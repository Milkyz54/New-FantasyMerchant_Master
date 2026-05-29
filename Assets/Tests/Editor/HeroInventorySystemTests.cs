using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroInventorySystemTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroInventorySaveBridge.ClearSaved();
            HeroInventorySystem.ClearInstanceForTests();
            WardrobeSystem.ClearInstanceForTests();
            _host = new GameObject("HeroInvHost");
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
        public void HeroBags_AreSeparatePerHeroId()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            Assert.IsTrue(inv.TryAddItem("HR000", "FriedEgg", 2));
            Assert.IsTrue(inv.TryAddItem("HR001", "Cucumber", 1));

            Assert.AreEqual(2, inv.CountItem("HR000", "FriedEgg"));
            Assert.AreEqual(0, inv.CountItem("HR001", "FriedEgg"));
            Assert.AreEqual(1, inv.CountItem("HR001", "Cucumber"));
        }

        [Test]
        public void HeroBag_AcceptsWeapon()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            Assert.IsTrue(inv.TryAddItem("HR000", "SteelSword", 1));
            Assert.AreEqual(1, inv.CountItem("HR000", "SteelSword"));
        }

        [Test]
        public void HeroBag_GearStacksSeparateByUpgradeTier()
        {
            HeroInventorySystem inv = HeroInventorySystem.Instance;
            Assert.IsTrue(inv.TryAddItem("HR000", "SteelSword", 1, 0));
            Assert.IsTrue(inv.TryAddItem("HR000", "SteelSword", 1, 5));

            var bag = inv.GetBagReadOnly("HR000");
            int stacks = 0;
            int tier0 = 0;
            int tier5 = 0;
            for (int i = 0; i < bag.Count; i++)
            {
                if (bag[i].IsEmpty || !string.Equals(bag[i].itemId, "SteelSword", System.StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                stacks++;
                if (bag[i].upgradeTier == 0)
                {
                    tier0 += bag[i].quantity;
                }
                else if (bag[i].upgradeTier == 5)
                {
                    tier5 += bag[i].quantity;
                }
            }

            Assert.AreEqual(2, stacks);
            Assert.AreEqual(1, tier0);
            Assert.AreEqual(1, tier5);
        }
    }
}
