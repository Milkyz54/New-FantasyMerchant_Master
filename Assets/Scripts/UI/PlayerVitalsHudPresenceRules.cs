using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Detects active scene or DDOL HP/STA HUD so raid overlay does not duplicate bars.</summary>
    public static class PlayerVitalsHudPresenceRules
    {
        public const string GlobalVitalsCanvasName = "GlobalVitalsHudCanvas";
        public const string DungeonRuntimeCanvasName = "DungeonRuntimeHUDCanvas";

        public static bool HasActiveVitalsHud()
        {
            if (!Application.isPlaying)
            {
                return false;
            }

            return HasActiveSceneHpHud() || HasActiveNamedOverlay(GlobalVitalsCanvasName) || HasActiveNamedOverlay(DungeonRuntimeCanvasName);
        }

        public static bool HasActiveSceneHpHud()
        {
            PlayerHpHUD hp = Object.FindFirstObjectByType<PlayerHpHUD>(FindObjectsInactive.Include);
            return hp != null && hp.isActiveAndEnabled && hp.gameObject.activeInHierarchy;
        }

        private static bool HasActiveNamedOverlay(string canvasObjectName)
        {
            GameObject[] roots = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject go = roots[i];
                if (go == null
                    || !string.Equals(go.name, canvasObjectName, System.StringComparison.Ordinal)
                    || !go.activeInHierarchy)
                {
                    continue;
                }

                if (go.GetComponent<DungeonRuntimeHudController>() == null)
                {
                    continue;
                }

                Canvas canvas = go.GetComponent<Canvas>();
                if (canvas != null && canvas.enabled)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
