using System;
using System.Collections.Generic;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// One of the rooms that lie apart from the streets, high above the town: the cats' houses from inside, and the three rooms of the dream. The painter of
    /// the rooms (Doc/Dev/PixelArt/paw_inside.py) writes down what stands in them, so what is painted and what stops a foot are the same.
    /// </summary>
    public sealed class PawRoom
    {
        public readonly string Name, Picture;
        public readonly Rect View;
        private Rect floor;
        private readonly List<Rect> things = new();
        private readonly List<(Vector2 At, string How)> cats = new();
        private readonly List<(Vector2 At, bool Flame)> fires = new();
        private GameObject built;

        public PawRoom(string name, string picture, Vector2 middle, Rect floor = default)
        {
            (Name, Picture) = (name, picture);
            View = new Rect(middle - new Vector2(8f, 4.5f), new Vector2(16f, 9f));
            this.floor = new Rect(middle + floor.min, floor.size);
        }

        public Vector2 Middle => View.center;
        public Vector2 Door => new(floor.center.x, floor.yMin + .5f);
        /// <summary>Where one stands after coming in: a step from the door, so that E is for the room and not for the way out.</summary>
        public Vector2 Inwards => Floor(Door + Vector2.up * 1.1f, .3f) ? Door + Vector2.up * 1.1f : Door + Vector2.up * .3f;
        public Rect Ground => floor;
        /// <summary>What is worth a closer look, if anything is.</summary>
        public Vector2? Closer { get; private set; }
        public bool Warm => fires.Count > 0;
        public IReadOnlyList<(Vector2 At, string How)> Cats => cats;

        /// <summary>One row of the painter's list.</summary>
        internal void Learn(string[] row)
        {
            float N(int i) => float.Parse(row[i], System.Globalization.CultureInfo.InvariantCulture);
            Rect Box(int i) => new(Middle.x + N(i), Middle.y + N(i + 1), N(i + 2), N(i + 3));
            Vector2 at = Middle + new Vector2(N(row[0] == "room" ? 2 : 1), N(row[0] == "room" ? 3 : 2));
            switch (row[0])
            {
                case "room": floor = Box(2); break;
                case "hard": things.Add(Box(1)); break;
                case "cat": cats.Add((at, row[3])); break;
                case "look": Closer = at; break;
                case "fire": fires.Add((at, row[3] == "1")); break;
            }
        }

        public bool Floor(Vector2 at, float margin)
        {
            if (at.x < floor.xMin + margin || at.x > floor.xMax - margin || at.y < floor.yMin + margin * .5f || at.y > floor.yMax - margin * .5f) return false;
            foreach (var one in things) if (at.x > one.xMin - margin && at.x < one.xMax + margin && at.y > one.yMin - margin * .5f && at.y < one.yMax + margin * .5f) return false;
            return true;
        }

        /// <summary>The picture of the room, its walls and what stands in it, the first time somebody comes in.</summary>
        public void Open(Transform town)
        {
            if (built) return;
            built = new GameObject("Room_" + Name);
            built.transform.SetParent(town, false);
            var root = built.transform;
            var sheet = Resources.Load<Texture2D>("PixelArt/" + Picture);
            if (sheet) PawArt.Put(root, Picture, Sprite.Create(sheet, new Rect(0, 0, sheet.width, sheet.height), Vector2.one * .5f, WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect), Middle, WorldArt.Ground);
            void Side(Rect room)
            {
                var wall = new GameObject("Side") { tag = WorldMovementTagDefinitions.Solid };
                wall.transform.SetParent(root, false);
                wall.transform.localPosition = room.center + Vector2.up * PawGround.Lift;
                WorldArt.Block(wall, room.size, Vector2.zero);
            }
            Side(Rect.MinMaxRect(floor.xMin - 3f, floor.yMax, floor.xMax + 3f, floor.yMax + 2f));
            Side(Rect.MinMaxRect(floor.xMin - 3f, floor.yMin - 2f, floor.xMax + 3f, floor.yMin));
            Side(Rect.MinMaxRect(floor.xMin - 2f, floor.yMin, floor.xMin, floor.yMax));
            Side(Rect.MinMaxRect(floor.xMax, floor.yMin, floor.xMax + 2f, floor.yMax));
            foreach (var one in things) Side(one);
            foreach (var (at, flame) in fires) PawFire.Light(root, at, flame);
            int first = TownFolk.StableHash(Name);
            for (int i = 0; i < cats.Count; i++)
            {
                var (at, how) = cats[i];
                int look = (first + i * 5) % PawStrays.Looks;
                PawArt.Stand(root, "pc_s" + look + "_" + how, at, WorldArt.Standing, how == "groom" ? 3f : how == "sleep" ? .7f : .6f);
                SeaSpot.Put(root, "Pet" + i, at, PawWords.Pet, 1.6f, 6, () => !PawHarbor.Live.Telling, () => PawStrays.Purr(look, at), .5f);
            }
            if (Closer is { } closer && PawWords.Has("look_" + Name))
                SeaSpot.Put(root, "Look", closer, PawWords.Look, 1.6f, 12, () => !PawHarbor.Live.Telling, () => PawHarbor.Live.Hud.Sound(PawWords.Told("look_" + Name), 5f), 1.2f);
        }
    }

    /// <summary>A fire in a hearth: its light goes up and down, and where the painter left room for it a flame moves in it.</summary>
    public sealed class PawFire : MonoBehaviour
    {
        private SpriteRenderer glow;
        private float phase;

        public static void Light(Transform room, Vector2 at, bool flame)
        {
            if (flame) PawArt.Stand(room, "pp_fire", at, WorldArt.Path, 8f);
            var picture = PawArt.Put(room, "Firelight", PlumLights.Haze, at + Vector2.up * .3f, WorldArt.Flat);
            var fire = picture.gameObject.AddComponent<PawFire>();
            (fire.glow, fire.phase) = (picture, at.x * .7f);
        }

        private void Update()
        {
            float beat = PawHarbor.Beat + phase, k = .5f + .28f * Mathf.Sin(beat * 7.3f) + .22f * Mathf.Sin(beat * 12.7f + 1f);
            glow.color = new Color(1f, .62f, .24f, .20f + .10f * k);
            glow.transform.localScale = new Vector3(5.6f + .3f * k, 4.2f + .3f * k, 1f);
        }
    }

    public static class PawRooms
    {
        public const string File = "PixelArt/PawRooms";
        private const float Apart = 26f, Up = 14f;
        private const int Row = 7;

        private static Dictionary<string, PawRoom> houses;

        public static readonly PawRoom[] Dream =
        {
            new("dream0", "Paw_Room1", new Vector2(60f, 72f), new Rect(-7.4f, -3.6f, 14.8f, 3.6f)),
            new("dream1", "Paw_Room2", new Vector2(90f, 72f), new Rect(-7.4f, -4.1f, 14.8f, 7f)),
            new("dream2", "Paw_Room3", new Vector2(120f, 72f), new Rect(-7.4f, -3.6f, 14.8f, 3.4f)),
        };

        /// <summary>The rooms of the houses by their names, as the painter wrote them down.</summary>
        public static IReadOnlyDictionary<string, PawRoom> Houses
        {
            get
            {
                if (houses != null) return houses;
                var all = new Dictionary<string, PawRoom>(StringComparer.Ordinal);
                var text = Resources.Load<TextAsset>(File);
                PawRoom room = null;
                foreach (string line in (text ? text.text : "").Split('\n'))
                {
                    var row = line.Trim().Split(' ');
                    if (row.Length < 3) continue;
                    if (row[0] == "room") all[row[1]] = room = new PawRoom(row[1], "Paw_In_" + row[1], new Vector2(-Apart * (all.Count % Row), 72f + Up * (all.Count / Row)));
                    room?.Learn(row);
                }
                return houses = all;
            }
        }

        public static PawRoom For(string name) => name != null && Houses.TryGetValue(name, out var room) ? room : null;

        /// <summary>The Tally House: the table with the book in the middle, the shelves along the wall, the cupboard with the drawer on the right.</summary>
        public static PawRoom Tally => For("tally");

        public static IEnumerable<PawRoom> All
        {
            get
            {
                foreach (var one in Houses.Values) yield return one;
                foreach (var one in Dream) yield return one;
            }
        }

        public static Vector2 Register => Tally.Middle + new Vector2(0f, -1.7f);
        public static Vector2 Drawer => Tally.Middle + new Vector2(5.3f, -.1f);
        public static Vector2 Keeper => Tally.Middle + new Vector2(-3f, -1.1f);

        /// <summary>The room a place lies in, or null in the streets.</summary>
        public static PawRoom Of(Vector2 at)
        {
            if (at.y < 60f) return null;
            foreach (var one in All) if (one.View.Contains(at)) return one;
            return null;
        }
    }
}
