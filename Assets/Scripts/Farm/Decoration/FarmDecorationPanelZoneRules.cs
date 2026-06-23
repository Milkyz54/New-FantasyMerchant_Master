using FantasyMerchant.Map;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-2 — Tab panel anywhere on Main (whole map = farm play area).</summary>
    public static class FarmDecorationPanelZoneRules
    {
        public const string MainSceneName = MainFarmPlayAreaRules.MainSceneName;

        public static bool CanUseDecorationPanel(ZoneType _, string activeSceneName, bool isInsideHouseInterior = false) =>
            MainFarmPlayAreaRules.IsMainFarmPlayArea(activeSceneName);

        public static bool CanUseDecorationPanelRuntime()
        {
            Scene active = SceneManager.GetActiveScene();
            return CanUseDecorationPanel(
                default,
                active.IsValid() ? active.name : string.Empty,
                FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior());
        }
    }
}
