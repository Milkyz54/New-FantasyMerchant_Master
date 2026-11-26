using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §26 Part B — BH03 (save pity/first heart/boost), BH04/H6 (no free heart loss), BH05/H5 (tier weights).</summary>
    public class BossHeartPartBV9Tests
    {
        private readonly List<Object> created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            HeroGradeRollTable.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in created)
            {
                if (o != null)
                {
                    Object.DestroyImmediate(o);
                }
            }

            created.Clear();
            HeroGradeRollTable.ResetForTests();
        }

        // ---------- BH05 / H5 ----------

        [TestCase(1, 55, 28, 14, 3)]
        [TestCase(2, 30, 35, 25, 10)]
        [TestCase(3, 10, 25, 40, 25)]
        public void Bh05_WeightsComeFromCsv_PerTier(int tier, int c, int b, int a, int s)
        {
            CollectionAssert.AreEqual(new[] { c, b, a, s }, HeroGradeRollTable.GetWeights(tier));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Bh05_TenThousandRolls_FixedSeed_WithinTwoPercent(int tier)
        {
            int[] w = HeroGradeRollTable.GetWeights(tier);
            var rng = new System.Random(20261126);
            var counts = new int[4];
            const int n = 10000;
            for (int i = 0; i < n; i++)
            {
                counts[(int)HeroGradeRollTable.Pick(tier, rng)]++;
            }

            for (int g = 0; g < 4; g++)
            {
                double actual = counts[g] * 100.0 / n;
                Assert.AreEqual(w[g], actual, 2.0, $"tier {tier} grade {(HeroGrade)g}");
            }
        }

        [Test]
        public void Bh05_RosterReroll_SameSeedSameResult_UsesTier()
        {
            HeroRosterSystem roster = NewRoster(HeroGrade.C);
            Assert.IsTrue(roster.RerollHeroGrade("HERO_A", 4242, 3));
            HeroGrade first = roster.Heroes[0].grade;
            Assert.IsTrue(roster.RerollHeroGrade("HERO_A", 4242, 3));
            Assert.AreEqual(first, roster.Heroes[0].grade, "deterministic with an external seed");
        }

        // ---------- BH04 / H6 ----------

        [TestCase(HeroGrade.A, "HEART_T2")]
        [TestCase(HeroGrade.S, "HEART_T2")]
        [TestCase(HeroGrade.A, "HEART_T1")]
        [TestCase(HeroGrade.S, "HEART_T3")]
        public void Bh04_HeroAtOrAboveTarget_RejectsAndKeepsHeart(HeroGrade current, string heartId)
        {
            HeroRosterSystem roster = NewRoster(current);
            InventorySystem inventory = NewInventory();
            inventory.AddItem(heartId, 1);
            HeroGradeExchangeSystem exchange = NewComponent<HeroGradeExchangeSystem>("exchange");
            exchange.Initialize(roster, inventory);

            Assert.IsFalse(exchange.ExchangeBossHeartForGrade("HERO_A", heartId));

            Assert.AreEqual(1, inventory.GetCount(heartId), "heart must not be lost");
            Assert.AreEqual(current, roster.Heroes[0].grade);
        }

        [Test]
        public void Bh04_HeroBelowTarget_ConsumesOneHeart_AndUpgrades()
        {
            HeroRosterSystem roster = NewRoster(HeroGrade.B);
            InventorySystem inventory = NewInventory();
            inventory.AddItem("HEART_T3", 2);
            HeroGradeExchangeSystem exchange = NewComponent<HeroGradeExchangeSystem>("exchange");
            exchange.Initialize(roster, inventory);

            Assert.IsTrue(exchange.ExchangeBossHeartForGrade("HERO_A", "HEART_T3"));

            Assert.AreEqual(1, inventory.GetCount("HEART_T3"));
            Assert.AreEqual(HeroGrade.S, roster.Heroes[0].grade);
        }

        // ---------- BH03 / H4 ----------

        [Test]
        public void Bh03_PityFirstHeartAndBoost_SurviveSaveLoad_NotGrantedTwice()
        {
            InventorySystem inventory = NewInventory();
            BossHeartManager manager = NewManager(inventory, "BossID,HeartID,BaseDropRate\nBOSS_X,HEART_X,0.0\n");
            PlayerStats player = NewComponent<PlayerStats>("player");

            // First heart is guaranteed (rate 0) and applies the +30% boost once.
            Assert.IsTrue(manager.TryRollAndGrant("BOSS_X", new DropContext { PlayerProxy = player }, "test"));
            Assert.IsTrue(manager.FirstHeartGranted);
            Assert.AreEqual(30, manager.FirstHeartBoostAppliedPercent);

            manager.RestoreState(new[] { "BOSS_X" }, new[] { 7 }, true, 30, null); // pretend 7 fails accumulated
            var file = new GameSaveFile();
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            GameSaveFile reloaded = JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(file));
            Assert.IsTrue(reloaded.hasBossHeartState);

            // Fresh runtime state (as after restarting the game) → apply the save.
            manager.RestoreState(null, null, false, 0, null);
            SetField(player, "bossHeartAttackMultiplier", 1f);
            EconomyV9SaveBridgeApplyWithPlayer(reloaded, player, manager);

            Assert.AreEqual(7, manager.GetPity("BOSS_X"));
            Assert.IsTrue(manager.FirstHeartGranted);
            Assert.AreEqual(1.3f, (float)GetField(player, "bossHeartAttackMultiplier"), 0.0001f, "boost restored once");

            int heartsBefore = inventory.GetCount("HEART_X");
            Assert.IsFalse(manager.TryRollAndGrant("BOSS_X", new DropContext { PlayerProxy = player }, "test"),
                "first-heart guarantee must not fire again after reload (rate 0)");
            Assert.AreEqual(heartsBefore, inventory.GetCount("HEART_X"));
        }

        [Test]
        public void Bh03_LegacySave_WithoutBossHeartState_LeavesManagerUnchanged()
        {
            InventorySystem inventory = NewInventory();
            BossHeartManager manager = NewManager(inventory, "BossID,HeartID,BaseDropRate\nBOSS_X,HEART_X,0.0\n");
            manager.RestoreState(new[] { "BOSS_X" }, new[] { 3 }, true, 0, null);

            GameSaveFile legacy = JsonUtility.FromJson<GameSaveFile>("{\"saveDataVersion\":1,\"gold\":0}");
            Assert.IsFalse(legacy.hasBossHeartState);
            EconomyV9SaveBridge.ApplyFromSaveFile(legacy);

            Assert.AreEqual(3, manager.GetPity("BOSS_X"));
            Assert.IsTrue(manager.FirstHeartGranted);
        }

        // ---------- helpers ----------

        private static void EconomyV9SaveBridgeApplyWithPlayer(GameSaveFile file, PlayerStats player, BossHeartManager manager)
        {
            // Same call the bridge makes, with the test's PlayerStats (PlayerStats.Instance is not set in EditMode).
            EconomyV9SaveBridge.ApplyFromSaveFile(file);
            manager.RestoreState(file.bossHeartPityBossIds, file.bossHeartPityCounts, file.bossHeartFirstGranted, file.bossHeartFirstBoostPercent, player);
        }

        private HeroRosterSystem NewRoster(HeroGrade grade)
        {
            var roster = NewComponent<HeroRosterSystem>("roster");
            var hero = ScriptableObject.CreateInstance<HeroData>();
            created.Add(hero);
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", grade);
            SetField(roster, "starterHeroes", new List<HeroData> { hero });
            roster.Initialize();
            return roster;
        }

        private InventorySystem NewInventory()
        {
            var inv = NewComponent<InventorySystem>("inventory");
            inv.Initialize();
            return inv;
        }

        private BossHeartManager NewManager(InventorySystem inventory, string csv)
        {
            var manager = NewComponent<BossHeartManager>("manager");
            var calc = NewComponent<BossHeartDropCalculator>("calc");
            var loader = NewComponent<BossHeartTableLoader>("loader");
            var ledger = NewComponent<LedgerSystem>("ledger");
            SetField(calc, "maxDropRate", 1f);
            SetField(loader, "dropTableCsv", new TextAsset(csv));
            SetField(manager, "tableLoader", loader);
            SetField(manager, "dropCalculator", calc);
            ledger.Initialize();
            manager.Initialize(ledger, inventory);
            return manager;
        }

        private T NewComponent<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            created.Add(go);
            return go.AddComponent<T>();
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo f = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(f, fieldName);
            f.SetValue(target, value);
        }

        private static object GetField(object target, string fieldName)
        {
            FieldInfo f = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(f, fieldName);
            return f.GetValue(target);
        }
    }
}
