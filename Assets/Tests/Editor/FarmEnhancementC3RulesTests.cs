using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{    public sealed class ActiveAnimalFeedEquipRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            ActiveAnimalFeedStore.ResetForTests();
        }

        [Test]
        public void IsHoldableAnimalFeed_StrawAndFlowerFeed()
        {
            Assert.IsTrue(ActiveAnimalFeedEquipRules.IsHoldableAnimalFeed("StrawFeed"));
            Assert.IsTrue(ActiveAnimalFeedEquipRules.IsHoldableAnimalFeed("FlowerFeed"));
            Assert.IsFalse(ActiveAnimalFeedEquipRules.IsHoldableAnimalFeed("Hoe"));
        }

        [Test]
        public void RmbPriority_RoutesAnimalFeedBeforeEquipmentDetail()
        {
            Assert.AreEqual(HeroBagRmbPriorityAction.AnimalFeedEquip,
                HeroBagRmbPriorityRules.Resolve("StrawFeed"));
        }
    }

    public sealed class AnimalFeedReadinessRulesTests
    {
        [Test]
        public void ValidateHeldFeed_MatchesAnimalFeedItem()
        {
            Assert.IsTrue(AnimalFeedReadinessRules.TryValidateHeldFeed("AN002", "StrawFeed", out string msg));
            Assert.IsEmpty(msg);
        }

        [Test]
        public void ValidateHeldFeed_WrongFeedBlocked()
        {
            Assert.IsFalse(AnimalFeedReadinessRules.TryValidateHeldFeed("AN001", "StrawFeed", out string msg));
            StringAssert.Contains("Need", msg);
        }

        [Test]
        public void ValidateHeldFeed_NoHeldFeedBlocked()
        {
            Assert.IsFalse(AnimalFeedReadinessRules.TryValidateHeldFeed("AN002", null, out string msg));
            Assert.AreEqual(AnimalFeedReadinessRules.PreFeedHintEn, msg);
        }
    }

    public sealed class AnimalFeedHeroBagBridgeTests
    {
        private GameObject invGo;
        private GameObject farmGo;
        private GameObject heroGo;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            BuildingDataCatalog.EnsureLoaded();
            ClearSingletons();

            invGo = new GameObject("inventory");
            farmGo = new GameObject("animalFarm");
            heroGo = new GameObject("heroInventory");

            InventorySystem inventory = invGo.AddComponent<InventorySystem>();
            inventory.Initialize();
            AnimalFarmSystem farm = farmGo.AddComponent<AnimalFarmSystem>();
            AssignStaticInstance(typeof(AnimalFarmSystem), farm);
            heroGo.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();

            Assert.IsNotNull(AnimalFarmSystem.Instance);
            Assert.IsNotNull(InventorySystem.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            ClearSingletons();
            if (invGo != null)
            {
                Object.DestroyImmediate(invGo);
            }

            if (farmGo != null)
            {
                Object.DestroyImmediate(farmGo);
            }

            if (heroGo != null)
            {
                Object.DestroyImmediate(heroGo);
            }
        }

        [Test]
        public void TryFeedSlotFromHeroBag_ConsumesHeroBag_NotMerchantOnly()
        {
            const string penGuid = "penfeed001";
            const string chickenId = "AN002";
            const string feedId = "StrawFeed";
            string heroId = HeroProgressionRules.MerchantHeroId;

            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            InventorySystem merchant = InventorySystem.Instance;
            HeroInventorySystem hero = HeroInventorySystem.Instance;

            Assert.IsTrue(farm.TryRegisterPen(penGuid, AnimalFarmSystem.LivestockPenBuildingId));
            merchant.AddItem(chickenId, 1);
            Assert.IsTrue(farm.TryAssignAnimalToSlot(penGuid, 0, chickenId));
            Assert.IsTrue(hero.TryAddItem(heroId, feedId, 2));
            Assert.AreEqual(0, merchant.GetCount(feedId));

            Assert.IsTrue(AnimalFeedHeroBagBridge.TryFeedSlotFromHeroBag(penGuid, 0, feedId));
            Assert.AreEqual(1, hero.CountItem(heroId, feedId));
            Assert.AreEqual(0, merchant.GetCount(feedId));
        }

        [Test]
        public void TryFeedSlotFromHeroBag_FailsWhenHeroBagEmpty()
        {
            const string penGuid = "penfeed002";
            const string chickenId = "AN002";
            const string feedId = "StrawFeed";

            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            InventorySystem merchant = InventorySystem.Instance;

            Assert.IsTrue(farm.TryRegisterPen(penGuid, AnimalFarmSystem.LivestockPenBuildingId));
            merchant.AddItem(chickenId, 1);
            Assert.IsTrue(farm.TryAssignAnimalToSlot(penGuid, 0, chickenId));

            Assert.IsFalse(AnimalFeedHeroBagBridge.TryFeedSlotFromHeroBag(penGuid, 0, feedId));
        }

        [Test]
        public void BarnPanelFeedBridge_ConsumesHeroBag_ForEachStrawFeedSlot()
        {
            const string penGuid = "penpanel001";
            const string chickenId = "AN002";
            const string pigId = "AN-NEW02";
            const string feedId = "StrawFeed";
            string heroId = HeroProgressionRules.MerchantHeroId;

            AnimalFarmSystem farm = AnimalFarmSystem.Instance;
            InventorySystem merchant = InventorySystem.Instance;
            HeroInventorySystem hero = HeroInventorySystem.Instance;

            Assert.IsTrue(farm.TryRegisterPen(penGuid, AnimalFarmSystem.LivestockPenBuildingId));
            merchant.AddItem(chickenId, 1);
            merchant.AddItem(pigId, 1);
            Assert.IsTrue(farm.TryAssignAnimalToSlot(penGuid, 0, chickenId));
            Assert.IsTrue(farm.TryAssignAnimalToSlot(penGuid, 1, pigId));
            Assert.IsTrue(hero.TryAddItem(heroId, feedId, 3));

            Assert.IsTrue(AnimalBarnPanelFeedBridge.TryFeedSlot(penGuid, 0, out string hint0), hint0);
            Assert.IsTrue(AnimalBarnPanelFeedBridge.TryFeedSlot(penGuid, 1, out string hint1), hint1);
            Assert.AreEqual(1, hero.CountItem(heroId, feedId));
        }

        private static void ClearSingletons()
        {
            ResetStaticInstance(typeof(InventorySystem));
            ResetStaticInstance(typeof(AnimalFarmSystem));
            HeroInventorySystem.ClearInstanceForTests();

            AnimalFarmSystem[] farms = Object.FindObjectsByType<AnimalFarmSystem>(FindObjectsSortMode.None);
            for (int i = 0; i < farms.Length; i++)
            {
                if (farms[i] != null)
                {
                    Object.DestroyImmediate(farms[i].gameObject);
                }
            }

            InventorySystem[] invs = Object.FindObjectsByType<InventorySystem>(FindObjectsSortMode.None);
            for (int i = 0; i < invs.Length; i++)
            {
                if (invs[i] != null)
                {
                    Object.DestroyImmediate(invs[i].gameObject);
                }
            }
        }

        private static void ResetStaticInstance(System.Type type)
        {
            PropertyInfo inst = type.GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }

        private static void AssignStaticInstance(System.Type type, object instance)
        {
            type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                ?.SetValue(null, instance);
        }
    }

    public sealed class LivestockPenBoundaryRulesTests
    {
        [Test]
        public void PenFence_UsesLocalHalfExtents_WhenPenScaled()
        {
            var pen = new GameObject("PenTest");
            pen.transform.localScale = new Vector3(3.5f, 3.5f, 1f);
            SpriteRenderer sr = pen.AddComponent<SpriteRenderer>();
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply(false, false);
            sr.sprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);

            WorldMovementLivestockPenBoundaryRules.EnsurePenFence(pen.transform);

            Transform north = pen.transform.Find("PenMovementBoundary/PenWall_N");
            Assert.IsNotNull(north);
            Assert.Less(Mathf.Abs(north.localPosition.y - 0.61f), 0.08f);

            BoxCollider2D col = north.GetComponent<BoxCollider2D>();
            Assert.IsNotNull(col);
            Assert.IsTrue(col.isTrigger, "Pen fence must be walk-through (trigger) so hero can enter pen");

            Object.DestroyImmediate(pen);
            Object.DestroyImmediate(tex);
        }
    }

    public sealed class LivestockPenHeroFootprintRulesTests
    {
        [Test]
        public void ResolveWorldFootprintUnits_DefaultWhenNoPlayer()
        {
            Assert.AreEqual(
                LivestockPenHeroFootprintRules.DefaultWorldSizeUnits,
                LivestockPenHeroFootprintRules.ResolveWorldFootprintUnits());
        }
    }

    public sealed class LivestockPenAnimalProxyLayoutRulesTests
    {
        [Test]
        public void Visual_IsHalfHero_DefaultHarness()
        {
            Assert.AreEqual(0.5f, LivestockPenAnimalProxyLayoutRules.ResolveAnimalVisualWorldUnits(), 0.001f);
        }

        [Test]
        public void InteractCollider_LocalMultiplier_DoublesWhenVisualHalf()
        {
            Assert.AreEqual(2.7f, LivestockPenAnimalProxyLayoutRules.ResolveInteractColliderLocalMultiplier(), 0.001f);
        }
    }

    public sealed class LivestockPenCapacityRulesTests
    {
        [Test]
        public void Af001_ResolvesMaxFourSlots()
        {
            Assert.AreEqual(4, LivestockPenCapacityRules.ResolveSlotCapacity(AnimalFarmSystem.LivestockPenBuildingId, 4));
            Assert.AreEqual(4, LivestockPenCapacityRules.ResolveSlotCapacity(AnimalFarmSystem.LivestockPenBuildingId, 99));
        }

        [Test]
        public void TryRegisterPen_CreatesFourSlots()
        {
            BuildingDataCatalog.EnsureLoaded();
            var farmGo = new GameObject("farm");
            var invGo = new GameObject("inv");
            invGo.AddComponent<InventorySystem>().Initialize();
            AnimalFarmSystem farm = farmGo.AddComponent<AnimalFarmSystem>();
            typeof(AnimalFarmSystem).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                ?.SetValue(null, farm);

            const string penGuid = "captest001";
            Assert.IsTrue(farm.TryRegisterPen(penGuid, AnimalFarmSystem.LivestockPenBuildingId));
            Assert.IsTrue(farm.TryGetPen(penGuid, out AnimalPenState pen));
            Assert.AreEqual(4, pen.slots.Count);

            Object.DestroyImmediate(farmGo);
            Object.DestroyImmediate(invGo);
            typeof(AnimalFarmSystem).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                ?.SetValue(null, null);
        }
    }

    public sealed class FarmAnimalsTabUiFormatRulesTests
    {
        [Test]
        public void FormatPenHeader_ShowsOccupiedOverCapacity()
        {
            var pen = new AnimalPenState
            {
                slots = new System.Collections.Generic.List<AnimalFarmSlotState>
                {
                    new AnimalFarmSlotState { animalDefId = "AN002", phase = AnimalFarmSlotPhase.Producing },
                    new AnimalFarmSlotState { phase = AnimalFarmSlotPhase.Empty },
                }
            };

            string header = FarmAnimalsTabUiFormatRules.FormatPenHeader(2, pen);
            StringAssert.Contains("Pen 2", header);
            StringAssert.Contains("1/4", header);
        }

        [Test]
        public void FormatSlotLine_EmptySlot_ShowsAddHint()
        {
            string line = FarmAnimalsTabUiFormatRules.FormatSlotLine(3, new AnimalFarmSlotState { phase = AnimalFarmSlotPhase.Empty });
            StringAssert.Contains("#3", line);
            StringAssert.Contains("Empty", line);
        }
    }

    public sealed class NpcShopPanelScrollBridgeTests
    {
        [Test]
        public void ScrollSensitivity_MatchesCraftingPanels()
        {
            Assert.AreEqual(400f, NpcShopPanelScrollBridge.ScrollSensitivity, 0.001f);
            Assert.AreEqual(24f, FarmAnimalsTabScrollBridge.ScrollSensitivity, 0.001f);
        }
    }
}