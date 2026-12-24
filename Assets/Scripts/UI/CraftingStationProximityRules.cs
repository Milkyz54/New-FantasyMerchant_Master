using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Shared proximity checks for the Main crafting station (§HS9 unified panel).</summary>
    public static class CraftingStationProximityRules
    {
        public const string StationObjectName = "CraftingStation";
        private const string PlayerTag = "Player";

        /// <summary>The bench itself, or null where there is none.</summary>
        public static Transform Station
        {
            get
            {
                GameObject station = GameObject.Find(StationObjectName);
                return station != null ? station.transform : null;
            }
        }

        public static bool IsPlayerNearCraftingStation()
        {
            GameObject station = GameObject.Find(StationObjectName);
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
            PlayerStats stats = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(UnityEngine.FindObjectsInactive.Include);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h == null || h == col)
                {
                    continue;
                }

                if (h.CompareTag(PlayerTag))
                {
                    return true;
                }

                if (stats != null
                    && (h.transform == stats.transform || h.transform.IsChildOf(stats.transform)))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool ShouldSuppressHeroPanelToggle()
        {
            return IsPlayerNearCraftingStation();
        }
    }
}
