using FantasyMerchant.UI;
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

        private GameObject ghost;
        private string selectedGuid;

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
                selectedGuid = null;
                return;
            }

            bool pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            if (Input.GetKeyDown(KeyCode.Q))
            {
                sys.RotatePending(-90);
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                sys.RotatePending(90);
            }

            Vector2 world = GetMouseWorld();
            if (sys.HasPendingPlacement)
            {
                EnsureGhost();
                ghost.transform.position = new Vector3(world.x, world.y, 0f);
                ghost.transform.rotation = Quaternion.Euler(0f, 0f, -sys.PendingPlacementRotationDegrees);

                if (Input.GetMouseButtonDown(0) && !pointerOverUi)
                {
                    if (sys.TryPlaceAt(world))
                    {
                        selectedGuid = null;
                    }
                }

                if (Input.GetMouseButtonDown(1) && !pointerOverUi)
                {
                    sys.CancelPlacement();
                    selectedGuid = null;
                }
            }
            else
            {
                DestroyGhost();
                if (Input.GetMouseButtonDown(0) && !pointerOverUi)
                {
                    // UX: LMB on placed piece = pick up (return to virtual inventory).
                    FurniturePlacementObject hit = PickPlacedObject(world);
                    if (hit != null && !string.IsNullOrEmpty(hit.InstanceGuid))
                    {
                        sys.TryRemovePlaced(hit.InstanceGuid);
                        selectedGuid = null;
                        return;
                    }

                    selectedGuid = null;
                }

                // Convenience: RMB on a placed piece removes it immediately (returns to virtual inventory).
                if (Input.GetMouseButtonDown(1) && !pointerOverUi)
                {
                    FurniturePlacementObject hit = PickPlacedObject(world);
                    if (hit != null && !string.IsNullOrEmpty(hit.InstanceGuid))
                    {
                        sys.TryRemovePlaced(hit.InstanceGuid);
                        selectedGuid = null;
                        return;
                    }
                }

                bool removeKey = Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace);
                if (!string.IsNullOrEmpty(selectedGuid) && removeKey)
                {
                    if (sys.TryRemovePlaced(selectedGuid))
                    {
                        selectedGuid = null;
                    }
                }
            }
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
            if (hits == null || hits.Length == 0)
            {
                return null;
            }

            for (int i = 0; i < hits.Length; i++)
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
