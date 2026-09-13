using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class PlayerHudRuntimeBootstrap : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private const string RuntimeCanvasName = "DungeonRuntimeHUDCanvas";

        private GameObject runtimeCanvasObject;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            PlayerHudRuntimeBootstrap existing = Object.FindFirstObjectByType<PlayerHudRuntimeBootstrap>();
            if (existing != null)
            {
                existing.RefreshForCurrentScene();
                return;
            }

            GameObject host = new GameObject(nameof(PlayerHudRuntimeBootstrap));
            host.AddComponent<PlayerHudRuntimeBootstrap>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
            RefreshForCurrentScene();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene _, LoadSceneMode __)
        {
            RefreshForCurrentScene();
        }

        private void RefreshForCurrentScene()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            bool isDungeon = string.Equals(activeScene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
            if (!isDungeon)
            {
                DestroyRuntimeCanvas();
                return;
            }

            EnsureRuntimeCanvasAndBars();
        }

        private void EnsureRuntimeCanvasAndBars()
        {
            if (runtimeCanvasObject != null)
            {
                return;
            }

            runtimeCanvasObject = new GameObject(
                RuntimeCanvasName,
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster),
                typeof(DungeonRuntimeHudController));
            DontDestroyOnLoad(runtimeCanvasObject);

            Canvas canvas = runtimeCanvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31000;

            RectTransform root = runtimeCanvasObject.GetComponent<RectTransform>();
            if (root != null)
            {
                root.anchorMin = Vector2.zero;
                root.anchorMax = Vector2.one;
                root.offsetMin = Vector2.zero;
                root.offsetMax = Vector2.zero;
            }

            Image hpFill = CreateBar(runtimeCanvasObject.transform, "DungeonHpBar", new Vector2(16f, -10f), new Color(0.95f, 0.2f, 0.2f, 1f));
            Image staminaFill = CreateBar(runtimeCanvasObject.transform, "DungeonStaminaBar", new Vector2(16f, -34f), new Color(0.2f, 0.85f, 0.2f, 1f));

            DungeonRuntimeHudController controller = runtimeCanvasObject.GetComponent<DungeonRuntimeHudController>();
            controller.Bind(hpFill, staminaFill);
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
            barRect.sizeDelta = new Vector2(240f, 18f);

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

        private void DestroyRuntimeCanvas()
        {
            if (runtimeCanvasObject == null)
            {
                GameObject existing = GameObject.Find(RuntimeCanvasName);
                if (existing != null)
                {
                    runtimeCanvasObject = existing;
                }
            }

            if (runtimeCanvasObject != null)
            {
                Destroy(runtimeCanvasObject);
                runtimeCanvasObject = null;
            }
        }
    }
}
