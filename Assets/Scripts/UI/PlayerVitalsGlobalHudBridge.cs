using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>HP/STA bars in scenes without scene <see cref="PlayerHpHUD"/> (not Main/Dungeon).</summary>
    [DisallowMultipleComponent]
    public sealed class PlayerVitalsGlobalHudBridge : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private const string HostObjectName = "__PlayerVitalsGlobalHudBridgeHost";

        private GameObject canvasRoot;
        private Image hpFill;
        private Image staminaFill;
        private DungeonRuntimeHudController hudController;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<PlayerVitalsGlobalHudBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<PlayerVitalsGlobalHudBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            BuildOverlay();
            SceneManager.sceneLoaded += HandleSceneLoaded;
            RefreshForScene(SceneManager.GetActiveScene());
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            RefreshForScene(scene);
        }

        private void RefreshForScene(Scene scene)
        {
            if (canvasRoot == null)
            {
                return;
            }

            bool isDungeon = scene.IsValid()
                && string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
            bool hasSceneHud = FindFirstObjectByType<PlayerHpHUD>(FindObjectsInactive.Include) != null;
            bool show = PlayerVitalsGlobalHudRules.ShouldShowOverlay(isDungeon, hasSceneHud);
            canvasRoot.SetActive(show);
            if (show && hudController != null)
            {
                hudController.Bind(hpFill, staminaFill);
            }
        }

        private void BuildOverlay()
        {
            canvasRoot = new GameObject(
                "GlobalVitalsHudCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster),
                typeof(DungeonRuntimeHudController));
            canvasRoot.transform.SetParent(transform, false);

            Canvas canvas = canvasRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30990;

            CanvasScaler scaler = canvasRoot.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            hpFill = CreateBar(canvasRoot.transform, "GlobalHpBar", new Vector2(160f, -5f), new Color(0.95f, 0.2f, 0.2f, 1f));
            staminaFill = CreateBar(canvasRoot.transform, "GlobalStaminaBar", new Vector2(160f, -30f), new Color(0.2f, 0.85f, 0.2f, 1f));
            hudController = canvasRoot.GetComponent<DungeonRuntimeHudController>();
            hudController.Bind(hpFill, staminaFill);
        }

        private static Image CreateBar(Transform parent, string name, Vector2 anchoredPos, Color fillColor)
        {
            GameObject barRoot = new GameObject(name, typeof(RectTransform));
            barRoot.transform.SetParent(parent, false);
            RectTransform barRect = barRoot.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = new Vector2(0f, 1f);
            barRect.pivot = new Vector2(0f, 1f);
            barRect.anchoredPosition = anchoredPos;
            barRect.sizeDelta = new Vector2(300f, 20f);

            GameObject bgGo = new GameObject("BG", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(barRoot.transform, false);
            RectTransform bgRect = bgGo.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bg = bgGo.GetComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.85f);
            bg.raycastTarget = false;

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(barRoot.transform, false);
            RectTransform fillRect = fillGo.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fill = fillGo.GetComponent<Image>();
            fill.color = fillColor;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.fillAmount = 1f;
            fill.raycastTarget = false;
            return fill;
        }
    }
}
