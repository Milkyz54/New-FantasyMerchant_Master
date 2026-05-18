using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// After house tier changes, reclaims placed furniture that falls outside the new tier's
    /// placement bounds (returns pieces to virtual inventory via <see cref="HouseDecorationSystem.TryRemovePlaced"/>).
    /// </summary>
    public static class HousePlacementTierMigration
    {
        /// <summary>Removes placements whose world XY is outside <paramref name="allowedWorld"/>.</summary>
        public static void ReclaimPlacementsOutsideBounds(HouseDecorationSystem deco, Rect allowedWorld)
        {
            if (deco == null)
            {
                return;
            }

            IReadOnlyList<FurnitureItem> snapshot = deco.GetPlacedItems();
            if (snapshot == null || snapshot.Count == 0)
            {
                return;
            }

            var guids = new List<string>(snapshot.Count);
            for (int i = 0; i < snapshot.Count; i++)
            {
                FurnitureItem it = snapshot[i];
                if (it == null || string.IsNullOrWhiteSpace(it.instanceGuid))
                {
                    continue;
                }

                Vector2 p = new Vector2(it.posX, it.posY);
                if (!allowedWorld.Contains(p))
                {
                    guids.Add(it.instanceGuid);
                }
            }

            for (int i = 0; i < guids.Count; i++)
            {
                deco.TryRemovePlaced(guids[i]);
            }

            if (guids.Count > 0)
            {
                Debug.Log("[HousePlacementTierMigration] Reclaimed " + guids.Count +
                    " placement(s) outside bounds.");
            }
        }
    }
}
