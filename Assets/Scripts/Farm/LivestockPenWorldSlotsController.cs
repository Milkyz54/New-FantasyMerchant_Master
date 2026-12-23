using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// On a placed AF001 world marker: spawns in-pen animal proxies (<see cref="LivestockPenWorldAnimalInteract"/>)
    /// and floor product pickups. All positions stay inside the pen marker interior rect.
    /// </summary>
    [DisallowMultipleComponent]
    public class LivestockPenWorldSlotsController : MonoBehaviour
    {
        private const float ProxyWorldSizeUnits = 1.0f;

        /// <summary>Fallback when hero is unavailable; runtime uses <see cref="LivestockPenHeroFootprintRules"/>.</summary>
        private static Texture2D _proxyOneWhite;

        [SerializeField] private string penInstanceGuid = string.Empty;
        [SerializeField, Min(0.05f)] private float resyncIntervalSeconds = 0.35f;

        [Tooltip("Logs marker scale, computed pen Rect vs SpriteRenderer.bounds, and each proxy world position (can spam while enabled).")]
        [SerializeField] private bool debugPenLayout;

        private readonly Dictionary<int, GameObject> slotAnimalRoots = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, GameObject> slotPickupRoots = new Dictionary<int, GameObject>();

        private AnimalFarmSystem cachedFarm;
        private float nextResyncTime;

        public void Configure(string instanceGuid)
        {
            penInstanceGuid = string.IsNullOrWhiteSpace(instanceGuid)
                ? string.Empty
                : instanceGuid.Trim();
        }

        public string PenInstanceGuid => penInstanceGuid;

        private static Texture2D GetProxyOneWhiteTexture()
        {
            if (_proxyOneWhite == null)
            {
                _proxyOneWhite = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _proxyOneWhite.SetPixel(0, 0, Color.white);
                _proxyOneWhite.Apply(false, false);
            }

            return _proxyOneWhite;
        }

        private float ResolveProxyWorldSizeUnits()
        {
            return LivestockPenAnimalProxyLayoutRules.ResolveAnimalVisualWorldUnits();
        }

        /// <summary>Sprite ≈ 50% hero; collider stays hero-sized for easier [E].</summary>
        private void ApplyProxyWorldFootprint(GameObject animalGo)
        {
            float worldSize = ResolveProxyWorldSizeUnits();
            float px = Mathf.Max(1e-4f, Mathf.Abs(transform.lossyScale.x));
            float py = Mathf.Max(1e-4f, Mathf.Abs(transform.lossyScale.y));
            animalGo.transform.localScale = new Vector3(worldSize / px, worldSize / py, 1f);

            SpriteRenderer sr = animalGo.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite == null)
            {
                Texture2D t = GetProxyOneWhiteTexture();
                sr.sprite = Sprite.Create(t, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            }

            BoxCollider2D box = animalGo.GetComponent<BoxCollider2D>();
            if (box != null)
            {
                float interactMult = LivestockPenAnimalProxyLayoutRules.ResolveInteractColliderLocalMultiplier();
                box.size = Vector2.one * interactMult;
                box.isTrigger = true;
            }
        }

        private void OnEnable()
        {
            cachedFarm = AnimalFarmSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();
            if (cachedFarm != null)
            {
                cachedFarm.OnAfterAnimalFarmDayTick += OnAnimalFarmDayTicked;
            }

            nextResyncTime = 0f;
        }

        private void OnDisable()
        {
            if (cachedFarm != null)
            {
                cachedFarm.OnAfterAnimalFarmDayTick -= OnAnimalFarmDayTicked;
                cachedFarm = null;
            }

            ClearAllSpawned();
        }

        private void OnAnimalFarmDayTicked(int _) => nextResyncTime = 0f;

        private void LateUpdate()
        {
            if (Time.unscaledTime < nextResyncTime)
            {
                return;
            }

            nextResyncTime = Time.unscaledTime + resyncIntervalSeconds;
            ResyncSpawnedVisuals();
        }

        private void ClearAllSpawned()
        {
            foreach (KeyValuePair<int, GameObject> pair in slotAnimalRoots)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value);
                }
            }

            slotAnimalRoots.Clear();

            foreach (KeyValuePair<int, GameObject> pair in slotPickupRoots)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value);
                }
            }

            slotPickupRoots.Clear();
        }

        /// <summary>Interior of the pen in world space — matches the visible marker via <see cref="SpriteRenderer.bounds"/>.</summary>
        private static Rect ComputePenInteriorWorldRect(Transform penTransform)
        {
            if (penTransform == null)
            {
                return Rect.zero;
            }

            SpriteRenderer sr = penTransform.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                Bounds b = sr.bounds;
                return Rect.MinMaxRect(b.min.x, b.min.y, b.max.x, b.max.y);
            }

            Vector3 p = penTransform.position;
            float sx = Mathf.Abs(penTransform.lossyScale.x);
            float sy = Mathf.Abs(penTransform.lossyScale.y);
            float halfW = Mathf.Clamp(sx * 0.42f, 0.35f, 2.8f);
            float halfH = Mathf.Clamp(sy * 0.36f, 0.28f, 2.4f);
            return new Rect(p.x - halfW, p.y - halfH, halfW * 2f, halfH * 2f);
        }

        private static Vector2 ClampIntoPen(Rect penRect, float x, float y, float pad)
        {
            return new Vector2(
                Mathf.Clamp(x, penRect.xMin + pad, penRect.xMax - pad),
                Mathf.Clamp(y, penRect.yMin + pad, penRect.yMax - pad));
        }

        /// <summary>Stable slot placement along the inner pen floor.</summary>
        private static Vector2 SlotAnimalPosition(Rect penRect, int slotIndex, int slotCount, float pad)
        {
            float innerW = Mathf.Max(0.05f, penRect.width - 2f * pad);
            float innerH = Mathf.Max(0.05f, penRect.height - 2f * pad);
            float yAnimal = penRect.yMin + pad + innerH * 0.4f;

            if (slotCount <= 1)
            {
                return ClampIntoPen(penRect, penRect.center.x, yAnimal, pad);
            }

            float u = slotIndex / (float)(slotCount - 1);
            float x = penRect.center.x + (u - .5f) * innerW * .76f; // clear of the side rails
            // Two loose rows, so the bigger animals do not stand inside one another.
            return ClampIntoPen(penRect, x, yAnimal + innerH * (slotIndex % 2 == 0 ? -.16f : .16f), pad);
        }

        private static Vector2 ProductDropPosition(Rect penRect, Vector2 animalPos, float pad)
        {
            Vector2 drop = animalPos;
            drop.y = Mathf.Max(penRect.yMin + pad, animalPos.y - 0.2f);
            drop.y = Mathf.Min(drop.y, penRect.yMax - pad);
            return ClampIntoPen(penRect, drop.x, drop.y, pad);
        }

        private void ResyncSpawnedVisuals()
        {
            if (string.IsNullOrWhiteSpace(penInstanceGuid))
            {
                ClearAllSpawned();
                return;
            }

            cachedFarm ??= AnimalFarmSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>();
            if (cachedFarm == null || !cachedFarm.TryGetPen(penInstanceGuid, out AnimalPenState pen) ||
                pen.slots == null)
            {
                ClearAllSpawned();
                return;
            }

            int n = pen.slots.Count;
            if (n <= 0)
            {
                ClearAllSpawned();
                return;
            }

            ItemDatabase.EnsureLoaded();

            Rect penRect = ComputePenInteriorWorldRect(transform);
            float pad = Mathf.Clamp(0.08f * Mathf.Min(penRect.width, penRect.height), 0.06f, 0.22f);
            float baseZ = transform.position.z;

            if (debugPenLayout)
            {
                LogPenLayoutDebug(penRect, pad);
            }

            var slotsSeen = new HashSet<int>();
            for (int i = 0; i < n; i++)
            {
                AnimalFarmSlotState s = pen.slots[i];
                slotsSeen.Add(i);

                Vector2 animalPos = SlotAnimalPosition(penRect, i, n, pad);
                float wx = animalPos.x;
                float wy = animalPos.y;

                bool hasAnimal = s != null &&
                    !string.IsNullOrWhiteSpace(s.animalDefId) &&
                    s.phase != AnimalFarmSlotPhase.Empty;

                if (!hasAnimal)
                {
                    DestroySlotAnimal(i);
                    DestroySlotPickup(i);
                    continue;
                }

                if (!slotAnimalRoots.TryGetValue(i, out GameObject animalGo) || animalGo == null)
                {
                    animalGo = new GameObject($"PenWorldAnimal_{i}");
                    animalGo.transform.SetParent(transform, false);
                    animalGo.transform.position = new Vector3(wx, wy, baseZ);
                    SpriteRenderer sr = animalGo.AddComponent<SpriteRenderer>();
                    sr.sortingOrder = 44;

                    BoxCollider2D box = animalGo.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;

                    animalGo.AddComponent<LivestockPenWorldAnimalInteract>();
                    ApplyProxyWorldFootprint(animalGo);
                    slotAnimalRoots[i] = animalGo;
                }
                else
                {
                    animalGo.transform.position = new Vector3(wx, wy, baseZ);
                    ApplyProxyWorldFootprint(animalGo);
                }

                AnimalNpc legacyNpc = animalGo.GetComponent<AnimalNpc>();
                if (legacyNpc != null)
                {
                    Destroy(legacyNpc);
                }

                LivestockPenWorldAnimalInteract worldInteract =
                    animalGo.GetComponent<LivestockPenWorldAnimalInteract>();
                if (worldInteract == null)
                {
                    worldInteract = animalGo.AddComponent<LivestockPenWorldAnimalInteract>();
                }

                worldInteract.Configure(penInstanceGuid, i, s.animalDefId);

                if (debugPenLayout)
                {
                    bool inside = penRect.Contains(new Vector2(wx, wy));
                    Debug.Log(
                        $"[LivestockPenWorldSlots] proxy slot={i} world=({wx:F3},{wy:F3}) z={baseZ:F3} " +
                        $"centerInsideComputedRect={inside} proxyWorldSize={ResolveProxyWorldSizeUnits():F2}",
                        this);
                }

                Announce(animalGo.transform, s);

                // Overworld pen only shows animal proxies. Product drops spawn inside Barn scene only.
                DestroySlotPickup(i);
            }

            RemoveStaleSlots(slotsSeen);
        }

        /// <summary>A bubble with the product over an animal that has something ready in the barn. It is a picture only.</summary>
        private static void Announce(Transform animal, AnimalFarmSlotState slot)
        {
            Transform bubble = animal.Find(ReadyName);
            string icon = slot.phase == AnimalFarmSlotPhase.ReadyToCollect
                && ItemDatabase.TryGetAnimalDefinition(slot.animalDefId, out AnimalFarmDefJson def) ? WorldArtCatalog.Item(def?.productItemId) : null;
            if (icon == null || !WorldArt.Has("p_ready"))
            {
                if (bubble) Destroy(bubble.gameObject);
                return;
            }

            WorldArtSkin body = WorldArtSkin.Of(animal.gameObject);
            Vector2 over = (Vector2)animal.position + Vector2.up * ((body ? body.Height : .8f) + .1f);
            SpriteRenderer paper = WorldArt.Place(animal, ReadyName, "p_ready", over, ReadyOrder);
            if (WorldArt.Place(paper.transform, "Product", icon, over + Vector2.up * .95f, ReadyOrder + 1) is { } product)
                product.transform.position += Vector3.down * (product.sprite.bounds.center.y);
        }

        private const string ReadyName = "ReadyBubble";
        private const int ReadyOrder = 400;

        private void LogPenLayoutDebug(Rect penRect, float pad)
        {
            Transform tr = transform;
            Vector3 ls = tr.lossyScale;
            SpriteRenderer sr = tr.GetComponent<SpriteRenderer>();
            Bounds? spriteWorld = sr != null ? sr.bounds : (Bounds?)null;

            Debug.Log(
                $"[LivestockPenWorldSlots] guid={penInstanceGuid} name={tr.name} " +
                $"markerPos=({tr.position.x:F3},{tr.position.y:F3},{tr.position.z:F3}) lossyScale=({ls.x:F3},{ls.y:F3},{ls.z:F3})",
                this);
            Debug.Log(
                $"[LivestockPenWorldSlots] computed penRect: xMin={penRect.xMin:F3} yMin={penRect.yMin:F3} " +
                $"width={penRect.width:F3} height={penRect.height:F3} center=({penRect.center.x:F3},{penRect.center.y:F3}) pad={pad:F3}",
                this);

            if (spriteWorld.HasValue)
            {
                Bounds b = spriteWorld.Value;
                Debug.Log(
                    $"[LivestockPenWorldSlots] SpriteRenderer.bounds (world): center=({b.center.x:F3},{b.center.y:F3}) " +
                    $"extents=({b.extents.x:F3},{b.extents.y:F3}) min=({b.min.x:F3},{b.min.y:F3}) max=({b.max.x:F3},{b.max.y:F3})",
                    this);
            }
            else
            {
                Debug.Log("[LivestockPenWorldSlots] No SpriteRenderer on pen marker — cannot compare visual footprint.", this);
            }
        }

        private void RemoveStaleSlots(HashSet<int> seen)
        {
            var removeAnim = new List<int>();
            foreach (int k in slotAnimalRoots.Keys)
            {
                if (!seen.Contains(k))
                {
                    removeAnim.Add(k);
                }
            }

            for (int r = 0; r < removeAnim.Count; r++)
            {
                DestroySlotAnimal(removeAnim[r]);
            }

            var removePick = new List<int>();
            foreach (int k in slotPickupRoots.Keys)
            {
                if (!seen.Contains(k))
                {
                    removePick.Add(k);
                }
            }

            for (int r = 0; r < removePick.Count; r++)
            {
                DestroySlotPickup(removePick[r]);
            }
        }

        private void DestroySlotAnimal(int i)
        {
            if (slotAnimalRoots.TryGetValue(i, out GameObject go) && go != null)
            {
                Destroy(go);
            }

            slotAnimalRoots.Remove(i);
        }

        private void DestroySlotPickup(int i)
        {
            if (slotPickupRoots.TryGetValue(i, out GameObject go) && go != null)
            {
                Destroy(go);
            }

            slotPickupRoots.Remove(i);
        }

        private void EnsurePickup(int slot, string productItemId, float wx, float wy, float z)
        {
            if (slotPickupRoots.TryGetValue(slot, out GameObject go) && go != null)
            {
                BarnAnimalProductPickup pk = go.GetComponent<BarnAnimalProductPickup>();
                if (pk != null)
                {
                    pk.Configure(penInstanceGuid, slot, productItemId);
                }

                go.transform.position = new Vector3(wx, wy, z);
                return;
            }

            GameObject g = new GameObject($"PenWorldProduct_{slot}");
            g.transform.SetParent(transform, false);
            g.transform.position = new Vector3(wx, wy, z);
            BarnAnimalProductPickup pickup = g.AddComponent<BarnAnimalProductPickup>();
            pickup.Configure(penInstanceGuid, slot, productItemId);
            slotPickupRoots[slot] = g;
        }
    }
}
