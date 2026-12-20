#if UNITY_EDITOR
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §BROKEN-GEAR and §HAZARD-RATE (Editor, Play Mode only). Breaking a sword by hand takes a
    /// hundred hits, and the first burning floor is behind five cleared dungeon floors.
    /// </summary>
    public static class GearAndHazardManualTestEditorMenu
    {
        private const string Root = "FantasyMerchant/Debug/GEAR-1 Gear And Hazard/";
        private const int AlmostBroken = 3;
        private const int FirstHazardFloor = 6;

        [MenuItem(Root + "Wear Equipped Gear Down To 3", false, 2300)]
        private static void WearDown()
        {
            if (!RequirePlayMode())
            {
                return;
            }

            EquipmentSystem gear = EquipmentSystem.Instance;
            string helmet = HeroFiveSlotEquipmentStore.GetEquipped(
                HeroFiveSlotEquipmentStore.ResolveActiveHeroId(), EquipmentFiveSlotKind.Head);
            int worn = 0;
            foreach (string itemId in new[] { gear?.EquippedWeaponId, gear?.EquippedArmorId, helmet })
            {
                if (!string.IsNullOrWhiteSpace(itemId))
                {
                    EquipmentDurabilityStore.SetCurrent(itemId, AlmostBroken);
                    worn++;
                }
            }

            EquipmentDurabilitySaveBridge.CaptureAndSave();
            Debug.Log("[GEAR-1] " + worn + " worn item(s) are down to " + AlmostBroken + " durability.");
        }

        [MenuItem(Root + "Go To Dungeon Floor 6 Without Monsters", false, 2301)]
        private static void GoToHazardFloor()
        {
            if (!RequirePlayMode())
            {
                return;
            }

            DungeonSystem dungeon = Object.FindFirstObjectByType<DungeonSystem>();
            if (dungeon == null || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Dungeon")
            {
                Debug.LogWarning("[GEAR-1] Walk into the dungeon first, then run this again.");
                return;
            }

            dungeon.SetFloor(FirstHazardFloor);
            DungeonItemPickupFloorChangeCleanupBridge.ClearPickupsOnFloorTransition();
            dungeon.RefreshSpawnForCurrentFloor();
            DungeonFloorWarpPlayerPlacementBridge.PlacePlayerAfterAscendingToFloor(FirstHazardFloor);
            foreach (SimpleEnemy monster in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None))
            {
                Object.Destroy(monster.gameObject);
            }

            Debug.Log("[GEAR-1] Floor 6, no monsters. The pink tiles burn.");
        }

        private static bool RequirePlayMode()
        {
            if (Application.isPlaying)
            {
                return true;
            }

            EditorUtility.DisplayDialog("GEAR-1", "Enter Play Mode first, then run this menu again.", "OK");
            return false;
        }
    }
}
#endif
