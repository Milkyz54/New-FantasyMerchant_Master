using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Assigns raid boss siege targets inside loaded CityIndoor commerce scene.</summary>
    public static class BossRaidCommerceTargetBridge
    {
        public static void AssignCommerceTargets(RaidBossEnemy boss)
        {
            if (boss == null)
            {
                return;
            }

            Scene cityIndoor = SceneManager.GetSceneByName(CityNavContext.CityIndoorSceneName);
            if (!cityIndoor.IsValid() || !cityIndoor.isLoaded)
            {
                return;
            }

            CityBuilding[] all = Object.FindObjectsByType<CityBuilding>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (all == null || all.Length == 0)
            {
                return;
            }

            int count = 0;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].gameObject.scene == cityIndoor)
                {
                    count++;
                }
            }

            if (count == 0)
            {
                return;
            }

            CityBuilding[] filtered = new CityBuilding[count];
            int write = 0;
            for (int i = 0; i < all.Length; i++)
            {
                CityBuilding building = all[i];
                if (building != null && building.gameObject.scene == cityIndoor)
                {
                    filtered[write++] = building;
                }
            }

            FieldInfo field = typeof(RaidBossEnemy).GetField(
                "targetBuildings",
                BindingFlags.NonPublic | BindingFlags.Instance);
            field?.SetValue(boss, filtered);
        }
    }
}
