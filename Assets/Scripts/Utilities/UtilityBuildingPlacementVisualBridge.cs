using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Utilities
{
    /// <summary>Spawns visible utility markers at placement position; enlarges placement ghost (§U2).</summary>
    public static class UtilityBuildingPlacementVisualBridge
    {
        public static bool TryConfigureGhost(string buildingId, GameObject ghost)
        {
            if (ghost == null || !UtilityBuildingPlacementVisualRules.IsUtilityBuilding(buildingId))
            {
                return false;
            }

            SpriteRenderer sr = ghost.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = ghost.AddComponent<SpriteRenderer>();
            }

            ApplySprite(sr, UtilityBuildingPlacementVisualRules.GetGhostColor(buildingId));
            sr.sortingOrder = UtilityBuildingPlacementVisualRules.SortingOrderGhost;
            ghost.transform.localScale = Vector3.one * UtilityBuildingPlacementVisualRules.MarkerWorldScale;
            return true;
        }

        public static void SpawnPlacedMarker(string buildingId, Vector3 worldPosition)
        {
            if (!UtilityBuildingPlacementVisualRules.IsUtilityBuilding(buildingId))
            {
                return;
            }

            string code = buildingId.Trim();
            GameObject go = new GameObject($"Placed_{code}");
            go.transform.position = worldPosition;
            go.transform.localScale = Vector3.one * UtilityBuildingPlacementVisualRules.MarkerWorldScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            ApplySprite(sr, UtilityBuildingPlacementVisualRules.GetMarkerColor(code));
            sr.sortingOrder = UtilityBuildingPlacementVisualRules.SortingOrderPlaced;

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            UtilityPlacedBuildingPointerRules.EnsurePickCollider(box);

            BuildingPlacementSceneRules.AttachMarkerToActivePlacementScene(go);
            UtilityPlacedBuildingMarkerTag marker = go.AddComponent<UtilityPlacedBuildingMarkerTag>();
            marker.Configure(code);
            FantasyMerchant.World.WorldArtDresser.AtOnce(go);
        }

        private static void ApplySprite(SpriteRenderer sr, Color color)
        {
            Texture2D t = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixel(0, 0, Color.white);
            t.Apply();
            sr.sprite = Sprite.Create(
                t,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                UtilityBuildingPlacementVisualRules.SpritePixelsPerUnit);
            sr.color = color;
        }
    }
}
