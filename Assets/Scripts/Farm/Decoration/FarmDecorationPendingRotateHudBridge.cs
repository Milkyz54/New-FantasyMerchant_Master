using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Hint bar while outdoor farm deco is pending (no unicode rotate buttons).</summary>
    [DefaultExecutionOrder(503)]
    public sealed class FarmDecorationPendingRotateHudBridge : MonoBehaviour
    {
        private const int HudSortingOrder = short.MaxValue - 15;

        private static FarmDecorationPendingRotateHudBridge s_instance;
        private Canvas hudCanvas;
        private Text hintText;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDecorationPendingRotateHudBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmDecorationPendingRotateHudBridge>();
        }

        private void Update()
        {
            if (!Application.isPlaying
                || FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior())
            {
                SetHudVisible(false);
                return;
            }

            FarmDecorationSystem sys = FarmDecorationSystem.Instance;
            if (sys == null || !sys.HasPendingPlacementItem)
            {
                SetHudVisible(false);
                return;
            }

            EnsureHudBuilt();
            SetHudVisible(true);
            if (hintText != null)
            {
                hintText.text = $"Facing {sys.PendingRotationDegrees} deg · RMB rotate · LMB place";
            }
        }

        private void EnsureHudBuilt()
        {
            if (hintText != null)
            {
                return;
            }

            GameObject canvasGo = new GameObject("FarmDecoRotateHudCanvas");
            canvasGo.transform.SetParent(transform, false);
            hudCanvas = canvasGo.AddComponent<Canvas>();
            hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvas.sortingOrder = HudSortingOrder;

            GameObject hintGo = new GameObject("Hint");
            hintGo.transform.SetParent(canvasGo.transform, false);
            RectTransform hintRt = hintGo.AddComponent<RectTransform>();
            hintRt.anchorMin = new Vector2(0.5f, 0f);
            hintRt.anchorMax = new Vector2(0.5f, 0f);
            hintRt.pivot = new Vector2(0.5f, 0f);
            hintRt.anchoredPosition = new Vector2(0f, 96f);
            hintRt.sizeDelta = new Vector2(420f, 36f);
            hintText = hintGo.AddComponent<Text>();
            hintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")
                ?? Font.CreateDynamicFontFromOSFont("Arial", 14);
            hintText.fontSize = 14;
            hintText.alignment = TextAnchor.MiddleCenter;
            hintText.color = new Color(0.92f, 0.96f, 1f, 1f);
            hintText.text = "RMB rotate · LMB place";
        }

        private void SetHudVisible(bool visible)
        {
            if (hudCanvas != null)
            {
                hudCanvas.enabled = visible;
            }
        }
    }
}
