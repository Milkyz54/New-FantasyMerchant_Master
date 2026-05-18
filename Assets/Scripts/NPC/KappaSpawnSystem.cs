using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Player;

namespace FantasyMerchant.NPC
{
    public class KappaSpawnSystem : MonoBehaviour
    {
        public static KappaSpawnSystem Instance { get; private set; }
        private static readonly Color KappaPurple = new Color(0.6f, 0f, 1f, 1f);

        [Header("Scene/Spawn")]
        [SerializeField] private string kappaPlaceholderName = "KappaNpcPlaceholder";
        [SerializeField] private Vector3 spawnOffset = Vector3.zero;

        [Header("Water Zone Selection")]
        [SerializeField] private string waterObjectName = "WaterZone";
        [SerializeField] private string waterNameContains = "Water";

        private WeatherSystem _weather;
        private TimeSystem _time;
        private KappaNpc _placeholderNpc;
        private Vector3 _offsetFromWater;

        private float _kappaSpawnChance;
        private bool _dataLoaded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            BindSystems();
            SceneManager.sceneLoaded += HandleSceneLoaded;
            LoadKappaData();
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            if (_time != null)
            {
                _time.OnHourChanged -= HandleHourChanged;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            KappaSpawnSystem[] existing = UnityEngine.Object.FindObjectsByType<KappaSpawnSystem>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);

            if (existing != null && existing.Length > 0)
            {
                return;
            }

            GameObject host = new GameObject(nameof(KappaSpawnSystem));
            host.AddComponent<KappaSpawnSystem>();
        }

        private void BindSystems()
        {
            // Best-effort binding; systems are normally created by GameBootstrapper.
            _weather = ResolveSystem<WeatherSystem>();
            _time = ResolveSystem<TimeSystem>();

            if (_time != null)
            {
                _time.OnHourChanged -= HandleHourChanged;
                _time.OnHourChanged += HandleHourChanged;
            }

            RefreshPlaceholderNpc();
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode __)
        {
            if (scene.IsValid() && ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                _placeholderNpc = null;
                return;
            }

            BindSystems();
        }

        private void RefreshPlaceholderNpc()
        {
            Scene active = SceneManager.GetActiveScene();
            if (active.IsValid() && ShopInteriorRegistry.IsShopInteriorScene(active.name))
            {
                _placeholderNpc = null;
                return;
            }

            Scene targetScene;
            if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                targetScene = active;
            }
            else if (!KappaSpawnSceneGate.TryGetForestZoneLoadedScene(out targetScene))
            {
                _placeholderNpc = null;
                return;
            }

            _placeholderNpc = null;
            List<KappaNpc> matches = new List<KappaNpc>(4);
            KappaNpc[] allNpcs = UnityEngine.Object.FindObjectsByType<KappaNpc>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            for (int i = 0; i < allNpcs.Length; i++)
            {
                KappaNpc npc = allNpcs[i];
                if (npc == null || npc.gameObject == null)
                {
                    continue;
                }

                if (!string.Equals(npc.gameObject.name, kappaPlaceholderName, StringComparison.Ordinal))
                {
                    continue;
                }

                if (targetScene.IsValid() && npc.gameObject.scene.handle != targetScene.handle)
                {
                    continue;
                }

                matches.Add(npc);
            }

            if (matches.Count > 1)
            {
                matches.Sort((a, b) => a.gameObject.GetInstanceID().CompareTo(b.gameObject.GetInstanceID()));
                Debug.LogWarning(
                    $"[KappaSpawnSystem] Found {matches.Count} objects named '{kappaPlaceholderName}'. " +
                    "Using the first by instance ID; disable or delete extras (menu: FantasyMerchant / Cleanup Duplicate KappaNpcPlaceholders).");
                for (int i = 1; i < matches.Count; i++)
                {
                    if (matches[i] != null && matches[i].gameObject != null)
                    {
                        matches[i].gameObject.SetActive(false);
                    }
                }
            }

            if (matches.Count > 0)
            {
                _placeholderNpc = matches[0];
                EnsurePlaceholderHasCollider2D(_placeholderNpc.gameObject);
            }
            else
            {
                CreateRuntimePlaceholderIfNeeded(targetScene);
            }

