using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Farm
{
    /// <summary>RMB rotates pending outdoor farm decoration (+90 each click).</summary>
    [DefaultExecutionOrder(504)]
    public sealed class FarmDecorationPendingRotateInputBridge : MonoBehaviour
    {
        private static FarmDecorationPendingRotateInputBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDecorationPendingRotateInputBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmDecorationPendingRotateInputBridge>();
        }

        private void Update()
        {
            if (!Application.isPlaying
                || FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior())
            {
                return;
            }

            FarmDecorationSystem sys = FarmDecorationSystem.Instance;
            if (sys == null || !sys.HasPendingPlacementItem || !Input.GetMouseButtonDown(1))
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            sys.RotatePendingDegrees(90);
            FarmDecorationRotationFeedbackToastBridge.ShowRotationDegrees(sys.PendingRotationDegrees);
        }
    }
}
