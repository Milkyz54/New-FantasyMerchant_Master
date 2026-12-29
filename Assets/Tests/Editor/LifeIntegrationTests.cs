using FantasyMerchant.Hero;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Fishing;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LifeIntegrationTests
    {
        private GameObject root;
        private Random.State random;
        private readonly System.Collections.Generic.Stack<System.Action> restore = new System.Collections.Generic.Stack<System.Action>();
        private void Bind<T>(T instance)
        {
            var property = typeof(T).GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            var previous = property.GetValue(null);
            restore.Push(() => property.SetValue(null, previous));
            property.SetValue(null, instance);
        }

        [SetUp]
        public void Setup()
        {
            random = Random.state;
            root = new GameObject("LifeIntegration");
        }

        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(root);
            while (restore.Count > 0) restore.Pop()();
            HeroInventorySystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
            SkillProgressionSystem.ClearInstanceForTests();
            Random.state = random;
        }

        [Test]
        public void Furniture_PreviewMoveCancelRotateStoreAndBounds()
        {
            var interior = root.AddComponent<HouseInteriorManager>();
            Bind(interior);
            typeof(HouseInteriorManager).GetProperty("IsInsideHouse").SetValue(interior, true);
            var sys = root.AddComponent<HouseDecorationSystem>();
            sys.EnterDecorationMode();
            sys.AddToVirtualInventory("BED_01", 2);
            sys.PickUpFromInventory("BED_01");
            Assert.AreEqual(2, sys.CopyVirtualInventory()["BED_01"]);
            Assert.IsFalse(sys.TryPlaceAt(Vector2.zero));
            var door = HouseLayoutResolver.GetLayoutEntry(1).ArrivalLocal + new Vector2(0, 420f);
            Assert.IsFalse(sys.TryPlaceAt(new Vector2(door.x, 418)), "where the hero steps in stays free");
            Assert.Less(Vector2.Distance(door, new Vector2(door.x, 418)), 1f);
            Assert.IsFalse(sys.TryPlaceAt(new Vector2(-3,422)));
            Assert.IsFalse(sys.TryPlaceAt(new Vector2(0,421)));
            Assert.IsTrue(sys.TryPlaceAt(new Vector2(1,420)));
            var first = sys.GetPlacedItems()[0];
            string guid = first.instanceGuid;
            sys.PickUpFromInventory("BED_01");
            Assert.IsFalse(sys.TryPlaceAt(new Vector2(1,420)));
            Assert.IsFalse(sys.TryPlaceAt(new Vector2(2,420)), "a bed is wider than one cell, and the house's own bed stands here");
            Assert.IsTrue(sys.TryPlaceAt(new Vector2(-2,420)));
            Assert.IsTrue(sys.TryBeginMove(guid));
            sys.RotatePending(90);
            Assert.IsFalse(sys.TryPlaceAt(new Vector2(-2,420)));
            sys.CancelPlacement();
            Assert.AreEqual(1, first.posX);
            Assert.AreEqual(0, first.rotation);
            Assert.IsTrue(sys.TryBeginMove(guid));
            sys.RotatePending(-90);
            Assert.IsTrue(sys.TryPlaceAt(new Vector2(-4,420)));
            Assert.AreEqual(guid, first.instanceGuid);
            Assert.AreEqual(270, first.rotation);
            Assert.AreEqual(-4, first.posX);
            Assert.Zero(sys.GetVirtualCount("BED_01"));
            var store = root.AddComponent<HouseDecorationSaveBridge>();
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            Assert.IsTrue(sys.TryBeginMove(guid));
            sys.RotatePending(90);
            typeof(HouseDecorationSaveBridge).GetMethod("Save", flags).Invoke(store, null);
            sys.ReplacePlacementsFromSave(null);
            typeof(HouseDecorationSaveBridge).GetMethod("TryLoad", flags).Invoke(store, new object[] { sys });
            Assert.AreEqual(2, sys.GetPlacedItems().Count);
            Assert.AreEqual(270, sys.GetPlacedItems()[0].rotation);
            Assert.IsFalse(sys.HasPendingPlacement);
            Assert.IsTrue(sys.TryRemovePlaced(guid));
            Assert.IsFalse(sys.TryRemovePlaced(guid));
            Assert.AreEqual(1, sys.GetVirtualCount("BED_01"));
        }

        [TestCase("AN001")]
        [TestCase("AN002")]
        [TestCase("AN-NEW01")]
        [TestCase("AN-NEW02")]
        public void Animals_BagToPenFeedSaveCollectAndReturn(string id)
        {
            var inv = root.AddComponent<InventorySystem>();
            Bind(inv);
            var cycle = root.AddComponent<DailyCycleSystem>();
            Bind(cycle);
            var bag = root.AddComponent<HeroInventorySystem>();
            bag.RegisterInstanceForEditModeTests();
            var farm = root.AddComponent<AnimalFarmSystem>();
            Bind(farm);
            Assert.IsTrue(ItemDatabase.TryGetAnimalDefinition(id, out var def));
            Assert.IsTrue(farm.TryRegisterPen("pen", "AF001"));
            string hero = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            int days = ItemDatabase.GetAnimalProductionGameDays(def);
            Assert.IsTrue(bag.TryAddItem(hero, id, 1));
            Assert.IsTrue(bag.TryAddItem(hero, def.feedItemId, days + 1));
            Assert.IsTrue(AnimalFarmHeroBagBridge.TryAssignAnimalToSlotFromHeroBag("pen", 0, id));
            for (int d = 0; d < days; d++)
            {
                Assert.IsTrue(AnimalFeedHeroBagBridge.TryFeedSlotFromHeroBag("pen", 0, def.feedItemId));
                Assert.IsFalse(AnimalFeedHeroBagBridge.TryFeedSlotFromHeroBag("pen", 0, def.feedItemId));
                Assert.IsFalse(farm.TryCollectSlot("pen", 0));
                cycle.AdvanceDay();
            }
            Assert.AreEqual(1, bag.CountItem(hero, def.feedItemId));
            farm.ApplySaveSnapshots(farm.BuildSaveSnapshots());
            var snapshot = bag.CaptureBagSnapshot(hero);
            var full = bag.CaptureBagSnapshot(hero);
            for (int i = 0; i < full.Length; i++)
                full[i] = new HeroItemSlot { itemId = "Apple", quantity = 1 };
            bag.ApplyBagSnapshot(hero, full);
            Assert.IsFalse(farm.TryCollectSlot("pen", 0));
            bag.ApplyBagSnapshot(hero, snapshot);
            Assert.IsTrue(farm.TryCollectSlot("pen", 0, out int count));
            Assert.AreEqual(count, bag.CountItem(hero, def.productItemId));
            Assert.IsFalse(farm.TryCollectSlot("pen", 0));
            Assert.IsTrue(farm.TryRemoveAnimalFromSlot("pen", 0));
            Assert.AreEqual(1, bag.CountItem(hero, id));
            Assert.Greater(ItemDatabase.GetSuggestedSellPrice(def.productItemId), days * ItemDatabase.GetNpcBuyPrice(def.feedItemId));
        }

        [Test]
        public void Fishing_FullBagDoesNotAwardExperience()
        {
            var bag = root.AddComponent<HeroInventorySystem>();
            bag.RegisterInstanceForEditModeTests();
            var skills = root.AddComponent<SkillProgressionSystem>();
            skills.RegisterInstanceForEditModeTests();
            string hero = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            var full = bag.CaptureBagSnapshot(hero);
            for (int i = 0; i < full.Length; i++)
                full[i] = new HeroItemSlot { itemId = "Apple", quantity = 1 };
            bag.ApplyBagSnapshot(hero, full);
            int before = skills.GetFishingTotalExp(hero);
            Assert.IsFalse(FishingCatchHeroBagBridge.TryStoreAndAwardExperience("CatchFishRare"));
            Assert.AreEqual(before, skills.GetFishingTotalExp(hero));
            full[0] = HeroItemSlot.Empty;
            bag.ApplyBagSnapshot(hero, full);
            Assert.IsTrue(FishingCatchHeroBagBridge.TryStoreAndAwardExperience("CatchFishRare"));
            Assert.AreEqual(1, bag.CountItem(hero, "CatchFishRare"));
            Assert.Greater(skills.GetFishingTotalExp(hero), before);
        }

        [TestCase(FishingBaitUseBridge.BasicBaitId, .18f, .02f)]
        [TestCase(FishingBaitUseBridge.SilverBaitId, .38f, .02f)]
        [TestCase(FishingBaitUseBridge.GoldBaitId, .18f, .12f)]
        public void Fishing_BaitDistributionAndMargin(string bait, float rareRate, float legendaryRate)
        {
            var fish = root.AddComponent<FishingSystem>();
            Random.InitState(1221);
            int rare = 0, legendary = 0, total = 0, special = 0;
            const int samples = 20000;
            for (int i = 0; i < samples; i++)
            {
                if (FishingRandomEvent.TryRollSpecialMaterial(out string id)) special++;
                else id = FishingLakeCatchIdRules.MapLakeRollToFarmCatchId(fish.RollFishWithBait(bait));
                if (id == "CatchFishRare" || id == "SalmonMeat") rare++;   // home 2026-12-21: the rarer rare roll (fish_marlin) is salmon
                if (id == "CatchFishLegendary") legendary++;
                total += ItemDatabase.GetSuggestedSellPrice(id);
            }
            int cost = ItemDatabase.GetNpcBuyPrice(bait);
            Assert.AreEqual(.15f, special / (float)samples, .015f);
            Assert.AreEqual(rareRate, rare / (float)(samples-special), .015f);
            Assert.AreEqual(legendaryRate, legendary / (float)(samples-special), .01f);
            Assert.Greater(total, samples * cost);
            Debug.Log($"[BaitBalance] {bait} rare={rare} legendary={legendary} special={special} gross={total} cost={cost*samples}");
        }

        [Test]
        public void Gather_ForestOreAndAllOutputsExist()
        {
            int iron = 0;
            for (int i = 0; i < 18; i++)
            {
                var kind = FarmGatherRuntimeSpawner.ResolveKind("ForestZone", i);
                var spec = FarmGatherRules.GetSpec(kind);
                Assert.IsTrue(ItemDatabase.TryGetItem(spec.RequiredToolId, out _));
                Assert.Greater(ItemDatabase.GetSuggestedSellPrice(spec.OutputItemId), 0);
                if (kind == FarmGatherKind.IronDeposit) iron++;
                Assert.AreNotEqual(FarmGatherKind.IronDeposit, FarmGatherRuntimeSpawner.ResolveKind("Main", i));
            }
            Assert.AreEqual(2, iron);
        }

        [Test]
        public void MagicFruit_PrefersSeedsThenSpendsLowestHeartOnce()
        {
            var bag = root.AddComponent<HeroInventorySystem>();
            bag.RegisterInstanceForEditModeTests();
            var hero = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            Assert.IsTrue(bag.TryAddItem(hero, "HEART_T3", 1));
            Assert.IsTrue(bag.TryAddItem(hero, "HEART_T1", 1));
            Assert.IsTrue(bag.TryAddItem(hero, "CucumberSeed", 1));
            Assert.IsTrue(FarmPlotHeroBagBridge.TryPickSeedForPlant(out var seed, out var def));
            Assert.AreEqual("Cucumber", def.CropId);
            Assert.IsTrue(FarmPlotHeroBagBridge.TryRemoveSeed(seed));
            Assert.IsTrue(FarmPlotHeroBagBridge.TryPickSeedForPlant(out seed, out def));
            Assert.AreEqual("MagicFruit", def.CropId);
            Assert.IsTrue(FarmPlotHeroBagBridge.TryRemoveSeed(seed));
            Assert.Zero(bag.CountItem(hero, "HEART_T1"));
            Assert.AreEqual(1, bag.CountItem(hero, "HEART_T3"));
        }

        [Test]
        public void Hero_StaleActiveIdKeepsRosterAndRollsCannotRepeat()
        {
            var unlock = root.AddComponent<HeroUnlockStateSystem>();
            unlock.ResetRuntimeForTests();
            unlock.ApplyUnlockedHeroIds(new[] { "HR001", "HR003" }, "missing");
            Assert.IsTrue(unlock.IsUnlocked("HR003"));
            Assert.IsTrue(unlock.IsUnlocked("HR000"));
            Assert.AreEqual("HR000", unlock.ActiveHeroId);
            Assert.IsFalse(unlock.UnlockHero("missing"));
            var rng = new System.Random(21);
            for (int i = 0; i < 4; i++)
            {
                var id = unlock.RollBossHeartGacha(rng);
                Assert.IsFalse(unlock.IsUnlocked(id));
                Assert.IsTrue(unlock.UnlockHero(id));
            }
            Assert.IsNull(unlock.RollBossHeartGacha(rng));
        }

        [Test]
        public void Hero_RollWeightsAndVisitChance()
        {
            var roster = HeroProgressionDataCatalog.HeroRoster.heroes;
            var owned = new System.Collections.Generic.HashSet<string> { "HR000" };
            var counts = new System.Collections.Generic.Dictionary<string, int>();
            var rng = new System.Random(1221);
            const int rolls = 30000;
            int success = 0;
            for (int i = 0; i < rolls; i++)
            {
                string id = HeroGachaRules.RollLockedHeroId(rng, roster, owned);
                counts.TryGetValue(id, out int n);
                counts[id] = n + 1;
                if (FantasyMerchant.NPC.ZincraeBossHeartGachaRules.RollHeroUnlockSuccess((float)rng.NextDouble())) success++;
            }
            Assert.AreEqual(6, counts.Count);
            foreach (var entry in roster)
                if (entry.gacha_weight > 0)
                    Assert.AreEqual(entry.gacha_weight / 100f, counts[entry.id] / (float)rolls, .012f);
            Assert.AreEqual(.30f, success / (float)rolls, .012f);
            Debug.Log($"[HeroBalance] success={success}/{rolls} HR006={counts["HR006"]}/{rolls}");
        }

        [Test]
        public void Gather_ReentryPreservesPartlyCutNode()
        {
            var pos = new Vector3(2, 7, 0);
            FarmGatherDepletionStore.RecordPartial("ForestZone", pos, 1);
            Assert.AreEqual(1, FarmGatherDepletionStore.Remaining("ForestZone", pos, 3));
            Assert.AreEqual(3, FarmGatherDepletionStore.Remaining("Main", pos, 3));
            FarmGatherDepletionStore.MarkDepleted("ForestZone", pos, 10);
            FarmGatherDepletionStore.ClearDepleted("ForestZone", pos);
            Assert.AreEqual(3, FarmGatherDepletionStore.Remaining("ForestZone", pos, 3));
        }

        [Test]
        public void Crops_TenPurchasableSeedsHavePositiveBaseMargin()
        {
            int count = 0;
            foreach (string row in Resources.Load<TextAsset>("Data/CropData").text.Split('\n'))
            {
                if (row.StartsWith("#") || row.StartsWith("crop_id") || string.IsNullOrWhiteSpace(row)) continue;
                Assert.IsTrue(CropCatalog.TryGetByCropId(row.Split(',')[0], out var crop));
                int cost = ItemDatabase.GetNpcBuyPrice(crop.SeedItemId);
                if(row.TrimEnd().EndsWith(",Farlight"))
                {
                    Assert.Zero(cost, "Exclusive to Grandpa Dou");
                    cost = System.Array.Find(FantasyMerchant.Story.FarlightGoods.Catalog, item => item.id == crop.SeedItemId).price;
                    Assert.Greater(cost, 0);
                    Assert.Greater(ItemDatabase.GetSuggestedSellPrice(crop.HarvestItemId)*crop.YieldCount,cost);
                    continue;
                }
                int gross = ItemDatabase.GetSuggestedSellPrice(crop.HarvestItemId) * crop.YieldCount;
                if (crop.CropId == "Moonflower")
                {
                    Assert.AreEqual("Moonseed",crop.SeedItemId);
                    Assert.AreEqual(6,crop.GrowDays);
                    Assert.AreEqual(1,crop.YieldCount);
                    Assert.Zero(cost,"Brewed by Isolde");
                    Assert.Zero(gross,"Story flower");
                    continue;
                }
                if (crop.CropId == "Nightbell")
                {
                    Assert.Zero(cost,"Night market only");
                    var offer=System.Array.Find(FantasyMerchant.Story.LanternFair.Stock,item=>item.item==crop.SeedItemId);
                    Assert.AreEqual(45,offer.price);
                    Assert.Greater(gross,offer.price);
                    continue;
                }
                if (crop.CropId == "MagicFruit")
                {
                    Assert.AreEqual("BossHeart", crop.SeedItemId);
                    Assert.Zero(cost);
                    continue;
                }
                Assert.Greater(cost, 0, crop.CropId);
                Assert.Greater(gross, cost, crop.CropId);
                Debug.Log($"[CropMargin] {crop.CropId} days={crop.GrowDays} net={gross-cost}");
                count++;
            }
            Assert.AreEqual(10, count);
        }
    }
}
