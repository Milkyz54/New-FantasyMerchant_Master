using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// After a save load, quiet building OPEX and re-wire SaveSystem ledger refs (no frozen-system edits).
    /// </summary>
    [DefaultExecutionOrder(250)]
    public sealed class SaveLoadQuietPeriodBridge : MonoBehaviour
    {
        private const float OpexSuppressSeconds = 8f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<SaveLoadQuietPeriodBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(SaveLoadQuietPeriodBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<SaveLoadQuietPeriodBridge>();
        }

        private void Start()
        {
            SaveSystem save = Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
            if (save == null || !save.HasSaveFile())
            {
                return;
            }

            SaveLedgerWireBridge.EnsureSaveSystemWired(save);
            BuildingOpexLoadGuard.SuppressForSeconds(OpexSuppressSeconds);
        }
    }
}
