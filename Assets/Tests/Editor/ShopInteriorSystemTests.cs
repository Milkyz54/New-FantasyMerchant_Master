using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class ShopInteriorSystemTests
    {
        [Test]
        public void ShopNavContext_StoresReturnPosition()
        {
            ShopNavContext.Clear();
            ShopNavContext.SetEntering(new Vector3(-6f, 2f, 0f));
            Assert.IsTrue(ShopNavContext.HasReturn);
            Assert.AreEqual(new Vector3(-6f, 2f, 0f), ShopNavContext.CityReturnWorldPosition);
            ShopNavContext.Clear();
            Assert.IsFalse(ShopNavContext.HasReturn);
        }

        [Test]
        public void ShopInteriorRegistry_HasFourteenInteriors()
        {
            Assert.AreEqual(15, ShopInteriorRegistry.Interiors.Count);
        }

        [Test]
        public void ShopInteriorRegistry_RecognizesScenePrefix()
        {
            Assert.IsTrue(ShopInteriorRegistry.IsShopInteriorScene("ShopInterior_Seed"));
            Assert.IsFalse(ShopInteriorRegistry.IsShopInteriorScene("CityIndoor"));
        }

        [Test]
        public void ShopInteriorRegistry_TryGetBySceneName_ReturnsSeedDef()
        {
            Assert.IsTrue(ShopInteriorRegistry.TryGetBySceneName("ShopInterior_Seed", out ShopInteriorDef def));
            Assert.AreEqual("Door_Seed", def.DoorName);
            Assert.AreEqual(1, def.Npcs.Length);
            Assert.AreEqual(NpcMerchantShopKind.SeedShop, def.Npcs[0].ShopKind);
        }

        [Test]
        public void ShopInteriorLegacyCleanup_LegacyNames_AreDefined()
        {
            Assert.IsTrue(ShopInteriorRegistry.IsShopInteriorScene("ShopInterior_Cake"));
            Assert.IsFalse(ShopInteriorRegistry.IsShopInteriorScene("ForestZone"));
        }

        [Test]
        public void ShopInteriorRegistry_ApeLoan_HasLoanBrokerNpc()
        {
            Assert.IsTrue(ShopInteriorRegistry.TryGetBySceneName("ShopInterior_ApeLoan", out ShopInteriorDef def));
            Assert.AreEqual("Door_ApeLoan", def.DoorName);
            Assert.AreEqual(1, def.Npcs.Length);
            Assert.AreEqual(ShopNpcSpawnRole.LoanApeBroker, def.Npcs[0].Role);
        }

        [Test]
        public void ShopInteriorRegistry_Pharmacy_HasCashierAndPartner()
        {
            Assert.IsTrue(ShopInteriorRegistry.TryGetBySceneName("ShopInterior_Pharmacy", out ShopInteriorDef def));
            Assert.AreEqual(2, def.Npcs.Length);
            Assert.AreEqual(ShopNpcSpawnRole.Cashier, def.Npcs[0].Role);
            Assert.AreEqual(ShopNpcSpawnRole.Partner, def.Npcs[1].Role);
        }
    }
}
