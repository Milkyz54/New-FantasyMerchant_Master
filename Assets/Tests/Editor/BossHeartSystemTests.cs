using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BossHeartSystemTests
    {
        [Test]
        public void TableLoader_ReadsBossHeartRows()
        {
            var go = new GameObject("loader");
            var loader = go.AddComponent<BossHeartTableLoader>();
            SetPrivateField(loader, "dropTableCsv", new TextAsset("BossID,HeartID,BaseDropRate\nBOSS_X,HEART_X,0.2\n"));
            loader.Initialize();

            bool ok = loader.TryGet("BOSS_X", out BossHeartData data);
            Assert.IsTrue(ok);
            Assert.AreEqual("HEART_X", data.HeartId);
            Assert.AreEqual(0.2f, data.BaseDropRate);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void BossHeartManager_GrantsHeart_WhenRollSucceeds()
        {
            var managerGo = new GameObject("manager");
            var calcGo = new GameObject("calc");
            var loaderGo = new GameObject("loader");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inv");

            var manager = managerGo.AddComponent<BossHeartManager>();
            var calculator = calcGo.AddComponent<BossHeartDropCalculator>();
            var loader = loaderGo.AddComponent<BossHeartTableLoader>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            SetPrivateField(calculator, "maxDropRate", 1f);
            SetPrivateField(loader, "dropTableCsv", new TextAsset("BossID,HeartID,BaseDropRate\nBOSS_X,HEART_X,1.0\n"));
            SetPrivateField(manager, "tableLoader", loader);
            SetPrivateField(manager, "dropCalculator", calculator);

            ledger.Initialize();
            inventory.Initialize();
            manager.Initialize(ledger, inventory);
            bool dropped = manager.TryRollAndGrant("BOSS_X", new DropContext(), "Dungeon");

            Assert.IsTrue(dropped);
            Assert.AreEqual(1, inventory.GetCount("HEART_X"));

            Object.DestroyImmediate(managerGo);
            Object.DestroyImmediate(calcGo);
            Object.DestroyImmediate(loaderGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        [Test]
        public void BossHeartManager_GuaranteesFirstDrop_EvenAtZeroRate()
        {
            var managerGo = new GameObject("manager");
            var calcGo = new GameObject("calc");
            var loaderGo = new GameObject("loader");
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inv");

            var manager = managerGo.AddComponent<BossHeartManager>();
            var calculator = calcGo.AddComponent<BossHeartDropCalculator>();
            var loader = loaderGo.AddComponent<BossHeartTableLoader>();
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();

            SetPrivateField(loader, "dropTableCsv", new TextAsset("BossID,HeartID,BaseDropRate\nBOSS_ZERO,HEART_ZERO,0.0\n"));
            SetPrivateField(manager, "tableLoader", loader);
            SetPrivateField(manager, "dropCalculator", calculator);
            SetPrivateField(manager, "guaranteeFirstHeartDrop", true);

            ledger.Initialize();
            inventory.Initialize();
            manager.Initialize(ledger, inventory);

            bool dropped = manager.TryRollAndGrant("BOSS_ZERO", new DropContext(), "Dungeon");

            Assert.IsTrue(dropped);
            Assert.AreEqual(1, inventory.GetCount("HEART_ZERO"));

            Object.DestroyImmediate(managerGo);
            Object.DestroyImmediate(calcGo);
            Object.DestroyImmediate(loaderGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
        }

        private static void SetPrivateField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
