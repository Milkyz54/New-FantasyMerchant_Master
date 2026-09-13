using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Green ghost follows mouse while outdoor farm decoration is pending.</summary>
    [DefaultExecutionOrder(502)]
    public sealed class FarmDecorationPendingGhostBridge : MonoBehaviour
    {
        private static FarmDecorationPendingGhostBridge s_instance;
        private GameObject ghost;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(FarmDecorationPendingGhostBridge));
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<FarmDecorationPendingGhostBridge>();
        }

        private void Update()
        {
            if (!Application.isPlaying
                || FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior())
            {
                DestroyGhost();
                return;
            }

            FarmDecorationSystem sys = FarmDecorationSystem.Instance;
            if (sys == null || !sys.HasPendingPlacementItem)
            {
                DestroyGhost();
                return;
            }

            EnsureGhost(sys.PendingPlacementItemId, sys.PendingRotationDegrees);
            UpdateGhostTransform(sys.PendingRotationDegrees);
        }

        private void EnsureGhost(string itemId, int rotationDegrees)
        {
            if (ghost != null)
            {
                return;
            }

            ghost = new GameObject("FarmDecoPendingGhost");
            ghost.transform.SetParent(transform, false);
            SpriteRenderer sr = ghost.AddComponent<SpriteRenderer>();
            sr.sprite = CreateGhostSprite();
            sr.color = FarmDecorationVisualRules.ResolveTintForItem(itemId);
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.62f);
            sr.sortingOrder = 52;
            ghost.transform.rotation = Quaternion.Euler(0f, 0f, -rotationDegrees);
        }

        private void UpdateGhostTransform(int rotationDegrees)
        {
            if (ghost == null)
            {
                return;
            }

            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            Vector3 screen = Input.mousePosition;
            screen.z = 0f - cam.transform.position.z;
            Vector3 world = cam.ScreenToWorldPoint(screen);
            world.z = 0f;
            ghost.transform.position = world;
            ghost.transform.rotation = Quaternion.Euler(0f, 0f, -rotationDegrees);
        }

        private static Sprite CreateGhostSprite()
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
    }
}
