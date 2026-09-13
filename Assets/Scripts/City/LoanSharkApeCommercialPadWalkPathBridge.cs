using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Spawn/exit corners for loan Ape walk-in along the commerce building pad edge.</summary>
    public static class LoanSharkApeCommercialPadWalkPathBridge
    {
        public static bool TryResolvePadEntryExit(Scene scene, out Vector3 entryWorld, out Vector3 exitWorld)
        {
            entryWorld = default;
            exitWorld = default;

            Transform pad = FindBuildingPadTransform(scene);
            if (pad != null)
            {
                SpriteRenderer sr = pad.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Bounds b = sr.bounds;
                    entryWorld = new Vector3(b.min.x - 2.5f, b.center.y, 0f);
                    exitWorld = entryWorld;
                    return true;
                }

                Vector3 center = pad.position;
                entryWorld = center + new Vector3(-20f, 0f, 0f);
                exitWorld = entryWorld;
                return true;
            }

            Vector3 padCenter = CityIndoorCommercialZoneLayoutRules.ZoneCenter
                + CityIndoorCommercialZoneLayoutRules.BuildingPadLocalOffset;
            entryWorld = padCenter + new Vector3(-22f, 0f, 0f);
            exitWorld = entryWorld;
            return true;
        }

        private static Transform FindBuildingPadTransform(Scene scene)
        {
            if (!scene.IsValid())
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(
                            all[i].name,
                            CityIndoorCommercialZoneLayoutRules.BuildingPadName,
                            System.StringComparison.Ordinal))
                    {
                        return all[i];
                    }
                }
            }

            return null;
        }
    }
}
