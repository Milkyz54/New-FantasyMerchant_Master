using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5b] §FPF: pre-flight validation before §A.</summary>
    public sealed class FarmEnhancementFpfValidationTests
    {
        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void Fpf1_And_Fpf7_ItemTypeEnumsPresent()
        {
            Assert.IsTrue(System.Enum.IsDefined(typeof(ItemType), ItemType.FarmTool));
            Assert.IsTrue(System.Enum.IsDefined(typeof(ItemType), ItemType.Seed));
            Assert.IsTrue(System.Enum.IsDefined(typeof(FarmToolSubType), FarmToolSubType.FishingRod));
            Assert.IsTrue(System.Enum.IsDefined(typeof(FarmToolSubType), FarmToolSubType.Hoe));
        }

        [Test]
        public void Fpf2_RmbPriority_FarmToolBeforeSeedAndEquipment()
        {
            Assert.AreEqual(HeroBagRmbPriorityAction.FarmToolEquip, HeroBagRmbPriorityRules.Resolve("Hoe"));
            Assert.AreEqual(HeroBagRmbPriorityAction.FarmToolEquip, HeroBagRmbPriorityRules.Resolve("FishingRod"));
            Assert.AreEqual(HeroBagRmbPriorityAction.SeedEquip, HeroBagRmbPriorityRules.Resolve("TomatoSeed"));
            Assert.AreEqual(HeroBagRmbPriorityAction.FiveSlotEquip, HeroBagRmbPriorityRules.Resolve("SteelSword"));
            Assert.AreEqual(HeroBagRmbPriorityAction.None, HeroBagRmbPriorityRules.Resolve("WoodLog"));
        }

        [Test]
        public void Fpf3_Tl001Deprecated_NotInMaterialShop()
        {
            var shop = new System.Collections.Generic.List<ItemDbEntry>();
            ItemDatabase.CollectNpcMerchantShopInventory(NpcMerchantShopKind.MaterialShop, shop);
            for (int i = 0; i < shop.Count; i++)
            {
                Assert.AreNotEqual("AutoWateringCan", shop[i].id);
            }

            Assert.IsTrue(ItemDatabase.TryGetItem("AutoWateringCan", out ItemDbEntry entry));
            StringAssert.Contains("[Deprecated]", entry.nameEn);
        }

        [Test]
        public void Fpf4_GameSaveFile_HasAnimalAffectionField()
        {
            FieldInfo field = typeof(GameSaveFile).GetField(nameof(GameSaveFile.animalAffection));
            Assert.IsNotNull(field);
            Assert.AreEqual(typeof(AnimalAffectionSnapshot[]), field.FieldType);
        }

        [Test]
        public void Fpf2_FishingRod_IsEquippableFarmTool()
        {
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("FishingRod"));
            Assert.IsTrue(FarmToolEquipRules.IsEquippableFarmTool("RareFishingRod"));
        }
    }
}
