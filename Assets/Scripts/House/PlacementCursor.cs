using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Ghost placement, grid snap via <see cref="HouseDecorationSystem.TryPlaceAt"/>,
    /// <c>Q</c>/<c>R</c> rotation while decoration mode is active, and <c>Delete</c> on selection.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlacementCursor : MonoBehaviour
    {
        private const string HostObjectName = "__PlacementCursor";

        private static readonly Color Fits = new(0.4f, 1f, 0.55f, 0.65f), Blocked = new(1f, 0.3f, 0.25f, 0.65f);

        private GameObject ghost;
        private SpriteRenderer plate;
        private string shown;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<PlacementCursor>();
        }

        private void Update()
        {
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys == null || !sys.IsDecorationModeActive)
            {
                DestroyGhost();
                return;
            }

            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.Q))
            {
                sys.RotatePending(-90);
            }

            if (FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.R))
            {
                sys.RotatePending(90);
            }

            Vector2 world = GetMouseWorld();
            if (sys.HasPendingPlacement)
            {
                EnsureGhost();
                string selectedGuid = sys.MovingGuid;
                if ((Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace)) && !string.IsNullOrEmpty(selectedGuid))
                {
                    sys.CancelPlacement();
                    sys.TryRemovePlaced(selectedGuid);
                    return;
                }
                Show(sys, new Vector2(Mathf.Round(world.x), Mathf.Round(world.y)));

                if (Input.GetMouseButtonDown(0) && !pointerOverUi)
                {
                    sys.TryPlaceAt(world);
                }

                if (Input.GetMouseButtonDown(1) && !pointerOverUi)
                {
                    sys.CancelPlacement();
                }
            }
            else
            {
                DestroyGhost();
                if (Input.GetMouseButtonDown(0) && !pointerOverUi)
                {
                    // LMB previews a move. RMB cancels without touching the original.
                    FurniturePlacementObject hit = PickPlacedObject(world);
                    if (hit != null && !string.IsNullOrEmpty(hit.InstanceGuid))
                    {
                        sys.TryBeginMove(hit.InstanceGuid);
                        return;
                    }

                }

                // Convenience: RMB on a placed piece removes it immediately (returns to virtual inventory).
                if (Input.GetMouseButtonDown(1) && !pointerOverUi)
                {
                    FurniturePlacementObject hit = PickPlacedObject(world);
                    if (hit != null && !string.IsNullOrEmpty(hit.InstanceGuid))
                    {
                        sys.TryRemovePlaced(hit.InstanceGuid);
                    }
                }
            }
        }

        // The piece itself, over the ground it will take up.
        private void Show(HouseDecorationSystem sys, Vector2 at)
        {
            string id = sys.PendingItemId;
            ghost.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, 0f, -sys.PendingPlacementRotationDegrees));
            Color colour = sys.CanPlaceAt(at) ? Fits : Blocked;
            Rect foot = HouseFurnitureSizes.Footprint(id, at);
            plate.transform.SetPositionAndRotation(foot.center, Quaternion.identity);
            plate.transform.localScale = new Vector3(foot.width, foot.height, 1f);
            plate.color = new Color(colour.r, colour.g, colour.b, .4f);
            var square = ghost.GetComponent<SpriteRenderer>();
            float lift = sys.LiftAt(id, at, sys.MovingGuid);
            string now = id + "|" + lift + "|" + sys.PendingPlacementRotationDegrees;
            if (now != shown)
            {
                shown = now;
                square.color = Color.white;
                WorldArtDresser.Furnish(ghost, id, lift, .8f);
            }
            square.color = colour == Blocked ? new Color(1f, .5f, .45f) : Color.white;
            if (!WorldArt.Has("furn_" + id)) square.color = colour;
        }

        private void EnsureGhost()
        {
            if (ghost != null)
            {
                return;
            }

            ghost = new GameObject("DecorationGhost");
            ghost.transform.SetParent(transform, false);
            SpriteRenderer sr = ghost.AddComponent<SpriteRenderer>();
            sr.sprite = CreateLocalGhostSprite();
            sr.color = new Color(0.4f, 1f, 0.5f, 0.55f);
            sr.sortingOrder = 50;
            plate = new GameObject("Footprint").AddComponent<SpriteRenderer>();
            plate.transform.SetParent(transform, false);
            plate.sprite = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
            plate.sortingOrder = WorldArt.Flat + 3;
            shown = null;
        }

        private static Sprite CreateLocalGhostSprite()
        {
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
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        private void DestroyGhost()
        {
            if (ghost != null)
            {
                Destroy(ghost);
                Destroy(plate.gameObject);
                ghost = null;
            }
        }

        private static Vector2 GetMouseWorld()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return Vector2.zero;
            }

            Vector3 p = cam.ScreenToWorldPoint(Input.mousePosition);
            p.z = 0f;
            return p;
        }

        private static FurniturePlacementObject PickPlacedObject(Vector2 world)
        {
            // Some projects disable trigger hit-testing (Physics2D.queriesHitTriggers = false),
            // but our placed furniture uses trigger colliders. Probe all colliders at the point
            // and locate the marker component defensively.
            Collider2D[] hits = Physics2D.OverlapPointAll(world);
            // The front piece whose picture is under the pointer comes first: most of a wardrobe is above the ground it stands on.
            FurniturePlacementObject front = null;
            foreach (FurniturePlacementObject piece in FindObjectsByType<FurniturePlacementObject>(FindObjectsSortMode.None))
            {
                if (WorldArtSkin.Of(piece.gameObject) is not { Picture: { sprite: not null } picture } || HouseFurnitureSizes.IsSurface(WorldArtCatalog.PlacedId(piece.name))) continue;
                Bounds seen = picture.bounds;
                bool under = world.x > seen.min.x && world.x < seen.max.x && world.y > seen.min.y && world.y < seen.max.y;
                if (under && (!front || piece.transform.position.y - piece.Lift * .1f < front.transform.position.y - front.Lift * .1f)) front = piece;
            }
            if (front) return front;

            for (int i = 0; hits != null && i < hits.Length; i++)
            {
                Collider2D h = hits[i];
                if (h == null)
                {
                    continue;
                }

                FurniturePlacementObject marker = h.GetComponent<FurniturePlacementObject>() ??
                    h.GetComponentInParent<FurniturePlacementObject>();
                if (marker != null)
                {
                    return marker;
                }
            }

            return null;
        }
    }
}
