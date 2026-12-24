using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Dresses the wider lake shore: palms up the hill, the stream and its pools, a hot spring, beach huts, a fishing village and the cove.</summary>
    public static class LakeHill
    {
        public const string RootName = "LakeHill";
        private const float PalmHeight = 5.6f, PalmHalf = 2f;

        private static readonly string[] Palms = { "palm0-0", "palm1-0", "palm2-0", "palm0-0", "palm1-0", "palm3-0" };
        private static readonly string[] Upland = { "palm0-0", "grand0", "palm1-0", "grand1", "palm2-0", "grand4", "palm0-0", "grand2", "palm1-0", "grand3" };
        private static readonly string[] Low = { "hibiscus0", "hibiscus1", "hibiscus2", "bush0", "hydrangea1", "bush1" };
        private static readonly string[] Floor = { "fern", "flowers0", "bed3", "tallgrass", "bed0", "flowers2", "bed6", "fern", "bed1", "flowers3", "bed7", "bed2", "flowers1", "bed5" };
        private static readonly string[] Below = { "fern", "bed0", "bed3", "bed6", "fern", "bed1", "bed7", "bed5" };
        private static readonly string[] Above = { "flowers0", "flowers1", "flowers2", "flowers3", "fern" };

        public static readonly Vector2[] Benches = { new(-15f, 17f), new(3f, 17f), new(28.6f, 17f), new(-19f, 25.2f), new(13.4f, 25.6f), new(26.6f, 25.2f), new(-14.8f, 37.4f), new(2.4f, 36.9f), new(13.2f, 36.9f), new(42f, 36.8f) };

        /// <summary>Two huts to the west where the fishers live, three to the east for guests.</summary>
        public static readonly (string Id, Vector2 At)[] Huts = { ("hut1", new(-48f, 6.2f)), ("hut0", new(-39.4f, 6.4f)), ("hut0", new(41.2f, 6f)), ("hut1", new(46f, 6.3f)), ("hut0", new(51.7f, 5.9f)) };

        /// <summary>Houses on the lower terrace.</summary>
        public static readonly (string Id, Vector2 At)[] Homes = { ("home2", new(-46f, 25f)), ("home6", new(-29.6f, 25.4f)), ("home9", new(-14f, 25.1f)), ("home0", new(2.4f, 25.3f)), ("home3", new(43.6f, 25.2f)) };

        public static void Dress(Transform layer, IEnumerable<(Vector2 At, Vector2 Foot)> standing)
        {
            Transform root = new GameObject(RootName).transform;
            root.SetParent(layer, false);
            WorldTerraces land = LakeHillLayoutRules.Land;
            var side = new WorldHillside(root, land, Busy, 20261226);
            foreach (var (at, foot) in standing) side.Reserve(new Rect(at.x - foot.x * .5f - .3f, at.y - .3f, foot.x + .6f, foot.y + .6f));
            land.Build(root);
            CoveWater(root);

            Water(root, side);
            Places(side);
            Vector2 gate = LakeZoneBiomeLayoutRules.ForestExitGateLocalPosition;
            side.Show(new Rect(gate.x - 6.5f, gate.y - 2.6f, 13f, 3f));
            SpriteRenderer Line(string id, Vector2 at, Vector2 foot)
            {
                foreach (WorldPath stream in LakeHillLayoutRules.Streams) if (stream.Near(at, 1f)) return null;
                foreach (Rect pool in LakeHillLayoutRules.Pools) if (WorldTerraces.InPond(at, pool.center, pool.size, 1f)) return null;
                return side.Put(id, at, foot, foot.x * .5f + .2f);
            }
            GateWalk.Lay(root, "gate_forest", gate, LakeHillLayoutRules.ForestWay, LakeHillLayoutRules.LaneHalfWidth, Line);
            foreach (Vector2 bench in Benches) side.Put("bench", bench, new Vector2(1.7f, .35f), 1f);
            side.Lamps(20);

            Rect area = LakeHillLayoutRules.Area;
            float foot0 = 16f;
            var shore = Rect.MinMaxRect(area.xMin, area.yMin, area.xMax, foot0);
            var hill = Rect.MinMaxRect(area.xMin, foot0, area.xMax, area.yMax);
            side.Trees(shore, 150, 3.1f, Palms, Low, spot => LakeHillLayoutRules.Grassy(spot) ? Mathf.InverseLerp(.12f, .42f, WorldHillside.Patches(spot, 9f)) : 0f, PalmHeight, PalmHalf);
            side.Trees(hill, 300, 2.8f, Upland, Low, spot => Mathf.Max(WorldHillside.Rim(area, spot), Mathf.InverseLerp(.16f, .46f, WorldHillside.Patches(spot, 11f))), PalmHeight, PalmHalf);
            side.Borders(area, Below, Above);
            side.Blooms(hill, 420, Floor);
            side.Blooms(Rect.MinMaxRect(area.xMin, 8.6f, area.xMax, foot0), 120, Floor);

            int n = 0;
            foreach (var (node, _, _) in side.Planted) // every palm sways in its own time
                if (node.TryGetComponent<SpriteRenderer>(out var palm) && palm.sprite.name.StartsWith("palm")) WorldArtLoop.Play(palm, palm.sprite.name.Substring(0, 5), 2.2f, n++ * 1.37f);
        }

        private static bool Busy(Vector2 spot, float margin) => LakeShoreLife.KeepClear(spot) || LakeHillLayoutRules.KeepClear(spot, margin);

        // The sea south of the cove. East of it the zone's own water rules stop the hero.
        private static void CoveWater(Transform root)
        {
            var sea = new GameObject("CoveSea") { tag = WorldMovementTagDefinitions.Solid };
            sea.transform.SetParent(root, false);
            var edge = new List<Vector2>();
            foreach (Vector2 p in LakeHillLayoutRules.Coast.Line) edge.Add(p + Vector2.down * .35f); // the hero may wet their feet
            float deep = LakeHillLayoutRules.Area.yMin - 3f;
            edge.Add(new Vector2(edge[^1].x, deep));
            edge.Add(new Vector2(edge[0].x, deep));
            sea.AddComponent<PolygonCollider2D>().points = edge.ToArray();
        }

        private static void Water(Transform root, WorldHillside side)
        {
            foreach (WorldPath stream in LakeHillLayoutRules.Streams) WorldStream.Bank(root, stream, LakeHillLayoutRules.Bridges);
            foreach (Vector2 bridge in LakeHillLayoutRules.Bridges) WorldStream.Bridge(root, bridge);
            foreach (Vector2 fall in LakeHillLayoutRules.Falls) WorldStream.Cascade(root, LakeHillLayoutRules.Land, (int)fall.y, fall.x);
            Rect[] pools = LakeHillLayoutRules.Pools;
            for (int i = 0; i < pools.Length; i++)
            {
                WorldTerraces.Pond(root, "Pool" + i, pools[i].center, pools[i].size);
                side.Show(pools[i]);
                for (int k = -1; k <= 1; k += 2)
                    WorldArtLoop.Play(WorldArt.Place(root, $"PoolRing{i}{k}", "ripple", pools[i].center + new Vector2(k * pools[i].width * .24f, k * .3f), WorldArt.Path + 2), "ripple", 3f, i + k);
                foreach (Vector2 reed in new Vector2[] { new(-.46f, .34f), new(-.36f, -.44f), new(.4f, -.42f), new(.47f, .3f) })
                    WorldArt.Place(root, $"Reed{i}{reed}", reed.x > 0f ? "tallgrass" : "fern", pools[i].center + reed * (pools[i].size + Vector2.one * .5f), WorldArt.Flat);
            }

            // Steam over the hot spring, stones and lanterns round it.
            Rect hot = pools[LakeHillLayoutRules.HotSpring];
            for (int i = 0; i < 6; i++)
            {
                var at = hot.center + new Vector2((i - 2.5f) * hot.width * .15f, i % 2 * 1.3f - 1f);
                if (WorldArt.Place(root, "Steam" + i, "steam-0", at, WorldArt.Standing) is not { } steam) continue;
                steam.color = new Color(1f, 1f, 1f, .75f);
                WorldArtLoop.Play(steam, "steam", 4f, i * 1.7f);
            }
            for (int i = 0; i < 9; i++)
            {
                float a = Mathf.PI * (.06f + i * .11f);
                side.Put("boulder" + i % 3, hot.center + new Vector2(Mathf.Cos(a) * (hot.width * .5f + 1f), Mathf.Sin(a) * (hot.height * .5f + .7f)), new Vector2(1.2f, .5f), 0f, "SpringStone" + i);
            }
            for (int s = -1; s <= 1; s += 2) side.Put("toro", hot.center + new Vector2(s * 3.6f, -hot.height * .5f - .9f), new Vector2(.7f, .3f), .8f);
            side.Reserve(new Rect(hot.center.x - 4.6f, hot.yMin - 2.4f, 9.2f, 1.4f));
            WorldDucks.Settle(root.Find("Pool2").gameObject, pools[2].center, pools[2].size, 3);
        }

        private static void Places(WorldHillside side)
        {
            for (int i = 0; i < Huts.Length; i++) side.House(Huts[i].Id, Huts[i].At, new Vector2(3f, 1.3f), "BeachHut" + i);
            for (int i = 0; i < Homes.Length; i++) side.House(Homes[i].Id, Homes[i].At, new Vector2(3.7f, 2.4f), "CoastHome" + i);
            foreach (Vector2 at in new Vector2[] { new(-44f, 5.7f), new(-51.6f, 5.4f), new(-41.6f, 25.6f), new(-25f, 25.7f), new(6.6f, 25.9f) }) side.Put("fishrack", at, new Vector2(2.4f, .35f), 1.4f);
            foreach (Vector2 at in new Vector2[] { new(43.2f, 9.2f), new(-44f, 9.8f), new(38.6f, 26.2f), new(-31f, 11.4f) }) side.Put("hammock", at, new Vector2(3.6f, .35f), 2f);
            side.Put("handcart", new Vector2(-18.8f, 26.6f), new Vector2(1.8f, .4f), 1f);
            side.Put("well", new Vector2(-9.6f, 25f), new Vector2(1.7f, .7f), 1.2f);

            // The upper terrace looks out over the water.
            side.Put("gazebo", new Vector2(8f, 38.8f), new Vector2(3.7f, 1.2f), 2.6f, "Arbour");
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 2; i++) side.Put("hibiscus" + (i + 1), new Vector2(8f + s * (2.9f + i * 1.5f), 39.2f), new Vector2(1.4f, .45f), .7f);
            side.Put("lookout", new Vector2(37.6f, 37.4f), new Vector2(2.7f, .9f), 2f, "Lookout");
            side.Put("tent", new Vector2(46.4f, 38.4f), new Vector2(3.2f, 1.2f), 2.2f);
            if (side.Put("campfire", new Vector2(43.2f, 37.8f), new Vector2(1.4f, .5f), 1.2f) is { } fire) WorldArtLoop.Play(fire, "campfire", 7f);
            side.Put("logpile", new Vector2(50f, 38.8f), new Vector2(2.4f, .5f), 1.3f);
            side.Put("eldertree", new Vector2(-45.6f, 37.4f), new Vector2(2.6f, 1.1f), 4.4f, "ElderTree");
            foreach (Vector2 stone in new Vector2[] { new(14.4f, 13f), new(26.8f, 12.6f), new(-33.4f, 37.8f), new(27.6f, 38.2f), new(11.6f, 28.2f), new(-9.4f, 11.6f), new(31.6f, 10.2f) })
                side.Put("boulder" + (int)Mathf.Abs(stone.x) % 3, stone, new Vector2(1.7f, .6f), .8f);
        }
    }
}
