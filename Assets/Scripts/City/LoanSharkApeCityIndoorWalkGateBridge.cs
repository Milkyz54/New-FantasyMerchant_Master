using System.Collections;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>Loads CityIndoor commerce hub before loan Ape walk-in (never spawns on Main).</summary>
    public static class LoanSharkApeCityIndoorWalkGateBridge
    {
        private const float ReadyTimeoutSeconds = 12f;
        private const int PostLoadSettleFrames = 4;
        private static bool s_loadRequested;

        public static IEnumerator EnsureCityIndoorCommerceHubReady()
        {
            if (CommercialPadApeSabotageCityIndoorScopeBridge.IsCommerceHubReady())
            {
                yield break;
            }

            if (!CommercialPadApeSabotageCityIndoorScopeBridge.IsActiveSceneCityIndoor()
                && !s_loadRequested)
            {
                s_loadRequested = true;
                Vector3 spawn = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.CityFromMain);
                ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.CityIndoorSceneName, spawn);
                Debug.Log("[LoanSharkApe] Loading CityIndoor commerce hub for Ape sabotage.");
            }

            float elapsed = 0f;
            while (elapsed < ReadyTimeoutSeconds)
            {
                if (CommercialPadApeSabotageCityIndoorScopeBridge.IsCommerceHubReady())
                {
                    for (int f = 0; f < PostLoadSettleFrames; f++)
                    {
                        yield return null;
                    }

                    s_loadRequested = false;
                    yield break;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            s_loadRequested = false;
            Debug.LogWarning("[LoanSharkApe] CityIndoor commerce hub not ready — Ape walk-in skipped.");
        }
    }
}
