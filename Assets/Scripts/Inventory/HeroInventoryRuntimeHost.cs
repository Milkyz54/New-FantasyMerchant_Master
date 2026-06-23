using FantasyMerchant.House;
using UnityEngine;

namespace FantasyMerchant.Inventory
{
    /// <summary>DDOL host for HS5 hero bags + wardrobe.</summary>
    public sealed class HeroInventoryRuntimeHost : MonoBehaviour
    {
        private static HeroInventoryRuntimeHost _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || HeroInventorySystem.Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HeroInventoryRuntimeHost));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<HeroInventoryRuntimeHost>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            if (GetComponent<HeroInventorySystem>() == null)
            {
                gameObject.AddComponent<HeroInventorySystem>();
            }

            if (GetComponent<WardrobeSystem>() == null)
            {
                gameObject.AddComponent<WardrobeSystem>();
            }

            HeroInventorySystem inv = HeroInventorySystem.Instance;
            WardrobeSystem wardrobe = WardrobeSystem.Instance;
            if (inv != null)
            {
                inv.EnsureDefaultBagsForRoster();
            }

            FarmEquipmentAutoWateringCanSaveMigrateBridge.RunBeforeLoad();
            HouseWardrobeDepositOnlySaveMigrationBridge.RunBeforeLoad();

            if (!HeroInventorySaveBridge.TryApplySaved())
            {
                inv?.EnsureDefaultBagsForRoster();
            }

            FarmEquipmentAutoWateringCanSaveMigrateBridge.MigrateRuntimeIfNeeded();
        }
    }
}
