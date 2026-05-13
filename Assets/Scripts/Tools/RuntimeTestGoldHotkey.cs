#if UNITY_EDITOR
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
        [SerializeField] private int grantAmount = 10_000;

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

        private void Update()
        {
            if (!Input.GetKeyDown(hotKey))
            {
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance ??
                FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if (ledger == null)
            {
                Debug.LogWarning("[RuntimeTestGoldHotkey] No LedgerSystem — cannot grant gold.");
                return;
            }

            int n = Mathf.Max(0, grantAmount);
            if (n > 0)
            {
                ledger.RecordIncome("EditorTestGold", n);
                Debug.Log($"[RuntimeTestGoldHotkey] Granted {n} gold ({hotKey}).");
            }
        }
    }
}
#endif
