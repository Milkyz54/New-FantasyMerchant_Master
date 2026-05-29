using FantasyMerchant.City;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    [DisallowMultipleComponent]
    public class NpcShopSystem : MonoBehaviour
    {
        public static NpcShopSystem Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<NpcShopSystem>() != null)
            {
                return;
            }

            new GameObject(nameof(NpcShopSystem)).AddComponent<NpcShopSystem>();
        }

        public bool TryPurchaseItem(string itemId, int quantity, LedgerSystem ledger, InventorySystem inventory)
        {
            ItemDatabase.EnsureLoaded();
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0 || ledger == null || inventory == null)
            {
                return false;
            }

            int unit = ItemDatabase.GetNpcBuyPrice(itemId);
            if (unit <= 0)
            {
                return false;
            }

            int total = unit * quantity;
            if (!ledger.TryRecordExpense("NpcShop_" + itemId, total))
            {
                return false;
            }

            return HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(itemId, quantity);
        }

        public bool TryPurchaseBuildingFromNpc(string buildingId, PlayerStats playerStats = null)
        {
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs == null)
            {
                Debug.Log($"[NpcShop] TryPurchaseBuildingFromNpc(\"{buildingId}\"): return false — BuildingSystem.Instance is null.");
                return false;
            }

            bool ok = bs.TryBuyFromNpc(buildingId, playerStats);
            Debug.Log(ok
                ? $"[NpcShop] TryPurchaseBuildingFromNpc(\"{buildingId}\"): return true — TryBuyFromNpc succeeded."
                : $"[NpcShop] TryPurchaseBuildingFromNpc(\"{buildingId}\"): return false — TryBuyFromNpc returned false (see [NpcShop] TryBuyFromNpc log above).");
            return ok;
        }
    }
}
