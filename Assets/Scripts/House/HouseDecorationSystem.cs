using System;
using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Singleton owning furniture catalog, virtual furniture inventory (not main
    /// <see cref="FantasyMerchant.Economy.InventorySystem"/>), in-house placements, and
    /// runtime placement visuals while inside the procedural interior.
    /// Loads <c>Resources/Data/HouseFurnitureData</c>. Persistence is handled by
    /// <see cref="HouseDecorationSaveBridge"/> (PlayerPrefs JSON: inventory + placements).
    /// </summary>
    public sealed class HouseDecorationSystem : MonoBehaviour
    {
        private static HouseDecorationSystem _instance;

        public static HouseDecorationSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindFirstObjectByType<HouseDecorationSystem>(
                        FindObjectsInactive.Include);
                }

                return _instance;
            }
            private set => _instance = value;
        }

        public event Action OnPlacementsChanged;
        public event Action<FurnitureItem> OnFurniturePlaced;
        public event Action<FurnitureItem> OnFurnitureRemoved;

        /// <summary>Fired when virtual furniture inventory changes (buy / consume / load).</summary>
        public event Action OnInventoryChanged;

        private readonly Dictionary<string, FurnitureDefinition> definitionsById =
            new Dictionary<string, FurnitureDefinition>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, int> virtualInventory =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        private readonly List<FurnitureItem> placed = new List<FurnitureItem>();

        private readonly Dictionary<string, GameObject> placementVisuals =
            new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

        private const float GridCellSize = 1f;

        private Transform placementParent;

        private bool inDecorationMode;
        private FurnitureItem pickedUpItem;
        private int pendingRotationDegrees;

        private bool definitionsLoaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntimeHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HouseDecorationSystem) + "_Host");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<HouseDecorationSystem>();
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

            EnsureDefinitionsLoaded();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void EnsureDefinitionsLoaded()
        {
            if (definitionsLoaded)
            {
                return;
            }

            definitionsById.Clear();
            TextAsset json = Resources.Load<TextAsset>("Data/HouseFurnitureData");
            if (json == null || string.IsNullOrWhiteSpace(json.text))
            {
                Debug.LogWarning("[HouseDecorationSystem] Missing Resources/Data/HouseFurnitureData.");
                definitionsLoaded = true;
                return;
            }

            FurnitureDefinitionRoot root = JsonUtility.FromJson<FurnitureDefinitionRoot>(json.text);
            if (root?.furniture == null)
            {
                definitionsLoaded = true;
                return;
            }

            for (int i = 0; i < root.furniture.Length; i++)
            {
                FurnitureDefinition def = root.furniture[i];
                if (def == null || string.IsNullOrWhiteSpace(def.id))
                {
                    continue;
                }

                definitionsById[def.id.Trim()] = def;
            }

            definitionsLoaded = true;
        }

        /// <summary>Returns catalog definitions whose category string matches (case-insensitive).</summary>
        public List<FurnitureDefinition> GetDefinitionsInCategory(string category)
        {
            EnsureDefinitionsLoaded();
            List<FurnitureDefinition> list = new List<FurnitureDefinition>();
            if (string.IsNullOrWhiteSpace(category))
            {
                return list;
            }

            foreach (KeyValuePair<string, FurnitureDefinition> kv in definitionsById)
            {
                FurnitureDefinition d = kv.Value;
                if (d == null)
                {
                    continue;
                }

                if (string.Equals(d.category, category, StringComparison.OrdinalIgnoreCase))
                {
                    list.Add(d);
                }
            }

            list.Sort((a, b) => string.Compare(a.id, b.id, StringComparison.OrdinalIgnoreCase));
            return list;
        }

        /// <summary>Distinct category strings from the catalog, sorted.</summary>
        public List<string> GetAllCategoryKeys()
        {
            EnsureDefinitionsLoaded();
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, FurnitureDefinition> kv in definitionsById)
            {
                if (kv.Value != null && !string.IsNullOrWhiteSpace(kv.Value.category))
                {
                    set.Add(kv.Value.category.Trim().ToLowerInvariant());
                }
            }

            List<string> list = new List<string>(set);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        public bool TryGetDefinition(string itemId, out FurnitureDefinition def)
        {
            EnsureDefinitionsLoaded();
            def = null;
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            return definitionsById.TryGetValue(itemId.Trim(), out def);
        }

        public void AddToVirtualInventory(string itemId, int count)
        {
            if (count <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            EnsureDefinitionsLoaded();
            string key = itemId.Trim();
            if (!definitionsById.ContainsKey(key))
            {
                Debug.LogWarning("[HouseDecorationSystem] AddToVirtualInventory: unknown id '" + key + "'.");
                return;
            }

            if (virtualInventory.TryGetValue(key, out int cur))
            {
                virtualInventory[key] = cur + count;
            }
            else
            {
                virtualInventory[key] = count;
            }

            OnInventoryChanged?.Invoke();
        }

        public bool TryConsumeFromVirtualInventory(string itemId, int count)
        {
            if (count <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            string key = itemId.Trim();
            if (!virtualInventory.TryGetValue(key, out int cur) || cur < count)
            {
                return false;
            }

            int next = cur - count;
            if (next <= 0)
            {
                virtualInventory.Remove(key);
            }
            else
            {
                virtualInventory[key] = next;
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        public int GetVirtualCount(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            return virtualInventory.TryGetValue(itemId.Trim(), out int c) ? c : 0;
        }

        /// <summary>Replaces virtual inventory (used by save bridge on load).</summary>
        public void ReplaceVirtualInventoryFromSave(Dictionary<string, int> incoming)
        {
            virtualInventory.Clear();
            if (incoming == null)
            {
                OnInventoryChanged?.Invoke();
                return;
            }

            EnsureDefinitionsLoaded();
            foreach (KeyValuePair<string, int> kv in incoming)
            {
                if (kv.Value <= 0 || string.IsNullOrWhiteSpace(kv.Key))
                {
                    continue;
                }

                // A piece this version does not know (another version of the game put it there) is kept, as placed ones are. The lists pass it over.
                virtualInventory[kv.Key.Trim()] = kv.Value;
            }

            OnInventoryChanged?.Invoke();
        }

        public Dictionary<string, int> CopyVirtualInventory()
        {
            return new Dictionary<string, int>(virtualInventory, StringComparer.OrdinalIgnoreCase);
        }

        public int DefinitionCount
        {
            get
            {
                EnsureDefinitionsLoaded();
                return definitionsById.Count;
            }
        }

        public bool IsDecorationModeActive => inDecorationMode;

        public bool HasPendingPlacement => pickedUpItem != null && !string.IsNullOrWhiteSpace(pickedUpItem.itemId);

        public int PendingPlacementRotationDegrees => pendingRotationDegrees;
        public string MovingGuid => pickedUpItem?.instanceGuid;
        public string PendingItemId => pickedUpItem?.itemId;

        public IReadOnlyList<FurnitureItem> GetPlacedItems()
        {
            return placed;
        }

        public void EnterDecorationMode()
        {
            if (HouseInteriorManager.Instance == null || !HouseInteriorManager.Instance.IsInsideHouse)
            {
                return;
            }

            inDecorationMode = true;
        }

        public void ExitDecorationMode()
        {
            inDecorationMode = false;
            CancelPlacement();
        }

        public void PickUpFromInventory(string itemId)
        {
            if (!inDecorationMode)
            {
                return;
            }

            if (HouseInteriorManager.Instance == null || !HouseInteriorManager.Instance.IsInsideHouse)
            {
                return;
            }

            if (pickedUpItem != null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(itemId) || GetVirtualCount(itemId.Trim()) < 1)
            {
                return;
            }

            pickedUpItem = new FurnitureItem
            {
                itemId = itemId.Trim(),
                rotation = pendingRotationDegrees,
                instanceGuid = null
            };
        }

        // Keep the committed object and inventory untouched until a valid click.
        public bool TryBeginMove(string guid)
        {
            if (!inDecorationMode || HasPendingPlacement || string.IsNullOrWhiteSpace(guid)) return false;
            var source = placed.Find(x => x.instanceGuid == guid);
            if (source == null) return false;
            pendingRotationDegrees = source.rotation;
            pickedUpItem = new FurnitureItem { itemId = source.itemId, instanceGuid = guid, rotation = source.rotation };
            return true;
        }

        public bool CanPlaceAt(Vector2 worldPos)
        {
            if (!inDecorationMode || !HasPendingPlacement) return false;
            int tier = HouseTierSystem.Instance != null ? HouseTierSystem.Instance.CurrentTier : 1;
            Vector2 pos = SnapWorldToGrid(worldPos);
            if (!HouseLayoutResolver.GetPlacementBoundsWorld(tier).Contains(pos)) return false;
            var layout = HouseLayoutResolver.GetLayoutEntry(tier);
            Vector2 local = pos - new Vector2(0, HouseInteriorManager.WorldYOffset);
            if (Vector2.Distance(local, layout.ArrivalLocal) < 1f ||
                Vector2.Distance(local, new Vector2(-layout.bedLocalX, layout.bedLocalY + 1.8f)) < 1f) return false;
            if (Vector2.Distance(local, new Vector2(layout.exitLocalX, layout.exitLocalY)) < 1f ||
                Vector2.Distance(local, new Vector2(layout.spawnLocalX, layout.spawnLocalY)) < 1f ||
                Vector2.Distance(local, new Vector2(layout.bedLocalX, layout.bedLocalY)) < 1f) return false;
            string id = pickedUpItem.itemId;
            if (!HouseFurnitureSizes.Hangs(id) && !HouseFurnitureSizes.IsSurface(id) && !FitsRoom(HouseFurnitureSizes.Footprint(id, pos), layout)) return false;
            return !placed.Exists(x => x.instanceGuid != pickedUpItem.instanceGuid
                && HouseFurnitureSizes.Collide(id, pos, x.itemId, new Vector2(x.posX, x.posY)));
        }

        // The whole piece stays on the floor, off the house's own bed and wardrobe, and off the spots the hero has to stand on.
        private static bool FitsRoom(Rect foot, HouseInteriorLayoutEntry layout)
        {
            const float slack = .35f, body = .35f;
            var middle = new Vector2(0, HouseInteriorManager.WorldYOffset);
            var floor = new Rect(middle - new Vector2(layout.floorScaleX, layout.floorScaleY) * .5f, new Vector2(layout.floorScaleX, layout.floorScaleY));
            if (foot.xMin < floor.xMin - slack || foot.xMax > floor.xMax + slack || foot.yMin < floor.yMin - slack || foot.yMax > floor.yMax + slack) return false;
            Rect Around(float x, float y, float width, float depth) => new Rect(middle.x + x - width * .5f, middle.y + y - depth * .5f, width, depth);
            if (foot.Overlaps(Around(layout.bedLocalX, layout.bedLocalY, 2.2f, 1.4f)) || foot.Overlaps(Around(-layout.bedLocalX, layout.bedLocalY + 1.8f, 1.8f, 1.2f))) return false;
            var near = new Rect(foot.x - body, foot.y - body, foot.width + body * 2f, foot.height + body * 2f);
            return !near.Contains(middle + layout.ArrivalLocal) && !near.Contains(middle + new Vector2(layout.exitLocalX, layout.exitLocalY))
                && !near.Contains(middle + new Vector2(layout.spawnLocalX, layout.spawnLocalY));
        }

        /// <summary>How high above the floor a piece at this spot is drawn: on a table, on the wall or from the ceiling.</summary>
        public float LiftAt(string itemId, Vector2 pos, string ownGuid = null)
        {
            float lift = HouseFurnitureSizes.HangsAt(itemId);
            foreach (FurnitureItem x in placed)
                if (x.instanceGuid != ownGuid && HouseFurnitureSizes.StandsOn(itemId, pos, x.itemId, new Vector2(x.posX, x.posY)))
                    lift = Mathf.Max(lift, HouseFurnitureSizes.TableHeight(x.itemId));
            return lift;
        }

        // A table that comes or goes takes what stands on it up or down with it.
        private void SettleVisuals()
        {
            foreach (FurnitureItem x in placed)
            {
                if (!placementVisuals.TryGetValue(x.instanceGuid, out GameObject go) || !go || !go.TryGetComponent<FurniturePlacementObject>(out var marker)) continue;
                float lift = LiftAt(x.itemId, new Vector2(x.posX, x.posY), x.instanceGuid);
                if (Mathf.Approximately(lift, marker.Lift)) continue;
                marker.Lift = lift;
                WorldArtDresser.Furnish(go, x.itemId, lift);
            }
        }

        // The trigger lies over the ground the piece takes up; the quarter turns only mirror the picture, so they do not turn it.
        private static void SizeTrigger(BoxCollider2D box, FurnitureItem it)
        {
            var at = new Vector2(it.posX, it.posY);
            Rect foot = HouseFurnitureSizes.Footprint(it.itemId, at);
            bool side = Mathf.RoundToInt(it.rotation / 90f) % 2 != 0;
            box.size = side ? new Vector2(foot.height, foot.width) : foot.size;
            box.offset = Quaternion.Euler(0f, 0f, it.rotation) * (foot.center - at);
        }

        public bool TryPlaceAt(Vector2 worldPos)
        {
            if (pickedUpItem == null || string.IsNullOrWhiteSpace(pickedUpItem.itemId))
            {
                return false;
            }

            if (HouseInteriorManager.Instance == null || !HouseInteriorManager.Instance.IsInsideHouse)
            {
                return false;
            }

            Vector2 snapped = SnapWorldToGrid(worldPos);
            if (!CanPlaceAt(snapped)) return false;
            if (!string.IsNullOrEmpty(pickedUpItem.instanceGuid))
            {
                var source = placed.Find(x => x.instanceGuid == pickedUpItem.instanceGuid);
                if (source == null) return false;
                source.posX = snapped.x;
                source.posY = snapped.y;
                source.rotation = pendingRotationDegrees;
                if (placementVisuals.TryGetValue(source.instanceGuid, out var visual) && visual != null)
                {
                    Transform room = visual.transform.parent;
                    DestroyPlacementVisual(source.instanceGuid);
                    CreateOrUpdatePlacementVisual(source, room);
                }
                CancelPlacement();
                SettleVisuals();
                OnPlacementsChanged?.Invoke();
                return true;
            }
            if (GetVirtualCount(pickedUpItem.itemId) < 1) return false;

            string guid = Guid.NewGuid().ToString("N");
            FurnitureItem placedItem = new FurnitureItem
            {
                instanceGuid = guid,
                itemId = pickedUpItem.itemId,
                posX = snapped.x,
                posY = snapped.y,
                rotation = pendingRotationDegrees
            };

            placed.Add(placedItem);
            CancelPlacement();
            // Inventory listeners save immediately. Commit both halves before notifying them.
            TryConsumeFromVirtualInventory(placedItem.itemId, 1);
            CreateOrUpdatePlacementVisual(placedItem, placementParent != null
                ? placementParent
                : HouseInteriorManager.Instance.GetInteriorRoot());
            SettleVisuals();

            OnPlacementsChanged?.Invoke();
            OnFurniturePlaced?.Invoke(placedItem);
            return true;
        }

        public void RotatePending(int degreesDelta)
        {
            pendingRotationDegrees = ((pendingRotationDegrees + degreesDelta) % 360 + 360) % 360;
            if (pickedUpItem != null)
            {
                pickedUpItem.rotation = pendingRotationDegrees;
            }
        }

        public void CancelPlacement()
        {
            pickedUpItem = null;
            pendingRotationDegrees = 0;
        }

        public bool TryRemovePlaced(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return false;
            }

            for (int i = 0; i < placed.Count; i++)
            {
                FurnitureItem it = placed[i];
                if (it == null || !string.Equals(it.instanceGuid, instanceGuid, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                placed.RemoveAt(i);
                DestroyPlacementVisual(instanceGuid);
                SettleVisuals();
                AddToVirtualInventory(it.itemId, 1);
                OnPlacementsChanged?.Invoke();
                OnFurnitureRemoved?.Invoke(it);
                return true;
            }

            return false;
        }

        public void SetPlacementParent(Transform parent)
        {
            placementParent = parent;
        }

        public void ClearPlacementVisualsOnly()
        {
            foreach (KeyValuePair<string, GameObject> kv in placementVisuals)
            {
                if (kv.Value != null)
                {
                    Destroy(kv.Value);
                }
            }

            placementVisuals.Clear();
        }

        public void RefreshPlacementVisuals(Transform parent)
        {
            ClearPlacementVisualsOnly();
            placementParent = parent;
            if (parent == null)
            {
                return;
            }

            for (int i = 0; i < placed.Count; i++)
            {
                FurnitureItem it = placed[i];
                if (it == null || string.IsNullOrWhiteSpace(it.instanceGuid))
                {
                    continue;
                }

                CreateOrUpdatePlacementVisual(it, parent);
            }
        }

        public void ReplacePlacementsFromSave(FurnitureItem[] items)
        {
            CancelPlacement();
            placed.Clear();
            ClearPlacementVisualsOnly();
            if (items == null)
            {
                OnPlacementsChanged?.Invoke();
                return;
            }

            for (int i = 0; i < items.Length; i++)
            {
                FurnitureItem it = items[i];
                if (it == null || string.IsNullOrWhiteSpace(it.itemId) || string.IsNullOrWhiteSpace(it.instanceGuid))
                {
                    continue;
                }

                // Houses furnished before the pieces had their true sizes keep everything, even what now stands close.
                if (placed.Exists(x => x.instanceGuid == it.instanceGuid || (x.itemId == it.itemId && x.posX == it.posX && x.posY == it.posY)))
                {
                    continue;
                }

                placed.Add(it);
            }

            OnPlacementsChanged?.Invoke();
        }

        private static Vector2 SnapWorldToGrid(Vector2 world)
        {
            float gx = Mathf.Round(world.x / GridCellSize) * GridCellSize;
            float gy = Mathf.Round(world.y / GridCellSize) * GridCellSize;
            return new Vector2(gx, gy);
        }

        private void CreateOrUpdatePlacementVisual(FurnitureItem it, Transform parent)
        {
            if (parent == null || string.IsNullOrWhiteSpace(it.instanceGuid))
            {
                return;
            }

            GameObject go = new GameObject("Placed_" + it.itemId);
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(it.posX, it.posY, 0f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, -it.rotation);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetSharedPlacementSprite();
            sr.sortingOrder = 8;
            Color tint = new Color(0.2f, 0.85f, 1f, 1f);
            bool isTv = false;
            bool isLamp = false;
            bool isWardrobe = false;
            if (TryGetDefinition(it.itemId, out FurnitureDefinition def) && def != null)
            {
                if (def.isTv)
                {
                    tint = new Color(1f, 0.82f, 0.15f, 1f);
                    isTv = true;
                }
                else if (def.autoLamp)
                {
                    tint = new Color(1f, 0.95f, 0.55f, 1f);
                    isLamp = true;
                }
                else if (def.isWardrobe)
                {
                    tint = new Color(0.72f, 0.45f, 0.95f, 1f);
                    isWardrobe = true;
                }
            }

            sr.color = tint;
            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            SizeTrigger(box, it);
            box.isTrigger = true;
            FurniturePlacementObject marker = go.AddComponent<FurniturePlacementObject>();
            marker.Configure(it.instanceGuid);
            marker.Lift = LiftAt(it.itemId, new Vector2(it.posX, it.posY), it.instanceGuid);
            if (isTv)
            {
                TVInteraction tv = go.AddComponent<TVInteraction>();
                tv.Configure(it.itemId);
            }

            if (isLamp)
            {
                LampAutoController lamp = go.AddComponent<LampAutoController>();
                lamp.Configure(it.itemId);
            }

            if (isWardrobe)
            {
                HouseWardrobeInteraction wardrobe = go.AddComponent<HouseWardrobeInteraction>();
                wardrobe.Configure(it.itemId);
            }

            placementVisuals[it.instanceGuid] = go;
            WorldArtDresser.AtOnce(go);
        }

        private void DestroyPlacementVisual(string instanceGuid)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return;
            }

            if (placementVisuals.TryGetValue(instanceGuid, out GameObject go) && go != null)
            {
                Destroy(go);
            }

            placementVisuals.Remove(instanceGuid);
        }

        private static Sprite _sharedPlacementSprite;

        private static Sprite GetSharedPlacementSprite()
        {
            if (_sharedPlacementSprite != null)
            {
                return _sharedPlacementSprite;
            }

            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color32[] pixels = new Color32[size * size];
            Color32 fill = new Color32(255, 255, 255, 255);
            Color32 clear = new Color32(0, 0, 0, 0);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // Asymmetric "L" mask so rotation is visually obvious.
                    bool cutCorner = x >= 10 && y >= 10;
                    pixels[y * size + x] = cutCorner ? clear : fill;
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            _sharedPlacementSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return _sharedPlacementSprite;
        }
    }
}
