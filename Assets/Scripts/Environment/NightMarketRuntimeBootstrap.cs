using FantasyMerchant.Map;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Environment
{
    /// <summary>Runtime placeholders + <see cref="NightMarketController"/> wire on CityIndoor (§HS10 scope).</summary>
    public static class NightMarketRuntimeBootstrap
    {
        private const string RuntimeRootName = "NightMarketRuntimeRoot";
        private const string StreetLampsName = "StreetLamps";
        private const string NightMarketName = "NightMarket";
        private const string DungeonSceneName = "Dungeon";

        private static Sprite s_placeholderSprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryApply(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryApply(scene);
        }

        private static bool IsSupportedCityScene(string sceneName)
        {
            return NightMarketSceneScopeRules.IsNightMarketGameplayScene(sceneName);
        }

        internal static void TryApply(Scene scene)
        {
            if (!scene.IsValid() || !IsSupportedCityScene(scene.name))
            {
                return;
            }

            GameObject root = EnsureRuntimeRoot(scene);
            GameObject lamps = EnsureChildRoot(root.transform, StreetLampsName, new Vector3(5f, 1f, 0f));
            GameObject market = EnsureChildRoot(root.transform, NightMarketName, new Vector3(5f, -2f, 0f));
            EnsureLampVisuals(lamps.transform);
            if (!lamps.TryGetComponent<Story.LedgerLamp>(out _)) lamps.AddComponent<Story.LedgerLamp>();
            EnsureMarketVisual(market.transform);

            WireController(lamps, market);
        }

        private static GameObject EnsureRuntimeRoot(Scene scene)
        {
            GameObject existing = GameObject.Find(RuntimeRootName);
            if (existing != null && existing.scene == scene)
            {
                return existing;
            }

            if (existing != null)
            {
                Object.Destroy(existing);
            }

            GameObject root = new GameObject(RuntimeRootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            return root;
        }

        private static GameObject EnsureChildRoot(Transform parent, string name, Vector3 localPosition)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                return child.gameObject;
            }

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            return go;
        }

        private static void EnsureLampVisuals(Transform lampsRoot)
        {
            if (lampsRoot.childCount > 0)
            {
                return;
            }

            Vector3[] offsets = { new Vector3(-2.5f, 0f, 0f), new Vector3(0f, 0f, 0f), new Vector3(2.5f, 0f, 0f) };
            for (int i = 0; i < offsets.Length; i++)
            {
                GameObject pole = new GameObject("Lamp_" + (i + 1));
                pole.transform.SetParent(lampsRoot, false);
                pole.transform.localPosition = offsets[i];
                SpriteRenderer sr = pole.AddComponent<SpriteRenderer>();
                sr.sprite = GetPlaceholderSprite();
                sr.color = new Color(1f, 0.92f, 0.45f, 1f);
                sr.sortingOrder = 8;
                pole.transform.localScale = new Vector3(0.45f, 0.9f, 1f);
            }
        }

        private static void EnsureMarketVisual(Transform marketRoot)
        {
            if (marketRoot.childCount > 0)
            {
                return;
            }

            GameObject stall = new GameObject("Stall");
            stall.transform.SetParent(marketRoot, false);
            SpriteRenderer sr = stall.AddComponent<SpriteRenderer>();
            sr.sprite = GetPlaceholderSprite();
            sr.color = new Color(0.55f, 0.35f, 0.85f, 1f);
            sr.sortingOrder = 7;
            stall.transform.localScale = new Vector3(2.2f, 1.4f, 1f);
        }

        private static void WireController(GameObject lamps, GameObject market)
        {
            GameClock clock = Object.FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            if (clock == null)
            {
                return;
            }

            NightMarketController controller = clock.GetComponent<NightMarketController>();
            if (controller == null)
            {
                controller = clock.gameObject.AddComponent<NightMarketController>();
            }

            controller.AssignRoots(lamps, market);
            controller.Initialize();
        }

        internal static bool IsDungeonScene(string sceneName)
        {
            return string.Equals(sceneName, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private static Sprite GetPlaceholderSprite()
        {
            if (s_placeholderSprite != null)
            {
                return s_placeholderSprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            s_placeholderSprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                tex.width);
            return s_placeholderSprite;
        }
    }
}