            if (_placeholderNpc != null)
            {
                // Ensure placeholder starts hidden so it can be spawned.
                _placeholderNpc.gameObject.SetActive(false);

                // Cache where "near water" should be: placeholder offset relative to the water object.
                if (KappaSpawnSceneGate.TryFindWaterInScene(targetScene, waterObjectName, waterNameContains, out Transform water))
                {
                    _offsetFromWater = _placeholderNpc.transform.position - water.position;
                }
                else
                {
                    _offsetFromWater = new Vector3(1.1f, 0f, 0f);
                }
            }
        }

        /// <summary>
        /// If the scene has no KappaNpcPlaceholder (e.g. removed by mistake), create a minimal one so spawn + cucumber flow still works.
        /// </summary>
        private void CreateRuntimePlaceholderIfNeeded(Scene targetScene)
        {
            if (!KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                if (!targetScene.IsValid()
                    || !KappaSpawnSceneGate.IsForestScene(targetScene)
                    || !KappaSpawnSceneGate.TryFindWaterInScene(targetScene, waterObjectName, waterNameContains, out _))
                {
                    return;
                }
            }

            GameObject go = new GameObject(kappaPlaceholderName);
            if (targetScene.IsValid())
            {
                SceneManager.MoveGameObjectToScene(go, targetScene);
            }

            if (KappaSpawnSceneGate.TryFindWaterInScene(targetScene, waterObjectName, waterNameContains, out Transform water))
            {
                go.transform.position = water.position + new Vector3(1.1f, 0f, 0f);
            }
            else if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                PlayerStats p = PlayerStats.Instance;
                go.transform.position = p != null ? p.transform.position + new Vector3(1f, 0.5f, 0f) : Vector3.zero;
            }
            else
            {
                UnityEngine.Object.Destroy(go);
                return;
            }

            EnsurePlaceholderHasCollider2D(go);
            _placeholderNpc = go.AddComponent<KappaNpc>();
            EnsureKappaPlaceholderSpriteVisible(go);
            go.SetActive(false);
            Debug.LogWarning(
                "[KappaSpawnSystem] No KappaNpcPlaceholder in scene — created a runtime placeholder. " +
                "Add one via FantasyMerchant/Setup Main Scene for a stable layout.");
        }

        /// <summary>
        /// <see cref="KappaNpc"/> has <c>[RequireComponent(typeof(Collider2D))]</c> — Unity rejects AddComponent if no collider exists yet.
        /// </summary>
        private static void EnsurePlaceholderHasCollider2D(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            if (go.GetComponent<Collider2D>() != null)
            {
                return;
            }

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1.5f, 1.5f);
        }

        private static void EnsureKappaPlaceholderSpriteVisible(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                go.transform.localScale = new Vector3(1.8f, 1.8f, 1f);
                sr = go.AddComponent<SpriteRenderer>();
                Texture2D tex = Texture2D.whiteTexture;
                sr.sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    64f);
                sr.sortingOrder = 8;
            }

            sr.color = KappaPurple;
        }

        private void LoadKappaData()
        {
            if (_dataLoaded)
            {
                return;
            }

            TextAsset csv = Resources.Load<TextAsset>("Data/KappaData");
            if (csv == null)
            {
                Debug.LogError("[ERROR] Missing Resources/Data/KappaData.csv");
                return;
            }

            string[] lines = csv.text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                // Skip header line; assume first non-empty is header.
                if (line.ToLowerInvariant().Contains("kappa_spawn_chance"))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 1)
                {
                    continue;
                }

                if (!float.TryParse(cols[0].Trim(), out _kappaSpawnChance))
                {
                    Debug.LogError("[ERROR] Failed parsing kappa_spawn_chance from KappaData.csv");
                    _kappaSpawnChance = 0f;
                    return;
                }

                _dataLoaded = true;
                break;
            }
        }

        private void HandleHourChanged(int hour)
        {
            // "Every night" interpreted as midnight tick.
            if (hour != 0)
            {
                return;
            }

            // Weather roll on day-advance may occur after OnHourChanged is fired.
            // Wait one frame so we use the updated WeatherSystem.CurrentWeather.
            StartCoroutine(CheckNightAndSpawn());
        }

        private IEnumerator CheckNightAndSpawn()
        {
            yield return null;

            if (_weather == null)
            {
                _weather = ResolveSystem<WeatherSystem>();
                if (_weather == null)
                {
                    yield break;
                }
            }

            if (!KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                Scene activeScene = SceneManager.GetActiveScene();
                if (!KappaSpawnSceneGate.IsForestScene(activeScene))
                {
                    yield break;
                }

                if (!KappaSpawnSceneGate.TryFindWaterInScene(activeScene, waterObjectName, waterNameContains, out _))
                {
                    yield break;
                }
            }

            if (!KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(_weather.CurrentWeather))
            {
                yield break;
            }

            if (!_dataLoaded)
            {
                LoadKappaData();
            }

            if (!_dataLoaded)
            {
                yield break;
            }

            if (UnityEngine.Random.value > _kappaSpawnChance)
            {
                yield break;
            }

            SpawnKappa();
        }

        private void SpawnKappa()
        {
            if (_placeholderNpc == null)
            {
                RefreshPlaceholderNpc();
            }

            if (_placeholderNpc == null)
            {
                Debug.LogError(
                    "[ERROR] Kappa placeholder not found. Open or load ForestZone (with WaterZone); Main alone has no kappa pond.");
                return;
            }

            if (_placeholderNpc.gameObject.activeSelf)
            {
                return; // already spawned and waiting for interaction
            }

            if (!KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                if (!KappaSpawnSceneGate.TryGetForestZoneLoadedScene(out Scene forestScene)
                    || !KappaSpawnSceneGate.TryFindWaterInScene(forestScene, waterObjectName, waterNameContains, out Transform pond))
                {
                    Debug.LogWarning("[KappaSpawnSystem] Spawn skipped: WaterZone missing in ForestZone.");
                    return;
                }

                _placeholderNpc.transform.position = pond.position + _offsetFromWater + spawnOffset;
            }
            else
            {
                Transform water = FindWaterTransform();
                if (water != null)
                {
                    _placeholderNpc.transform.position = water.position + _offsetFromWater + spawnOffset;
                }
                else
                {
                    _placeholderNpc.transform.position = ResolveWaterPosition() + spawnOffset;
                }
            }

            EnsureKappaPlaceholderSpriteVisible(_placeholderNpc.gameObject);

            _placeholderNpc.gameObject.SetActive(true);
        }

        // TEST-ONLY: manual spawn helper for NPC interaction testing.
        [ContextMenu("Force Spawn Kappa")]
        public void ForceSpawnKappa()
        {
            if (_placeholderNpc == null)
            {
                RefreshPlaceholderNpc();
            }

            if (_placeholderNpc == null)
            {
                Debug.LogError(
                    "[ERROR] Kappa placeholder not found. Open or load ForestZone (with WaterZone); Main alone has no kappa pond.");
                return;
            }

            Vector3 spawnPosition;
            if (KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate)
            {
                spawnPosition = new Vector3(-3f, 4f, 0f);
            }
            else
            {
                if (!KappaSpawnSceneGate.TryGetForestZoneLoadedScene(out Scene sc)
                    || !KappaSpawnSceneGate.TryFindWaterInScene(sc, waterObjectName, waterNameContains, out Transform waterTr))
                {
                    Debug.LogError("[ERROR] ForceSpawnKappa: no WaterZone in ForestZone scene (is Forest loaded?).");
                    return;
                }

                spawnPosition = waterTr.position + new Vector3(1.1f, 0f, 0f);
            }

            _placeholderNpc.transform.position = spawnPosition;

            EnsureKappaPlaceholderSpriteVisible(_placeholderNpc.gameObject);

            GameObject spawnedKappa = _placeholderNpc.gameObject;
            var col = spawnedKappa.GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = spawnedKappa.AddComponent<BoxCollider2D>();
            }
            col.isTrigger = true;
            col.size = new Vector2(1.5f, 1.5f);

            spawnedKappa.SetActive(true);
            Debug.Log("Kappa spawned at " + spawnPosition);
        }

        private Transform FindWaterTransform()
        {
            Scene s = SceneManager.GetActiveScene();
            return KappaSpawnSceneGate.TryFindWaterInScene(s, waterObjectName, waterNameContains, out Transform t)
                ? t
                : null;
        }

        private Vector3 ResolveWaterPosition()
        {
            Transform water = FindWaterTransform();
            return water != null ? water.position : Vector3.zero;
        }

        private static T ResolveSystem<T>() where T : Component
        {
            T[] systems = UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            return systems.Length > 0 ? systems[0] : null;
        }
    }
}

