using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Puts the harbor together from <see cref="PawMap"/>, and keeps in motion what moves by itself: windows that blink, a chimney that is a tail, boats that
    /// breathe, ships on the swell, the water that the Pouring Pot pours, stones that light up under a shoe, the moon in the bay, and the mist.
    /// </summary>
    public sealed class PawBuild
    {
        /// <summary>Something tall that is seen through while the hero stands behind it.</summary>
        public readonly struct Tall
        {
            public readonly SpriteRenderer Picture;
            public readonly Rect Behind;
            public Tall(SpriteRenderer picture, Rect behind) => (Picture, Behind) = (picture, behind);
        }

        private sealed class House
        {
            public SpriteRenderer Picture;
            public Sprite[] Frames;
            public string Kind;
            public float Next, Beat;
            public bool Open;
        }

        private sealed class Bank
        {
            public SpriteRenderer Picture;
            public Vector2 At;
            public float Pace, Thick, Beat;
        }

        private const int MistLow = WorldArt.Flat + 1, Banks = 44, Front = 10;
        private readonly Transform root;
        private readonly List<House> houses = new();
        private readonly List<Bank> mist = new();
        private readonly List<(SpriteRenderer Picture, Vector2 At, float Lit)> paws = new();
        private readonly List<SpriteRenderer> smoke = new();
        private readonly SpriteRenderer[] posts = new SpriteRenderer[9];
        private readonly float[] rung = new float[9];
        private readonly List<(Transform Node, Vector2 At, float Beat)> afloat = new();
        private readonly SpriteRenderer boat, harborBell, moon, steam;
        private readonly Vector2 chimney, spout;
        private readonly Color leaves;
        private float bellRings;

        public readonly List<Tall> Talls = new();
        public SpriteRenderer Big { get; }
        public SpriteRenderer Shop { get; }
        public Transform Boat => boat.transform;

        public PawBuild(Transform root, PawLog log, PawAir air)
        {
            this.root = root;
            WorldArt.LayGround(root, "Paw", PawMap.Painted.center);
            if (WorldSea.Lay(root, "Paw", PawMap.Painted.center) is { } sea) sea.color = PawSky.Water(air);
            leaves = PawSky.Leaves(air);
            WorldCurrent.Still(root, PawMap.Painted.center, PawMap.Painted.size);
            var edge = new GameObject("TheEdgeOfTheLand") { tag = WorldMovementTagDefinitions.Solid };
            edge.transform.SetParent(root, false);
            Hard(edge, PawGround.Walls());
            for (int i = 0; i < PawMap.Houses.Length; i++)
            {
                var house = PawMap.Houses[i];
                var picture = Raise(house);
                bool faint = log.ending == PawEnding.Choose && System.Array.IndexOf(PawMap.Faint, i) >= 0;
                if (faint)
                {
                    picture.color = new Color(.92f, .92f, 1f, .42f);
                    WorldGlow.With(picture, System.Array.Empty<WorldGlow.Lamp>());
                }
                var frames = PawArt.Frames(house.Art);
                if (frames.Length > 1) houses.Add(new House { Picture = picture, Frames = frames, Kind = house.Art, Next = 2f + i * 1.3f % 7f, Beat = i * .9f });
                if (house.Art == "ph_loaf") chimney = house.At + new Vector2(4.1f, 5.5f);
            }
            foreach (var thing in PawMap.Laid)
            {
                var picture = Raise(thing);
                if (thing.Art == "pp_harborbell") harborBell = picture;
                if (thing.Art == "pt_teapot") WorldFlow.Pour(picture, 42f, 120f, 22f, WorldStream.Gentle * .9f);
            }
            Meadow();
            foreach (var thing in PawMap.Afloat) afloat.Add((PawArt.Stand(root, thing.Art, thing.At, WorldArt.Standing, thing.Speed).transform, thing.At, thing.At.x * 1.3f + thing.At.y));
            for (int i = 0; i < posts.Length; i++) posts[i] = Raise(new PearlThing(i == 8 ? "pp_post9" : "pp_post", PawMap.Posts[i].x, PawMap.Posts[i].y));
            PawArt.Stand(root, "pp_sand", PawMap.Yard, WorldArt.Path);
            foreach (var at in PawMap.Paws) paws.Add((PawArt.Put(root, "Paw", PawArt.Get("pp_paw"), at, WorldArt.Path), at, 0f));
            for (int i = 0; i < PawMap.Strings.Length; i++) PawArt.Stand(root, "pp_string" + i, PawMap.Strings[i].From, WorldArt.Standing + 1, 1.3f);
            boat = PawArt.Stand(root, "pp_boat", PawMap.Boat, WorldArt.Standing, 1.1f);
            Big = PawArt.Put(root, "BigPrint", PawArt.Get("pp_big"), PawMap.Drowned, WorldArt.Path);
            Shop = PawArt.Put(root, "Shop", PawArt.Get("pp_shop"), PawMap.ShopCrate, WorldArt.Standing);
            PawArt.Put(root, "Chair", PawArt.Get("pp_chair"), PawMap.Bowl + new Vector2(-.9f, .2f), WorldArt.Standing);
            PawArt.Put(root, "Bowl", PawArt.Get("pp_bowl"), PawMap.Bowl, WorldArt.Standing);
            // The moon lies in the arms of the island that has its shape.
            string face = "pp_moonwater" + PawRules.Moon(log.crossingsDone);
            moon = PawArt.Put(root, "MoonOnTheWater", PawArt.Get(face), PawMap.MoonOnWater, WorldArt.Path + 1);
            WorldGlow.With(moon, PawArt.Lamps(face));
            spout = PawMap.Houses[3].At + new Vector2(3.9f, 7.3f);
            for (int i = 0; i < 5; i++) smoke.Add(PawArt.Put(root, "Smoke", PlumLights.Haze, chimney, WorldArt.Standing + 2));
            steam = PawArt.Put(root, "Steam", PlumLights.Haze, spout, WorldArt.Standing + 2);
            steam.enabled = PawRules.KitchenOpen(air);
            if (!PawRules.KitchenOpen(air))
                foreach (var house in houses) if (house.Kind == "ph_kitchen") (house.Picture.sprite, house.Open) = (house.Frames[1], true);
            Mist(log, air);
        }

        // Grass and flowers high enough to show from where the wind comes, wherever nothing else stands.
        private void Meadow()
        {
            var dice = new System.Random(41);
            for (int i = 0, set = 0; i < 1500 && set < 150; i++)
            {
                var at = new Vector2(-36f + 76f * (float)dice.NextDouble(), -34f + 68f * (float)dice.NextDouble());
                int kind = dice.Next(6), look = dice.Next(4);
                if (PawMap.Under(at) != PawUnder.Grass || !PawGround.Open(at, .5f)) continue;
                var tuft = WorldArt.Place(root, "Meadow" + set, kind == 0 ? "flowers" + look : kind == 1 ? "fern" : "tallgrass", at);
                if (!tuft) continue;
                tuft.color = leaves;
                set++;
            }
        }

        // ---- standing things ---------------------------------------------------------------------------------------------------------------

        private SpriteRenderer Raise(PearlThing thing)
        {
            bool flat = thing.Art.StartsWith("pt_flat", System.StringComparison.Ordinal) || thing.Art is "pw_sandbox" or "pw_picnic";
            var picture = PawArt.Stand(root, thing.Art, thing.At, flat ? WorldArt.Path : WorldArt.Standing, thing.Art.StartsWith("pp_yarn", System.StringComparison.Ordinal) ? 1.6f : thing.Art == "pp_bench" ? .7f : thing.Speed);
            if (PawArt.Grows(thing.Art)) picture.color = leaves;
            var edges = PawGround.Of(thing.Art);
            if (!flat && edges.Count > 0)
            {
                picture.gameObject.tag = WorldMovementTagDefinitions.Solid;
                var lines = new List<Vector2[]>();
                foreach (var one in edges) lines.Add(one.Points);
                Hard(picture.gameObject, lines);
            }
            if (picture.sprite && Behind(thing, picture.sprite.bounds, edges) is { } behind) Talls.Add(new Tall(picture, behind));
            return picture;
        }

        // Where somebody's feet are while the upper part of a picture hides them. A post hides nobody.
        private static Rect? Behind(PearlThing thing, Bounds picture, IReadOnlyList<SolidEdge> edges)
        {
            float hard = 0f;
            foreach (var edge in edges) hard = Mathf.Max(hard, edge.Room.yMax);
            float to = picture.max.y - .6f, side = picture.extents.x - .4f;
            if (side < .7f || to - hard < 1.2f) return null;
            return Rect.MinMaxRect(thing.At.x + picture.center.x - side, thing.At.y + hard, thing.At.x + picture.center.x + side, thing.At.y + to);
        }

        // Drawn where feet are; the hero is stopped by their own place, which is higher.
        private static void Hard(GameObject node, IReadOnlyList<Vector2[]> lines)
        {
            var wall = node.AddComponent<PolygonCollider2D>();
            wall.pathCount = lines.Count;
            for (int i = 0; i < lines.Count; i++) wall.SetPath(i, lines[i]);
            wall.offset = Vector2.up * PawGround.Lift;
        }

        // ---- the mist -----------------------------------------------------------------------------------------------------------------------

        public static Color MistOf(PawAir air) => air switch { PawAir.Silver => new Color(.93f, .96f, 1f), PawAir.Plain => new Color(.88f, .85f, .98f), PawAir.Grey => new Color(.66f, .66f, .74f), _ => new Color(.42f, .38f, .42f) };

        private void Mist(PawLog log, PawAir air)
        {
            var dice = new System.Random(41);
            float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();
            float thick = log.ending == PawEnding.Break ? .45f : air switch { PawAir.Silver => .8f, PawAir.Plain => 1f, PawAir.Grey => 1.15f, _ => 1.3f };
            for (int i = 0; i < Banks + Front; i++)
            {
                bool front = i >= Banks;
                var land = PawMap.Painted;
                var one = new Bank { At = new Vector2(Between(land.xMin, land.xMax), Between(land.yMin, land.yMax)), Pace = Between(.12f, .5f), Thick = (front ? .10f : Between(.16f, .30f)) * thick, Beat = Between(0f, 9f) };
                one.Picture = PawArt.Put(root, "Mist", PlumLights.Haze, one.At, front ? WorldArt.Standing + 3 : MistLow);
                one.Picture.transform.localScale = new Vector3(Between(7f, 14f), Between(1.6f, 3.2f), 1f);
                mist.Add(one);
            }
            Tint(MistOf(air));
        }

        private Color tone;
        private void Tint(Color to) => tone = to;

        // ---- what moves ---------------------------------------------------------------------------------------------------------------------

        /// <summary>One of the nine posts swings its bell. The ninth one only creaks.</summary>
        public void Ring(int post)
        {
            if ((uint)post < 9) rung[post] = 1.2f;
        }

        public void RingHarbor() => bellRings = 2.2f;

        public void Step(float dt, float beat, Vector2 feet, Vector2 other)
        {
            foreach (var house in houses) Live(house, dt, beat);
            for (int i = 0; i < 9; i++)
            {
                if (rung[i] <= 0f || i == 8) continue;
                rung[i] -= dt;
                posts[i].sprite = PawArt.Get("pp_post-" + (rung[i] <= 0f ? 0 : 1 + (int)(rung[i] * 7f) % 2));
            }
            if (bellRings > 0f)
            {
                bellRings -= dt;
                harborBell.sprite = PawArt.Get("pp_harborbell-" + (bellRings <= 0f ? 0 : 1 + (int)(bellRings * 6f) % 2));
            }
            for (int i = 0; i < paws.Count; i++)
            {
                var (picture, at, lit) = paws[i];
                bool on = ((at - feet) * new Vector2(1f, 1.4f)).sqrMagnitude < .5f || ((at - other) * new Vector2(1f, 1.4f)).sqrMagnitude < .5f;
                float now = on ? 1f : Mathf.MoveTowards(lit, 0f, dt * .55f);
                if (now == lit) continue;
                bool shines = now > .35f;
                if (shines != lit > .35f)
                {
                    picture.sprite = PawArt.Get(shines ? "pp_pawlit" : "pp_paw");
                    WorldGlow.With(picture, shines ? PawArt.Lamps("pp_pawlit") : System.Array.Empty<WorldGlow.Lamp>());
                }
                paws[i] = (picture, at, now);
            }
            for (int i = 0; i < smoke.Count; i++) Puff(smoke[i], chimney, Mathf.Repeat(beat * .22f + i / (float)smoke.Count, 1f), i, .34f);
            if (steam.enabled) Puff(steam, spout, Mathf.Repeat(beat * .4f, 1f), 3, .4f);
            foreach (var one in mist)
            {
                one.At.x += one.Pace * dt;
                if (one.At.x > PawMap.Painted.xMax + 8f) one.At.x = PawMap.Painted.xMin - 8f;
                one.Picture.transform.localPosition = one.At + Vector2.up * (.16f * Mathf.Sin(beat * .5f + one.Beat));
                one.Picture.color = new Color(tone.r, tone.g, tone.b, one.Thick * (.8f + .2f * Mathf.Sin(beat * .3f + one.Beat)));
            }
            foreach (var (node, at, phase) in afloat) node.localPosition = at + Vector2.up * (Mathf.Round(Mathf.Sin(beat * .9f + phase) * 1.6f) / 24f);
            moon.transform.localPosition = PawMap.MoonOnWater + new Vector2(Mathf.Round(Mathf.Sin(beat * .5f) * 2f), Mathf.Round(Mathf.Sin(beat * .8f) * 1.4f)) / 24f;
            moon.color = new Color(1f, 1f, 1f, .84f + .08f * Mathf.Sin(beat * .7f));
        }

        private static void Puff(SpriteRenderer one, Vector2 from, float k, int i, float thick)
        {
            one.transform.localPosition = from + new Vector2(.5f * Mathf.Sin(k * 4f + i) + k * .7f, k * 2.6f);
            one.transform.localScale = Vector3.one * (.5f + k * 1.1f);
            one.color = new Color(.96f, .94f, 1f, thick * Mathf.Sin(Mathf.PI * Mathf.Clamp01(k)));
        }

        private static void Live(House house, float dt, float beat)
        {
            string kind = house.Kind;
            if (kind == "ph_kitchen") return;
            if (kind.StartsWith("ph_boat", System.StringComparison.Ordinal))
            {
                // Somebody sleeps below: the whole boat goes up a little and down a little.
                house.Picture.sprite = house.Frames[Mathf.Sin(beat * 1.5f + house.Beat) > .1f ? 1 : 0];
                return;
            }
            if ((house.Next -= dt) > 0f) return;
            int at = System.Array.IndexOf(house.Frames, house.Picture.sprite);
            if (kind == "ph_box")
            {
                house.Open = !house.Open;
                (house.Picture.sprite, house.Next) = (house.Frames[house.Open ? 1 : 0], house.Open ? 2.6f : 7f + house.Beat % 3f);
            }
            else if (kind == "ph_condo") (house.Picture.sprite, house.Next) = (house.Frames[(at + 1) % house.Frames.Length], 2.2f);
            else if (at == 0) (house.Picture.sprite, house.Next, house.Open) = (house.Frames[1], .07f, true);
            else if (at == 1 && house.Open) (house.Picture.sprite, house.Next, house.Open) = (house.Frames[2], .14f, false);
            else if (at == 2) (house.Picture.sprite, house.Next) = (house.Frames[1], .07f);
            else (house.Picture.sprite, house.Next) = (house.Frames[0], 3f + Mathf.Repeat(house.Beat + beat, 5f));
        }

        /// <summary>A house blinks at whoever knocks.</summary>
        public void Blink(int which)
        {
            string art = PawMap.Houses[which].Art;
            foreach (var house in houses) if (house.Picture.transform.localPosition == (Vector3)PawMap.Houses[which].At && house.Kind == art) house.Next = 0f;
        }
    }
}
