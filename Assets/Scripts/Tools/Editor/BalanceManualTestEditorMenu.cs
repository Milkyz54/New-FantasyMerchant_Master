#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §BALANCE-163 (Editor, Play Mode only). Six houses and four utilities cost 40,300 gold and an evening
    /// of placing them, and nobody reaches the first Skeleton with a merchant's 130 HP.
    /// </summary>
    public static class BalanceManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/BAL-1 Balance/";
        private const int SkeletonFloor = 4;
        private const float TestHp = 3000f;

        [MenuItem(Root + "Give Me Ingredients", false, 2499)]
        private static void GiveIngredients()
        {
            if (!RequirePlayMode() || HeroInventorySystem.Instance == null)
            {
                return;
            }

            // Two sauces, and one each of Merchant Helm 01, Merchant Armor 03, Steel Sword and Magic Shield.
            var parts = new Dictionary<string, int>
            {
                { "Tomato", 10 }, { "WoodLog", 3 }, { "IronOre", 2 }, { "SteelBar", 2 }, { "SilverOre", 5 }, { "Crystal", 1 }
            };
            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            foreach (KeyValuePair<string, int> part in parts)
            {
                if (!HeroInventorySystem.Instance.TryAddItem(hero, part.Key, part.Value))
                {
                    Debug.LogWarning("[BAL-1] No room in the hero bag for " + part.Key + ".");
                }
            }

            HeroInventorySaveBridge.CaptureAndSave();
            Debug.Log("[BAL-1] The ingredients are in the hero bag (I). Craft at H.");
        }

        [MenuItem(Root + "Give Me Six Houses And Four Utilities", false, 2500)]
        private static void BuildTown()
        {
            if (!RequirePlayMode() || BuildingSystem.Instance == null)
            {
                return;
            }

            var town = new List<PlacedBuildingSnapshot>(BuildingSystem.Instance.CapturePlacementsForSave());
            string[] ids = { "RS001", "RS001", "RS001", "RS001", "RS001", "RS001", "UT001", "UT002", "UT003", "UT004" };
            Vector3 pad = CityIndoorCommercialZoneLayoutRules.ZoneCenter + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            for (int i = 0; i < ids.Length; i++)
            {
                town.Add(new PlacedBuildingSnapshot
                {
                    instanceGuid = Guid.NewGuid().ToString("N"),
                    buildingId = ids[i],
                    placementSceneName = CityNavContext.CityIndoorSceneName,
                    worldX = pad.x - 13f + i % 5 * 6f,
                    worldY = pad.y + (i < 5 ? 5f : -5f)
                });
            }

            BuildingSystem.Instance.RestorePlacementsFromSave(town.ToArray());
            Debug.Log("[BAL-1] Six houses and four utilities stand in the city.");
        }

        [MenuItem(Root + "Go To Dungeon Floor 4 With 3000 HP", false, 2501)]
        private static void GoToSkeletons()
        {
            if (!RequirePlayMode())
            {
                return;
            }

            DungeonSystem dungeon = Object.FindFirstObjectByType<DungeonSystem>();
            if (dungeon == null || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Dungeon")
            {
                Debug.LogWarning("[BAL-1] Walk into the dungeon first, then run this again.");
                return;
            }

            dungeon.SetFloor(SkeletonFloor);
            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            dungeon.RefreshSpawnForCurrentFloor();
            DungeonFloorWarpPlayerPlacementBridge.PlacePlayerAfterAscendingToFloor(SkeletonFloor);
            PlayerStats.Instance?.ApplyRuntimeVitals(TestHp, 1000f, TestHp, 1000f);
            Debug.Log("[BAL-1] Floor 4. Skeletons have 200 HP and bite for 20. The 3000 HP are gone after a restart.");
        }

        [MenuItem(Root + "Break My Farm Tools", false, 2502)]
        private static void BreakFarmTools()
        {
            if (!RequirePlayMode() || HeroInventorySystem.Instance == null)
            {
                return;
            }

            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            foreach (string tool in new[] { "Axe", "Shovel", "Sickle", "Hoe", "WateringCan", "FishingRod" })
            {
                if (HeroInventorySystem.Instance.CountItem(hero, tool) <= 0)
                {
                    HeroInventorySystem.Instance.TryAddItem(hero, tool, 1);
                }

                EquipmentDurabilityStore.SetCurrent(tool, 0);
            }

            EquipmentDurabilitySaveBridge.CaptureAndSave();
            HeroInventorySaveBridge.CaptureAndSave();
            Debug.Log("[BAL-1] Six broken tools are in the hero bag (I). H > Repair mends each for 20 gold.");
        }

        [MenuItem(Root + "Give Me Rare Tools, Two Rings And Every Hero", false, 2503)]
        private static void GiveRareToolsRingsAndHeroes()
        {
            if (!RequirePlayMode() || HeroInventorySystem.Instance == null || HeroUnlockStateSystem.Instance == null)
            {
                return;
            }

            string hero = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            foreach (string id in new[] { "RareAxe", "RareShovel", "RareSickle", "RareHoe", "RG-MC02" })
            {
                if (!HeroInventorySystem.Instance.TryAddItem(hero, id, 1))
                {
                    Debug.LogWarning("[BAL-1] No room in the hero bag for " + id + ".");
                }
            }

            // Each hero has a bag of his own; the Dragon Knight finds his ring when he takes over.
            HeroInventorySystem.Instance.TryAddItem("HR006", "RG-DK01", 1);

            foreach (string id in new[] { "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" })
            {
                HeroUnlockStateSystem.Instance.UnlockHero(id);
            }

            HeroInventorySaveBridge.CaptureAndSave();
            HeroProgressionSaveBridge.CaptureAndSave();
            Debug.Log("[BAL-1] Four rare tools and Merchant Ring 02 are in the bag, a ring waits in the Dragon Knight's; every hero is unlocked.");
        }

        private static bool RequirePlayMode()
        {
            if (Application.isPlaying)
            {
                return true;
            }

            EditorUtility.DisplayDialog("BAL-1", "Enter Play Mode first, then run this menu again.", "OK");
            return false;
        }
    }
}
#endif
