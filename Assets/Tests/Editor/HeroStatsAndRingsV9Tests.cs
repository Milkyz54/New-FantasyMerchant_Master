using FantasyMerchant.Combat.Dungeon;
using System.Linq;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Until 2026-12-21 nothing read a hero's base HP and attack or a ring's effect: the Dragon Knight fought exactly
    /// like the Merchant, and a ring gave nothing. Owner: the Merchant stays at 130 / 10 and the others differ from him
    /// as Hero_System_Design_v1_7 says; ring effects the game has no mechanism for become the same average gain.
    /// </summary>
    public sealed class HeroStatsAndRingsV9Tests
    {
        private const string FiveSlotKey = "fm.hero5slot.HR000";
        private string backup;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroProgressionDataCatalog.EnsureLoaded();
            backup = PlayerPrefs.HasKey(FiveSlotKey) ? PlayerPrefs.GetString(FiveSlotKey) : null;
            HeroFiveSlotEquipmentStore.ClearForTests();
            HeroFiveSlotEquipmentStore.ClearSlot(HeroProgressionRules.MerchantHeroId, EquipmentFiveSlotKind.RingLeft);
            HeroFiveSlotEquipmentStore.ClearSlot(HeroProgressionRules.MerchantHeroId, EquipmentFiveSlotKind.RingRight);
            EquipmentDurabilityStore.ClearForTests();
        }

        [TearDown]
        public void TearDown()
        {
            if (backup == null)
            {
                PlayerPrefs.DeleteKey(FiveSlotKey);
            }
            else
            {
                PlayerPrefs.SetString(FiveSlotKey, backup);
            }

            HeroFiveSlotEquipmentStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
        }

        [Test]
        public void HeroWear_SaveReload_TradeThroughWardrobe_NoCrossRepair()
        {
            var go = new GameObject("HeroWearTest");
            var previous = HeroUnlockStateSystem.Instance;
            var roster = previous != null ? previous : go.AddComponent<HeroUnlockStateSystem>();
            string[] saved = roster.CaptureUnlockedHeroIds();
            string active = roster.ActiveHeroId;
            string key = EquipmentDurabilitySaveBridge.PlayerPrefsKey;
            var backupWear = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
            try
            {
                roster.ResetRuntimeForTests();
                roster.UnlockHero("HR001");
                const string id = "AR-MC03";
                EquipmentDurabilityStore.ApplySnapshot(new[] { id, id }, new[] { 16, 75 });
                EquipmentDurabilityStore.TransferWardrobe(id, true);
                Assert.IsTrue(roster.SetActiveHero("HR001"));
                Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent(id));
                EquipmentDurabilityStore.TransferWardrobe(id, false);
                Assert.AreEqual(75, EquipmentDurabilityStore.GetCurrent(id));
                EquipmentDurabilityStore.ApplyWear(id, 5);
                EquipmentDurabilitySaveBridge.CaptureAndSave();
                EquipmentDurabilityStore.ClearForTests();
                Assert.IsTrue(roster.SetActiveHero("HR000"));
                Assert.IsTrue(EquipmentDurabilitySaveBridge.TryApplySaved());
                Assert.AreEqual(16, EquipmentDurabilityStore.GetCurrent(id));
                EquipmentDurabilityStore.RepairOne(id);
                Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent(id));
                Assert.IsTrue(roster.SetActiveHero("HR001"));
                Assert.AreEqual(70, EquipmentDurabilityStore.GetCurrent(id));
                EquipmentDurabilityStore.RemoveSoldCopy(id);
                Assert.AreEqual(100, EquipmentDurabilityStore.GetCurrent(id));
            }
            finally
            {
                roster.ApplyUnlockedHeroIds(saved, active);
                if (backupWear == null) PlayerPrefs.DeleteKey(key);
                else PlayerPrefs.SetString(key, backupWear);
                PlayerPrefs.Save();
                Object.DestroyImmediate(go);
                if (previous == null) HeroUnlockStateSystem.ClearInstanceForTests();
            }
        }

        [Test]
        public void OldAxe_NewAxe_Save_Break_RepairExactlyOne()
        {
            EquipmentDurabilityStore.ApplySnapshot(new[] { "Axe" }, new[] { 7 });
            EquipmentDurabilityStore.RegisterFresh("Axe", 1);
            Assert.AreEqual(7, EquipmentDurabilityStore.GetCurrent("Axe"));
            EquipmentDurabilityStore.ApplyWear("Axe", 7);
            EquipmentDurabilityStore.ApplyWear("Axe", 12);
            EquipmentDurabilityStore.CaptureSnapshot(out var ids, out var values);
            Assert.AreEqual(2, ids.Length);
            EquipmentDurabilityStore.ApplySnapshot(ids, values);
            Assert.AreEqual(88, EquipmentDurabilityStore.GetCurrent("Axe"));
            Assert.AreEqual(0, EquipmentDurabilityStore.RepairTarget("Axe"));
            EquipmentDurabilityStore.RepairOne("Axe");
            Assert.AreEqual(88, EquipmentDurabilityStore.RepairTarget("Axe"));
            EquipmentDurabilityStore.CaptureSnapshot(out _, out values);
            CollectionAssert.AreEquivalent(new[] { 88, 100 }, values);
        }

        [Test]
        public void Demand_RewardDiversification_KeepPositiveMarginalIncome()
        {
            Assert.AreEqual(1f, FantasyMerchant.City.PassiveIncomeSystem.LocalDemand(3));
            for (int i = 4; i <= 100; i++)
                Assert.AreEqual(.55f, i * FantasyMerchant.City.PassiveIncomeSystem.LocalDemand(i) -
                    (i - 1) * FantasyMerchant.City.PassiveIncomeSystem.LocalDemand(i - 1), .0001f);
        }

        [Test]
        public void ActiveHeroAbilities_BoundsAndCooldowns()
        {
            Assert.AreEqual(95, HeroStatsAndRingsRules.ShopPrice(100, "HR000"));
            Assert.AreEqual(92, HeroStatsAndRingsRules.ShopPrice(100, "HR000", 3));
            Assert.AreEqual(100, HeroStatsAndRingsRules.ShopPrice(100, "HR002"));
            Assert.AreEqual(.32f, HeroSwing.Interval("HR002", .4f), .001f);
            Assert.AreEqual(115, HeroSwing.Damage("HR003", 100, 1), .001f);
            Assert.AreEqual(150, HeroSwing.Damage("HR005", 100, .249f));
            Assert.AreEqual(100, HeroSwing.Damage("HR005", 100, .25f));
        }

        [TestCase("HR000", 130, 10)]
        [TestCase("HR001", 160, 12)]
        [TestCase("HR002", 120, 17)]
        [TestCase("HR003", 110, 27)]
        [TestCase("HR004", 180, 14)]
        [TestCase("HR005", 130, 32)]
        [TestCase("HR006", 220, 37)]
        public void EachHero_HasItsOwnHpAndAttack_AtLevelOne(string heroId, int hp, int attack)
        {
            HeroRosterEntryJson hero = Hero(heroId), merchant = Hero("HR000");
            Assert.AreEqual(hp, 130 + HeroStatsAndRingsRules.HpExtra(hero, merchant), heroId + " HP");
            Assert.AreEqual(attack, 10 + HeroStatsAndRingsRules.AttackExtra(hero, merchant, 1), heroId + " ATK");
        }

        [Test]
        public void Attack_GrowsWithLevel_ByThePlansFormula()
        {
            HeroRosterEntryJson merchant = Hero("HR000"), knight = Hero("HR006");
            Assert.AreEqual(13, 10 + HeroStatsAndRingsRules.AttackExtra(merchant, merchant, 5), "8 x (1 + 0.08 x 4) = 10.56, rounds to 11");
            Assert.AreEqual(170, 10 + HeroStatsAndRingsRules.AttackExtra(knight, merchant, 20), "35 x (1 + 0.2 x 19) = 168");
        }

        [Test]
        public void EveryRing_DoesSomething()
        {
            foreach (string id in WeaponCraftByHeroCatalog.GetRecipeIds()
                         .Select(r => { WeaponCraftByHeroCatalog.TryGetRecipe(r, out WeaponCraftByHeroRecipeJson x); return x.outputItemId; })
                         .Where(i => i.StartsWith("RG-")))
            {
                Assert.IsFalse(string.IsNullOrEmpty(HeroStatsAndRingsRules.DescribeRing(id)), id + " gives nothing");
            }

            Assert.AreEqual("HP +20, damage taken -5%", HeroStatsAndRingsRules.DescribeRing("RG-WR02"));
            Assert.AreEqual("hero EXP +15%, farming EXP +15%, fishing EXP +15%", HeroStatsAndRingsRules.DescribeRing("RG-GL04"));
        }

        [Test]
        public void TwoRings_AddUp_AndABrokenOneGivesNothing()
        {
            string hero = HeroProgressionRules.MerchantHeroId;
            HeroFiveSlotEquipmentStore.SetEquipped(hero, EquipmentFiveSlotKind.RingLeft, "RG-MC02");
            HeroFiveSlotEquipmentStore.SetEquipped(hero, EquipmentFiveSlotKind.RingRight, "RG-MC01");
            HeroRingTotals t = HeroStatsAndRingsRules.RingsNow();
            Assert.AreEqual(15, t.DropPercent);
            Assert.AreEqual(3, t.ShopDiscountPercent);
            Assert.AreEqual(97, HeroStatsAndRingsRules.ApplyShopDiscount(100));
            Assert.AreEqual(1.15f, HeroStatsAndRingsRules.DropChanceScale(), 1e-5f);

            EquipmentDurabilityStore.SetCurrent("RG-MC02", 0);
            Assert.AreEqual(5, HeroStatsAndRingsRules.RingsNow().DropPercent, "a broken ring is not worn for its effect");
            Assert.AreEqual(100, HeroStatsAndRingsRules.ApplyShopDiscount(100));
        }

        [Test]
        public void TheHero_TakesTheRingsHpAttackAndDamage()
        {
            var go = new GameObject("HeroStatsTestPlayer");
            try
            {
                PlayerStats stats = go.AddComponent<PlayerStats>();
                stats.ApplyBaseVitals(130f, 125f);
                float bare = stats.Attack;
                stats.SetHeroAttackBonuses(27f, 15);
                Assert.AreEqual((bare + 27f) * 1.15f, stats.Attack, 0.01f);

                stats.ApplyHeroMaxHp(220f);
                Assert.AreEqual(220f, stats.MaxHp);
                Assert.AreEqual(220, stats.CurrentHp, "a full bar stays full");
                stats.TakeDamage(100, isAttack: false);
                stats.ApplyHeroMaxHp(150f);
                Assert.AreEqual(120, stats.CurrentHp, "the HP the hero has is kept");

                HeroFiveSlotEquipmentStore.SetEquipped(HeroProgressionRules.MerchantHeroId, EquipmentFiveSlotKind.RingLeft, "RG-WR02");
                Assert.AreEqual(19, HeroStatsAndRingsRules.ScaleDamageTaken(20), "-5%");
                Assert.AreEqual(1, HeroStatsAndRingsRules.ScaleDamageTaken(1), "never down to nothing");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private static HeroRosterEntryJson Hero(string id) =>
            HeroProgressionDataCatalog.HeroRoster.heroes.First(h => h.id == id);
    }
}
