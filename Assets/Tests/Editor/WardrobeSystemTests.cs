using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class WardrobeSystemTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroInventorySaveBridge.ClearSaved();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            _host = new GameObject("WardrobeHost");
            _host.AddComponent<WardrobeSystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            WardrobeSystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void Wardrobe_AcceptsWeapon_RejectsFood()
        {
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            Assert.IsTrue(wardrobe.TryDeposit("SteelSword", 1));
            Assert.IsFalse(wardrobe.TryDeposit("FriedEgg", 1));
        }
    }
}
