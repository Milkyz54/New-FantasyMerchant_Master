using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Attaches unified craft interaction and disables legacy split panels/keys on CraftingStation.
    /// </summary>
    internal sealed class CraftingStationUnifiedBinder : MonoBehaviour
    {
        private const string BinderName = "__CraftingStationUnifiedBinder";
        private const string StationName = CraftingStationProximityRules.StationObjectName;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (GameObject.Find(BinderName) != null)
            {
                TryAttach();
                return;
            }

            GameObject binder = new GameObject(BinderName);
            DontDestroyOnLoad(binder);
            binder.AddComponent<CraftingStationUnifiedBinder>();
        }

        private void Awake()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryAttach();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryAttach();
        }

        private void Start()
        {
            TryAttach();
        }

        internal static void TryAttach()
        {
            GameObject station = GameObject.Find(StationName);
            if (station == null)
            {
                return;
            }

            if (station.GetComponent<CraftingStationUnifiedInteraction>() == null)
            {
                station.AddComponent<CraftingStationUnifiedInteraction>();
            }

            WeaponCraftingInteraction weapon = station.GetComponent<WeaponCraftingInteraction>();
            if (weapon != null)
            {
                weapon.enabled = false;
            }

            FoodCraftingInteraction food = station.GetComponent<FoodCraftingInteraction>();
            if (food != null)
            {
                food.enabled = false;
            }

            CraftingStationInteraction legacyE = station.GetComponent<CraftingStationInteraction>();
            if (legacyE != null)
            {
                legacyE.enabled = false;
            }

            EquipmentUpgradeCraftStationBridge.DisableLegacyUpgradeHotkey();
        }
    }
}
