using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Bootstraps upgrade system + combat tier bridge at runtime (§HS9).</summary>
    public sealed class EquipmentUpgradeRuntimeHost : MonoBehaviour
    {
        private const string HostName = "__EquipmentUpgradeRuntimeHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (EquipmentUpgradeSystem.Instance != null)
            {
                EquipmentUpgradeCombatBonusBridge.EnsureSubscribed();
                EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
                return;
            }

            GameObject existing = GameObject.Find(HostName);
            if (existing != null)
            {
                return;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            go.AddComponent<EquipmentUpgradeSystem>();
            EquipmentUpgradeCombatBonusBridge.EnsureSubscribed();
        }
    }
}
