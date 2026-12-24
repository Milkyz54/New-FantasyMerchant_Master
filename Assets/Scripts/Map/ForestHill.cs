using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Dresses the wider forest: river, tarn and lake, the elder tree, the old shrine, a cabin, a camp, a lookout and deep woods.</summary>
    public static class ForestHill
    {
        public const string RootName = "ForestHill";

        private static readonly string[] Tall = { "grand0", "fir0", "grand1", "fir1", "grand4", "birch", "fir0", "grand2", "fir1", "grand0", "grand3" };
        private static readonly string[] Low = { "bush0", "bush1", "hydrangea0", "bush0", "hydrangea1", "bush1", "hydrangea2" };
        private static readonly string[] Floor = { "fern", "bed2", "bed3", "toadstools", "bed7", "fern", "bed0", "tallgrass", "bed5", "bed1", "flowers2", "bed6", "flowers3", "fern", "toadstools", "tallgrass" };
        private static readonly string[] Below = { "fern", "bed2", "bed3", "fern", "bed7", "bed5", "tallgrass" };
        private static readonly string[] Above = { "flowers0", "fern", "flowers2", "flowers3", "tallgrass" };

        public static readonly Vector2[] Benches = { new(-9.6f, 24.9f), new(9.4f, 24.9f), new(-24f, 32.8f), new(26f, 32.8f), new(-22.6f, 18.6f), new(33f, 17.8f), new(4.4f, -26.1f), new(23f, -25.6f), new(-12f, -16.6f), new(-13.4f, -21.2f) };

        public static void Dress(Transform layer)
        {
            Transform root = new GameObject(RootName).transform;
            root.SetParent(layer, false);
            WorldTerraces land = ForestHillLayoutRules.Land;
            var side = new WorldHillside(root, land, Busy, 20261225) { Turn = (plant, spot) => GateWalk.Withered(ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, plant, spot) };
            land.Build(root);

            Water(root, side);
            Places(root, side);
            foreach (Vector2 bench in Benches) side.Put("bench", bench, new Vector2(1.7f, .35f), 1f);
            foreach (var (at, up) in ForestScenery.Forks) side.Reserve(new Rect(at.x - 2.6f, at.y - (up ? .5f : 2.6f), 5.2f, 3.1f)); // the forks have lamps already
            side.Lamps(21);
            // The open ground before the gates: no crown may stand in front of it.
            Vector2 castle = ForestZoneExpandedLayoutRules.DungeonGateLocalPosition, temple = ForestZoneExpandedLayoutRules.LakeGateLocalPosition, home = ForestZoneExpandedLayoutRules.ForestExitLocalPosition;
            Rect area = ForestHillLayoutRules.Area;
            side.Show(Rect.MinMaxRect(34f, castle.y - 2.6f, area.xMax, castle.y));
            side.Show(Rect.MinMaxRect(area.xMin, home.y - 2.6f, -34f, home.y));
            side.Show(new Rect(temple.x - 6f, temple.y - 2.6f, 12f, 3f));
            SpriteRenderer Line(string id, Vector2 at, Vector2 foot) =>
                ForestHillLayoutRules.KeepClear(at, .1f) || ForestScenery.Brook.Near(at, .6f) ? null : side.Put(id, at, foot, foot.x * .5f + .2f);
            GateWalk.Lay(root, "gate_dungeon", castle, ForestScenery.Trail, ForestScenery.Trail[0].HalfWidth, Line);
            GateWalk.Lay(root, "gate_home", home, ForestScenery.Trail, ForestScenery.Trail[0].HalfWidth, Line);
            GateWalk.Lay(root, "gate_lake", temple, ForestHillLayoutRules.LakeWay, ForestHillLayoutRules.LaneHalfWidth, Line);

            side.Trees(area, 560, 2.15f, Tall, Low, spot => OnTrail(spot) ? 0f : Mathf.Max(GateWalk.Closing(castle, spot), GateWalk.Closing(temple, spot), WorldHillside.Rim(area, spot), Mathf.InverseLerp(.22f, .5f, WorldHillside.Patches(spot, 11f))));
            side.Borders(area, Below, Above);
            side.Blooms(area, 620, Floor);
        }

        // The old trail has woods and flowers of its own; see ForestWoods.
        private static bool OnTrail(Vector2 spot) => Mathf.Abs(spot.x) < 35f && spot.y > -11f && spot.y < 9f;

        // Whoever wants to sit down must get to the bench.
        private static bool Busy(Vector2 spot, float margin) =>
            ForestScenery.KeepClear(spot, margin) || System.Array.Exists(Benches, bench => (bench + Vector2.down * .8f - spot).sqrMagnitude < (1.1f + margin) * (1.1f + margin));

        private static void Water(Transform root, WorldHillside side)
        {
            Vector2 tarn = ForestHillLayoutRules.TarnMiddle, tarnSize = ForestHillLayoutRules.TarnSize, lake = ForestHillLayoutRules.LakeMiddle, lakeSize = ForestHillLayoutRules.LakeSize;
            WorldTerraces.Pond(root, "Tarn", tarn, tarnSize);
            WorldDucks.Settle(WorldTerraces.Pond(root, "GladeLake", lake, lakeSize).gameObject, lake, lakeSize, 5);
            // The rock beside and above the great falls, which nobody climbs.
            var rock = new GameObject("CliffTop") { tag = WorldMovementTagDefinitions.Solid };
            rock.transform.SetParent(root, false);
            rock.AddComponent<PolygonCollider2D>().points = new Vector2[]
            {
                new(-11.5f, 9f), new(-11.4f, 10.4f), new(-10f, 11.4f), new(-8.2f, 13.2f), new(-7.2f, 14.6f), new(-4.7f, 15.9f), new(-3.3f, 17.2f),
                new(3.3f, 17.2f), new(4.7f, 15.9f), new(7.2f, 14.6f), new(8.2f, 13.2f), new(10f, 11.4f), new(11.4f, 10.4f), new(11.5f, 9f),
            };

            foreach (Vector2 fall in ForestHillLayoutRules.Falls) WorldStream.Cascade(root, ForestHillLayoutRules.Land, (int)fall.y, fall.x);
            for (int i = 0; i < 3; i++)
            {
                WorldArtLoop.Play(WorldArt.Place(root, "TarnRing" + i, "ripple", tarn + new Vector2(-3.6f + i * 3.5f, i % 2 * 1.1f - .3f), WorldArt.Path + 2), "ripple", 3f, i * 1.3f);
                WorldArtLoop.Play(WorldArt.Place(root, "LakeRing" + i, "ripple", lake + new Vector2(-5f + i * 5.2f, .9f - i % 2 * 1.7f), WorldArt.Path + 2), "ripple", 3f, i * 1.7f);
            }
            WorldLeaps.Settle(root, tarn, tarnSize * .7f, 1);
            WorldLeaps.Settle(root, lake, lakeSize * .7f, 2);
            side.Show(new Rect(lake - lakeSize * .5f, lakeSize));
            side.Show(new Rect(tarn - tarnSize * .5f, tarnSize));
            side.Put("willow", lake + new Vector2(-12.6f, -1.7f), WorldHillside.TreeFoot, 1.7f);
            side.Put("willow", lake + new Vector2(11.5f, -.1f), WorldHillside.TreeFoot, 1.7f);
            side.Put("willow", tarn + new Vector2(-7.8f, -1.6f), WorldHillside.TreeFoot, 1.7f);
            side.Put("willow", tarn + new Vector2(7.8f, -1.6f), WorldHillside.TreeFoot, 1.7f);
            side.Put("rowboat", lake + new Vector2(-4.4f, 3.5f), new Vector2(3.2f, .8f), 1.6f);
            foreach (Vector2 reed in new Vector2[] { new(-8.4f, 2.3f), new(-8.9f, -2.1f), new(-5.2f, -3.3f), new(-1f, -3.6f), new(3.8f, -3.4f), new(7.6f, -2.5f), new(9.3f, 1.8f), new(5.6f, 3.1f) })
                WorldArt.Place(root, "Reed" + reed, Mathf.Abs(reed.x) > 6f ? "tallgrass" : "fern", lake + reed, WorldArt.Flat);
        }

        private static void Places(Transform root, WorldHillside side)
        {
            // The elder tree, with stone lanterns before it and what has fallen beside it.
            Vector2 elder = ForestHillLayoutRules.Elder;
            side.Put("eldertree", elder, new Vector2(2.6f, 1.1f), 4.4f, "ElderTree");
            for (int s = -1; s <= 1; s += 2) side.Put("toro", elder + new Vector2(s * 3.1f, -.6f), new Vector2(.7f, .3f), .8f);
            side.Put("hollowlog", elder + new Vector2(8.6f, 3.2f), new Vector2(3.2f, .8f), 1.9f);
            side.Put("stump", elder + new Vector2(-6.4f, 1.8f), new Vector2(.9f, .4f), .6f);
            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f; // a fairy ring
                WorldArt.Place(root, "FairyRing" + i, "toadstools", elder + new Vector2(9.4f + Mathf.Cos(a) * 2.5f, -.6f + Mathf.Sin(a) * 1.3f), WorldArt.Flat);
            }

            Vector2 shrine = ForestHillLayoutRules.Shrine;
            WorldArt.Block(WorldArt.Place(root, "ShrineStone", "boulder2", shrine + new Vector2(0f, 2.5f)).gameObject, new Vector2(2.2f, .7f), new Vector2(0f, .35f));
            if (WorldArt.Place(root, "Torii", "torii", shrine) is { } gate)
                foreach (float x in new[] { -1.15f, 1.18f })
                {
                    var post = new GameObject("ToriiPost") { tag = WorldMovementTagDefinitions.Solid };
                    post.transform.SetParent(gate.transform, false);
                    post.AddComponent<BoxCollider2D>().size = new Vector2(.6f, .3f);
                    post.transform.localPosition = new Vector3(x, .15f);
                }
            side.Reserve(new Rect(shrine.x - 2f, shrine.y - .2f, 4f, 3.6f), 2.6f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 2; i++) side.Put("toro", shrine + new Vector2(s * 2.9f, -.7f + i * 2.2f), new Vector2(.7f, .3f), .8f);

            side.Put("lookout", ForestHillLayoutRules.Lookout, new Vector2(2.7f, .9f), 2f, "Lookout");

            Vector2 cabin = ForestHillLayoutRules.Cabin;
            side.House("home4", cabin, new Vector2(3.7f, 2.4f), "WoodcuttersCabin");
            side.Put("logpile", cabin + new Vector2(4.3f, .5f), new Vector2(2.4f, .5f), 1.3f);
            side.Put("logpile", cabin + new Vector2(4.6f, 1.9f), new Vector2(2.4f, .5f), 1.3f);
            side.Put("stump", cabin + new Vector2(-3.4f, -.4f), new Vector2(.9f, .4f), .6f);
            side.Put("handcart", cabin + new Vector2(-4.4f, 1f), new Vector2(1.8f, .4f), 1f);

            Vector2 camp = ForestHillLayoutRules.Camp;
            side.Put("tent", camp, new Vector2(3.2f, 1.2f), 2.2f);
            if (side.Put("campfire", camp + new Vector2(-3.5f, -.9f), new Vector2(1.4f, .5f), 1.2f) is { } fire) WorldArtLoop.Play(fire, "campfire", 7f);
            side.Put("stump", camp + new Vector2(-5.2f, .3f), new Vector2(.9f, .4f), .6f);
            side.Put("logpile", camp + new Vector2(4.1f, .8f), new Vector2(2.4f, .5f), 1.3f);
            foreach (Vector2 stone in new Vector2[] { new(-49f, 21.4f), new(-14.6f, 22.2f), new(15.4f, 22.4f), new(48.6f, 22f), new(-46.6f, -15.8f), new(38f, -15.8f), new(-47f, 34.6f), new(12f, 34.8f), new(46f, 35f), new(44.6f, -23f) })
                side.Put("boulder" + (int)Mathf.Abs(stone.x) % 3, stone, new Vector2(1.7f, .6f), .8f);
        }
    }
}
