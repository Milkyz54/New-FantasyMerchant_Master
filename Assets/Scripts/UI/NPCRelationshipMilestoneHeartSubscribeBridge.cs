using FantasyMerchant.NPC;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-F — red heart level up → milestone toast (bridge, no NPCRelationshipSystem edit).</summary>
    public sealed class NPCRelationshipMilestoneHeartSubscribeBridge : MonoBehaviour
    {
        private static NPCRelationshipMilestoneHeartSubscribeBridge s_instance;
        private NPCRelationshipSystem m_subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(NPCRelationshipMilestoneHeartSubscribeBridge));
            s_instance = host.AddComponent<NPCRelationshipMilestoneHeartSubscribeBridge>();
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
            m_subscribed.OnRelationshipChanged += HandleRelationshipChanged;
        }

        private void Unsubscribe()
        {
            if (m_subscribed == null)
            {
                return;
            }

            m_subscribed.OnRelationshipChanged -= HandleRelationshipChanged;
            m_subscribed = null;
        }

        private static void HandleRelationshipChanged(string npcId)
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            int redHearts = rel.GetRedHearts(npcId);
            if (!NPCRelationshipMilestoneHeartTrackRules.TryConsumeHeartIncrease(npcId, redHearts, out int newLevel))
            {
                return;
            }

            NPCRelationshipMilestone.ShowHeartMilestone(npcId, newLevel);
        }
    }
}
