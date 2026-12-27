using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using static FantasyMerchant.UI.ItemCardRules;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The window with a thing's details finds a place for everything that is said about the thing.</summary>
    public sealed class ItemCardRulesTests
    {
        private static readonly Regex Word = new(@"[^\s:·•,]+");
        private static readonly HashSet<string> Titles = new() { "Category", "Grade", "Quantity", "Owned", "Status" };        // said by the place where it stands

        private static Card Of(params string[] lines) => Read(string.Join("\r\n", lines));
        private static (Shape, string, string)[] Rows(Card card) => card.Rows.Select(r => (r.Shape, r.Words, r.Value)).ToArray();

        [Test]
        public void WorkshopGoods_HaveTheDailyIncomeIcon()
        {
            Card card = Of("Goods/day 18 G · Opex/day 6 G · Payback 10 days");
            Assert.AreEqual("up", card.Rows.Single(r => r.Words == "Goods/day").Icon);
        }

        private static IEnumerable<string> Lost(string words, Card card)
        {
            string all = string.Join(" ", card.Rows.Select(r => r.Words + " " + r.Value).Append(card.Sort).Append(card.Grade).Append(card.Count));
            var there = new HashSet<string>(Word.Matches(all).Select(m => m.Value));
            foreach (string line in words.Replace("no payback", "none").Split('\n').Select(l => l.Trim()).Where(l => l != "Effect:"))
            foreach (Match word in Word.Matches(line))
                if (!there.Contains(word.Value) && !(word.Index == 0 && Titles.Contains(word.Value))) yield return word.Value;
        }

        [Test]
        public void EveryThing_KeepsAllItsWords_AndEveryRowHasItsPicture()
        {
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
            string[] things = ItemDatabase.GetAllItemEntriesSnapshot().Select(e => e.id).Concat(BuildingDataCatalog.Database.buildings.Select(b => b.id))
                .Concat(ItemDatabase.GetAnimalDefinitions().Select(a => a.id)).Distinct().ToArray();
            Assert.That(things.Length, Is.GreaterThan(250));
            var wrong = new List<string>();
            foreach (string id in things)
            foreach (int tier in new[] { -1, 2 })
            {
                string words = ItemDetailPanelUiRules.FormatBody(id, 3, tier);
                Card card = Read(words);
                string lost = string.Join(" ", Lost(words, card));
                if (lost.Length > 0) wrong.Add($"{id}: not said any more: {lost}");
                if (card.Sort.Length == 0 || card.Count != "x3") wrong.Add($"{id}: what is it, and how many?");
                foreach (Row row in card.Rows)
                {
                    bool number = row.Shape is Shape.Fact or Shape.Bar or Shape.Point;
                    if (row.Words.Length == 0 || number == (row.Value.Length == 0)) wrong.Add($"{id}: {row.Shape} '{row.Words}' '{row.Value}'");
                    if (row.Shape != Shape.Point && !ItemCardPictures.Has("ic-" + row.Icon)) wrong.Add($"{id}: no picture for {row.Words}");
                    if (row.Words == "ID") wrong.Add($"{id}: shows its code");
                    if (row.Shape == Shape.Fact && card.Rows.Any(r => r != row && r.Words.EndsWith(row.Words) && r.Value.StartsWith(row.Value))) wrong.Add($"{id}: {row.Words} is said twice");
                }
            }
            Assert.That(wrong, Is.Empty);
        }

        [Test]
        public void AWeapon_HasItsGradeOnTheRibbon_ItsWearOnABar_AndItsWarning()
        {
            Card card = Of("Category: Weapon", "Grade: Epic", "Upgrade tier: +2", "Durability: 30/120", "Sell price: 783 G", "Status: Low durability — repair soon", "Quantity: x1");
            Assert.That((card.Sort, card.Grade, card.Level, card.Count), Is.EqualTo(("Weapon", "Epic", 4, "x1")));
            Assert.That(Rows(card), Is.EqualTo(new[]
            {
                (Shape.Fact, "Upgrade tier", "+2"), (Shape.Bar, "Durability", "30/120"), (Shape.Fact, "Sell price", "783 G"), (Shape.Warning, "Low durability — repair soon", ""),
            }));
            Assert.That(card.Rows[1].Share, Is.EqualTo(.25f));
            Assert.That(Of("Durability: 0/100").Rows[0].Share, Is.Zero);
        }

        [Test]
        public void TheGrades_ClimbFromCommonToLegendary()
        {
            string[] grades = { "Common", "Uncommon", "Rare", "Epic", "Legendary" };
            Assert.That(grades.Select(g => Of("Grade: " + g).Level), Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
            Assert.That(Of("Grade: Mythic").Level, Is.EqualTo(1), "a grade nobody knows still has a ribbon");
            Assert.That(Of("Category: Seed").Level, Is.Zero, "no grade, no ribbon");
        }

        [Test]
        public void AMeal_SaysOnceWhatItGives_AndHowLongItHelps()
        {
            Card soup = Of("Category: Food", "Sell price: 105 G", "HP +20", "Stamina +10", "Effect:", "  Restore HP +20 instantly", "  Restore Stamina +10 instantly", "Quantity: x3");
            Assert.That(Rows(soup), Is.EqualTo(new[] { (Shape.Fact, "Sell price", "105 G"), (Shape.Fact, "Restore HP", "+20 instantly"), (Shape.Fact, "Restore Stamina", "+10 instantly") }));
            Card egg = Of("Category: Food", "Effect:", "  Buff DEF +8%", "  5 min", "Quantity: x3");
            Assert.That(Rows(egg), Is.EqualTo(new[] { (Shape.Fact, "Buff DEF", "+8%, 5 min") }));
            Assert.That(Rows(Of("HP +20", "Effect:", "  Restore HP +200 instantly")), Has.Length.EqualTo(2), "another number is another thing to say");
        }

        [Test]
        public void ABuilding_HasItsMoneyInRowsOfItsOwn_AndItsBuffsUnderTheirHead()
        {
            Card card = Of("Category: Amusement", "Footprint: 5×5", "Income/day 0 G · Opex/day 1,000 G · Payback no payback", "Effect: All hero buffs", "Also: ATK DEF STA",
                "City buff (per placed copy):", "  • ATK +5%", "City buff caps (all amusement stacks):", "  • Swap cooldown -10% max", "  • ALL stats +10% (1 placed)", "Quantity: x1");
            Assert.That(Rows(card), Is.EqualTo(new[]
            {
                (Shape.Fact, "Footprint", "5×5"), (Shape.Fact, "Income/day", "0 G"), (Shape.Fact, "Opex/day", "1,000 G"), (Shape.Fact, "Payback", "none"), (Shape.Fact, "Effect", "All hero buffs"),
                (Shape.Fact, "Also", "ATK DEF STA"), (Shape.Head, "City buff (per placed copy)", ""), (Shape.Point, "ATK", "+5%"), (Shape.Head, "City buff caps (all amusement stacks)", ""),
                (Shape.Point, "Swap cooldown", "-10% max"), (Shape.Point, "ALL stats", "+10% (1 placed)"),
            }));
        }

        [Test]
        public void Furniture_SaysWhatItDoes_InNotes()
        {
            Card card = Of("House decoration", "Category: Tv", "Shop price: 400g", "TV — shows daily news.", "Enter your house and press Tab to place it.", "Owned: x2");
            Assert.That((card.Sort, card.Count), Is.EqualTo(("House decoration · Tv", "x2")));
            Assert.That(Rows(card), Is.EqualTo(new[] { (Shape.Fact, "Shop price", "400g"), (Shape.Note, "TV — shows daily news.", ""), (Shape.Note, "Enter your house and press Tab to place it.", "") }));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("\r\n \n:")]
        public void Nothing_IsNoTrouble(string words) => Assert.That(Read(words).Rows.All(r => r.Shape == Shape.Head && r.Words.Length == 0));

        [Test]
        public void EveryPictureOfTheWindow_IsPainted_AsLargeAsThePageLaysIt()
        {
            var wanted = new Dictionary<string, Vector2>
            {
                ["top"] = new(256, 150), ["front"] = new(256, 150), ["mid"] = new(256, 48), ["foot"] = new(256, 22), ["plate"] = new(256, 36), ["count"] = new(44, 22),
                ["rule"] = new(204, 9), ["leader"] = new(200, 1), ["under"] = new(60, 7), ["point"] = new(5, 5), ["gem-0"] = new(21, 21),
            };
            for (int level = 1; level <= 5; level++)
            {
                wanted["gem-" + level] = new(21, 21);
                wanted["grade-" + level] = new(66, 21);
                for (int turn = 0; turn < 3; turn++) wanted[$"halo-{level}-{turn}"] = new(150, 92);
            }
            for (int beat = 0; beat < 4; beat++) wanted["twinkle-" + beat] = new(9, 9);
            Assert.That(wanted.Where(w => !ItemCardPictures.Get(w.Key) || ItemCardPictures.Get(w.Key).rect.size != w.Value).Select(w => w.Key), Is.Empty);
        }
    }
}
