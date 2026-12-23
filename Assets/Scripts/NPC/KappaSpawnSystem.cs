using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.UI;

namespace FantasyMerchant.NPC
{
    public class KappaSpawnSystem : MonoBehaviour
    {
        public static KappaSpawnSystem Instance { get; private set; }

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
        private int _spawnHour = DefaultSpawnHour;
        private bool _dataLoaded;

        /// <summary>
        /// Owner decision 2026-12-20: out from 20:00, gone at midnight. It used to appear at midnight, the
        /// very moment the game takes the hero home to bed, so the two could never meet.
        /// </summary>
        private const int DefaultSpawnHour = 20;

        /// <summary>Kappa waits by the pond tonight, whether or not the forest is loaded yet.</summary>
        private bool _outTonight;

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

        private void HandleSceneLoaded(Scene _, LoadSceneMode __)
        {
            BindSystems();
            if (_outTonight && _time != null && _time.CurrentHour >= _spawnHour)
            {
                ShowIfForestIsLoaded();
            }
        }

        private void ShowIfForestIsLoaded()
        {
            if (KappaSpawnForestResolveRules.CanForceSpawnInForest(waterObjectName, waterNameContains))
            {
                SpawnKappa();
            }
        }

        /// <summary>Called once someone has talked to Kappa; it does not come back the same night.</summary>
        public void MarkMet()
        {
            _outTonight = false;
        }

        private void RefreshPlaceholderNpc()
        {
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

                if (string.Equals(npc.gameObject.name, kappaPlaceholderName, StringComparison.Ordinal))
                {
                    matches.Add(npc);
                }
            }

            if (matches.Count > 1)
            {
                matches.Sort((a, b) => a.gameObject.GetInstanceID().CompareTo(b.gameObject.GetInstanceID()));
                Debug.LogWarning(
                    $"[KappaSpawnSystem] Found {matches.Count} objects named '{kappaPlaceholderName}'. " +
                    "Using ForestZone placeholder when available; disable extras (menu: FantasyMerchant / Cleanup Duplicate KappaNpcPlaceholders).");
                for (int i = 1; i < matches.Count; i++)
                {
                    if (matches[i] != null && matches[i].gameObject != null)
                    {
                        matches[i].gameObject.SetActive(false);
                    }
                }
            }

            if (KappaSpawnForestResolveRules.TryPickForestPlaceholder(
                    allNpcs,
                    kappaPlaceholderName,
                    out KappaNpc forestPlaceholder))
            {
                _placeholderNpc = forestPlaceholder;
                EnsurePlaceholderHasCollider2D(_placeholderNpc.gameObject);
            }
            else
            {
                CreateRuntimePlaceholderIfNeeded();
            }

