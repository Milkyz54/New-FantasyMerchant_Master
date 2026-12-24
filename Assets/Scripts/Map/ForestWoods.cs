using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The forest's trees and flowers. Trees fill both wings and the land behind and below the trail, tall ones only
    /// where they hide no path; the gathering ground in the middle keeps to flowers and ferns, which block nothing.
    /// </summary>
    public static class ForestWoods
    {
        private static readonly string[] Around = { "grand0", "fir0", "grand1", "fir1", "grand4", "fir0", "grand0", "birch" };
        private static readonly string[] Tall = { "grand0", "fir0", "grand1", "fir1", "grand4", "birch", "grand3", "fir0", "grand2" };
        private static readonly string[] Middling = { "tree0", "pine0", "tree1", "pine1", "tree3", "birch" };
        private static readonly string[] Low = { "bush0", "bush1", "hydrangea0", "hydrangea1", "hydrangea2" };
        private static readonly string[] Floor = { "fern", "bed2", "bed3", "toadstools", "bed7", "fern", "bed0", "tallgrass", "bed5", "bed1", "flowers2", "bed6", "flowers3" };

        private static readonly Vector2 TrailLand = new(72f, 22f);
        private const float GatheringHalfWidth = 13f;
        private const float GatheringTop = 3.4f;
        private const float GatheringBottom = -4.6f;
        private const float Spacing = 1.95f;
        private const int Trees = 190;

        public static void Plant(Transform parent)
        {
            WorldScenery.Surround(parent, ForestHillLayoutRules.Area, "t_forest", Around);
            var area = new Rect(TrailLand * -.5f, TrailLand); // the wider land has woods of its own: ForestHill

            var random = new System.Random(20261223);
            float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
            var used = new List<Vector2>();
            foreach (Transform child in parent)
                if (child.TryGetComponent<Collider2D>(out _)) used.Add(child.position);
            foreach (Transform child in parent.Find(ForestHill.RootName))
                if (area.Contains(child.position) && child.TryGetComponent<Collider2D>(out _)) used.Add(child.position);
            for (int i = 0, n = 0; i < 7000 && n < Trees; i++)
            {
                var spot = new Vector2(Next(area.xMin + .8f, area.xMax - .8f), Next(area.yMin + .4f, area.yMax - .4f));
                if (Mathf.Abs(spot.x) < GatheringHalfWidth && spot.y > GatheringBottom && spot.y < GatheringTop) continue;
                if (used.Exists(other => (other - spot).sqrMagnitude < Spacing * Spacing)) continue;
                string id = !Hides(spot, 3.7f) ? Tall[random.Next(Tall.Length)] : !Hides(spot, 2.2f) ? Middling[random.Next(Middling.Length)]
                    : !Hides(spot, .8f) ? Low[random.Next(Low.Length)] : null;
                if (id == null) continue;
                used.Add(spot);
                bool low = System.Array.IndexOf(Low, id) >= 0;
                id = GateWalk.Withered(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, id, spot);
                WorldScenery.Plant(parent, (low ? "Thicket" : "Wood") + n++, id, spot, low ? new Vector2(1f, .45f) : new Vector2(.64f, .5f));
            }

            // Flowers and ferns: along both sides of every path, then scattered over the forest floor.
            int bloom = 0;
            foreach (WorldPath path in ForestScenery.Paths)
                for (int i = 2; i < path.Line.Count - 2; i += 3)
                {
                    Vector2 along = (path.Line[i + 1] - path.Line[i - 1]).normalized;
                    var side = new Vector2(-along.y, along.x) * (i % 2 == 0 ? 1f : -1f);
                    Bloom(path.Line[i] + side * (path.HalfWidth + Next(.8f, 1.2f)) + Vector2.down * .4f);
                }
            for (int i = 0; i < 260; i++) Bloom(new Vector2(Next(area.xMin + 1f, area.xMax - 1f), Next(area.yMin + .4f, area.yMax - 1f)));

            void Bloom(Vector2 spot)
            {
                if (random.Next(6) == 0 || ForestScenery.KeepClear(spot, .15f) || ForestScenery.KeepClear(spot + Vector2.up * .9f, .1f)) return;
                string plant = Floor[(bloom / 2 + random.Next(4)) % Floor.Length];
                WorldArt.Place(parent, "Bloom" + bloom++, GateWalk.Withered(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, plant, spot), spot, WorldArt.Flat);
            }
        }

        // A crown over a path would hide whoever walks there.
        private static bool Hides(Vector2 foot, float height)
        {
            if (ForestScenery.KeepClear(foot, .4f)) return true;
            for (float y = .6f; y <= height; y += .6f)
            {
                Vector2 leaf = foot + Vector2.up * y;
                // Trees may stand before a terrace wall, but not before the water, a path or the steps.
                if (ForestScenery.KeepClear(leaf, y > 1f ? 0f : .4f) && (!ForestHillLayoutRules.Land.OnWall(leaf, .7f) || ForestHillLayoutRules.OnWay(leaf))) return true;
            }
            return false;
        }
    }
}
