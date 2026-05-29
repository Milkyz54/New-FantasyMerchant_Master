using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Thin collider walls around the Ape loan interior so the player cannot walk into other shop triggers.</summary>
    public static class LoanSharkShopInteriorBoundaryVisuals
    {
        private const float WallThickness = 0.35f;

        public static void EnsureWalls(Transform interiorRoot, Vector3 floorScale)
        {
            if (interiorRoot == null || interiorRoot.Find("InteriorBoundary") != null)
            {
                return;
            }

            float hw = Mathf.Max(0.5f, floorScale.x * 0.5f);
            float hh = Mathf.Max(0.5f, floorScale.y * 0.5f);
            float roomW = hw * 2f;
            float roomH = hh * 2f;

            GameObject boundaryRoot = new GameObject("InteriorBoundary");
            boundaryRoot.transform.SetParent(interiorRoot, false);
            boundaryRoot.transform.localPosition = Vector3.zero;

            CreateWall(boundaryRoot.transform, "Wall_North",
                new Vector3(0f, hh + WallThickness * 0.5f, 0f),
                new Vector3(roomW + WallThickness * 2f, WallThickness, 1f));
            CreateWall(boundaryRoot.transform, "Wall_South",
                new Vector3(0f, -hh - WallThickness * 0.5f, 0f),
                new Vector3(roomW + WallThickness * 2f, WallThickness, 1f));
            CreateWall(boundaryRoot.transform, "Wall_East",
                new Vector3(hw + WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
            CreateWall(boundaryRoot.transform, "Wall_West",
                new Vector3(-hw - WallThickness * 0.5f, 0f, 0f),
                new Vector3(WallThickness, roomH, 1f));
        }

        private static void CreateWall(Transform parent, string name, Vector3 localPos, Vector3 scale)
        {
            GameObject wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = localPos;
            wall.transform.localScale = scale;

            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
        }
    }
}