            if (_placeholderNpc != null)
            {
                // Ensure placeholder starts hidden so it can be spawned.
                _placeholderNpc.gameObject.SetActive(false);

                // Cache where "near water" should be: placeholder offset relative to the water object.
                Transform water = FindWaterTransform();
                if (water != null)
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
        private void CreateRuntimePlaceholderIfNeeded()
        {
            Scene forestScene = default;
            if (!KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate
                && !KappaSpawnSceneGate.TryGetForestZoneLoadedScene(out forestScene))
            {
                return;
            }

            GameObject go = new GameObject(kappaPlaceholderName);
            Scene targetScene = KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate
                ? SceneManager.GetActiveScene()
                : forestScene;
            if (targetScene.IsValid())
            {
                SceneManager.MoveGameObjectToScene(go, targetScene);
            }

            Transform water = FindWaterTransform();
            if (water != null)
            {
                go.transform.position = water.position + new Vector3(1.1f, 0f, 0f);
            }
            else
            {
                PlayerStats p = PlayerStats.Instance;
                go.transform.position = p != null ? p.transform.position + new Vector3(1f, 0.5f, 0f) : Vector3.zero;
            }

            EnsurePlaceholderHasCollider2D(go);
            _placeholderNpc = go.AddComponent<KappaNpc>();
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

        private void LoadKappaData()
        {
            if (_dataLoaded)
            {
                return;
            }

            TextAsset csv = Resources.Load<TextAsset>("Data/KappaData");
            if (csv == null)
            {
                Debug.LogError("❌ Missing Resources/Data/KappaData.csv");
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
                    Debug.LogError("❌ Failed parsing kappa_spawn_chance from KappaData.csv");
                    _kappaSpawnChance = 0f;
                    return;
                }

                if (cols.Length > 3 && int.TryParse(cols[3].Trim(), out int hour))
                {
                    _spawnHour = Mathf.Clamp(hour, 1, 23);
                }

                _dataLoaded = true;
                break;
            }
        }

        private void HandleHourChanged(int hour)
        {
            if (hour == 0)
            {
                _outTonight = false;
                if (_placeholderNpc != null)
                {
                    _placeholderNpc.gameObject.SetActive(false);
                }

                return;
            }

            if (hour == _spawnHour)
            {
                StartCoroutine(CheckNightAndSpawn());
            }
        }

        private IEnumerator CheckNightAndSpawn()
        {
            _outTonight = false;
            yield return null;

            if (_weather == null)
            {
                _weather = ResolveSystem<WeatherSystem>();
                if (_weather == null)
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

            ComeOutTonight();
        }

        // TEST-ONLY as a menu entry: skips the weather and the roll, not the hour.
        [ContextMenu("Come Out Tonight")]
        public void ComeOutTonight()
        {
            _outTonight = true;
            WorldEventNotificationKappaNotifyBridge.TryShow();
            ShowIfForestIsLoaded();
        }

        private void SpawnKappa()
        {
            if (_placeholderNpc == null)
            {
                RefreshPlaceholderNpc();
            }

            if (_placeholderNpc == null)
            {
                Debug.LogError("❌ Kappa placeholder not found in scene.");
                return;
            }

            if (_placeholderNpc.gameObject.activeSelf)
            {
                return; // already spawned and waiting for interaction
            }

            Transform water = FindWaterTransform();
            if (water == null)
            {
                Debug.LogWarning(
                    "[KappaSpawnSystem] Spawn skipped — ForestZone WaterZone not available.");
                return;
            }

            // The forest's pool is wide, so the kappa comes up on the stone by the near bank, within reach.
            Transform perch = water.parent != null ? water.parent.Find("ForestScenery/" + FantasyMerchant.Map.ForestScenery.PerchName) : null;
            _placeholderNpc.transform.position = perch != null
                ? perch.position + new Vector3(0f, .55f, 0f)
                : water.position + _offsetFromWater + spawnOffset;
            KappaNpcSpawnVisualRules.EnsureSpawnVisual(_placeholderNpc.gameObject);

            _placeholderNpc.gameObject.SetActive(true);
        }

        // TEST-ONLY: manual spawn helper for NPC interaction testing.
        [ContextMenu("Force Spawn Kappa")]
        public void ForceSpawnKappa()
        {
            if (!KappaSpawnForestResolveRules.CanForceSpawnInForest(waterObjectName, waterNameContains))
            {
                Debug.LogWarning(
                    "[KappaSpawnSystem] Force spawn requires ForestZone loaded with WaterZone (visit Forest gate first).");
                return;
            }

            SpawnKappa();
            WorldEventNotificationKappaNotifyBridge.TryShow();
        }

        private Transform FindWaterTransform()
        {
            return KappaSpawnForestResolveRules.TryGetForestWater(
                waterObjectName,
                waterNameContains,
                out _,
                out Transform water)
                ? water
                : null;
        }

        private static T ResolveSystem<T>() where T : Component
        {
            T[] systems = UnityEngine.Object.FindObjectsByType<T>(FindObjectsSortMode.None);
            return systems.Length > 0 ? systems[0] : null;
        }
    }
}

