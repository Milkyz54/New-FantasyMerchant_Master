using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Dresses the wider home land: the mill and its fields, the arbour, the orchard, the duck pond, the camp and the woods.</summary>
    public static class HomeHill
    {
        public const string RootName = "HomeHill";
        private const float WallPiece = 1.5f;
        private const float MillTurns = 3.2f; // sail pictures a second

        private static readonly string[] Tall = { "grand0", "grand1", "grand3", "birch", "grand4", "fir0", "grand2", "fir1", "grand0", "grand3", "tree0", "tree2" };
        private static readonly string[] Thicket = { "fir0", "grand1", "fir1", "grand0", "fir0" };
        private static readonly string[] Low = { "bush0", "hydrangea0", "bush1", "hydrangea1", "bush0", "hydrangea2" };
        private static readonly string[] Floor = { "bed0", "flowers0", "bed3", "tallgrass", "bed1", "flowers2", "bed6", "fern", "bed2", "flowers3", "bed7", "tallgrass", "bed5", "flowers1", "bed6" };
        private static readonly string[] Below = { "bed0", "bed1", "bed2", "bed3", "bed5", "bed6", "bed7" };
        private static readonly string[] Above = { "flowers0", "flowers1", "flowers2", "flowers3" };

        public static readonly Vector2[] Benches =
        {
            new(-9.4f, 21.8f), new(1.6f, 23.4f), new(16f, 27.4f), new(30f, 27.6f), new(-20.6f, 33.4f), new(1f, 34.6f), new(41.5f, 37f), new(-24.6f, -12.8f), new(-6.5f, -23.6f), new(4.5f, -23.9f),
        };

        /// <returns>Every solid thing with the middle and size of its foot, walls included: what the player builds may take its place.</returns>
        public static List<(GameObject Node, Vector2 Centre, Vector2 Size)> Dress(Transform yard)
        {
            Transform root = new GameObject(RootName).transform;
            root.SetParent(yard, false);
            WorldTerraces land = HomeHillLayoutRules.Land;
            var side = new WorldHillside(root, land, Busy, 20261224);
            land.Build(root, WallPiece, (node, centre, size) => side.Planted.Add((node, centre, size)));

            foreach (Rect ground in HomeYardLayoutRules.PlotClearings) side.Show(ground);
            foreach (Rect ground in HomeYardLayoutRules.AnimalClearings) side.Show(ground);

            Rect area = HomeHillLayoutRules.Area;
            Upland(root, side);
            Lowland(root, side);
            Vector2 west = HomeYardLayoutRules.Spots["ForestZoneGate"].Use, east = HomeYardLayoutRules.Spots["CommerceHubGate"].Use;
            // No crown hides the road beyond the yard, nor the open ground before the gates.
            side.Show(Rect.MinMaxRect(area.xMin, west.y - 2.4f, -33f, west.y));
            side.Show(Rect.MinMaxRect(33f, east.y - 2.4f, area.xMax, east.y));
            SpriteRenderer Line(string id, Vector2 at, Vector2 foot) => land.OnLane(at, .2f) ? null : side.Put(id, at, foot, foot.x * .5f + .2f);
            GateWalk.Lay(root, "gate_forest", west, HomeYardLayoutRules.Road, HomeYardLayoutRules.Road[0].HalfWidth, Line);
            GateWalk.Lay(root, "gate_market", east, HomeYardLayoutRules.Road, HomeYardLayoutRules.Road[0].HalfWidth, Line);
            foreach (Vector2 bench in Benches) side.Put("bench", bench, new Vector2(1.7f, .35f), 1f);
            side.Lamps(17);

            // The walls run out into a thicket at both ends of the land.
            foreach (WorldPath rim in land.Rims)
                foreach (Vector2 end in new[] { rim.Line[0], rim.Line[rim.Line.Count - 1] })
                {
                    float away = Mathf.Sign(end.x);
                    int n = 0;
                    foreach (Vector2 tree in new Vector2[] { new(-1.3f, -3.1f), new(.5f, -3.4f), new(1.3f, -1.9f), new(1.5f, -.3f), new(-.5f, .5f), new(2.7f, -3f), new(2.9f, -1f), new(1.4f, 1.2f), new(3.6f, -2.1f) })
                        side.Put(Thicket[n++ % Thicket.Length], end + new Vector2(tree.x * away, tree.y), WorldHillside.TreeFoot);
                }

            side.Trees(area, 440, 2.6f, Tall, Low, spot => InYard(spot) ? 0f : Mathf.Max(GateWalk.Closing(west, spot), GateWalk.Closing(east, spot) * .7f, WorldHillside.Rim(area, spot), Mathf.InverseLerp(.32f, .58f, WorldHillside.Patches(spot, 12f))));
            side.Borders(area, Below, Above);
            for (int i = 0; i < 2; i++) side.Blooms(area, 260, Floor);
            return side.Planted;
        }

        // The yard has a garden of its own, planted by HomeYardScenery.
        private static bool InYard(Vector2 spot) => Mathf.Abs(spot.x) < 34f && spot.y < 11f && spot.y > -21f;

        private static bool Busy(Vector2 spot, float margin) => HomeHillLayoutRules.KeepClear(spot, margin) || HomeYardLayoutRules.KeepClear(spot);

        private static void Upland(Transform root, WorldHillside side)
        {
            Vector2 mill = HomeHillLayoutRules.Mill;
            side.House("windmill", mill, new Vector2(2.9f, 1.3f), "Windmill");
            if (WorldArt.Place(root, "MillSails", "sails-0", mill + new Vector2(0f, 4.35f)) is { } sails)
            {
                sails.sortingOrder++; // on the tower's face, in front of its wall
                WorldArtLoop.Play(sails, "sails", MillTurns);
            }
            side.Put("handcart", mill + new Vector2(3.2f, .1f), new Vector2(1.8f, .4f), 1f);
            side.Put("hay", mill + new Vector2(-3.1f, .2f), new Vector2(1.3f, .5f), .7f);
            side.Put("hay", mill + new Vector2(-4.7f, .5f), new Vector2(1.3f, .5f), .7f);

            Rect[] fields = HomeHillLayoutRules.Fields;
            side.Put("scarecrow", new Vector2(fields[0].center.x + .6f, fields[0].center.y - .4f), new Vector2(.4f, .3f), 1f);
            side.Rows(fields[0], 2.25f, 1.02f, WorldArt.Standing, "wheat0", "wheat1");
            side.Rows(fields[1], 2.1f, 1.02f, WorldArt.Flat, "bed2");
            side.Rows(fields[2], 2.35f, 1.15f, WorldArt.Standing, "sunflowers");
            for (int i = 0; i < 3; i++) side.Put("hive", new Vector2(-29.9f + (i == 2 ? .2f : 0f), 21.4f + i * 1.7f), new Vector2(1f, .35f), .6f);

            // The arbour above the house, with hedges and beds laid out on both sides of it.
            Vector2 arbour = HomeHillLayoutRules.Arbour;
            side.Put("gazebo", arbour, new Vector2(3.7f, 1.2f), 2.6f, "Arbour");
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 3; i++)
                {
                    side.Put("hydrangea" + i, arbour + new Vector2(s * (3.1f + i * 1.7f), .5f + i * .12f), new Vector2(1.2f, .45f), .7f);
                    side.Bloom("bed" + (i * 2 + 1), arbour + new Vector2(s * (3f + i * 2.1f), -.5f), .02f);
                    side.Bloom("bed" + (i + 5), arbour + new Vector2(s * (2.6f + i * 2.1f), 1.9f), .02f);
                }
            // Cherry trees along the terraces.
            foreach (float x in new[] { -22.6f, -12.2f, 10.4f, 18.6f, 29f, 42f, 47f })
                side.Put("grand3", new Vector2(x, HomeHillLayoutRules.Land.RimAt(1, x) - 4.7f), WorldHillside.TreeFoot, 1f);
            side.Put("well", new Vector2(43.6f, 28f), new Vector2(1.7f, .7f), 1.2f);
        }

        private static void Lowland(Transform root, WorldHillside side)
        {
            // Apples and oranges in rows, the front row lowest.
            Rect orchard = HomeHillLayoutRules.Orchard;
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 4; col++)
                    side.Put((row + col) % 2 == 0 ? "appletree" : "orangetree", new Vector2(orchard.xMin + 1.2f + col * 3.45f, orchard.yMin + .5f + row * 3.5f), WorldHillside.TreeFoot, .8f);
            side.Put("handcart", new Vector2(42.4f, -4.4f), new Vector2(1.8f, .4f), 1f);
            for (int i = 0; i < 3; i++) side.Put("hive", new Vector2(45.6f + i * 1.7f, -4.6f + i % 2 * .3f), new Vector2(1f, .35f), .6f);
            for (int i = 0; i < 4; i++) side.Put("hay", new Vector2(44.2f + i % 2 * 1.6f, 13f + i / 2 * 1.1f), new Vector2(1.3f, .5f), .7f);

            Vector2 pond = HomeHillLayoutRules.PondMiddle, size = HomeHillLayoutRules.PondSize;
            PolygonCollider2D water = WorldTerraces.Pond(root, "DuckPond", pond, size);
            side.Planted.Add((water.gameObject, pond, size * .8f));
            WorldDucks.Settle(water.gameObject, pond, size, 5);
            side.Put("willow", pond + new Vector2(-8.6f, 1.6f), WorldHillside.TreeFoot, 1.6f);
            side.Put("willow", pond + new Vector2(8.7f, 2f), WorldHillside.TreeFoot, 1.6f);
            side.Put("rowboat", pond + new Vector2(5.4f, 3.4f), new Vector2(3.2f, .8f), 1.6f);
            foreach (Vector2 reed in new Vector2[] { new(-5.8f, 2.4f), new(-3f, 3.1f), new(1.2f, 3.2f), new(-6.9f, -1.9f), new(-3.2f, -3.4f), new(3.4f, -3.5f), new(6.8f, -2.2f) })
                WorldArt.Place(root, "Reed" + reed, reed.x > 0f ? "tallgrass" : "fern", pond + reed, WorldArt.Flat);

            Vector2 camp = HomeHillLayoutRules.Camp;
            side.Put("tent", camp, new Vector2(3.2f, 1.2f), 2.2f);
            if (side.Put("campfire", camp + new Vector2(3.4f, -.7f), new Vector2(1.4f, .5f), 1.2f) is { } fire) WorldArtLoop.Play(fire, "campfire", 7f);
            side.Put("logpile", camp + new Vector2(-3.8f, .5f), new Vector2(2.4f, .5f), 1.3f);
            side.Put("stump", camp + new Vector2(5f, .5f), new Vector2(.9f, .4f), .6f);
            side.Put("hollowlog", new Vector2(-45f, -12.6f), new Vector2(3.2f, .8f), 1.8f);
            side.Put("scarecrow", new Vector2(11.7f, -17.4f), new Vector2(.4f, .3f), 1f);
        }
    }
}
