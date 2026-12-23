using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Scenery shared by the outdoor zones: planted solids, and the woods around a map's edge.</summary>
    public static class WorldScenery
    {
        public const int BeyondOrder = -1;
        private const float BeyondDepth = 16f;
        private const float TreeStep = 1.9f;

        /// <summary>A picture with a solid foot, so the hero walks around it and can stand behind it.</summary>
        public static SpriteRenderer Plant(Transform parent, string objectName, string id, Vector2 world, Vector2 foot)
        {
            SpriteRenderer art = WorldArt.Place(parent, objectName, id, world);
            if (art) WorldArt.Block(art.gameObject, foot, new Vector2(0f, foot.y * .5f));
            return art;
        }

        /// <summary>Carries the ground on past the walkable area and closes it with a double row of trees.</summary>
        public static void Surround(Transform parent, Rect area, string ground, params string[] trees)
        {
            Transform woods = parent.Find("Surroundings");
            if (woods || !WorldArt.Has(ground)) return;
            woods = new GameObject("Surroundings").transform;
            woods.SetParent(parent, false);
            WorldArt.PlaceArea(woods, "Beyond", ground, Rect.MinMaxRect(area.xMin - BeyondDepth, area.yMin - BeyondDepth,
                area.xMax + BeyondDepth, area.yMax + BeyondDepth), BeyondOrder);
            if (trees.Length == 0) return;
            var random = new System.Random(20261223);
            int n = 0;
            for (int ring = 0; ring < 2; ring++)
            {
                float out1 = .9f + ring * 1.7f;
                for (float x = area.xMin - out1; x <= area.xMax + out1; x += TreeStep)
                {
                    Tree(x, area.yMax + out1 - .5f);
                    // The crown stands taller than its foot, so the lower row sits further out.
                    Tree(x, area.yMin - out1 - 1.7f);
                }
                for (float y = area.yMin - out1; y <= area.yMax + out1; y += TreeStep * .8f)
                {
                    Tree(area.xMin - out1 - .3f, y);
                    Tree(area.xMax + out1 + .3f, y);
                }
            }

            void Tree(float x, float y)
            {
                var spot = new Vector2(x + (float)random.NextDouble() * .7f - .35f, y + (float)random.NextDouble() * .6f - .3f);
                WorldArt.Place(woods, "Tree" + n++, trees[random.Next(trees.Length)], spot);
            }
        }
    }
}
