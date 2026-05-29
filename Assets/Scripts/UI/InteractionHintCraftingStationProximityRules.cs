using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Hint-only proximity for CraftingStation (does not change craft input rules).</summary>
    public static class InteractionHintCraftingStationProximityRules
    {
        private const string PlayerTag = "Player";
        private const float ExtraReach = 0.75f;

        public static bool IsPlayerNearForHint(Transform station)
        {
            if (station == null)
            {
                return false;
            }

            if (CraftingStationProximityRules.IsPlayerNearCraftingStation())
            {
                return true;
            }

            GameObject player = PlayerStats.Instance != null
                ? PlayerStats.Instance.gameObject
                : GameObject.FindWithTag(PlayerTag);
            if (player == null)
            {
                return false;
            }

            Collider2D col = station.GetComponent<Collider2D>();
            float reach = ExtraReach;
            if (col != null)
            {
                reach += Mathf.Max(col.bounds.extents.x, col.bounds.extents.y);
            }

            return Vector3.Distance(player.transform.position, station.position) <= reach;
        }
    }
}
