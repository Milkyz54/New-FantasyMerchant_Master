using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §26 H2/H3 / BH02 — raid boss hearts go through the drop table (no flat 40%); gold 50/80/120, one row per boss.</summary>
    public class BossRaidHeartTableV9Tests
    {
        private readonly List<GameObject> created = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in created)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            created.Clear();
        }

        [Test]
        public void DropTable_HasOneRowPerBoss_GoldAndRatesMatchSpec()
        {
            TextAsset csv = Resources.Load<TextAsset>("Data/BossHeartDropTable");
            Assert.IsNotNull(csv);
            string[] lines = csv.text.Replace("\r", string.Empty).Split('\n');
            Assert.AreEqual("BossID,HeartID,BaseDropRate,GoldReward", lines[0].Trim());

            var seen = new HashSet<string>();
            var expected = new Dictionary<string, (string heart, string rate, int gold)>
            {
                { "BOSS_T1", ("HEART_T1", "0.10", 50) },
                { "BOSS_T2", ("HEART_T2", "0.08", 80) },
                { "BOSS_T3", ("HEART_T3", "0.06", 120) }
            };
            ItemDatabase.EnsureLoaded();
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] c = line.Split(',');
                Assert.AreEqual(4, c.Length, line);
                Assert.IsTrue(seen.Add(c[0]), "duplicate bossId " + c[0]);
                Assert.IsTrue(expected.ContainsKey(c[0]), c[0]);
                Assert.AreEqual(expected[c[0]].heart, c[1]);
                Assert.AreEqual(expected[c[0]].rate, c[2]);
                Assert.AreEqual(expected[c[0]].gold, int.Parse(c[3]));
                Assert.IsTrue(ItemDatabase.TryGetItem(c[1], out _), c[1] + " must be in ItemDB");
            }

            Assert.AreEqual(3, seen.Count);
        }

        [TestCase("BOSS_T1", 50)]
        [TestCase("BOSS_T2", 80)]
        [TestCase("BOSS_T3", 120)]
        public void Loader_ReadsGoldRewardColumn(string bossId, int gold)
        {
            var loader = New("loader").AddComponent<BossHeartTableLoader>();
            loader.Initialize();
            Assert.IsTrue(loader.TryGet(bossId, out BossHeartData data));
            Assert.AreEqual(gold, data.GoldReward);
        }

        [Test]
        public void RaidBoss_IgnoresLegacyFlatChance_UsesTable()
        {
            InventorySystem inventory = BuildManager("BossID,HeartID,BaseDropRate\nBOSS_X,HEART_X,0.0\n");
            RaidBossEnemy boss = NewBoss(legacyChance: 1f);

            Invoke(boss, "HandleBossDrops");

            Assert.AreEqual(0, inventory.GetCount("HEART_X"), "rate 0 in the table → no heart even with legacy chance 1.0");
            Assert.AreEqual(0, inventory.GetCount("BossHeart"), "legacy item id is no longer granted");
        }

        [Test]
        public void RaidBoss_GrantsTableHeart_WhenTableRollSucceeds()
        {
            InventorySystem inventory = BuildManager("BossID,HeartID,BaseDropRate\nBOSS_X,HEART_X,1.0\n");
            RaidBossEnemy boss = NewBoss(legacyChance: 0f);

            Invoke(boss, "HandleBossDrops");

            Assert.AreEqual(1, inventory.GetCount("HEART_X"));
        }

        private InventorySystem BuildManager(string csv)
        {
            var manager = New("manager").AddComponent<BossHeartManager>();
            var calculator = New("calc").AddComponent<BossHeartDropCalculator>();
            var loader = New("loader").AddComponent<BossHeartTableLoader>();
            var ledger = New("ledger").AddComponent<LedgerSystem>();
            var inventory = New("inv").AddComponent<InventorySystem>();
            Set(calculator, "maxDropRate", 1f);
            Set(loader, "dropTableCsv", new TextAsset(csv));
            Set(manager, "tableLoader", loader);
            Set(manager, "dropCalculator", calculator);
            Set(manager, "guaranteeFirstHeartDrop", false);
            ledger.Initialize();
            inventory.Initialize();
            manager.Initialize(ledger, inventory);
            return inventory;
        }

        private RaidBossEnemy NewBoss(float legacyChance)
        {
            var boss = New("raidBoss").AddComponent<RaidBossEnemy>();
            Set(boss, "bossId", "BOSS_X");
            Set(boss, "bossHeartDropChance", legacyChance);
            return boss;
        }

        private GameObject New(string name)
        {
            var go = new GameObject(name);
            created.Add(go);
            return go;
        }

        private static void Set(object target, string field, object value)
        {
            FieldInfo f = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(f, field);
            f.SetValue(target, value);
        }

        private static void Invoke(object target, string method)
        {
            MethodInfo m = target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(m, method);
            m.Invoke(target, null);
        }
    }
}
