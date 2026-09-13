using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Refreshes R panel when Zincrae hearts change (§HS10).</summary>
    public sealed class RelationshipPanelZincraeRefreshBridge : MonoBehaviour
    {
        private const string PanelHostName = "__RelationshipPanelHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHook()
        {
            if (Object.FindFirstObjectByType<RelationshipPanelZincraeRefreshBridge>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(RelationshipPanelZincraeRefreshBridge));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<RelationshipPanelZincraeRefreshBridge>();
        }

        private void OnEnable()
        {
            ZincraeFriendshipSystem.OnHeartsChanged += HandleHeartsChanged;
        }

        private void OnDisable()
        {
            ZincraeFriendshipSystem.OnHeartsChanged -= HandleHeartsChanged;
        }

        private static void HandleHeartsChanged(int before, int after)
        {
            GameObject host = GameObject.Find(PanelHostName);
            if (host == null)
            {
                return;
            }

            RelationshipPanel panel = host.GetComponent<RelationshipPanel>();
            panel?.RequestRefreshIfVisible();
        }
    }
}
