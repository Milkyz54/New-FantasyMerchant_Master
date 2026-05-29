using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>Spawns debug Zincrae placeholder when Night Market is open (§HS10; HS11 adds 30% roll).</summary>
    public sealed class ZincraeNpcRuntimeBootstrap : MonoBehaviour
    {
        private const string ZincraeObjectName = "Zincrae_NPC_HS10";
        private GameObject _spawned;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallHooks()
        {
            // Superseded by ZincraeNightMarketSpawnController (§HS11 — 30% roll + note prop).
        }

        private void Update()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !IsCityScene(scene.name))
            {
                Despawn();
                return;
            }

            NightMarketController market = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            if (market == null || !market.IsNightMarketOpen)
            {
                Despawn();
                return;
            }

            if (_spawned == null || _spawned.scene != scene)
            {
                SpawnInScene(scene, market);
            }
        }

        private static bool IsCityScene(string sceneName)
        {
            return NightMarketSceneScopeRules.IsNightMarketGameplayScene(sceneName);
        }

        private void SpawnInScene(Scene scene, NightMarketController market)
        {
            Despawn();
            Transform anchor = ResolveMarketAnchor(market);
            Vector3 pos = anchor != null ? anchor.position + new Vector3(2.5f, 0f, 0f) : new Vector3(7f, -2f, 0f);

            _spawned = new GameObject(ZincraeObjectName);
            SceneManager.MoveGameObjectToScene(_spawned, scene);
            _spawned.transform.position = pos;

            SpriteRenderer sr = _spawned.AddComponent<SpriteRenderer>();
            Texture2D t = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixel(0, 0, new Color(0.75f, 0.45f, 0.95f, 1f));
            t.Apply();
            sr.sprite = Sprite.Create(t, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            sr.sortingOrder = 11;

            BoxCollider2D box = _spawned.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1.2f, 1.2f);
            _spawned.AddComponent<ZincraeNightMarketInteractable>();
        }

        private static Transform ResolveMarketAnchor(NightMarketController market)
        {
            GameObject runtimeRoot = GameObject.Find("NightMarketRuntimeRoot");
            if (runtimeRoot != null)
            {
                Transform nightMarket = runtimeRoot.transform.Find("NightMarket");
                if (nightMarket != null)
                {
                    return nightMarket;
                }
            }

            return market != null ? market.transform : null;
        }

        private void Despawn()
        {
            if (_spawned != null)
            {
                Object.Destroy(_spawned);
                _spawned = null;
            }
        }
    }
}
