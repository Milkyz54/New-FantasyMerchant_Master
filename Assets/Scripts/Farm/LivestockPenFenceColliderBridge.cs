using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// V9 C06-PEN-1 — builds the solid fence rails around a placed AF001 pen.
    ///
    /// Adds child objects only. The pen root's own full-sprite trigger, the enter portal and the
    /// animal proxies are all left exactly as they were, so [E] Enter pen and petting keep working.
    /// </summary>
    public static class LivestockPenFenceColliderBridge
    {
        private const string FenceRootName = "PenFence";
        private const string RailPrefix = "PenFenceRail_";

        /// <summary>Pen floor draws at 42 and the animal proxies at 44, so the fence sits between:
        /// above the floor it stands on, behind the animals so it never hides one.</summary>
        private const int FenceSortingOrder = 43;

        private static readonly Color FenceColor = new Color(0.45f, 0.31f, 0.18f, 1f);

        private static Sprite s_railSprite;

        public static void EnsureFence(Transform penRoot)
        {
            if (penRoot == null)
            {
                return;
            }

            BoxCollider2D penBox = penRoot.GetComponent<BoxCollider2D>();
            if (penBox == null)
            {
                return;
            }

            LivestockPenFenceRules.Rail[] rails =
                LivestockPenFenceRules.BuildRails(penBox.offset, penBox.size);
            if (rails.Length == 0)
            {
                return;
            }

            Transform fenceRoot = penRoot.Find(FenceRootName);
            if (fenceRoot == null)
            {
                var go = new GameObject(FenceRootName);
                go.transform.SetParent(penRoot, false);
                go.transform.localPosition = Vector3.zero;
                fenceRoot = go.transform;
            }

            for (int i = 0; i < rails.Length; i++)
            {
                ApplyRail(fenceRoot, i, rails[i]);
            }
        }

        /// <summary>True once the pen carries its fence, so the installer can stop re-checking it.</summary>
        public static bool HasFence(Transform penRoot)
        {
            return penRoot != null && penRoot.Find(FenceRootName) != null;
        }

        private static void ApplyRail(Transform fenceRoot, int index, LivestockPenFenceRules.Rail rail)
        {
            string railName = RailPrefix + index;
            Transform existing = fenceRoot.Find(railName);
            GameObject railGo = existing != null ? existing.gameObject : new GameObject(railName);

            railGo.transform.SetParent(fenceRoot, false);

            // Position and scale carry the rail's shape, so the drawn rail and the collider are the
            // same rectangle by construction - a sprite sized separately from the collider would
            // eventually drift and show a fence where there is none, or worse, the reverse.
            railGo.transform.localPosition = new Vector3(rail.Center.x, rail.Center.y, 0f);
            railGo.transform.localScale = new Vector3(rail.Size.x, rail.Size.y, 1f);

            // Tag "Solid" + a non-trigger collider is what WorldMovementTagBlockingRules looks for.
            railGo.tag = WorldMovementTagDefinitions.Solid;

            BoxCollider2D box = railGo.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = railGo.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = false;
            box.offset = Vector2.zero;
            box.size = Vector2.one;

            ApplyRailSprite(railGo);
        }

        /// <summary>
        /// Draws the rail. Without this the fence is an invisible wall with an invisible gap, and
        /// the player has to find the way in by bumping along the edge - which is exactly what
        /// happened the first time it was played.
        /// </summary>
        private static void ApplyRailSprite(GameObject railGo)
        {
            SpriteRenderer sr = railGo.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = railGo.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetRailSprite();
            sr.color = FenceColor;
            sr.sortingOrder = FenceSortingOrder;
        }

        /// <summary>A one-unit white square, stretched to the rail by the transform's scale.
        /// Placeholder art, same trick the pen's own animal proxies use.</summary>
        private static Sprite GetRailSprite()
        {
            if (s_railSprite != null)
            {
                return s_railSprite;
            }

            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                name = "PenFenceRail1x1",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();

            s_railSprite = Sprite.Create(
                tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            return s_railSprite;
        }
    }
}
