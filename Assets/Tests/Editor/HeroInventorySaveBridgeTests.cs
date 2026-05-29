using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroInventorySaveBridgeTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroInventorySaveBridge.ClearSaved();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            _host = new GameObject("SaveHost");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroInventorySaveBridge.ClearSaved();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void SaveLoad_RoundTripPreservesBagAndWardrobe()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;

            inv.TryAddItem("HR000", "FriedEgg", 3);
            wardrobe.TryDeposit("SteelSword", 1);
            HeroInventorySaveBridge.CaptureAndSave();

            Object.DestroyImmediate(_host);
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            _host = new GameObject("SaveHostReload");
            _host.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
            inv = HeroInventorySystem.Instance;
            wardrobe = WardrobeSystem.Instance;

            Assert.IsTrue(HeroInventorySaveBridge.TryApplySaved());
            Assert.AreEqual(3, inv.CountItem("HR000", "FriedEgg"));
            Assert.IsTrue(wardrobe.TryWithdraw("SteelSword", 1));
        }
    }
}
