using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 §26 H1 / BH01, BH06–BH08 — HEART_T1–3 is the only heart family; legacy BossHeart reads as T1, lowest first, no loss, no clone.</summary>
    public class BossHeartUnifiedIdV9Tests
    {
        private GameObject invGo, craftGo;
        private InventorySystem inventory;

        [SetUp]
        public void SetUp()
        {
            MagicFruitDailyPlantLimit.ResetForTests();
            invGo = new GameObject("inventory");
            inventory = invGo.AddComponent<InventorySystem>();
            inventory.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(invGo);
            if (craftGo != null)
            {
                Object.DestroyImmediate(craftGo);
            }

            FoodCraftRecipeSystem.ClearInstanceForTests();
            MagicFruitDailyPlantLimit.ResetForTests();
        }

        [TestCase("HEART_T1")]
        [TestCase("HEART_T2")]
        [TestCase("HEART_T3")]
        public void Bh01_HeartTiers_AreInItemDb_WithSellPriceZero(string id)
        {
            ItemDatabase.EnsureLoaded();
            Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry e), id);
            Assert.AreEqual(0, e.sellPrice);
        }

        [Test]
        public void LegacyBossHeart_ReadsAsTier1()
        {
            Assert.AreEqual(1, BossHeartItemRules.ResolveTier("BossHeart"));
            Assert.AreEqual(1, BossHeartItemRules.ResolveTier("HEART_T1"));
            Assert.AreEqual(3, BossHeartItemRules.ResolveTier("HEART_T3"));
            Assert.AreEqual(0, BossHeartItemRules.ResolveTier("Tomato"));

            inventory.AddItem("BossHeart", 2);
            inventory.AddItem("HEART_T1", 1);
            Assert.AreEqual(3, BossHeartItemRules.CountTier(inventory, "HEART_T1"));
            Assert.IsTrue(BossHeartItemRules.TryConsumeTier(inventory, "HEART_T1", 2));
            Assert.AreEqual(0, inventory.GetCount("BossHeart"), "legacy spent first");
            Assert.AreEqual(1, inventory.GetCount("HEART_T1"));
        }

        [Test]
        public void ConsumeLowest_OrderIsLegacyThenT1T2T3_AllOrNothing()
        {
            inventory.AddItem("HEART_T3", 1);
            inventory.AddItem("HEART_T2", 1);
            inventory.AddItem("BossHeart", 1);

            Assert.IsFalse(BossHeartItemRules.TryConsumeLowest(inventory, 4), "not enough → nothing removed");
            Assert.AreEqual(3, BossHeartItemRules.CountAll(inventory));

            Assert.IsTrue(BossHeartItemRules.TryConsumeLowest(inventory, 2));
            Assert.AreEqual(0, inventory.GetCount("BossHeart"));
            Assert.AreEqual(0, inventory.GetCount("HEART_T2"));
            Assert.AreEqual(1, inventory.GetCount("HEART_T3"), "highest tier kept");
        }

        [TestCase("HEART_T1")]
        [TestCase("HEART_T2")]
        [TestCase("HEART_T3")]
        [TestCase("BossHeart")]
        public void GoldenScissors_AcceptsAnyHeartTier_ConsumesOne(string heartId)
        {
            craftGo = new GameObject("craft");
            FoodCraftRecipeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem craft = craftGo.AddComponent<FoodCraftRecipeSystem>();
            craft.RegisterInstanceForEditModeTests();
            inventory.AddItem(heartId, 1);
            inventory.AddItem("IronOre", 2);
            inventory.AddItem("SilverOre", 3);
            inventory.AddItem("Crystal", 1);

            Assert.IsTrue(craft.CanCraft("CRAFT_GoldenScissors", inventory));
            Assert.IsTrue(craft.TryCraft("CRAFT_GoldenScissors", inventory));

            Assert.AreEqual(0, inventory.GetCount(heartId));
            Assert.AreEqual(1, inventory.GetCount("GoldenScissors"));
        }

        [Test]
        public void GoldenScissors_UsesLowestTierFirst()
        {
            craftGo = new GameObject("craft");
            FoodCraftRecipeSystem.ClearInstanceForTests();
            FoodCraftRecipeSystem craft = craftGo.AddComponent<FoodCraftRecipeSystem>();
            craft.RegisterInstanceForEditModeTests();
            inventory.AddItem("HEART_T3", 1);
            inventory.AddItem("HEART_T1", 1);
            inventory.AddItem("IronOre", 2);
            inventory.AddItem("SilverOre", 3);
            inventory.AddItem("Crystal", 1);

            Assert.IsTrue(craft.TryCraft("CRAFT_GoldenScissors", inventory));

            Assert.AreEqual(0, inventory.GetCount("HEART_T1"));
            Assert.AreEqual(1, inventory.GetCount("HEART_T3"));
        }

        [TestCase("HEART_T1")]
        [TestCase("HEART_T2")]
        [TestCase("HEART_T3")]
        public void MagicFruit_AnyHeartTier_IsItsSeed(string heartId)
        {
            Assert.IsTrue(CropCatalog.TryGetBySeedItemId(heartId, out CropDefinition def), heartId);
            Assert.AreEqual("MagicFruit", def.CropId);
            Assert.IsTrue(CropCatalog.IsRegisteredPlantingItem(heartId));
        }

        [Test]
        public void MagicFruit_AtMostOnePerDay()
        {
            Assert.IsFalse(SeasonalCropPlantingRules.TryGetDenialMessage(
                "MagicFruit", "Summer", SeasonType.Summer, WeatherType.Sunny, "Magic Fruit", out _));

            MagicFruitDailyPlantLimit.RecordPlanted("MagicFruit");

            Assert.IsTrue(SeasonalCropPlantingRules.TryGetDenialMessage(
                "MagicFruit", "Summer", SeasonType.Summer, WeatherType.Sunny, "Magic Fruit", out string msg));
            StringAssert.Contains("per day", msg);
            Assert.IsFalse(MagicFruitDailyPlantLimit.IsLimitReached(MagicFruitDailyPlantLimit.DayIndex + 1), "next day allowed again");

            MagicFruitDailyPlantLimit.RecordPlanted("Tomato");
            Assert.AreEqual(1, MagicFruitDailyPlantLimit.PlantedToday, "other crops are not counted");
        }

        [Test]
        public void DungeonFloor3_DropsHeartT1_NotLegacyId()
        {
            // Re-pointed 2026-11-29 (owner approved). The assertions are unchanged - this guards the
            // unified id, not a floor. It used to read DungeonItemDropTable, where the only HEART_T1
            // row was 3,HEART_T1,...,MS007: floor 3 never spawns MS007, so that row could never fire
            // and was removed with the other nine dead rows in P3. Hearts never came from that table
            // anyway - DungeonSystem.TryRollBossHeartDropFromDungeon rolls them on floor clear from
            // BossHeartDropTable.csv, which is the file this now watches.
            TextAsset csv = Resources.Load<TextAsset>("Data/BossHeartDropTable");
            Assert.IsNotNull(csv);
            StringAssert.Contains(",HEART_T1,", csv.text);
            StringAssert.DoesNotContain(",BossHeart,", csv.text);
        }
    }
}
