using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseWardrobeDepositOnlySaveMigrationBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteKey(HeroInventorySaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey(HouseWardrobeDepositOnlySaveMigrationBridge.MigrationDoneKey);
            PlayerPrefs.Save();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(HeroInventorySaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey(HouseWardrobeDepositOnlySaveMigrationBridge.MigrationDoneKey);
            PlayerPrefs.Save();
        }

        [Test]
        public void RunBeforeLoad_ClearsWardrobeArraysInPlayerPrefs()
        {
            string json =
                "{\"schemaVersion\":1,\"heroBags\":[],\"wardrobeItemIds\":[\"SteelSword\"],\"wardrobeQuantities\":[1]}";
            PlayerPrefs.SetString(HeroInventorySaveBridge.PlayerPrefsKey, json);
            PlayerPrefs.Save();

            HouseWardrobeDepositOnlySaveMigrationBridge.RunBeforeLoad();

            string migrated = PlayerPrefs.GetString(HeroInventorySaveBridge.PlayerPrefsKey, string.Empty);
            Assert.That(migrated, Does.Not.Contain("SteelSword"));
            Assert.AreEqual(1, PlayerPrefs.GetInt(HouseWardrobeDepositOnlySaveMigrationBridge.MigrationDoneKey, 0));
        }
    }
}
