using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.City
{
    /// <summary>
    /// The money lender's visit as the player sees it. What he breaks is settled at daybreak by <see cref="LoanApeSabotageExecutor"/>;
    /// until his hammer lands the building still stands, and every blow shows a little more of the damage.
    /// </summary>
    public static class LoanSharkApeVisit
    {
        /// <summary>Blows it takes to bring a building down.</summary>
        public const int BlowsNeeded = WorldDamage.Ruined;

        /// <summary>He is on his way or here, and has not finished yet.</summary>
        public static bool Expected { get; private set; }

        public static int Blows { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Over();

        public static void Expect()
        {
            Expected = true;
            Blows = 0;
        }

        public static void Land() => Blows++;

        public static void Over()
        {
            Expected = false;
            Blows = 0;
        }

        /// <summary>How much of today's damage has been seen to happen. Older damage is always seen whole.</summary>
        public static int Seen(int real, string placedGuid, string cityBuildingId)
        {
            LoanApeSabotageExecutor.Result today = LoanApeSabotageExecutor.Latest;
            bool his = !string.IsNullOrEmpty(placedGuid) && placedGuid == today.damagedPlacedGuid
                || !string.IsNullOrEmpty(cityBuildingId) && cityBuildingId == today.damagedCityBuildingId;
            return Expected && his ? Mathf.Min(real, Blows) : real;
        }

        /// <summary>The building he broke today, where it stands in this scene; null when it has no place here or is already repaired.</summary>
        public static GameObject FindTarget(Scene scene, BuildingSystem lots, CityBuildingSystem town)
        {
            LoanApeSabotageExecutor.Result today = LoanApeSabotageExecutor.Latest;
            if (!scene.IsValid() || !today.HasEffect) return null;
            string guid = today.damagedPlacedGuid?.Trim();
            bool lot = !string.IsNullOrEmpty(guid) && lots && lots.IsPlacedDamaged(guid);
            bool inTown = !string.IsNullOrEmpty(today.damagedCityBuildingId) && town && town.IsBuildingDamaged(today.damagedCityBuildingId);
            string ending = lot ? "_" + (guid.Length >= 8 ? guid.Substring(0, 8) : guid) : null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (lot)
                    foreach (SpriteRenderer sr in root.GetComponentsInChildren<SpriteRenderer>())
                        if (sr.name.StartsWith("Placed_", System.StringComparison.Ordinal) && sr.name.EndsWith(ending, System.StringComparison.Ordinal)) return sr.gameObject;
                if (inTown)
                    foreach (CityBuilding building in root.GetComponentsInChildren<CityBuilding>())
                        if (CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId(building.BuildingId) == today.damagedCityBuildingId) return building.gameObject;
            }
            return null;
        }

        /// <summary>The name of what he broke today; null when nothing was left to break.</summary>
        public static string BrokenName(BuildingSystem lots)
        {
            LoanApeSabotageExecutor.Result today = LoanApeSabotageExecutor.Latest;
            string id = today.damagedCityBuildingId;
            if (!string.IsNullOrEmpty(today.damagedPlacedGuid) && lots)
                foreach (BuildingSystem.PlacedBuilding placed in lots.GetPlacedBuildings())
                    if (placed?.instanceGuid == today.damagedPlacedGuid) id = placed.buildingId;
            return string.IsNullOrEmpty(id) ? null : BuildingDataCatalog.GetBuildingDisplayName(id);
        }
    }
}
