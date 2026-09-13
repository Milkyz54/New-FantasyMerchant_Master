using UnityEngine;

namespace FantasyMerchant.City
{
    public static class CommercialPadPlacedBuildingVisualBridge
    {
        private static Texture2D s_circleTexture;

        public static bool TryConfigurePlacedMarker(
            SpriteRenderer sr,
            BuildingEntryJson def,
            Vector3 worldPosition,
            string placementSceneName)
        {
            if (sr == null
                || !CommercialPadPlacedBuildingVisualRules.ShouldUseLargeCircleAtPosition(
                    def,
                    worldPosition,
                    placementSceneName))
            {
                return false;
            }

            ApplyCircleSprite(sr, CommercialPadPlacedBuildingVisualRules.GetMarkerColor(def));
            sr.sortingOrder = CommercialPadPlacedBuildingVisualRules.SortingOrderPlaced;
            sr.transform.localScale = Vector3.one * CommercialPadPlacedBuildingVisualRules.MarkerWorldScale;
            return true;
        }

        public static bool TryConfigureGhost(SpriteRenderer sr, BuildingEntryJson def, Transform ghostRoot)
        {
            if (sr == null
                || ghostRoot == null
                || !CommercialPadPlacedBuildingVisualRules.ShouldUseLargeCircleGhost(def))
            {
                return false;
            }

            ApplyCircleSprite(sr, CommercialPadPlacedBuildingVisualRules.GetGhostColor(def));
            sr.sortingOrder = CommercialPadPlacedBuildingVisualRules.SortingOrderGhost;
            ghostRoot.localScale = Vector3.one * CommercialPadPlacedBuildingVisualRules.MarkerWorldScale;
            return true;
        }

        public static void ResyncMarkerGameObject(GameObject go, string buildingId, string sceneName)
        {
            if (go == null || string.IsNullOrWhiteSpace(buildingId))
            {
                return;
            }

            BuildingDataCatalog.EnsureLoaded();
            if (!BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def))
            {
                return;
            }

            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                return;
            }

            if (TryConfigurePlacedMarker(sr, def, go.transform.position, sceneName))
            {
                BoxCollider2D box = go.GetComponent<BoxCollider2D>();
                if (box == null)
                {
                    box = go.AddComponent<BoxCollider2D>();
                }

                EnsurePickCollider(box);
            }
        }

        public static void EnsurePickCollider(BoxCollider2D box)
        {
            if (box == null)
            {
                return;
            }

            box.isTrigger = true;
            float size = CommercialPadPlacedBuildingVisualRules.PickColliderSize;
            box.size = new Vector2(size, size);
        }

        private static void ApplyCircleSprite(SpriteRenderer sr, Color color)
        {
            sr.sprite = Sprite.Create(
                GetCircleTexture(),
                new Rect(0f, 0f, s_circleTexture.width, s_circleTexture.height),
                new Vector2(0.5f, 0.5f),
                CommercialPadPlacedBuildingVisualRules.SpritePixelsPerUnit);
            sr.color = color;
        }

        private static Texture2D GetCircleTexture()
        {
            if (s_circleTexture != null)
            {
                return s_circleTexture;
            }

            const int size = 64;
            s_circleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = size * 0.46f;
            float radiusSq = radius * radius;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center.x;
                    float dy = y - center.y;
                    float distSq = dx * dx + dy * dy;
                    float alpha = distSq <= radiusSq ? 1f : 0f;
                    if (alpha > 0f && distSq > (radius - 1.5f) * (radius - 1.5f))
                    {
                        alpha = Mathf.Clamp01((radius - Mathf.Sqrt(distSq)) / 1.5f);
                    }

                    s_circleTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            s_circleTexture.Apply();
            return s_circleTexture;
        }
    }
}
