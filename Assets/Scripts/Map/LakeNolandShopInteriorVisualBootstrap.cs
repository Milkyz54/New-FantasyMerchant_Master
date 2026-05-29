using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.1 — Floor, walls, counter, camera สำหรับร้าน Noland เมื่อเข้าจาก Lake.</summary>
    public static class LakeNolandShopInteriorVisualBootstrap
    {
        public const string CounterObjectName = "NolandShop_Counter";

        private static readonly Color FloorColor = new Color(0.42f, 0.40f, 0.36f, 1f);
        private static readonly Color CounterColor = new Color(0.55f, 0.4f, 0.22f, 1f);
        private static readonly Color CameraBackground = new Color(0.22f, 0.2f, 0.18f, 1f);

        public static void EnsureShell(Scene scene)
        {
            if (!scene.IsValid() || !LakeShopNavContext.IsFromLake)
            {
                return;
            }

            Transform root = FindShopInteriorRoot(scene);
            if (root == null)
            {
                GameObject rootGo = new GameObject("ShopInteriorRoot");
                SceneManager.MoveGameObjectToScene(rootGo, scene);
                root = rootGo.transform;
            }

            Vector2 patrol = new Vector2(
                LakeNolandShopInteriorRules.PatrolHalfExtents.x,
                LakeNolandShopInteriorRules.PatrolHalfExtents.y);

            EnsureFloor(root, patrol);
            EnsureBoundary(root, patrol);
            EnsureCounter(root);
            EnsureCamera(scene);
        }

        private static void EnsureFloor(Transform root, Vector2 halfExtents)
        {
            Transform floor = root.Find("InteriorFloor");
            if (floor != null && !HasWorkingSpriteRenderer(floor.gameObject))
            {
                Object.Destroy(floor.gameObject);
                floor = null;
            }

            if (floor == null)
            {
                GameObject floorGo = new GameObject("InteriorFloor");
                floorGo.transform.SetParent(root, false);
                floorGo.transform.localPosition = Vector3.zero;
                floor = floorGo.transform;
            }

            floor.localScale = new Vector3(halfExtents.x * 2.2f, halfExtents.y * 2.2f, 1f);
            ApplySpriteVisual(floor.gameObject, FloorColor, 0);
        }

        private static void EnsureBoundary(Transform root, Vector2 halfExtents)
        {
            Transform boundary = root.Find("InteriorBoundary");
            if (boundary != null && boundary.Find("Wall_North") == null)
            {
                Object.Destroy(boundary.gameObject);
            }

            ShopInteriorBoundaryVisuals.EnsureVisibleWalls(root, halfExtents);
            boundary = root.Find("InteriorBoundary");
            if (boundary == null)
            {
                return;
            }

            ApplyBoundaryVisibility(boundary);
        }

        private static void ApplyBoundaryVisibility(Transform boundary)
        {
            for (int i = 0; i < boundary.childCount; i++)
            {
                Transform child = boundary.GetChild(i);
                if (child == null)
                {
                    continue;
                }

                if (!child.TryGetComponent(out SpriteRenderer sr))
                {
                    continue;
                }

                if (string.Equals(child.name, "FloorOutline", System.StringComparison.Ordinal))
                {
                    sr.color = new Color(0.78f, 0.7f, 0.58f, 1f);
                    sr.sortingOrder = 2;
                    continue;
                }

                if (child.name.StartsWith("Wall_", System.StringComparison.Ordinal))
                {
                    sr.color = new Color(0.5f, 0.42f, 0.34f, 1f);
                    sr.sortingOrder = 6;
                }
            }
        }

        private static void EnsureCounter(Transform root)
        {
            Transform counter = root.Find(CounterObjectName);
            if (counter != null && !HasWorkingSpriteRenderer(counter.gameObject))
            {
                Object.Destroy(counter.gameObject);
                counter = null;
            }

            if (counter == null)
            {
                GameObject counterGo = new GameObject(CounterObjectName);
                counterGo.transform.SetParent(root, false);
                counter = counterGo.transform;
            }

            counter.localPosition = new Vector3(0f, 0.85f, 0f);
            counter.localScale = new Vector3(4.5f, 0.75f, 1f);
            ApplySpriteVisual(counter.gameObject, CounterColor, 4);
        }

        private static bool HasWorkingSpriteRenderer(GameObject go)
        {
            if (go == null)
            {
                return false;
            }

            return go.TryGetComponent(out SpriteRenderer sr) && sr != null;
        }

        private static void ApplySpriteVisual(GameObject go, Color color, int sortingOrder)
        {
            if (!go.TryGetComponent(out SpriteRenderer sr))
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = WhiteSprite();
            sr.color = color;
            sr.sortingOrder = sortingOrder;
        }

        private static void EnsureCamera(Scene scene)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject[] roots = scene.GetRootGameObjects();
                for (int i = 0; i < roots.Length; i++)
                {
                    cam = roots[i].GetComponentInChildren<Camera>(true);
                    if (cam != null)
                    {
                        break;
                    }
                }
            }

            if (cam == null)
            {
                return;
            }

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = CameraBackground;
            if (cam.orthographic && cam.orthographicSize > 10f)
            {
                cam.orthographicSize = 8f;
            }
        }

        private static Transform FindShopInteriorRoot(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (string.Equals(roots[i].name, "ShopInteriorRoot", System.StringComparison.Ordinal))
                {
                    return roots[i].transform;
                }
            }

            return null;
        }

        private static Sprite s_whiteSprite;

        private static Sprite WhiteSprite()
        {
            if (s_whiteSprite != null)
            {
                return s_whiteSprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            s_whiteSprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                64f);
            return s_whiteSprite;
        }
    }
}
