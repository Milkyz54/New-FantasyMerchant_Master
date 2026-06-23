using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5b] §REG: cross-gate validation before Farm Enhancement OFFICIAL CLOSE.</summary>
    public sealed class FarmEnhancementRegValidationTests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
            PlayerPositionPendingRestoreBridge.ClearPending();
            PlayerPositionSaveLoadCoordinatorBridge.ResetForTests();
        }

        [Test]
        public void Reg_GameSaveFile_HasFarmEnhancementSaveFields()
        {
            AssertField<GameSaveFile, AnimalAffectionSnapshot[]>(nameof(GameSaveFile.animalAffection));
            AssertField<GameSaveFile, FarmDecorationPlacedEntry[]>(nameof(GameSaveFile.farmDecorations));
            AssertField<GameSaveFile, InventoryItemSnapshot[]>(nameof(GameSaveFile.farmDecorationTabInventory));
            AssertField<GameSaveFile, WorldFarmTileSnapshot[]>(nameof(GameSaveFile.worldFarmTiles));
            AssertField<GameSaveFile, string>(nameof(GameSaveFile.playerSceneName));
            AssertField<GameSaveFile, float>(nameof(GameSaveFile.playerWorldX));
            AssertField<GameSaveFile, float>(nameof(GameSaveFile.playerWorldY));
        }

        [Test]
        public void Reg_LegacyMinimalSave_ApplyWireDoesNotThrow()
        {
            var file = new GameSaveFile();
            Assert.DoesNotThrow(() => GameSaveHeroEquipmentWireBridge.ApplyFromSaveFile(file));
        }

        [Test]
        public void Reg_NpcShop_FiveToolsRodSevenDecorations_NoFarmPlotBuy()
        {
            var material = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.MaterialShop, material);
            AssertShopContains(material, FarmToolItemDbRules.WateringCanCommonId);
            AssertShopContains(material, FarmToolItemDbRules.ShovelCommonId);
            AssertShopContains(material, FarmToolItemDbRules.AxeCommonId);
            AssertShopContains(material, FarmToolItemDbRules.SickleCommonId);
            AssertShopContains(material, FarmToolItemDbRules.HoeCommonId);

            var noland = new List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.NolandFishingShop, noland);
            AssertShopContains(noland, FarmFishingRodItemDbRules.CommonRodId);

            var robin = new List<ItemDbEntry>();
            FarmEquipmentRobinDecorationShopRules.CollectShopInventory(robin);
            Assert.AreEqual(7, robin.Count);

            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("FP001", out BuildingEntryJson fp));
            Assert.AreEqual(0, fp.npcBuyPrice);

            for (int i = 0; i < material.Count; i++)
            {
                Assert.AreNotEqual(FarmEquipmentDeprecatedItemRules.DeprecatedAutoWateringCanId, material[i].id);
            }
        }

        [Test]
        public void Reg_DecorationItemDb_HasTwentyOneFarmDecoIds()
        {
            int count = 0;
            foreach (string id in new[]
                     {
                         "FarmDecoSp01", "FarmDecoSp02", "FarmDecoSp03",
                         "FarmDecoWp01", "FarmDecoWp02", "FarmDecoWp03",
                         "FarmDecoSf01", "FarmDecoSf02", "FarmDecoSf03",
                         "FarmDecoWf01", "FarmDecoWf02", "FarmDecoWf03",
                         "FarmDecoBw01", "FarmDecoBw02", "FarmDecoBw03",
                         "FarmDecoCw01", "FarmDecoCw02", "FarmDecoCw03",
                         "FarmDecoLt01", "FarmDecoLt02", "FarmDecoLt03"
                     })
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), id);
                Assert.IsTrue(FarmDecorationItemDbRules.IsFarmDecorationItemId(id), id);
                count++;
            }

            Assert.AreEqual(21, count);
        }

        [Test]
        public void Reg_WorldFarmTileSaveBridge_RoundTripEmptyArrays()
        {
            var capture = new GameSaveFile();
            WorldFarmTileSaveBridge.PopulateCaptureFields(capture);
            Assert.IsNotNull(capture.worldFarmTiles);

            var apply = new GameSaveFile { worldFarmTiles = capture.worldFarmTiles };
            Assert.DoesNotThrow(() => WorldFarmTileSaveBridge.ApplyFromSaveFile(apply));
        }

        private static void AssertField<TType, TField>(string fieldName)
        {
            FieldInfo field = typeof(TType).GetField(fieldName);
            Assert.IsNotNull(field, fieldName);
            Assert.AreEqual(typeof(TField), field.FieldType, fieldName);
        }

        private static void AssertShopContains(List<ItemDbEntry> shop, string itemId)
        {
            Assert.IsTrue(ItemDatabase.TryGetItem(itemId, out _), itemId);
            bool found = false;
            for (int i = 0; i < shop.Count; i++)
            {
                if (string.Equals(shop[i].id, itemId, System.StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    break;
                }
            }

            Assert.IsTrue(found, itemId);
        }
    }
}
