using UnityEngine;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Tab toggle + LMB placement while <see cref="FarmDecorationPanel"/> is open.</summary>
    [DefaultExecutionOrder(500)]
    public sealed class FarmDecorationPanelInputBridge : MonoBehaviour
    {
        private static FarmDecorationPanelInputBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDecorationPanelInputBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmDecorationPanelInputBridge>();
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            FarmDecorationPanel panel = FarmDecorationPanel.EnsureInstance();
            if (panel == null)
            {
                return;
            }

            // Do not allow Tab decoration panel while onboarding entry modals are active.
            if (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys)
            {
                if (panel.IsOpen)
                {
                    panel.Close();
                }

                return;
            }

            if (FarmDecorationPanelToggleRules.ShouldClose(
                    panel.IsOpen,
                    FarmDecorationPanelZoneRules.CanUseDecorationPanelRuntime()))
            {
                panel.Close();
            }

            if (FarmDecorationPanelTabInputDetectRules.WasTabPressedThisFrame()
                && FarmDecorationPanelZoneRules.CanUseDecorationPanelRuntime()
                && !FantasyMerchant.UI.DecorationShopPanelVisibilityRules.IsRobinShopPanelVisibleRuntime())
            {
                panel.Toggle();
            }

            if (FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior())
            {
                return;
            }

            if (FarmDecorationPanelPlacementInputRules.ShouldHandlePlacementClick(
                    panel.IsOpen,
                    FarmDecorationSystem.Instance != null && FarmDecorationSystem.Instance.HasPendingPlacementItem,
                    0)
                && Input.GetMouseButtonDown(0)
                && !IsPointerOverPanelUi())
            {
                Camera cam = Camera.main;
                panel.TryPlacePendingAtMouse(cam);
            }
        }

        private static bool IsPointerOverPanelUi()
        {
            FarmDecorationPanel panel = FarmDecorationPanel.Instance;
            if (panel == null || !panel.IsOpen)
            {
                return false;
            }

            return UnityEngine.EventSystems.EventSystem.current != null
                && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
        }
    }
}
