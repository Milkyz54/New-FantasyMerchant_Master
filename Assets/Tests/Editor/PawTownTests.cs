using System.Collections.Generic;
using System.IO;
using System.Linq;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The island of Pawprint Harbor: what stands on it is painted, everybody can get to where they live, and nobody walks through a wall or into the water.</summary>
    public sealed class PawTownTests
    {
        private const float Net = .35f;
        private static HashSet<(int, int)> streets;

        private static (int, int) Cell(Vector2 at) => (Mathf.RoundToInt(at.x / Net), Mathf.RoundToInt(at.y / Net));

        /// <summary>Everywhere the hero gets to on foot from the end of the pier.</summary>
        private static HashSet<(int, int)> Streets
        {
            get
            {
                if (streets != null) return streets;
                var start = Cell(PawMap.Arrival);
                var open = new Queue<(int, int)>(new[] { start });
                streets = new HashSet<(int, int)> { start };
                while (open.Count > 0)
                {
                    var (x, y) = open.Dequeue();
                    foreach (var next in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                        if (!streets.Contains(next) && PawGround.Open(new Vector2(next.Item1, next.Item2) * Net, .22f)) { streets.Add(next); open.Enqueue(next); }
                }
                return streets;
            }
        }

        private static bool Reached(Vector2 at, float reach = .6f)
        {
            var (x, y) = Cell(at);
            int r = Mathf.CeilToInt(reach / Net);
            for (int dy = -r; dy <= r; dy++) for (int dx = -r; dx <= r; dx++) if (Streets.Contains((x + dx, y + dy)) && (new Vector2(x + dx, y + dy) * Net - at).magnitude <= reach + .2f) return true;
            return false;
        }

        [Test]
        public void EverythingOnTheMap_IsPainted()
        {
            var missing = PawMap.Houses.Concat(PawMap.Laid).Concat(PawMap.Afloat).Select(one => one.Art).Concat(new[] { "pp_post", "pp_post9", "pp_sand", "pp_boat", "pp_big", "pp_shop", "pp_chair", "pp_bowl", "pp_paw", "pp_pawlit", "pp_fire", "pp_ink", "pp_own", "pp_heart", "pp_spark", "pp_ball" })
                .Concat(Enumerable.Range(0, 4).Select(i => "pp_moonwater" + i)).Concat(PawMap.Strings.Select((_, i) => "pp_string" + i)).Distinct().Where(art => !PawArt.Get(art)).ToList();
            Assert.IsEmpty(missing, string.Join(", ", missing));
            foreach (string sheet in new[] { "Ground_Paw", "Sea_Paw", "Map_Paw" }) Assert.NotNull(Resources.Load<Texture2D>("PixelArt/" + sheet), sheet);
        }

        [Test]
        public void EverybodyIsPainted_AndHasAFaceAndAName()
        {
            foreach (string who in PawPeople.All.Concat(PawNeighbours.All.Select(one => one.Id)))
            {
                foreach (string how in new[] { "", "_side", "_back", "_sit", "_sleep" }) Assert.NotNull(PawArt.Get("pc_" + who + how), who + how);
                Assert.NotNull(PawPeople.Face(who, ""), who);
                Assert.IsNotEmpty(PawPeople.Name(who) ?? "", who);
            }
            for (int i = 0; i < PawStrays.Looks; i++) foreach (string how in new[] { "", "_side", "_back", "_sit", "_sleep", "_groom" }) Assert.NotNull(PawArt.Get("pc_s" + i + how), i + how);
        }

        [Test]
        public void EverybodyLives_WhereOneCanWalkTo()
        {
            var bad = new List<string>();
            foreach (string who in PawPeople.All)
                for (int part = 0; part < 3; part++)
                {
                    var at = PawPeople.Place(who, part).At;
                    if (!PawGround.Open(at, .25f)) bad.Add($"{who} {part} stands in something at {at}");
                    else if (!Reached(at)) bad.Add($"{who} {part} cannot be reached at {at}");
                }
            foreach (var one in PawNeighbours.All)
                if (!PawGround.Open(one.At, .25f)) bad.Add($"{one.Name} stands in something at {one.At}");
                else if (!Reached(one.At)) bad.Add($"{one.Name} cannot be reached at {one.At}");
            if (!PawGround.Open(PawTale.AtTheNinth, .25f)) bad.Add($"Biscuit at the ninth bell stands in something at {PawTale.AtTheNinth}");
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        [Test]
        public void EveryDoorAndEveryPlaceOfTheStory_CanBeReached()
        {
            var bad = new List<string>();
            foreach (var door in PawMap.Doors) if (!Reached(door.At)) bad.Add($"door {door.House} {door.Room} at {door.At}");
            foreach (var (name, at) in PawMap.Places) if (!Reached(at, 1.6f)) bad.Add($"{name} at {at}");
            foreach (string which in new[] { PawWalk.First, PawWalk.Second })
                for (int i = 1; i <= PawWalk.Last(which); i++) if (!Reached(PawWalk.PlaceOf(which, i), 1f)) bad.Add($"walk {which}{i} at {PawWalk.PlaceOf(which, i)}");
            foreach (var (name, at, reach) in new[] { ("bell", PawMap.HarborBell + new Vector2(0f, -.4f), 1.2f), ("fountain", PawMap.Fountain, 2.6f), ("shop", PawMap.ShopCrate, 1.6f), ("ninth bell", PawMap.NinthBell + new Vector2(0f, -.6f), 1f), ("circle", PawTale.Heart, .5f) })
                if (!Reached(at, reach)) bad.Add($"{name} at {at}");
            Assert.IsEmpty(bad, string.Join("\n", bad));
        }

        [Test]
        public void TheCircle_HasRoomForEverybody()
        {
            for (int i = 0; i < 10; i++)
            {
                float turn = Mathf.PI * (-.28f + 1.56f * i / 9f);
                Vector2 at = PawTale.Heart + new Vector2(Mathf.Cos(turn) * 2.7f, Mathf.Sin(turn) * 1.7f);
                Assert.IsTrue(PawGround.Open(at, .15f), $"{i} at {at}");
            }
        }

        [Test]
        public void NobodyWalksIntoTheWater_OrThroughTheWall()
        {
            foreach (var at in new[] { new Vector2(4f, 8f), PawMap.MoonOnWater, PawMap.Pool, new Vector2(20.2f, -5.2f), new Vector2(-42f, 0f), new Vector2(38f, -27f) }) Assert.IsFalse(PawGround.Open(at, .1f), $"water at {at}");
            for (float x = -33f; x < PawMap.WallEnds - 3f; x += .5f)
            {
                if (PawMap.Flights.Any(one => Mathf.Abs(x - one[0]) < one[1] * .5f + .4f)) continue;
                var at = new Vector2(x, PawMap.RimAt(x) - PawMap.WallHeight * .5f);
                if (PawMap.Shore(at) > .5f) Assert.IsFalse(PawGround.Open(at, .1f), $"wall at {at}");
            }
            foreach (var one in PawMap.Flights) for (float y = -PawMap.WallHeight - .4f; y < .5f; y += .2f) Assert.IsTrue(PawGround.Open(new Vector2(one[0], PawMap.RimAt(one[0]) + y), .2f), $"steps at {one[0]}");
            // Every net point even a cat can get to is dry, and none lies in a house. How much is left beside a hero, the next test says.
            foreach (var (x, y) in Streets) Assert.Greater(PawMap.Dry(new Vector2(x, y) * Net), .1f, $"wet at {new Vector2(x, y) * Net}");
        }

        /// <summary>
        /// A hero is half a unit round and walks in four directions. With a tenth to spare on every side they get from the pier to everything there is, also over the
        /// bridges, and their feet stay on the boards. Measured against the very lines that stop them.
        /// </summary>
        [Test]
        public void ARealHero_GetsToEverythingOnFoot()
        {
            const float net = .1f, body = .6f;
            var hard = new Dictionary<(int, int), List<(Vector2 A, Vector2 B)>>();
            void Line(Vector2 a, Vector2 b)
            {
                for (int x = Mathf.FloorToInt(Mathf.Min(a.x, b.x) - body); x <= Mathf.FloorToInt(Mathf.Max(a.x, b.x) + body); x++)
                    for (int y = Mathf.FloorToInt(Mathf.Min(a.y, b.y) - body); y <= Mathf.FloorToInt(Mathf.Max(a.y, b.y) + body); y++)
                    {
                        if (!hard.TryGetValue((x, y), out var list)) hard[(x, y)] = list = new List<(Vector2, Vector2)>();
                        list.Add((a, b));
                    }
            }
            foreach (var line in PawGround.Walls()) for (int i = 0; i < line.Length; i++) Line(line[i], line[(i + 1) % line.Length]);
            foreach (var (at, edge) in PawGround.InTheWay) for (int i = 0; i < edge.Points.Length; i++) Line(at + edge.Points[i], at + edge.Points[(i + 1) % edge.Points.Length]);
            bool Fits(Vector2 feet)
            {
                if (!hard.TryGetValue((Mathf.FloorToInt(feet.x), Mathf.FloorToInt(feet.y)), out var list)) return true;
                foreach (var (a, b) in list)
                {
                    Vector2 way = b - a;
                    float k = way.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(feet - a, way) / way.sqrMagnitude) : 0f;
                    if ((feet - a - way * k).sqrMagnitude < body * body) return false;
                }
                return true;
            }
            (int, int) start = (Mathf.RoundToInt(PawMap.Arrival.x / net), Mathf.RoundToInt(PawMap.Arrival.y / net));
            var seen = new HashSet<(int, int)> { start };
            var open = new Queue<(int, int)>(seen);
            Vector2 outmost = PawMap.Arrival;
            while (open.Count > 0)
            {
                var (x, y) = open.Dequeue();
                if (PawMap.Dry(new Vector2(x, y) * net) < PawMap.Dry(outmost)) outmost = new Vector2(x, y) * net;
                foreach (var next in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                    if (!seen.Contains(next) && Fits(new Vector2(next.Item1, next.Item2) * net)) { seen.Add(next); open.Enqueue(next); }
            }
            Assert.Greater(PawMap.Dry(outmost), .2f, $"a tenth nearer to the rail the feet are off the boards at {outmost}");
            var far = new List<string>();
            void Near(string what, Vector2 at, float reach)                     // E measures from the middle of the hero, half a unit above their feet
            {
                int r = Mathf.CeilToInt(reach / net), cx = Mathf.RoundToInt(at.x / net), cy = Mathf.RoundToInt((at.y - PawGround.Lift) / net);
                for (int y = cy - r; y <= cy + r; y++)
                    for (int x = cx - r; x <= cx + r; x++)
                        if (seen.Contains((x, y)) && (new Vector2(x, y) * net + Vector2.up * PawGround.Lift - at).magnitude <= reach - .05f) return;
                far.Add($"{what} at {at}");
            }
            foreach (var door in PawMap.Doors) Near($"door {door.House} {door.Room}", door.At, 1.25f);
            foreach (string who in PawPeople.All) for (int part = 0; part < 3; part++) Near($"{who} in part {part} of the day", PawPeople.Place(who, part).At, 2.1f);
            foreach (var one in PawNeighbours.All) Near(one.Name, one.At, 2.1f);
            foreach (string which in new[] { PawWalk.First, PawWalk.Second }) for (int i = 1; i <= PawWalk.Last(which); i++) Near($"print {which}{i}", PawWalk.PlaceOf(which, i) + Vector2.down * .5f, 1.4f);
            foreach (var (name, at) in PawMap.Places) Near(name, at, 2.5f);
            Near("Biscuit at the ninth bell", PawTale.AtTheNinth, 2.1f);
            Assert.IsEmpty(far, string.Join("\n", far));
        }

        [Test]
        public void TheHeroIsStopped_WhereTheCatsAre()
        {
            // The walls of the hero are the zero line of the same measure.
            var walls = PawGround.Walls();
            Assert.Greater(walls.Count, 1);
            int looked = 0;
            foreach (var line in walls.Skip(1)) foreach (var at in line) { Assert.Less(Mathf.Abs(PawGround.Free(at)), .4f, at.ToString()); looked++; }
            Assert.Greater(looked, 60);
        }

        [Test]
        public void EveryDoor_LeadsIntoARoom()
        {
            Assert.AreEqual(22, PawRooms.Houses.Count);
            CollectionAssert.AreEquivalent(PawRooms.Houses.Keys, PawMap.Doors.Select(one => one.Room).Distinct());
            foreach (var (name, room) in PawRooms.Houses)
            {
                Assert.NotNull(Resources.Load<Texture2D>("PixelArt/" + room.Picture), name);
                Assert.IsTrue(PawWords.Rooms.ContainsKey(name), name);
                Assert.IsTrue(room.Floor(room.Door + Vector2.up * .3f, .3f), name + ": the way in");
                Assert.AreSame(room, PawRooms.Of(room.Door));
                Assert.GreaterOrEqual(room.Cats.Count, 1, name);
                if (name == "tally") continue;
                Assert.IsTrue(room.Closer.HasValue && PawWords.Has("look_" + name), name + ": nothing to look at");
            }
            var all = PawRooms.All.ToList();
            for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count; j++) Assert.IsFalse(all[i].View.Overlaps(all[j].View), all[i].Name + " " + all[j].Name);
        }

        [Test]
        public void InEveryRoom_OneGetsToWhatThereIs()
        {
            const float step = .2f;
            foreach (var (name, room) in PawRooms.Houses)
            {
                Vector2 start = room.Door + Vector2.up * .3f;
                var seen = new HashSet<(int, int)> { (0, 0) };
                var open = new Queue<(int, int)>(seen);
                while (open.Count > 0)
                {
                    var (x, y) = open.Dequeue();
                    foreach (var next in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) }) if (!seen.Contains(next) && room.Floor(start + new Vector2(next.Item1, next.Item2) * step, .3f)) { seen.Add(next); open.Enqueue(next); }
                }
                bool Near(Vector2 at, float reach) => seen.Any(one => (start + new Vector2(one.Item1, one.Item2) * step - at).magnitude < reach);
                if (room.Closer is { } closer) Assert.IsTrue(Near(closer, 1.5f), name + ": the thing to look at");
                if (name == "tally") foreach (var at in new[] { PawRooms.Register, PawRooms.Drawer }) Assert.IsTrue(Near(at, 1.2f), "tally " + at);
                Assert.IsTrue(room.Cats.Any(cat => Near(cat.At, 1.5f)), name + ": no cat to stroke");
            }
        }

        /// <summary>A cat needs less room than the hero, who is half a step wide to every side. With that body one is put down inside the door, gets to what there is and out again.</summary>
        [Test]
        public void InEveryRoom_TheHeroGetsAboutWithTheirRealBody()
        {
            const float step = .1f, body = .51f;
            var ring = Enumerable.Range(0, 32).Select(i => new Vector2(Mathf.Cos(i * Mathf.PI / 16f), Mathf.Sin(i * Mathf.PI / 16f)) * body).ToArray();
            var shut = new List<string>();
            foreach (var (name, room) in PawRooms.Houses)
            {
                bool Stands(Vector2 feet) => ring.All(off => room.Floor(feet + off, 0f));
                Vector2 start = room.Inwards;
                if (!Stands(start)) { shut.Add(name + ": whoever comes in is put down in something"); continue; }
                var seen = new HashSet<(int, int)> { (0, 0) };
                var open = new Queue<(int, int)>(seen);
                while (open.Count > 0)
                {
                    var (x, y) = open.Dequeue();
                    foreach (var next in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) }) if (!seen.Contains(next) && Stands(start + new Vector2(next.Item1, next.Item2) * step)) { seen.Add(next); open.Enqueue(next); }
                }
                void Near(Vector2 at, float reach, string what)                 // E measures from the middle of the hero, half a step above their feet
                {
                    float away = seen.Min(one => (start + new Vector2(one.Item1, one.Item2) * step + Vector2.up * .5f - at).magnitude);
                    if (away > reach - .05f) shut.Add($"{name}: {what} is {away:0.00} away and answers within {reach}");
                }
                Near(room.Door, .8f, "the way out");
                if (room.Closer is { } closer) Near(closer, 1.6f, "the thing to look at");
                Near(room.Cats.OrderBy(cat => seen.Min(one => (start + new Vector2(one.Item1, one.Item2) * step + Vector2.up * .5f - cat.At).magnitude)).First().At, 1.6f, "the nearest cat");
                if (name == "tally") { Near(PawRooms.Register, 1.8f, "the book"); Near(PawRooms.Drawer, 1.7f, "the drawer"); }
            }
            Assert.IsEmpty(shut, string.Join("; ", shut));
        }

        [Test]
        public void EveryDoorAndEveryNeighbour_HasSomethingToSay()
        {
            foreach (var door in PawMap.Doors) if (door.Told != null) Assert.IsNotEmpty(PawWords.Told(door.Told), door.Told);
            foreach (var one in PawNeighbours.All) for (int i = 1; i <= PawNeighbours.Sayings + 1; i++) Assert.IsTrue(PawWords.Has(one.Id + "_" + i), one.Id + "_" + i);
            foreach (var (talk, lines) in PawWords.Talks)
                foreach (var line in lines) if (line.Answers == null && !string.IsNullOrEmpty(line.Who)) Assert.IsNotEmpty(PearlWords.Name(line.Who), talk + ": " + line.Who);
        }

        /// <summary>One gets behind and below every box of the dream, and each can be pushed along its row and then up until it lies on its mark.</summary>
        [Test]
        public void TheBoxesOfTheDream_CanBePushedUnderTheBell()
        {
            var room = PawRooms.Dream[0];
            var floor = new Rect(room.Ground.min - room.Middle, room.Ground.size);
            foreach (float early in new[] { .1f, .25f, .4f })                       // however early somebody turns from pushing along to pushing up
            {
                var boxes = (Vector2[])PawDream.Boxes.Clone();
                var settled = new bool[boxes.Length];
                for (int i = 0; i < boxes.Length; i++)
                {
                    var mark = PawDream.Marks[i];
                    void Go(Vector2 feet, Vector2 by, System.Func<bool> there)
                    {
                        Assert.IsTrue(room.Floor(room.Middle + feet, .3f), $"box {i}: nobody can stand at {feet} to push it {by}");
                        for (int step = 0; step < 400 && !there() && !settled[i]; step++) feet = PawDream.Push(boxes, settled, feet, feet + by * .1f, floor);
                    }
                    Go(boxes[i] + Vector2.left * 1.05f, Vector2.right, () => boxes[i].x > mark.x - early);
                    if (!settled[i]) Go(boxes[i] + Vector2.down * .85f, Vector2.up, () => false);
                    Assert.IsTrue(settled[i], $"box {i} stays at {boxes[i]} and does not get to {mark}");
                }
            }
        }

        [Test]
        public void TheSceneAndItsMap_AreThere()
        {
            StringAssert.Contains("PawprintHarbor.unity", File.ReadAllText("ProjectSettings/EditorBuildSettings.asset"));
            Assert.IsTrue(MiniMapRules.TryZone(PawHarbor.Scene, out _));
        }
    }
}
