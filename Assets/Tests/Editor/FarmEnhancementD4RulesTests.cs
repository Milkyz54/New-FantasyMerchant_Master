using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarmEnhancementD4RulesTests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void TabInventoryPurchase_GrantsWithoutHeroBag()
        {
            FarmDecorationTabInventoryBridge.ResetForTests();
            FarmDecorationTabInventoryBridge.GrantPurchased("FarmDecoSp01", 1);
            Assert.AreEqual(1, FarmDecorationTabInventoryBridge.CountOwned("FarmDecoSp01"));
            var candidates = FarmDecorationPanelCandidateRules.CollectHeroBagDecorationCandidates();
            Assert.AreEqual(1, candidates.Count);
            Assert.AreEqual("FarmDecoSp01", candidates[0].ItemId);
        }

        [Test]
        public void RobinTabCatalog_IncludesHouseVirtualInventory()
        {
            FarmDecorationTabInventoryBridge.ResetForTests();
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            GameObject sysGo = new GameObject("HouseDecoTest");
            HouseDecorationSystem sys = sysGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", sys);
            try
            {
                sys.AddToVirtualInventory("BED_01", 2);
                List<FarmDecorationPanelCandidateRules.DecorationCandidate> candidates =
                    RobinTabInventoryCatalogRules.CollectAllOwned();
                bool found = false;
                for (int i = 0; i < candidates.Count; i++)
                {
                    FarmDecorationPanelCandidateRules.DecorationCandidate c = candidates[i];
                    if (c.ItemId == "BED_01" &&
                        c.BagCount == 2 &&
                        c.Kind == RobinTabInventoryCatalogRules.EntryKind.HouseFurniture)
                    {
                        found = true;
                        break;
                    }
                }

                Assert.IsTrue(found);
            }
            finally
            {
                Object.DestroyImmediate(sysGo);
                ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            }
        }

        [Test]
        public void FurnitureDetailUiRules_FormatsHouseCategory()
        {
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            GameObject sysGo = new GameObject("HouseDecoUiTest");
            HouseDecorationSystem sys = sysGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", sys);
            try
            {
                string body = FurnitureDetailPanelUiRules.FormatBody("BED_01", 1);
                Assert.IsTrue(body.Contains("House decoration"));
                Assert.IsTrue(body.Contains("Enter your house"));
            }
            finally
            {
                Object.DestroyImmediate(sysGo);
                ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            }
        }

        [Test]
        public void TabPanelCategory_FiltersHouseAndFarm()
        {
            FarmDecorationTabInventoryBridge.ResetForTests();
            FarmDecorationTabInventoryBridge.GrantPurchased("FarmDecoSp01", 1);
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            GameObject sysGo = new GameObject("HouseCatTest");
            HouseDecorationSystem sys = sysGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", sys);
            try
            {
                sys.AddToVirtualInventory("BED_01", 1);
                var all = RobinTabInventoryCatalogRules.CollectAllOwned();
                int farmCount = 0;
                int houseCount = 0;
                for (int i = 0; i < all.Count; i++)
                {
                    if (RobinTabPanelCategoryRules.MatchesCandidate(
                            all[i], RobinTabPanelCategoryRules.Category.FarmOutdoor))
                    {
                        farmCount++;
                    }

                    if (RobinTabPanelCategoryRules.MatchesCandidate(
                            all[i], RobinTabPanelCategoryRules.Category.HouseInterior))
                    {
                        houseCount++;
                    }
                }

                Assert.AreEqual(1, farmCount);
                Assert.AreEqual(1, houseCount);
            }
            finally
            {
                Object.DestroyImmediate(sysGo);
                ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            }
        }

        [Test]
        public void FarmDecorationRotation_NormalizesDegrees()
        {
            ResetStaticSingletonProperty(typeof(FarmDecorationSystem), "Instance");
            GameObject go = new GameObject("FarmDecoRotTest");
            FarmDecorationSystem system = go.AddComponent<FarmDecorationSystem>();
            AssignStaticSingleton(typeof(FarmDecorationSystem), "Instance", system);
            try
            {
                system.SetPendingPlacementItem("FarmDecoSp01");
                system.RotatePendingDegrees(-90);
                Assert.AreEqual(270, system.PendingRotationDegrees);
            }
            finally
            {
                Object.DestroyImmediate(go);
                ResetStaticSingletonProperty(typeof(FarmDecorationSystem), "Instance");
            }
        }

        [Test]
        public void RobinShopOpen_TabBlockedWhileShopOpen()
        {
            Assert.IsFalse(DecorationShopPanelVisibilityRules.IsRobinShopPanelVisibleRuntime());
            Assert.IsFalse(RobinShopTabPanelToggleBridge.ShouldHandleTabWhileRobinShopOpen());
        }

        [Test]
        public void TabInputDetectRules_HasLegacyFallback()
        {
            Assert.IsFalse(FarmDecorationPanelTabInputDetectRules.WasTabPressedThisFrame());
        }

        [Test]
        public void DecorateHouseClick_OutsideHouse_OpensOwnedHousePreview()
        {
            Assert.IsFalse(DecorationShopDecorateHouseClickRules.CanEnterInHouseDecorationMode(null));
            Assert.AreEqual(
                "Owned house furniture — enter your house to place (Tab → House).",
                DecorationShopDecorateHouseClickRules.OwnedHousePreviewHint);
        }

        [Test]
        public void OwnedInventoryViewBridge_FiltersFarmAndHouse()
        {
            FarmDecorationTabInventoryBridge.ResetForTests();
            FarmDecorationTabInventoryBridge.GrantPurchased("FarmDecoSp01", 2);
            ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            GameObject sysGo = new GameObject("HouseDecoOwnedViewTest");
            HouseDecorationSystem sys = sysGo.AddComponent<HouseDecorationSystem>();
            AssignStaticSingleton(typeof(HouseDecorationSystem), "Instance", sys);
            try
            {
                sys.AddToVirtualInventory("BED_01", 1);
                GameObject contentGo = new GameObject("Content");
                Transform content = contentGo.transform;
                Font font = Font.CreateDynamicFontFromOSFont("Arial", 14);
                var rows = new List<GameObject>();
                int farmCount = DecorationShopOwnedInventoryViewBridge.PopulateOwnedRows(
                    content,
                    font,
                    RobinTabPanelCategoryRules.Category.FarmOutdoor,
                    rows);
                int houseCount = DecorationShopOwnedInventoryViewBridge.PopulateOwnedRows(
                    content,
                    font,
                    RobinTabPanelCategoryRules.Category.HouseInterior,
                    rows);
                Assert.AreEqual(1, farmCount);
                Assert.AreEqual(1, houseCount);
                Object.DestroyImmediate(contentGo);
            }
            finally
            {
                Object.DestroyImmediate(sysGo);
                ResetStaticSingletonProperty(typeof(HouseDecorationSystem), "Instance");
            }
        }

        [Test]
        public void RobinShopOpen_SyncsTabPanelLayerAboveShop()
        {
            Assert.Greater(
                RobinTabPanelLayerRules.ResolveSortingOrder(robinShopOpen: true),
                RobinTabPanelLayerRules.ResolveSortingOrder(robinShopOpen: false));
        }

        [Test]
        public void TabPanelLayer_RendersAboveRobinShopWhenOpen()
        {
            Assert.Greater(
                RobinTabPanelLayerRules.AboveRobinShopSortingOrder,
                RobinTabPanelLayerRules.DefaultSortingOrder);
        }

        [Test]
        public void TabPanelPlaceButton_LabelReflectsContext()
        {
            Assert.AreEqual("Place", RobinTabPanelRowPlaceButtonRules.ResolveButtonLabel(false, true));
            Assert.AreEqual("View", RobinTabPanelRowPlaceButtonRules.ResolveButtonLabel(true, false));
            Assert.AreEqual("Place", RobinTabPanelRowPlaceButtonRules.ResolveButtonLabel(true, true));
        }

        [Test]
        public void ShopRowLayout_HasReadableColumns()
        {
            Assert.GreaterOrEqual(DecorationShopItemRowLayoutBridge.RowHeight, 84f);
            Assert.GreaterOrEqual(DecorationShopItemRowLayoutBridge.IconSize, 72f);
        }

        [Test]
        public void PanelLayout_ItemListUsesFullWidthInsets()
        {
            Assert.GreaterOrEqual(DecorationShopPanelLayoutBridge.ListTopInset,
                DecorationShopPanelLayoutBridge.CategoryTopInset);
            Assert.AreEqual(16f, DecorationShopPanelLayoutBridge.SidePadding, 0.001f);
        }

        [Test]
        public void UnifiedRobinShop_HasFarmDecorationCategoryWithSevenItems()
        {
            Assert.IsTrue(FarmRobinDecorationShopInteractRules.UsesUnifiedRobinShopPanel);
            Assert.IsTrue(DecorationShopFarmDecorationRules.IsFarmDecorationCategory(
                DecorationShopFarmDecorationRules.CategoryKey));
            Assert.AreEqual("Farm Decoration", DecorationShopFarmDecorationRules.CategoryDisplayName);

            var catalog = new System.Collections.Generic.List<ItemDbEntry>();
            DecorationShopFarmDecorationRules.CollectCatalog(catalog);
            Assert.AreEqual(7, catalog.Count);
        }

        [Test]
        public void DecorationShopScrollSensitivity_MatchesBridge()
        {
            Assert.AreEqual(400f, DecorationShopPanelScrollBridge.ItemListScrollSensitivity, 0.001f);
            Assert.AreEqual(120f, DecorationShopPanelScrollBridge.CategoryScrollSensitivity, 0.001f);
        }

        [Test]
        public void RobinFarmDecorationShopKind_ResolvesItemDbTag()
        {
            Assert.IsTrue(ItemDatabase.TryResolveNpcMerchantShopTag(
                NpcMerchantShopKind.RobinFarmDecorationShop,
                out string tag));
            Assert.AreEqual(FarmDecorationItemDbRules.RobinFarmDecorationShopTag, tag);
        }

        [Test]
        public void RobinFarmDecorationShopInventory_HasSevenTierOneItems()
        {
            var shop = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.RobinFarmDecorationShop, shop);
            Assert.AreEqual(7, shop.Count);
            foreach (string docId in FarmDecorationItemDbRules.TierOneDocIds)
            {
                Assert.IsTrue(TryFindByDocId(shop, docId, out ItemDbEntry entry), docId);
                Assert.IsTrue(FarmDecorationItemDbRules.IsTierOneBuyable(entry), docId);
            }
        }

        [Test]
        public void RobinFarmDecorationShopInventory_MatchesFe9RulesCollector()
        {
            var viaKind = new List<ItemDbEntry>();
            var viaRules = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.RobinFarmDecorationShop, viaKind);
            FarmEquipmentRobinDecorationShopRules.CollectShopInventory(viaRules);
            Assert.AreEqual(viaRules.Count, viaKind.Count);
            for (int i = 0; i < viaKind.Count; i++)
            {
                Assert.AreEqual(viaRules[i].id, viaKind[i].id);
            }
        }

        private static bool TryFindByDocId(List<ItemDbEntry> shop, string docId, out ItemDbEntry entry)
        {
            for (int i = 0; i < shop.Count; i++)
            {
                ItemDbEntry row = shop[i];
                if (row != null && string.Equals(row.docId, docId, System.StringComparison.OrdinalIgnoreCase))
                {
                    entry = row;
                    return true;
                }
            }

            entry = null;
            return false;
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }

        private static void AssignStaticSingleton(System.Type type, string propertyName, object value)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { value });
        }
    }
}
