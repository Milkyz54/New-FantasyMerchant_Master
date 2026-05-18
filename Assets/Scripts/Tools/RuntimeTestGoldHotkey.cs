#if UNITY_EDITOR
using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// Editor-only: press the hotkey in Play Mode to grant gold for shop/UI tests. Does not ship in player builds.
    /// </summary>
    internal sealed class RuntimeTestGoldHotkey : MonoBehaviour
    {
        [SerializeField] private KeyCode hotKey = KeyCode.F9;
        [SerializeField] private int targetGoldForTesting = 50_000;
        [SerializeField] private bool topUpOnPlayStart = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<RuntimeTestGoldHotkey>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(RuntimeTestGoldHotkey));
            DontDestroyOnLoad(go);
            go.AddComponent<RuntimeTestGoldHotkey>();
        }

        private void Start()
        {
            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();
            if (topUpOnPlayStart)
            {
                StartCoroutine(TopUpWhenLedgerReady("PlayStart"));
            }
        }

        private IEnumerator TopUpWhenLedgerReady(string reason = "PlayStart")
        {
            // Bootstrap loads save in GameBootstrapper.Start and may zero gold after an early top-up.
            while (GameBootstrapper.Instance == null)
            {
                yield return null;
            }

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();
            yield return new WaitForEndOfFrame();
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            TopUpToTarget(reason);
        }

        private void Update()
        {
            if (!Input.GetKeyDown(hotKey))
            {
                return;
            }

            TopUpToTarget(hotKey.ToString());
        }

        private void TopUpToTarget(string reason)
        {
            LedgerSystem ledger = LedgerSystem.Instance;
            if (ledger == null)
            {
                ledger = FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            }
            if (ledger == null)
            {
                Debug.LogWarning("[RuntimeTestGoldHotkey] No LedgerSystem — cannot grant gold.");
                return;
            }

            int target = Mathf.Max(0, targetGoldForTesting);
            int need = target - ledger.Gold;
            if (need <= 0)
            {
                return;
            }

            ledger.RecordIncome("EditorTestGold", need);
            Debug.Log($"[RuntimeTestGoldHotkey] Topped up {need} gold → {ledger.Gold} total ({reason}). Press {hotKey} again anytime.");
        }
    }
}
#endif
