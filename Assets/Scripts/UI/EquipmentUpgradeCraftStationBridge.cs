using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Opens <see cref="NpcCraftUpgradePanel"/> with U near CraftingStation in City (§HS9).</summary>
    public sealed class EquipmentUpgradeCraftStationBridge : MonoBehaviour
    {
        private const string HostName = "__EquipmentUpgradeCraftStationBridge";
        private const string StationName = "CraftingStation";

        private static bool legacyHotkeyDisabled;

        [SerializeField] private KeyCode interactKey = KeyCode.U;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private ZoneType requiredZone = ZoneType.City;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (GameObject.Find(HostName) != null)
            {
                return;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            go.AddComponent<EquipmentUpgradeCraftStationBridge>();
        }

        public static void DisableLegacyUpgradeHotkey()
        {
            legacyHotkeyDisabled = true;
            EquipmentUpgradeCraftStationBridge bridge =
                Object.FindFirstObjectByType<EquipmentUpgradeCraftStationBridge>(FindObjectsInactive.Include);
            if (bridge != null)
            {
                bridge.enabled = false;
            }
        }

        private void Update()
        {
            if (legacyHotkeyDisabled)
            {
                return;
            }

            if (!Input.GetKeyDown(interactKey))
            {
                return;
            }

            MapZoneManager zones = MapZoneManager.Instance;
            if (zones != null && zones.CurrentZone != requiredZone)
            {
                return;
            }

            if (!IsPlayerNearCraftingStation())
            {
                return;
            }

            NpcCraftUpgradePanel panel = NpcCraftUpgradePanel.EnsureInstance();
            if (panel == null)
            {
                return;
            }

            panel.Toggle();
            WindowReach.Keep(CraftingStationProximityRules.Station, () => panel != null && panel.IsVisible, () => panel.SetVisible(false));
        }

        private static bool IsPlayerNearCraftingStation()
        {
            GameObject station = GameObject.Find(StationName);
            if (station == null)
            {
                return false;
            }

            Collider2D col = station.GetComponent<Collider2D>();
            if (col == null)
            {
                return false;
            }

            Bounds b = col.bounds;
            Collider2D[] hits = Physics2D.OverlapBoxAll(b.center, b.size, 0f);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h != null && h != col && h.CompareTag("Player"))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
