using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Waits for a yes. The proposal window first shows its answer for a moment, then the wedding begins; when it ends the window is
    /// closed with its own button, so the player is back in the game.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WeddingSceneHost : MonoBehaviour
    {
        public const float AnswerSeconds = 1.4f;

        private MarriageSystem heard;
        private string waiting;
        private float left;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<WeddingSceneHost>()) return;
            var host = new GameObject("__WeddingSceneHost");
            DontDestroyOnLoad(host);
            host.AddComponent<WeddingSceneHost>();
        }

        private void Update()
        {
            MarriageSystem now = MarriageSystem.Instance;
            if (now != heard)
            {
                if (heard) heard.OnProposalAccepted -= Accepted;
                heard = now;
                if (heard) heard.OnProposalAccepted += Accepted;
            }
            if (waiting == null) return;
            left -= Mathf.Min(.1f, Time.unscaledDeltaTime);
            if (left > 0f) return;
            string npc = waiting;
            waiting = null;
            WeddingScene.Show(npc);
        }

        private void OnDestroy()
        {
            if (heard) heard.OnProposalAccepted -= Accepted;
        }

        private void Accepted(string npcId)
        {
            waiting = npcId;
            left = AnswerSeconds;
        }

        /// <summary>Presses the X of the proposal window when it is still open.</summary>
        public static void CloseProposal()
        {
            var window = FindFirstObjectByType<ProposeInteraction>();
            if (!window) return;
            foreach (Button button in window.GetComponentsInChildren<Button>())
                if (button.name == "CloseButton") { button.onClick.Invoke(); return; }
        }
    }
}
