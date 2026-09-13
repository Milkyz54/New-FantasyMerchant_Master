using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Toggles decoration mode with <c>Y</c> while inside the procedural house interior.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DecorationModeController : MonoBehaviour
    {
        private const string HostObjectName = "__DecorationModeController";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<DecorationModeController>();
        }

        private void Update()
        {
            if (!Input.GetKeyDown(KeyCode.Y))
            {
                return;
            }

            HouseInteriorManager him = HouseInteriorManager.Instance;
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (him == null || sys == null)
            {
                return;
            }

            if (!him.IsInsideHouse)
            {
                // Outside the house: allow a view-only toggle for owned furniture (virtual inventory).
                if (FantasyMerchant.UI.DecorationInventoryPanel.IsAnyVisible())
                {
                    FantasyMerchant.UI.DecorationInventoryPanel.HidePanelStatic();
                }
                else
                {
                    FantasyMerchant.UI.DecorationInventoryPanel.ShowPanelStatic();
                }

                return;
            }

            if (sys.IsDecorationModeActive)
            {
                sys.ExitDecorationMode();
                FantasyMerchant.UI.DecorationInventoryPanel.HidePanelStatic();
            }
            else
            {
                sys.EnterDecorationMode();
                FantasyMerchant.UI.DecorationInventoryPanel.ShowPanelStatic();
            }
        }
    }
}
