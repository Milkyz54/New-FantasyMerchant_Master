using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationVisualBridge
    {
        private const string VisualRootName = "FarmDecorationVisualRoot";
        private const float VisualScale = 0.92f;
        private const int SortingOrder = 8;

        public static Transform EnsureVisualRoot(Transform parent)
        {
            if (parent == null)
            {
                return null;
            }

            Transform existing = parent.Find(VisualRootName);
            if (existing != null)
            {
                return existing;
            }

            GameObject root = new GameObject(VisualRootName);
            root.transform.SetParent(parent, false);
            return root.transform;
        }

        public static GameObject CreatePlacementVisual(Transform parent, FarmDecorationPlacedEntry entry)
        {
            if (parent == null || entry == null || string.IsNullOrWhiteSpace(entry.itemId))
            {
                return null;
            }

            string suffix = string.IsNullOrWhiteSpace(entry.instanceGuid)
                ? "tmp"
                : entry.instanceGuid.Substring(0, Mathf.Min(8, entry.instanceGuid.Length));
            GameObject go = new GameObject($"FarmDeco_{entry.itemId}_{suffix}");
            go.transform.SetParent(parent, false);
            go.transform.position = FarmDecorationGridRules.CellToWorldCenter3(
                new Vector2Int(entry.cellX, entry.cellY));
            go.transform.localScale = new Vector3(VisualScale, VisualScale, 1f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, -entry.rotation);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Texture2D tex = Texture2D.whiteTexture;
            sr.sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 1f);
            sr.color = FarmDecorationVisualRules.ResolveTintForItem(entry.itemId);
            sr.sortingOrder = SortingOrder;

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = Vector2.one;
            FantasyMerchant.World.WorldArtDresser.AtOnce(go);

            return go;
        }

        public static void DestroyVisual(GameObject visual)
        {
            if (visual == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Object.Destroy(visual);
            }
            else
            {
                Object.DestroyImmediate(visual);
            }
        }
    }
}
