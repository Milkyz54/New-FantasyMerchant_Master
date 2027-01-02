using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The eighty achievements, their pictures and their words, and what the trophy hall tells of them. Everything here works with an invented player.</summary>
    public sealed class TrophyListTests
    {
        private const string Steam = "Doc/Dev/Achievements/Steam/";

        [Test]
        public void ThereAreEighty_EachWithANameOfItsOwn()
        {
            Assert.AreEqual(80, TrophyList.All.Count);
            for (int i = 0; i < 80; i++)
            {
                Trophy one = TrophyList.All[i];
                Assert.AreEqual(i + 1, one.Number);
                Assert.AreEqual($"ACH_FM_{i + 1:000}", one.Id);
                Assert.GreaterOrEqual(one.Goal, 1, one.Name);
                Assert.IsNotEmpty(one.Name);
                Assert.IsNotEmpty(one.Tale);
            }

            Assert.AreEqual(80, TrophyList.All.Select(t => t.Name).Distinct().Count());
            Assert.AreEqual(80, TrophyList.All.Select(t => t.Tale).Distinct().Count());
            for (int g = 1; g <= TrophyList.Groups; g++) Assert.AreEqual(TrophyList.PerGroup, TrophyList.All.Count(t => t.Group == g), TrophyList.Full[g]);
        }

        [Test]
        public void TwentySevenAreHidden_AndOnlyTheVeryLastIsTheLast()
        {
            int[] hidden = { 22, 24, 46, 47, 52, 53, 54, 55, 56, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79 };
            CollectionAssert.AreEqual(hidden, TrophyList.All.Where(t => t.Hidden).Select(t => t.Number));
            CollectionAssert.AreEqual(new[] { 80 }, TrophyList.All.Where(t => t.Show == TrophyShow.Last).Select(t => t.Number));
            Assert.AreEqual(TrophyShow.Loud, TrophyList.Get(1).Show);
        }

        [Test]
        public void EveryTrophy_HasItsPictures_AndAHiddenOneOnlyACurtain()
        {
            foreach (Trophy one in TrophyList.All)
            {
                Sprite on = TrophyPictures.Trophy("on" + one.Number), off = TrophyPictures.Trophy(one.Hidden ? "veil" + one.Group : "off" + one.Number);
                Assert.IsTrue(on, one.Name);
                Assert.IsTrue(off, one.Name);
                Assert.AreEqual(new Vector2(64f, 64f), on.rect.size, one.Name);
                Assert.AreEqual(new Vector2(64f, 64f), off.rect.size, one.Name);
                if (one.Hidden) Assert.IsNull(TrophyPictures.Trophy("off" + one.Number), one.Name + ": a grey picture would tell what it is.");
            }

            for (int g = 0; g <= TrophyList.Groups; g++) Assert.IsTrue(TrophyPictures.Trophy("group" + g), "group " + g);
        }

        [Test]
        public void ThePicturesForTheShop_AreTheSameDots_FourTimesAsLarge()
        {
            foreach (Trophy one in TrophyList.All)
                foreach (string end in new[] { "_on.png", "_off.png" })
                {
                    Color32[] small = Dots(Steam + "Masters/" + one.Id + end, 64), large = Dots(Steam + "Steam256/" + one.Id + end, 256);
                    for (int i = 0; i < large.Length; i += 7)
                    {
                        Color32 a = large[i], b = small[i / 256 / 4 * 64 + i % 256 / 4];
                        if (a.r != b.r || a.g != b.g || a.b != b.b || a.a != 255) Assert.Fail($"{one.Name}{end}: another dot at {i % 256}, {i / 256}");
                    }
                }
        }

        [Test]
        public void TheLockedPictures_OfHiddenOnes_AreAllAlikeInAGroup()
        {
            foreach (IGrouping<int, Trophy> group in TrophyList.All.Where(t => t.Hidden).GroupBy(t => t.Group))
            {
                byte[] first = File.ReadAllBytes(Steam + "Masters/" + group.First().Id + "_off.png");
                foreach (Trophy one in group) CollectionAssert.AreEqual(first, File.ReadAllBytes(Steam + "Masters/" + one.Id + "_off.png"), one.Name);
            }
        }

        [Test]
        public void EveryWordOfTheHall_IsSaidInEveryLanguage()
        {
            var words = new List<string>
            {
                "Achievements", TrophyTabs.Progress, TrophyTabs.Trophies, "Everything", "Earned", "Not Yet", "Not earned yet", "Trophy Earned!", "A Special Trophy!", "The Last Trophy!", "12 Trophies Earned!",
                "They are all in your trophy hall.", TrophyRules.HiddenName, TrophyRules.HiddenTale, TrophyRules.NothingYet, TrophyRules.NothingLeft,
            };
            words.AddRange(TrophyList.Short.Concat(TrophyList.Full));
            words.AddRange(TrophyList.All.SelectMany(t => new[] { t.Name, t.Tale }));
            foreach (GameLanguage.Tongue tongue in GameLanguage.All.Skip(1))
            {
                LanguageBook book = LanguageBook.Read(tongue.Code);
                foreach (string one in words) book.Say(one);
                CollectionAssert.IsEmpty(book.Missing, tongue.Code);
                StringAssert.Contains("12", book.Say("12 Trophies Earned!"), tongue.Code);
                string[] said = TrophyList.All.Select(t => book.Say(t.Name)).ToArray();
                Assert.AreEqual(80, said.Distinct().Count(), tongue.Code + ": two have the same name: " + string.Join(", ", said.GroupBy(s => s).Where(g => g.Count() > 1).Select(g => g.Key)));
            }
        }

        [Test]
        public void TheWordsOfHiddenOnes_AreNotOnThePage_BeforeTheyAreEarned()
        {
            var player = new TrophyMemory();
            foreach (Trophy one in TrophyList.All.Where(t => t.Hidden))
            {
                player.Set(one.Number, one.Goal - 1);
                Assert.AreEqual(TrophyRules.HiddenName, TrophyRules.NameOf(one, player));
                Assert.AreEqual(TrophyRules.HiddenTale, TrophyRules.TaleOf(one, player));
                Assert.AreEqual("veil" + one.Group, TrophyRules.PictureOf(one, player));
                Assert.IsFalse(TrophyRules.ShowsWay(one, player), one.Name + ": a count would tell of it.");
                player.Earn(one.Number);
                Assert.AreEqual(one.Name, TrophyRules.NameOf(one, player));
                Assert.AreEqual(one.Tale, TrophyRules.TaleOf(one, player));
                Assert.AreEqual("on" + one.Number, TrophyRules.PictureOf(one, player));
            }
        }

        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(40, 50)]
        [TestCase(79, 98)]
        [TestCase(80, 100)]
        public void TheSums_AreRight(int got, int percent)
        {
            var player = new TrophyMemory();
            player.First(got);
            Assert.AreEqual((got, 80), TrophyRules.Sum(0, player));
            Assert.AreEqual(percent, TrophyRules.Percent(got, 80));
            Assert.AreEqual(got, Enumerable.Range(1, 10).Sum(g => TrophyRules.Sum(g, player).got));
            Assert.AreEqual(got, TrophyRules.Pick(0, TrophyFilter.Earned, player).Count);
            Assert.AreEqual(80 - got, TrophyRules.Pick(0, TrophyFilter.NotYet, player).Count);
            Assert.AreEqual(80, TrophyRules.Pick(0, TrophyFilter.Everything, player).Count);
            for (int g = 1; g <= 10; g++) Assert.AreEqual(8, TrophyRules.Pick(g, TrophyFilter.Earned, player).Count + TrophyRules.Pick(g, TrophyFilter.NotYet, player).Count);
        }

        [Test]
        public void WhatIsNotEarned_IsNeverQuiteFull()
        {
            var player = new TrophyMemory();
            Trophy coins = TrophyList.Get(3);
            Assert.AreEqual(1000, coins.Goal);
            player.Set(3, 999);
            Assert.AreEqual(.99f, TrophyRules.Way(coins, player), .0001f);
            Assert.AreEqual("999 / 1,000", TrophyRules.WayWords(coins, player));
            player.Set(3, 500);
            Assert.AreEqual(.5f, TrophyRules.Way(coins, player), .0001f);
            player.Set(3, -4);
            Assert.AreEqual(0f, TrophyRules.Way(coins, player));
            player.Set(3, 5_000_000_000);
            Assert.AreEqual("1,000 / 1,000", TrophyRules.WayWords(coins, player));
            Assert.Less(TrophyRules.Way(coins, player), 1f);
            player.Earn(3);
            Assert.AreEqual(1f, TrophyRules.Way(coins, player));
            Assert.IsFalse(TrophyRules.ShowsWay(coins, player));
            Assert.IsFalse(TrophyRules.ShowsWay(TrophyList.Get(1), player), "Nothing is counted there.");
        }

        [Test]
        public void Notices_ComeOneAfterTheOther_AndNoneTwice()
        {
            var queue = new TrophyQueue();
            Assert.IsTrue(queue.Add(3));
            Assert.IsTrue(queue.Add(1));
            Assert.IsFalse(queue.Add(3));
            Assert.IsFalse(queue.Add(0));
            Assert.IsFalse(queue.Add(81));
            Assert.IsTrue(queue.Next(out TrophyQueue.Notice first));
            Assert.AreEqual(3, first.First.Number);
            Assert.IsTrue(queue.Next(out TrophyQueue.Notice second));
            Assert.AreEqual(1, second.First.Number);
            Assert.AreEqual(TrophyShow.Loud, second.Show);
            Assert.Less(first.Seconds, second.Seconds, "The first one makes room, the special one takes its time.");
            Assert.IsFalse(queue.Next(out _));
            Assert.IsFalse(queue.Add(1), "It was told already.");
            queue.Forget();
            Assert.IsTrue(queue.Add(1), "Another player.");
        }

        [Test]
        public void AWholeHandful_SharesANotice_AndTheLastOneHasItsOwn()
        {
            var queue = new TrophyQueue();
            queue.Add(80);
            for (int i = 1; i <= 40; i++) queue.Add(i);
            Assert.IsTrue(queue.Next(out TrophyQueue.Notice all));
            Assert.IsTrue(all.Together);
            Assert.AreEqual(40, all.About.Count);
            Assert.IsTrue(queue.Next(out TrophyQueue.Notice last));
            Assert.IsFalse(last.Together);
            Assert.AreEqual(TrophyShow.Last, last.Show);
            Assert.IsFalse(queue.Next(out _));
        }

        /// <summary>The hall stays a view. Only the record may access local awards and relationship evidence.</summary>
        [Test]
        public void TheHall_OnlyUsesTheRecordAndNoSteam()
        {
            var forbidden = new Regex(@"\b(SaveSystem|PlayerPrefs|LedgerSystem|InventorySystem|MarketSystem|GameBootstrapper|CsvDataLibrary|HeroRosterSystem|MarriageSystem|CityFinanceSystem|Steamworks|SteamManager)\b");
            foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts/Achievements"), "*.cs", SearchOption.AllDirectories))
            {
                string source = File.ReadAllText(file);
                if (Path.GetFileName(file) == "TrophyBook.cs") source = source.Replace("PlayerPrefs", "");
                if (Path.GetFileName(file) == "TrophyTown.cs") source = source.Replace("MarriageSystem", "");
                Assert.IsFalse(forbidden.IsMatch(source), Path.GetFileName(file));
            }
            foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories))
                if (!file.Replace('\\', '/').Contains("/Achievements/")) Assert.IsFalse(Regex.IsMatch(File.ReadAllText(file), @"\bTrophy(Page|Toast|List|Sounds)\b"), Path.GetFileName(file));
            Assert.IsFalse(UnityEditor.EditorBuildSettings.scenes.Any(s => s.path.Contains("AchievementTrial")), "The trial scene is in no build.");
        }

        private static Color32[] Dots(string path, int size)
        {
            var picture = new Texture2D(2, 2);
            Assert.IsTrue(picture.LoadImage(File.ReadAllBytes(path)), path);
            Assert.AreEqual(size, picture.width, path);
            Assert.AreEqual(size, picture.height, path);
            Color32[] dots = picture.GetPixels32();
            Object.DestroyImmediate(picture);
            return dots;
        }
    }
}
