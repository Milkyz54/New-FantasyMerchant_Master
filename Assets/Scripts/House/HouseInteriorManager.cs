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
        private const float WorldYOffset = 420f;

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

        public Transform GetInteriorRoot()
        {
            return runtimeRoot != null ? runtimeRoot.transform : null;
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

            PlayerStats ps = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (ps == null)
            {
                Debug.LogWarning("[HouseInteriorManager] No PlayerStats — cannot enter house.");
                return false;
            }

            savedMainWorldPosition = mainWorldReturnPosition;
            BuildRuntimeInterior();
            ps.transform.position = interiorPlayerSpawn != null
                ? interiorPlayerSpawn.position
                : runtimeRoot.transform.position + new Vector3(0f, 1f, 0f);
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

            TeardownRuntimeInterior();
            HouseDecorationSystem deco = HouseDecorationSystem.Instance;
            if (deco != null)
            {
                deco.ExitDecorationMode();
            }

            DecorationInventoryPanel.HidePanelStatic();

            PlayerStats ps = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (ps != null)
            {
                ps.transform.position = savedMainWorldPosition;
            }

            IsInsideHouse = false;
            Debug.Log("[HouseInteriorManager] Exited house interior.");
        }

        private void BuildRuntimeInterior()
        {
            TeardownRuntimeInterior();
            runtimeRoot = new GameObject("HouseInterior_Runtime");
            runtimeRoot.transform.position = new Vector3(0f, WorldYOffset, 0f);

            // Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Quad);
            floor.name = "Floor";
            floor.transform.SetParent(runtimeRoot.transform, false);
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(12f, 8f, 1f);
            floor.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Object.Destroy(floor.GetComponent<Collider>());

            // Player spawn
            GameObject spawnGo = new GameObject("PlayerSpawn");
            spawnGo.transform.SetParent(runtimeRoot.transform, false);
            spawnGo.transform.localPosition = new Vector3(0f, 1f, 0f);
            HouseSpawnPoint sp = spawnGo.AddComponent<HouseSpawnPoint>();
            sp.Configure(HouseSpawnPoint.Role.InteriorPlayerSpawn);
            interiorPlayerSpawn = spawnGo.transform;

            // Bed
            GameObject bed = new GameObject("Bed");
            bed.transform.SetParent(runtimeRoot.transform, false);
            bed.transform.localPosition = new Vector3(3f, 0.5f, 0f);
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

            // Exit zone
            GameObject exit = new GameObject("HouseExit");
            exit.transform.SetParent(runtimeRoot.transform, false);
            exit.transform.localPosition = new Vector3(-4.5f, 0.5f, 0f);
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
