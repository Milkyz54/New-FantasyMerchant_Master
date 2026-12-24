using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.Farm
{
    /// <summary>LMB on a planted farm tile shows crop name + estimated minutes until harvest.</summary>
    [DefaultExecutionOrder(505)]
    public sealed class FarmTileCropDetailClickBridge : MonoBehaviour
    {
        private static FarmTileCropDetailClickBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmTileCropDetailClickBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmTileCropDetailClickBridge>();
        }

        private void Update()
        {
            if (!FarmTileCropDetailClickRules.ShouldHandleClick(Input.GetMouseButtonDown(0), 0))
            {
                return;
            }

            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (FarmTileCropDetailClickRules.ShouldBlockForUi(pointerOverUi))
            {
                return;
            }

            Camera cam = Camera.main;
            if (!FarmTileCropDetailClickRules.TryResolveScreenClick(
                    cam,
                    Input.mousePosition,
                    out WorldFarmTile worldTile,
                    out FarmPlotWorldInteract legacyPlot))
            {
                return;
            }

            FarmCropDetailSnapshot snap = default;
            bool ok = worldTile != null
                ? FarmTileCropDetailQueryRules.TryFromWorldFarmTile(worldTile, out snap)
                : FarmTileCropDetailQueryRules.TryFromFarmPlot(legacyPlot, out snap);
            if (!ok)
            {
                return;
            }

            FarmCropDetailPopupController.Show(snap);
            WindowReach.Keep(worldTile != null ? (Component)worldTile : legacyPlot, () => FarmCropDetailPopupController.IsVisible, FarmCropDetailPopupController.Hide);
        }
    }
}
