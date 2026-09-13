using System.Reflection;
using FantasyMerchant.City;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Resolves the same <see cref="CityBuildingSystem"/> used by <see cref="CityDefenseSystem"/> siege damage.</summary>
    public static class CityRaidSystemsAuthority
    {
        private static CityBuildingSystem s_cached;

        public static CityBuildingSystem ResolveCityBuildingSystem()
        {
            if (s_cached != null)
            {
                return s_cached;
            }

            CityDefenseSystem defense = Object.FindFirstObjectByType<CityDefenseSystem>(FindObjectsInactive.Include);
            if (defense != null)
            {
                CityBuildingSystem linked = GetDefenseLinkedCitySystem(defense);
                if (linked != null)
                {
                    s_cached = linked;
                    return s_cached;
                }
            }

            CityBuildingSystem[] all = Object.FindObjectsByType<CityBuildingSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                CityBuildingSystem candidate = all[i];
                if (candidate != null && IsDontDestroy(candidate.gameObject.scene))
                {
                    s_cached = candidate;
                    return s_cached;
                }
            }

            s_cached = all.Length > 0 ? all[0] : null;
            return s_cached;
        }

        public static void ClearCache()
        {
            s_cached = null;
        }

        private static CityBuildingSystem GetDefenseLinkedCitySystem(CityDefenseSystem defense)
        {
            FieldInfo field = typeof(CityDefenseSystem).GetField(
                "cityBuildingSystem",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null && field.GetValue(defense) is CityBuildingSystem linked && linked != null)
            {
                return linked;
            }

            return defense.GetComponent<CityBuildingSystem>()
                ?? defense.GetComponentInChildren<CityBuildingSystem>(true);
        }

        private static bool IsDontDestroy(Scene scene)
        {
            return scene.IsValid() && scene.name == "DontDestroyOnLoad";
        }
    }
}
