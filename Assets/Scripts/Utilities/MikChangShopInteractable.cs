using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Utilities
{
    [DisallowMultipleComponent]
    public sealed class MikChangShopInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private int interactionPriority = 14;
        private bool playerNearby;
        private MikChangShop shop;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            SceneManager.sceneLoaded += (_, _) => TrySpawnInCityIndoor();
            TrySpawnInCityIndoor();
        }

        private static void TrySpawnInCityIndoor()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (Object.FindFirstObjectByType<MikChangShopInteractable>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject go = new GameObject("MikChang_NPC");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = new Vector3(14f, -4f, 0f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Texture2D t = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixel(0, 0, new Color(0.9f, 0.55f, 0.2f, 1f));
            t.Apply();
            sr.sprite = Sprite.Create(t, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            sr.color = Color.white;
            sr.sortingOrder = 10;
            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1f, 1f);
            go.AddComponent<MikChangShopInteractable>();
        }

        private void Awake()
        {
            UtilityBlueprintData data = UtilityBlueprintData.CreateRuntimeDefaults();
            UtilityBlueprintData asset = Resources.Load<UtilityBlueprintData>("Data/UtilityBlueprintData");
            shop = new MikChangShop(asset != null ? asset : data);
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(this, transform, () => playerNearby, Interact, interactionPriority);
            UIManager.Instance?.ShowPrompt("Press E — MikChang Utility Supply");
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        public void Interact()
        {
            MikChangShopPanel panel = MikChangShopPanel.EnsureInstance();
            panel.Open(shop);
            WindowReach.Keep(this, () => MikChangShopPanel.IsShopOpen, panel.Close);
        }

        private static bool IsPlayer(Collider2D other)
        {
            return other != null && (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }
    }
}
