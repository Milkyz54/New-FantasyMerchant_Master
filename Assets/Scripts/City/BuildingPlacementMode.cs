using System;
using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.City
{
    /// <summary>Free-place mode: ghost at cursor, LMB confirm, Esc cancel (inventory unchanged until confirm).</summary>
    [DisallowMultipleComponent]
    public class BuildingPlacementMode : MonoBehaviour
    {
        public static BuildingPlacementMode Instance { get; private set; }

        public static bool IsActive => Instance != null && Instance.activeMode;

        /// <summary>Ensures singleton exists (covers cases where RuntimeInitialize order leaves Instance null).</summary>
        public static void EnsureReady()
        {
            if (Instance != null)
            {
                return;
            }

            BuildingPlacementMode[] all = UnityEngine.Object.FindObjectsByType<BuildingPlacementMode>(
                UnityEngine.FindObjectsInactive.Include,
                UnityEngine.FindObjectsSortMode.None);
            if (Instance != null)
            {
                return;
            }

            if (all != null && all.Length > 0)
            {
                Debug.LogWarning($"[BuildingPlacementMode] EnsureReady: Instance null but found {all.Length} host(s); destroying stray objects and recreating.");
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null)
                    {
                        UnityEngine.Object.Destroy(all[i].gameObject);
                    }
                }
            }

            GameObject host = new GameObject(nameof(BuildingPlacementMode));
            host.AddComponent<BuildingPlacementMode>();
            Debug.Log("[BuildingPlacementMode] EnsureReady created new host.");
        }

        private bool activeMode;
        private string pendingBuildingId;
        /// <summary>When placement ends: <c>true</c> = cancel / aborted (re-open inventory); <c>false</c> = confirmed place (keep bag closed).</summary>
        private Action<bool> onFinished;
        private GameObject ghost;
        private BuildingEntryJson ghostDef;
        private Camera mainCam;
        private int suppressInputFrames = 2;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[BuildingPlacementMode] Awake: Instance assigned, host active=" + gameObject.activeSelf);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<BuildingPlacementMode>() != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(BuildingPlacementMode));
            host.AddComponent<BuildingPlacementMode>();
            Debug.Log("[BuildingPlacementMode] EnsureRuntime created host instance.");
        }

        /// <summary>Starts placement. <paramref name="onFinished"/> runs when mode ends: <c>true</c> if cancelled or begin failed, <c>false</c> if placed successfully.</summary>
        public void Begin(string buildingId, Action<bool> onFinished)
        {
            Debug.Log($"[BuildingPlacementMode] Begin(\"{buildingId}\") entry. Instance={(Instance != null)}, activeMode={activeMode}");
            EnsureReady();

            if (activeMode)
            {
                EndPlacementSilently();
            }

            if (Application.isPlaying && !BuildingPlacementSceneRules.IsPlacementAllowedInActiveScene())
            {
                Debug.LogWarning("[BuildingPlacementMode] Begin aborted: active scene does not allow building placement (use Main or CityIndoor).");
                onFinished?.Invoke(true);
                return;
            }

            BuildingPlacementRuntimeResolver.EnsureBuildingSystemExists();
            BuildingDataCatalog.EnsureLoaded();
            if (!BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def) || def == null)
            {
                Debug.LogWarning($"[BuildingPlacementMode] Begin aborted: TryGetBuilding failed for \"{buildingId}\".");
                onFinished?.Invoke(true);
                return;
            }

            InventorySystem inv = BuildingPlacementRuntimeResolver.ResolveInventory();
            int count = inv != null ? inv.GetCount(def.id) : 0;
            if (inv == null || count < 1)
            {
                Debug.LogWarning($"[BuildingPlacementMode] Begin aborted: inventory missing or count={count} for def.id=\"{def.id}\".");
                onFinished?.Invoke(true);
                return;
            }

            ghostDef = def;
            pendingBuildingId = def.id.Trim();
            this.onFinished = onFinished;
            activeMode = true;
            suppressInputFrames = 2;
            mainCam = Camera.main;
            CreateGhost();
            Debug.Log($"[BuildingPlacementMode] Begin active for \"{pendingBuildingId}\". Camera.main={(mainCam != null)}, ghost={(ghost != null)}");
        }

        private void Update()
        {
            if (!activeMode)
            {
                return;
            }

            if (mainCam == null)
            {
                mainCam = Camera.main;
            }

            if (suppressInputFrames > 0)
            {
                suppressInputFrames--;
            }

            if (ghost != null)
            {
                ghost.transform.position = ScreenToBuildingPlane(Input.mousePosition);
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Debug.Log("[BuildingPlacementMode] Cancel (Escape).");
                CancelFromUser();
                return;
            }

            if (suppressInputFrames > 0)
            {
                return;
            }

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                Vector3 world = ScreenToBuildingPlane(Input.mousePosition);
                BuildingSystem bs = BuildingPlacementRuntimeResolver.ResolveBuildingSystem();
                bool ok = bs != null && bs.TryPlaceFromInventory(pendingBuildingId, world);
                Debug.Log($"[BuildingPlacementMode] Confirm click world={world} TryPlaceFromInventory={(ok ? "SUCCESS" : "FAIL")} buildingId=\"{pendingBuildingId}\"");
                if (ok)
                {
                    EndModeAfterSuccessfulPlace();
                }
            }
        }

        /// <summary>Clears ghost/placement state without notifying listener (used when starting a new placement over an active one).</summary>
        private void EndPlacementSilently()
        {
            activeMode = false;
            pendingBuildingId = null;
            ghostDef = null;
            if (ghost != null)
            {
                Destroy(ghost);
                ghost = null;
            }

            onFinished = null;
        }

        private void CancelFromUser()
        {
            if (!activeMode)
            {
                return;
            }

            EndMode(reopenInventory: true);
        }

        private void EndModeAfterSuccessfulPlace()
        {
            EndMode(reopenInventory: false);
        }

        private void EndMode(bool reopenInventory)
        {
            activeMode = false;
            pendingBuildingId = null;
            ghostDef = null;
            if (ghost != null)
            {
                Destroy(ghost);
                ghost = null;
            }

            Action<bool> done = onFinished;
            onFinished = null;
            done?.Invoke(reopenInventory);
        }

        private void CreateGhost()
        {
            if (ghost != null)
            {
                Destroy(ghost);
            }

            ghost = new GameObject("BuildingPlacementGhost");
            float sizeHint = Mathf.Max(1f, ghostDef.gridW + ghostDef.gridH) * 0.12f;
            float scale = Mathf.Clamp(sizeHint, 0.35f, 2.5f);
            ghost.transform.localScale = new Vector3(scale, scale, 1f);

            SpriteRenderer sr = ghost.AddComponent<SpriteRenderer>();
            Texture2D t = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 64f);
            sr.color = new Color(0.55f, 0.88f, 0.95f, 0.45f);
            sr.sortingOrder = 32000;
        }

        private Vector3 ScreenToBuildingPlane(Vector3 screen)
        {
            Camera c = mainCam != null ? mainCam : Camera.main;
            if (c == null)
            {
                return Vector3.zero;
            }

            Vector3 mp = new Vector3(screen.x, screen.y, 10f);
            if (!c.orthographic)
            {
                mp.z = Mathf.Abs(c.transform.position.z);
            }

            Vector3 w = c.ScreenToWorldPoint(mp);
            w.z = 0f;
            return w;
        }
    }
}
