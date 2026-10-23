using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Resolves where the hero lands when leaving a shop interior: the spot they entered from when it is
    /// known, otherwise in front of that shop's own door on the commerce lane. Previously the fallback was
    /// <c>Vector3.zero</c>, which teleported the hero to the middle of CityIndoor.
    /// </summary>
    public static class ShopInteriorReturnAnchorBridge
    {
        /// <summary>
        /// The door wins over the remembered spot on purpose: the hero should step out of the shop they
        /// were in, every time. The remembered position is only a fallback for interiors that are not in
        /// the registry, where no door position can be resolved.
        /// </summary>
        public static Vector3 ResolveCityReturnPosition(bool hasReturn, Vector3 rememberedReturn)
        {
            if (TryResolveOwnDoorStandingSpot(out Vector3 doorSpot))
            {
                return doorSpot;
            }

            if (ZoneWarpReturnAnchorRules.IsUsableReturn(hasReturn, rememberedReturn))
            {
                return rememberedReturn;
            }

            return rememberedReturn;
        }

        private static bool TryResolveOwnDoorStandingSpot(out Vector3 standingSpot)
        {
            standingSpot = Vector3.zero;

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !ShopInteriorRegistry.TryGetBySceneName(scene.name, out ShopInteriorDef def))
            {
                return false;
            }

            if (!CityIndoorCommercialZoneLayoutRules.TryGetShopDoorWorldPosition(def.DoorName, out Vector3 doorWorld))
            {
                return false;
            }

            standingSpot = ZoneWarpReturnAnchorRules.ResolveStandingSpot(doorWorld);
            return true;
        }
    }
}
