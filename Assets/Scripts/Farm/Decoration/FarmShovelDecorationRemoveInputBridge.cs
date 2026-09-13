using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Farm
{
    /// <summary>§B-3 — Shovel equipped + LMB on Main removes farm decoration via <see cref="FarmDecorationSystem.TryRemoveAt"/>.</summary>
    [DefaultExecutionOrder(510)]
    public sealed class FarmShovelDecorationRemoveInputBridge : MonoBehaviour
    {
        private static FarmShovelDecorationRemoveInputBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmShovelDecorationRemoveInputBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmShovelDecorationRemoveInputBridge>();
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (!FarmShovelDecorationRemoveRules.ShouldHandleRemoveClick(
                    Input.GetMouseButtonDown(0),
                    0))
            {
                return;
            }

            bool zoneOk = FarmDecorationPanelZoneRules.CanUseDecorationPanelRuntime();
            bool insideHouse = FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior();
            if (!FarmShovelDecorationRemoveRules.CanAttemptRemove(zoneOk, insideHouse))
            {
                return;
            }

            FarmDecorationSystem system = FarmDecorationSystem.Instance;
            bool pendingPlacement = system != null && system.HasPendingPlacementItem;
            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (FarmShovelDecorationRemoveRules.ShouldBlockForUi(
                    pointerOverUi,
                    DecorationShopPanelVisibilityRules.IsRobinShopPanelVisibleRuntime(),
                    pendingPlacement))
            {
                return;
            }

            if (!FarmShovelDecorationRemoveRules.TryResolveEquippedOutcome(
                    out FarmGatherOutcome outcome,
                    out _))
            {
                ErrorToastBridge.Show(FarmShovelDecorationRemoveRules.ResolveOutcomeToast(FarmGatherOutcome.NoTool));
                return;
            }

            if (outcome != FarmGatherOutcome.Success)
            {
                string toast = FarmShovelDecorationRemoveRules.ResolveOutcomeToast(outcome);
                if (!string.IsNullOrEmpty(toast))
                {
                    ErrorToastBridge.Show(toast);
                }

                return;
            }

            if (system == null)
            {
                FarmDecorationSystem.EnsureHost();
                system = FarmDecorationSystem.Instance;
            }

            if (system == null)
            {
                return;
            }

            Camera cam = Camera.main;
            if (!FarmDecorationPanelPlacementInputRules.TryResolveMouseWorldPosition(cam, out Vector2 worldPos))
            {
                return;
            }

            system.TryRemoveAt(worldPos);
        }
    }
}
