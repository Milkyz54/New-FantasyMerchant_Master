using System.Linq;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Whatever is done in the game has a noise that is really there (owner, 2026-12-26).</summary>
    public sealed class SoundNamesTests
    {
        private static void IsThere(string id, string whose)
        {
            Assert.IsNotNull(id, whose);
            Assert.IsNotNull(SoundTable.Find(id), $"{whose}: {id} is not in the table");
        }

        [Test]
        public void EveryHero_HasAWeaponThatIsHeard()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            string[] heroes = HeroProgressionDataCatalog.HeroRoster.heroes.Select(h => h.id).Where(id => WorldArt.Has("fx_" + id)).ToArray();
            Assert.GreaterOrEqual(heroes.Length, 7);
            foreach (string hero in heroes)
                foreach (string kind in new[] { "swing_", "hit_" }) IsThere(kind + hero, hero);
            IsThere("great", "a hard blow");
        }

        [Test]
        public void EveryMonster_CriesInItsOwnWay_AndFalls([NUnit.Framework.Range(1, 7)] int number)
        {
            string picture = "mob_MS00" + number;
            Assert.IsTrue(WorldArt.Has(picture), picture);
            Assert.AreEqual("ouch_MS00" + number, SoundNames.Pain(picture));
            CollectionAssert.AreEqual(new[] { "gone_MS00" + number, "puff" }, SoundNames.End(picture));
            foreach (string id in SoundNames.End(picture).Append(SoundNames.Pain(picture))) IsThere(id, picture);
            Assert.IsNull(SoundNames.Roar(picture), "only bosses roar");
        }

        [Test]
        public void AMonsterThatIsNewHere_BorrowsAVoice()
        {
            IsThere(SoundNames.Pain("mob_MS999"), "a new monster");
            IsThere(SoundNames.Roar("boss_SOMEBODY_NEW"), "a new boss");
            foreach (string id in SoundNames.End("boss_SOMEBODY_NEW")) IsThere(id, "a new boss");
            foreach (string hero in new[] { "HR000", "hero_HR001", null })
            {
                Assert.IsNull(SoundNames.Pain(hero));
                Assert.IsEmpty(SoundNames.End(hero));
            }
        }

        [Test]
        public void EveryBoss_RoarsWithItsOwnVoice()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                string id = DungeonFloorBosses.For(floor).Id;
                Assert.AreEqual("roar_" + id, SoundNames.Roar("boss_" + id));
                IsThere("roar_" + id, id);
                Assert.IsFalse(SoundNames.IsGiant("boss_" + id));
            }
            for (int i = 1; i <= 5; i++)
            {
                Assert.AreEqual("roar_BS00" + i, SoundNames.Roar("boss_BS00" + i));
                IsThere("roar_BS00" + i, "raid");
                Assert.IsTrue(SoundNames.IsGiant("boss_BS00" + i));
            }
            Assert.AreEqual("roar_APE", SoundNames.Roar(SoundNames.Lender));
            Assert.IsTrue(WorldArt.Has(SoundNames.Lender), "the lender has another picture now");
        }

        [TestCase(WorldToil.Chop, "i_Axe", false, "chop")]
        [TestCase(WorldToil.Chop, "i_RareAxe", false, "chop")]
        [TestCase(WorldToil.Chop, "i_Shovel", false, "mine")]
        [TestCase(WorldToil.Chop, "i_Shovel", true, "hoe")]
        [TestCase(WorldToil.Chop, "i_Hoe", false, "hoe")]
        [TestCase(WorldToil.Reap, "i_Sickle", false, "sickle")]
        [TestCase(WorldToil.Pour, "i_WateringCan", true, "pour")]
        [TestCase(WorldToil.Sow, null, true, "sow")]
        [TestCase(WorldToil.Pick, "i_Tomato", true, "harvest")]
        [TestCase(WorldToil.Pat, null, false, "yip")]
        public void EveryPieceOfWork_SoundsLikeItself(WorldToil how, string thing, bool soil, string id)
        {
            Assert.AreEqual(id, SoundNames.Toil(how, thing, soil));
            IsThere(id, how.ToString());
        }

        [Test]
        public void AnEgg_IsNotPulledOutOfTheGround()
        {
            ItemDatabase.EnsureLoaded();
            Assert.AreEqual("animal_product", ItemDatabase.TryGetItem("ChickenEgg", out ItemDbEntry egg) ? egg.category : null);
            Assert.IsNull(SoundNames.Toil(WorldToil.Pick, "i_ChickenEgg"));
        }

        [TestCase(WorldToil.Reach)]
        [TestCase(WorldToil.Strike)]
        [TestCase(WorldToil.Cheer)]
        [TestCase(WorldToil.Angle)]
        [TestCase(WorldToil.Catch)]
        public void WhatIsHeardInAnotherWay_IsNotHeardTwice(WorldToil how) => Assert.IsNull(SoundNames.Toil(how, "i_Axe"));

        [Test]
        public void Drinks_AreDrunk_AndSteaksAreNot()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in new[] { "HoneyLemonDrink", "FruitSmoothie", "GrapeJuice", "MixedFruitJuice", "CatnipTea", "CatnipHoneyTea", "WildHoneyDrink" })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), id);
                Assert.IsTrue(SoundNames.IsDrink(id), id);
            }
            foreach (string id in new[] { "SalmonSteak", "MilkSoup", "HoneyBread", "TomatoPasta" })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), id);
                Assert.IsFalse(SoundNames.IsDrink(id), id);
            }
            Assert.IsFalse(SoundNames.IsDrink(null));
        }

        [Test]
        public void AMessageThatSaysNo_SoundsLikeOne()
        {
            foreach (string no in new[] { ErrorToastRules.FormatInsufficientGold(500, 9), "Shovel is broken — repair it", "Water the crop first", "Nothing to harvest here", "Can't till here", "No seed left in bag",
                         "Watering can is empty — refill at the well", "Already tilled here", "Equip a Hoe first (right-click it in bag)", "Enter your house first, then Tab → House to place furniture.",
                         "Sell failed: Tomato x1", "Swap cooldown active: 0:12" })
                Assert.IsTrue(SoundNames.Refuses(no), no);
            foreach (string yes in new[] { "Harvested Tomato x3", "Planted Tomato — press E to water", "Soil filled in", "Watered! (4/10 charge left)", "Purchased Toro! Press Tab → Farm category to view and place.",
                         "Attack boosted to 61 after first Boss Heart.", "Boss Heart acquired: Slime Heart", "", null })
                Assert.IsFalse(SoundNames.Refuses(yes), yes);
        }

        [TestCase("CityIndoor", "ShopInterior_Seed", "shop_bell")]
        [TestCase("ShopInterior_Seed", "CityIndoor", "door")]
        [TestCase("Main", "Barn", "door")]
        [TestCase("Barn", "Main", "door")]
        [TestCase("Main", "ForestZone", "warp")]
        [TestCase("ForestZone", "Dungeon", "warp")]
        [TestCase("Main", "Main", null)]
        [TestCase(null, "Main", null)]
        public void EveryWay_IsHeard(string from, string to, string id)
        {
            Assert.AreEqual(id, SoundRules.Way(from, to));
            if (id != null) IsThere(id, $"{from} to {to}");
        }

        [Test]
        public void ASmallPiece_DoesNotCutOffAGreatOne()
        {
            Assert.IsTrue(SoundRules.GivesWay("levelup", "victory"));
            Assert.IsTrue(SoundRules.GivesWay("joy", "victory"));
            Assert.IsTrue(SoundRules.GivesWay("found", "joy"));
            Assert.IsFalse(SoundRules.GivesWay("levelup", "found"));
            Assert.IsFalse(SoundRules.GivesWay("faint", "victory"));
            Assert.IsFalse(SoundRules.GivesWay("levelup", null));
        }

        [Test]
        public void EverybodySpeaksInATone_ThatStaysTheirs()
        {
            foreach (string who in new[] { "Puri", "Niko", "Marisa", "Astra", "Zincrae", "Kappa" })
            {
                Assert.That(SpokenWords.Tone(who), Is.InRange(.88f, 1.16f), who);
                Assert.AreEqual(SpokenWords.Tone(who), SpokenWords.Tone(" " + who.ToUpperInvariant()), who);
            }
            Assert.Greater(new[] { "Puri", "Niko", "Marisa", "Astra", "Zincrae", "Kappa" }.Select(SpokenWords.Tone).Distinct().Count(), 2, "they all sound the same");
            Assert.AreEqual(1f, SpokenWords.Tone(null));
            Assert.Less(SpokenWords.Tone(SpokenWords.Ape), .6f);
        }

        [Test]
        public void WhatIsPressed_SoundsLikeAButton_AndWhatIsSetLikeASmallStep()
        {
            var host = new GameObject("Pressed", typeof(RectTransform));
            try
            {
                var button = new GameObject("Button", typeof(RectTransform)).AddComponent<Button>();
                button.transform.SetParent(host.transform);
                var slider = new GameObject("Slider", typeof(RectTransform)).AddComponent<Slider>();
                slider.transform.SetParent(host.transform);
                Assert.AreEqual("press", SoundNames.Press(button));
                Assert.AreEqual("tick", SoundNames.Press(slider));
                button.interactable = false;
                Assert.AreEqual("deny", SoundNames.Press(button));
                Assert.IsNull(SoundNames.Press(null));
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
    }
}
