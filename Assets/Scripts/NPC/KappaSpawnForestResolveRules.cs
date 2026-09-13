using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>§P5-E — Kappa spawn/placeholder must resolve ForestZone pond only (not Main).</summary>
    public static class KappaSpawnForestResolveRules
    {
        public const string DefaultPlaceholderName = "KappaNpcPlaceholder";
        public const string DefaultWaterObjectName = "WaterZone";
        public const string DefaultWaterNameContains = "Water";

        public static bool CanAttemptMidnightSpawn(
            WeatherType weather,
            string waterObjectName = DefaultWaterObjectName,
            string waterNameContains = DefaultWaterNameContains)
        {
            if (!KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(weather))
            {
                return false;
            }

            if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                return true;
            }

            return TryGetForestWater(waterObjectName, waterNameContains, out _, out _);
        }

        public static bool CanForceSpawnInForest(
            string waterObjectName = DefaultWaterObjectName,
            string waterNameContains = DefaultWaterNameContains)
        {
            if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                return true;
            }

            return TryGetForestWater(waterObjectName, waterNameContains, out _, out _);
        }

        public static bool TryGetForestWater(
            string waterObjectName,
            string waterNameContains,
            out Scene forestScene,
            out Transform water)
        {
            forestScene = default;
            water = null;

            if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                water = TryFindAnyWaterTransform(waterObjectName, waterNameContains);
                return water != null;
            }

            if (!KappaSpawnSceneGate.TryGetForestZoneLoadedScene(out forestScene))
            {
                return false;
            }

            if (!KappaSpawnSceneGate.TryFindWaterInScene(forestScene, waterObjectName, waterNameContains, out water))
            {
                return false;
            }

            return water != null;
        }

        public static bool TryPickForestPlaceholder(
            KappaNpc[] allNpcs,
            string placeholderName,
            out KappaNpc picked)
        {
            picked = null;
            if (allNpcs == null || allNpcs.Length == 0)
            {
                return false;
            }

            KappaNpc forestMatch = null;
            KappaNpc anyNamedMatch = null;

            for (int i = 0; i < allNpcs.Length; i++)
            {
                KappaNpc npc = allNpcs[i];
                if (npc == null || npc.gameObject == null)
                {
                    continue;
                }

                if (!string.Equals(npc.gameObject.name, placeholderName, System.StringComparison.Ordinal))
                {
                    continue;
                }

                anyNamedMatch = npc;
                if (KappaSpawnSceneGate.IsForestScene(npc.gameObject.scene))
                {
                    forestMatch = npc;
                    break;
                }
            }

            if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                picked = forestMatch ?? anyNamedMatch;
                return picked != null;
            }

            picked = forestMatch;
            return forestMatch != null;
        }

        private static Transform TryFindAnyWaterTransform(string waterObjectName, string waterNameContains)
        {
            GameObject water = GameObject.Find(waterObjectName);
            if (water != null)
            {
                return water.transform;
            }

            GameObject[] all = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                GameObject go = all[i];
                if (go == null)
                {
                    continue;
                }

                string name = go.name ?? string.Empty;
                if (!string.IsNullOrEmpty(waterNameContains)
                    && name.IndexOf(waterNameContains, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return go.transform;
                }
            }

            return null;
        }
    }
}
