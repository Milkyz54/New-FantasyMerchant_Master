using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>Placement stock + confirm from active hero bag without editing frozen <see cref="Economy.InventorySystem"/>.</summary>
    public static class BuildingPlacementHeroBagBridge
    {
        public static string ResolveActiveHeroId()
        {
            return HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
        }

        public static int CountActiveHeroItem(string buildingId)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return 0;
            }

            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null)
            {
                return 0;
            }

            return heroInv.CountItem(ResolveActiveHeroId(), buildingId.Trim());
        }

        /// <summary>Stages one token from hero bag into merchant inventory, then calls <see cref="BuildingSystem.TryPlaceFromInventory"/>.</summary>
        public static bool TryPlaceFromActiveHeroBag(string buildingId, Vector3 world)
        {
            if (string.IsNullOrWhiteSpace(buildingId))
            {
                return false;
            }

            string id = buildingId.Trim();
            string heroId = ResolveActiveHeroId();
            HeroInventorySystem heroInv = HeroInventorySystem.Instance;
            if (heroInv == null || heroInv.CountItem(heroId, id) < 1)
            {
                return false;
            }

            if (!heroInv.TryRemoveItem(heroId, id, 1))
            {
                return false;
            }

            FantasyMerchant.Economy.InventorySystem merchant = BuildingPlacementRuntimeResolver.ResolveInventory();
            BuildingSystem bs = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
            if (merchant == null || bs == null)
            {
                heroInv.TryAddItem(heroId, id, 1);
                return false;
            }

            merchant.AddItem(id, 1);
            bool placed = bs.TryPlaceFromInventory(id, world);
            if (!placed)
            {
                merchant.RemoveItem(id, 1);
                heroInv.TryAddItem(heroId, id, 1);
            }
            else
            {
                int placedCount = bs.GetCountForBuildingId(id);
                BuffStackCapPlacementNotifyBridge.TryNotifyAfterPlacement(id, placedCount);
                FantasyMerchant.Economy.MerchantExpBuildingPlaceBridge.OnBuildingPlaced(id);
            }

            return placed;
        }
    }
}
