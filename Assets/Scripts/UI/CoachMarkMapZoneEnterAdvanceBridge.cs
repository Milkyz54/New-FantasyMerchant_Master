using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A — zone-enter signals for dismiss-only CoachMark steps (no MapZoneManager edits).</summary>
    public sealed class CoachMarkMapZoneEnterAdvanceBridge : MonoBehaviour
    {
        private const string HostObjectName = "__CoachMarkMapZoneEnterAdvanceBridge";

        private static CoachMarkMapZoneEnterAdvanceBridge s_instance;
        private bool m_subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<CoachMarkMapZoneEnterAdvanceBridge>();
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
            if (m_subscribed || MapZoneManager.Instance == null)
            {
                return;
            }

            MapZoneManager.Instance.OnPlayerEnterZone += HandleZoneEntered;
            m_subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!m_subscribed || MapZoneManager.Instance == null)
            {
                return;
            }

            MapZoneManager.Instance.OnPlayerEnterZone -= HandleZoneEntered;
            m_subscribed = false;
        }

        private static void HandleZoneEntered(ZoneType zone)
        {
            CoachMarkAdvanceBridge.NotifyZoneEntered(zone);
        }
    }
}
