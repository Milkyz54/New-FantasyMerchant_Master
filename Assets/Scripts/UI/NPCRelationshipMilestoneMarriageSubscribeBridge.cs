using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-F — marriage accepted → milestone toast (bridge).</summary>
    public sealed class NPCRelationshipMilestoneMarriageSubscribeBridge : MonoBehaviour
    {
        private static NPCRelationshipMilestoneMarriageSubscribeBridge s_instance;
        private NPCRelationshipSystem m_subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NPCRelationshipMilestoneMarriageSubscribeBridge));
            s_instance = host.AddComponent<NPCRelationshipMilestoneMarriageSubscribeBridge>();
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }

            s_instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            Unsubscribe();
            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private void Update()
        {
            TrySubscribe();
        }

        private void TrySubscribe()
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null || rel == m_subscribed)
            {
                return;
            }

            Unsubscribe();
            m_subscribed = rel;
            m_subscribed.OnMarriageOccurred += HandleMarriageOccurred;
        }

        private void Unsubscribe()
        {
            if (m_subscribed == null)
            {
                return;
            }

            m_subscribed.OnMarriageOccurred -= HandleMarriageOccurred;
            m_subscribed = null;
        }

        private static void HandleMarriageOccurred(string npcId)
        {
            NPCRelationshipMilestone.ShowMarriageAccepted(npcId);
        }
    }
}
