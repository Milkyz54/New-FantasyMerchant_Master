using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Where Kappa's words and the time left of its blessing are drawn. Both looked for an object named
    /// "Canvas", which only Main has - and Kappa lives in the forest, so nobody ever saw it speak.
    /// </summary>
    public static class KappaHudCanvasBridge
    {
        private const string SceneCanvasName = "Canvas";
        private const string OwnCanvasName = "__KappaHudCanvas";
        private const int SortingOrder = 1000;

        private static GameObject ownCanvas;

        /// <summary>The scene's own canvas, or one that stays across scenes when it has none.</summary>
        public static GameObject Resolve()
        {
            GameObject sceneCanvas = GameObject.Find(SceneCanvasName);
            if (sceneCanvas != null)
            {
                return sceneCanvas;
            }

            if (ownCanvas != null)
            {
                return ownCanvas;
            }

            ownCanvas = new GameObject(OwnCanvasName);
            Canvas canvas = ownCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            ownCanvas.AddComponent<CanvasScaler>();
            if (Application.isPlaying)
            {
                Object.DontDestroyOnLoad(ownCanvas);
            }

            return ownCanvas;
        }
    }
}
