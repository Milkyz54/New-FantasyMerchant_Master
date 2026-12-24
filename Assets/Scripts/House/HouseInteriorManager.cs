using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Phase 1B: procedural house interior (offset world) + door enter / exit + bed sleep hook.
    /// If a real <c>HouseInterior</c> scene is added later, this manager can be extended to load it instead.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HouseInteriorManager : MonoBehaviour
    {
        private const string HostObjectName = "__HouseInteriorManager";
        internal const float WorldYOffset = 420f;

        private static HouseInteriorManager _instance;

        public static HouseInteriorManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindFirstObjectByType<HouseInteriorManager>(FindObjectsInactive.Include);
                }

                return _instance;
            }
            private set => _instance = value;
        }

        public bool IsInsideHouse { get; private set; }

        public Vector3 GetMainWorldReturnPosition()
        {
            Vector3 p = savedMainWorldPosition;
            p.z = 0f;
            return p;
        }

        /// <summary>Resume procedural interior after load (Save &amp; Quit) without using the door flow.</summary>
        public bool TryResumeInsideHouseAtSavedState(Vector3 interiorWorldPosition, Vector3 mainWorldReturnPosition)
        {
            if (IsInsideHouse)
            {
                return false;
            }

            PlayerStats ps = HouseInteriorActivePlayerResolver.Resolve();
            if (ps == null)
            {
                return false;
            }

            mainWorldReturnPosition.z = 0f;
            interiorWorldPosition.z = 0f;
            savedMainWorldPosition = mainWorldReturnPosition;
            BuildRuntimeInterior();
            HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(interiorWorldPosition);
            IsInsideHouse = true;
            Debug.Log("[HouseInteriorManager] Resumed procedural house interior from save.");
            return true;
        }

        public Transform GetInteriorRoot()
        {
            return runtimeRoot != null ? runtimeRoot.transform : null;
        }

        public bool TryGetInteriorSpawnWorldPosition(out Vector3 worldPosition)
        {
            if (!IsInsideHouse || interiorPlayerSpawn == null)
            {
                worldPosition = default;
                return false;
            }

            worldPosition = interiorPlayerSpawn.position;
            return true;
        }

        private Vector3 savedMainWorldPosition;
        private GameObject runtimeRoot;
        private Transform interiorPlayerSpawn;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<HouseInteriorManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject);
                }

                return;
            }

            Instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Enter procedural interior from the main-world door. Returns false if already inside or no player.
        /// </summary>
        public bool TryEnterHouseFromDoor(Vector3 mainWorldReturnPosition)
        {
            if (IsInsideHouse)
            {
                return false;
            }

            PlayerStats ps = HouseInteriorActivePlayerResolver.Resolve();
            if (ps == null)
            {
                Debug.LogWarning("[HouseInteriorManager] No PlayerStats — cannot enter house.");
                return false;
            }

            savedMainWorldPosition = mainWorldReturnPosition;
            BuildRuntimeInterior();
            Vector3 interiorPos = interiorPlayerSpawn != null
                ? interiorPlayerSpawn.position
                : runtimeRoot.transform.position + new Vector3(0f, 1f, 0f);
            HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(interiorPos);
            IsInsideHouse = true;
            Debug.Log("[HouseInteriorManager] Entered procedural house interior.");
            return true;
        }

        public void ExitHouse()
        {
            if (!IsInsideHouse)
            {
                return;
            }

            Core.PlayerPositionPostSaveLoadRestoreBridge.CancelPendingHouseRestore();
            TeardownRuntimeInterior();
            HouseDecorationSystem deco = HouseDecorationSystem.Instance;
            if (deco != null)
            {
                deco.ExitDecorationMode();
            }

            DecorationInventoryPanel.HidePanelStatic();
            FantasyMerchant.Farm.FarmDecorationPanel.Instance?.Close();

            PlayerStats ps = HouseInteriorActivePlayerResolver.Resolve();
            if (ps != null)
            {
                HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(savedMainWorldPosition);
            }

            IsInsideHouse = false;
            Debug.Log("[HouseInteriorManager] Exited house interior.");
        }

        /// <summary>
        /// Rebuilds procedural geometry when house tier changes while the player is inside.
        /// Preserves return position; snaps player to the new interior spawn.
        /// </summary>
        public void RebuildRuntimeInteriorWhenInsideHouse()
        {
            if (!IsInsideHouse)
            {
                return;
            }

            PlayerStats ps = HouseInteriorActivePlayerResolver.Resolve();
            BuildRuntimeInterior();
            if (ps != null && interiorPlayerSpawn != null)
            {
                HouseInteriorPlayerPositionBridge.SnapPlayerToWorld(interiorPlayerSpawn.position);
            }
        }

        private void BuildRuntimeInterior()
        {
            TeardownRuntimeInterior();
            runtimeRoot = new GameObject("HouseInterior_Runtime");
            runtimeRoot.transform.position = new Vector3(0f, WorldYOffset, 0f);

            int tier = HouseTierSystem.Instance != null ? HouseTierSystem.Instance.CurrentTier : 1;
            HouseInteriorLayoutEntry layout = HouseLayoutResolver.GetLayoutEntry(tier);

            // Floor (2D sprite — 3D Quad rotated on X is edge-on to orthographic camera)
            GameObject floor = new GameObject("Floor");
            floor.transform.SetParent(runtimeRoot.transform, false);
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(layout.floorScaleX, layout.floorScaleY, 1f);
            SpriteRenderer floorSr = floor.AddComponent<SpriteRenderer>();
            floorSr.sprite = CreateSolidSprite1x1();
            floorSr.color = new Color(0.38f, 0.34f, 0.3f, 1f);
            floorSr.sortingOrder = 2;

            CreateRoomBoundaryRing(runtimeRoot.transform, layout, tier);

            // Player spawn — stand just in front of the exit door (orange), offset slightly
            // toward room center so the hero is not on the exit trigger.
            GameObject spawnGo = new GameObject("PlayerSpawn");
            spawnGo.transform.SetParent(runtimeRoot.transform, false);
            float spawnInFrontOfExitX = layout.exitLocalX + (layout.exitLocalX < 0f ? 1.5f : -1.5f);
            spawnGo.transform.localPosition = new Vector3(spawnInFrontOfExitX, layout.exitLocalY, 0f);
            HouseSpawnPoint sp = spawnGo.AddComponent<HouseSpawnPoint>();
            sp.Configure(HouseSpawnPoint.Role.InteriorPlayerSpawn);
            interiorPlayerSpawn = spawnGo.transform;

            // Bed
            GameObject bed = new GameObject("Bed");
            bed.transform.SetParent(runtimeRoot.transform, false);
            bed.transform.localPosition = new Vector3(layout.bedLocalX, layout.bedLocalY, 0f);
            BoxCollider2D bedCol = bed.AddComponent<BoxCollider2D>();
            bedCol.isTrigger = true;
            bedCol.size = new Vector2(2.2f, 1.4f);
            SpriteRenderer bedSr = bed.AddComponent<SpriteRenderer>();
            bedSr.sprite = CreateMarkerSprite();
            bedSr.sortingOrder = 12;
            bedSr.color = new Color(0.45f, 0.95f, 0.55f, 1f);
            CreateWorldLabel(bed.transform, "BED  (E)", new Vector3(0f, 1.2f, 0f));
            bed.AddComponent<BedInteraction>();
            HouseSpawnPoint bedAnchor = bed.AddComponent<HouseSpawnPoint>();
            bedAnchor.Configure(HouseSpawnPoint.Role.BedSleepAnchor);

            HouseInteriorDefaultWardrobeBootstrap.EnsureDefaultWardrobe(runtimeRoot.transform, layout);

            // Exit zone
            GameObject exit = new GameObject("HouseExit");
            exit.transform.SetParent(runtimeRoot.transform, false);
            exit.transform.localPosition = new Vector3(layout.exitLocalX, layout.exitLocalY, 0f);
            BoxCollider2D exitCol = exit.AddComponent<BoxCollider2D>();
            exitCol.isTrigger = true;
            exitCol.size = new Vector2(1.5f, 2f);
            SpriteRenderer exitSr = exit.AddComponent<SpriteRenderer>();
            exitSr.sprite = CreateMarkerSprite();
            exitSr.sortingOrder = 12;
            exitSr.color = new Color(1f, 0.62f, 0.25f, 1f);
            CreateWorldLabel(exit.transform, "EXIT  (E)", new Vector3(0f, 1.4f, 0f));
            exit.AddComponent<HouseExitInteraction>();

            HouseDecorationSystem deco = HouseDecorationSystem.Instance;
            if (deco != null)
            {
                deco.SetPlacementParent(runtimeRoot.transform);
                deco.RefreshPlacementVisuals(runtimeRoot.transform);
            }
        }

        private void TeardownRuntimeInterior()
        {
            HouseDecorationSystem.Instance?.ClearPlacementVisualsOnly();
            interiorPlayerSpawn = null;
            if (runtimeRoot != null)
            {
                Destroy(runtimeRoot);
                runtimeRoot = null;
            }
        }

        /// <summary>
        /// Visible floor outline + tier label so tier upgrades are obvious in play mode.
        /// </summary>
        private static void CreateRoomBoundaryRing(Transform parent, HouseInteriorLayoutEntry layout, int tier)
        {
            const float border = 0.3f;
            float hw = layout.floorScaleX * 0.5f;
            float hh = layout.floorScaleY * 0.5f;
            Color edge = new Color(0.16f, 0.2f, 0.3f, 1f);

            CreateBoundaryBar(parent, "RoomBounds_N", new Vector3(0f, hh + border * 0.5f, 0f),
                new Vector3(layout.floorScaleX + border * 2f, border, 1f), edge);
            CreateBoundaryBar(parent, "RoomBounds_S", new Vector3(0f, -hh - border * 0.5f, 0f),
                new Vector3(layout.floorScaleX + border * 2f, border, 1f), edge);
            CreateBoundaryBar(parent, "RoomBounds_W", new Vector3(-hw - border * 0.5f, 0f, 0f),
                new Vector3(border, layout.floorScaleY + border * 2f, 1f), edge);
            CreateBoundaryBar(parent, "RoomBounds_E", new Vector3(hw + border * 0.5f, 0f, 0f),
                new Vector3(border, layout.floorScaleY + border * 2f, 1f), edge);

            CreateTierCornerLabel(parent, tier, hw, hh);
        }

        private static void CreateBoundaryBar(Transform parent, string name, Vector3 localPos, Vector3 localScale, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSolidSprite1x1();
            sr.color = color;
            sr.sortingOrder = 4;
        }

        private static void CreateTierCornerLabel(Transform parent, int tier, float hw, float hh)
        {
            GameObject go = new GameObject("RoomTierLabel");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(hw - 0.6f, hh + 0.35f, 0f);
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = "Tier " + Mathf.Clamp(tier, HouseTierSystem.MinTier, HouseTierSystem.MaxTier);
            tm.fontSize = 26;
            tm.characterSize = 0.045f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = new Color(0.88f, 0.9f, 1f, 1f);
        }

        private static Sprite CreateSolidSprite1x1()
        {
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32 w = new Color32(255, 255, 255, 255);
            tex.SetPixels32(new[] { w, w, w, w });
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
        }

        private static Sprite CreateMarkerSprite()
        {
            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32 fill = new Color32(255, 255, 255, 255);
            Color32 clear = new Color32(0, 0, 0, 0);
            Color32[] pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool cutCorner = x >= 10 && y >= 10;
                    pixels[y * size + x] = cutCorner ? clear : fill;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private static void CreateWorldLabel(Transform parent, string text, Vector3 localOffset)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localOffset;
            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = 40;
            tm.characterSize = 0.05f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Color.white;
        }
    }
}
