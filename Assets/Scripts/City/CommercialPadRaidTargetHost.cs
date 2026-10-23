using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>
    /// Makes the buildings the player placed on the commercial pad first-class raid targets by giving them
    /// the same two components the market hall gets: <see cref="CityBuilding"/> (what
    /// <c>RaidBossEnemy.ResolveNearestTarget</c> searches for) and <see cref="CityBuildingClickTarget"/>
    /// (what the durability readout and repair flow read). Everything downstream — siege damage, the
    /// ruined flag, <c>TryRepairDamagedBuilding</c> and its gold + boss-heart cost — is already keyed on a
    /// building id, so nothing in the raid or repair systems has to change.
    /// Markers are created and replaced at runtime (place, resync, load), which is why this rescans
    /// instead of running once.
    /// </summary>
    [DisallowMultipleComponent]
    internal sealed class CommercialPadRaidTargetHost : MonoBehaviour
    {
        private const float RescanInterval = 1.5f;

        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<CommercialPadRaidTargetHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(CommercialPadRaidTargetHost));
            DontDestroyOnLoad(go);
            go.AddComponent<CommercialPadRaidTargetHost>();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + RescanInterval;

            if (!IsCommerceScene())
            {
                return;
            }

            CommercialPadPlacedBuildingMarkerTag[] markers = FindObjectsByType<CommercialPadPlacedBuildingMarkerTag>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < markers.Length; i++)
            {
                TryMakeRaidTarget(markers[i]);
            }
        }

        private static bool IsCommerceScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            return scene.IsValid()
                && string.Equals(
                    scene.name,
                    CityNavContext.CityIndoorSceneName,
                    System.StringComparison.OrdinalIgnoreCase);
        }

        private static void TryMakeRaidTarget(CommercialPadPlacedBuildingMarkerTag marker)
        {
            if (marker == null)
            {
                return;
            }

            string buildingId = marker.BuildingId;
            bool onPad = CommercialPadApeSabotageRules.IsOnCommercialBuildingPad(marker.transform.position);
            if (!CommercialPadRaidTargetRules.ShouldBeRaidTarget(buildingId, isInCommerceScene: true, isOnBuildingPad: onPad))
            {
                return;
            }

            CityBuilding building = marker.GetComponent<CityBuilding>();
            if (building == null)
            {
                building = marker.gameObject.AddComponent<CityBuilding>();
            }

            building.SetBuildingIdForRuntime(buildingId);

            CityBuildingClickTarget click = marker.GetComponent<CityBuildingClickTarget>();
            if (click == null)
            {
                click = marker.gameObject.AddComponent<CityBuildingClickTarget>();
            }

            click.Configure(buildingId);
        }
    }
}
