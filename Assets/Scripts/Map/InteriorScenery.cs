using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Back walls and fittings for the rooms built at run time: shops, the hero's house and the barn. A room is recognised
    /// by its north wall and measured from it, so rooms of any size are fitted out the same way. By day the sun lies on the
    /// floor; after dark it is gone and the windows show the night.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteriorScenery : MonoBehaviour
    {
        public const string FittingsName = "Fittings";
        public const string RowsPath = "Data/RoomFittings";
        private const string OwnCounter = "NolandShop_Counter", Counter = "Till", Flames = "r_flames";
        private const float CheckSeconds = .2f;
        private const float WallHeight = 2.5f;

        /// <summary>One thing standing in a room: from the middle of the foot of its back wall, in units. Without a foot it blocks nobody.</summary>
        public readonly struct Fitting
        {
            public readonly string Name, Picture;
            public readonly Vector2 At, Foot;
            public Fitting(string name, string picture, Vector2 at, Vector2 foot) { Name = name; Picture = picture; At = at; Foot = foot; }
        }

        private static readonly Color Around = new(.055f, .035f, .045f);
        private static Dictionary<string, List<Fitting>> rows;
        private static readonly List<(SpriteRenderer Sun, SpriteRenderer Night)> views = new();
        private static Sprite plain;

        private float nextCheck;
        private Environment.GameClock clock;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (WorldArt.Atlas == null || FindFirstObjectByType<InteriorScenery>()) return;
            var host = new GameObject(nameof(InteriorScenery));
            DontDestroyOnLoad(host);
            host.AddComponent<InteriorScenery>();
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + CheckSeconds;
            FitOut("ShopInteriorRoot", "InteriorBoundary/Wall_North", Shop);
            FitOut("HouseInterior_Runtime", "RoomBounds_N", Home);
            FitOut("BarnPenInteriorVisual", "BarnPenBorder_N", Barn);
            if (views.Count == 0) return;
            if (!clock) clock = FindFirstObjectByType<Environment.GameClock>();
            Light(clock ? clock.Hour + clock.Minute / 60f : 12f);
        }

        /// <summary>Lets the sun into the rooms, or the night into their windows.</summary>
        public static void Light(float hour)
        {
            float dark = WorldMood.DarknessAt(hour);
            for (int i = views.Count - 1; i >= 0; i--)
            {
                (SpriteRenderer sun, SpriteRenderer night) = views[i];
                if (!sun && !night) { views.RemoveAt(i); continue; }
                if (sun) sun.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - dark * 1.6f));
                if (night) night.color = new Color(1f, 1f, 1f, dark);
            }
        }

        /// <summary>The painted room of a shop scene. A shop without one of its own borrows the builder's.</summary>
        public static string RoomOf(string sceneName)
        {
            string shop = sceneName.Substring(sceneName.LastIndexOf('_') + 1);
            return WorldArt.Has("room_" + shop + "_wall") ? shop : "Building";
        }

        /// <summary>What stands in a room (Data/RoomFittings).</summary>
        public static IReadOnlyList<Fitting> FittingsOf(string room)
        {
            rows ??= Read(Resources.Load<TextAsset>(RowsPath)?.text);
            return rows.TryGetValue(room, out var own) ? own : System.Array.Empty<Fitting>();
        }

        /// <summary>room,name,picture,x,y,width,depth</summary>
        public static Dictionary<string, List<Fitting>> Read(string csv)
        {
            var known = new Dictionary<string, List<Fitting>>(System.StringComparer.Ordinal);
            string[] lines = (csv ?? string.Empty).Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string[] part = lines[i].Trim().Split(',');
                if (part.Length != 7) continue;
                float Number(int at) => float.Parse(part[at], System.Globalization.CultureInfo.InvariantCulture);
                if (!known.TryGetValue(part[0], out var own)) known[part[0]] = own = new List<Fitting>();
                own.Add(new Fitting(part[1], part[2], new Vector2(Number(3), Number(4)), new Vector2(Number(5), Number(6))));
            }
            return known;
        }

        private static void FitOut(string rootName, string wallPath, System.Action<Transform, Rect> fit)
        {
            Transform root = GameObject.Find(rootName)?.transform;
            if (!root || root.Find(FittingsName)) return;
            Transform wall = root.Find(wallPath);
            if (!wall || !wall.TryGetComponent<SpriteRenderer>(out var line) || !line.sprite) return;
            Transform fittings = new GameObject(FittingsName).transform;
            fittings.SetParent(root, false);
            Bounds b = line.bounds;
            fit(fittings, new Rect(b.min.x, b.min.y, b.size.x, WallHeight));
        }

        private static void Shop(Transform room, Rect wall) => Dress(room, wall, RoomOf(room.gameObject.scene.name), WorldArt.Path);

        private static void Home(Transform room, Rect wall)
        {
            if (room.parent.Find("Floor") is not { } floor) return;
            Dress(room, wall, HomeFor(floor.lossyScale.x), WorldArt.Ground);
            // The bed, the wardrobe and the mat at the door are plain to see now.
            foreach (TextMesh words in room.parent.GetComponentsInChildren<TextMesh>())
                if (words.name == "Label") words.gameObject.SetActive(false);
            House.HouseCorgi.Settle(room, new Rect(floor.position - floor.lossyScale * .5f, floor.lossyScale));
        }

        /// <summary>The house whose painted floor is as wide as this one.</summary>
        public static string HomeFor(float width)
        {
            string best = "Home1";
            float off = float.MaxValue;
            for (int i = 1; WorldArt.Get("room_Home" + i + "_floor") is { } floor; i++)
            {
                float by = Mathf.Abs(floor.rect.width / WorldArt.PixelsPerUnit - width);
                if (by < off) (best, off) = ("Home" + i, by);
            }
            return best;
        }

        // The five parts of a room share one point, the middle of the foot of its back wall. The floor of a house lies lower than
        // that of a shop, under the boards and wallpaper the hero may lay on it.
        private static void Dress(Transform room, Rect wall, string id, int floorOrder)
        {
            var foot = new Vector2(wall.center.x, wall.yMin);
            Darken(room, foot);
            foreach (string part in new[] { "floor", "left", "right", "sill", "wall" })
                WorldArt.Place(room, part == "wall" ? "BackWall" : "Room_" + part, "room_" + id + "_" + part, foot, part == "floor" ? floorOrder : WorldArt.Flat + 1);
            SpriteRenderer sun = WorldArt.Place(room, "Sunlight", "room_" + id + "_sun", foot, WorldArt.Flat), night = WorldArt.Place(room, "NightView", "room_" + id + "_night", foot, WorldArt.Flat + 2);
            if (sun || night) views.Add((sun, night));
            // Noland has his own counter in the middle of the room.
            bool ownCounter = room.parent.Find(OwnCounter);
            foreach (Fitting one in FittingsOf(id))
            {
                if (ownCounter && one.Name == Counter) continue;
                if (one.Foot.x > 0f) WorldScenery.Plant(room, one.Name, one.Picture, foot + one.At, one.Foot);
                else WorldArtLoop.Play(WorldArt.Place(room, one.Name, one.Picture, foot + one.At, WorldArt.Flat + 2), one.Picture, one.Picture == Flames ? 9f : 6f, one.At.x);
            }
        }

        // Round the walls there is nothing but dusk.
        private static void Darken(Transform room, Vector2 middle)
        {
            if (!plain) plain = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
            var dusk = new GameObject("Dusk").AddComponent<SpriteRenderer>();
            dusk.transform.SetParent(room, false);
            dusk.transform.position = middle;
            dusk.transform.localScale = new Vector3(90f, 90f, 1f);
            dusk.sprite = plain;
            dusk.color = Around;
            dusk.sortingOrder = WorldArt.Ground - 5;
        }

        private static void Barn(Transform room, Rect wall)
        {
            // The painted room takes the place of the plain floor and the beams round it.
            if (WorldArt.Has("room_Barn_floor"))
                foreach (SpriteRenderer plainOne in room.parent.GetComponentsInChildren<SpriteRenderer>())
                    if (plainOne.name.StartsWith("BarnPen")) plainOne.enabled = false;
            Dress(room, wall, "Barn", WorldArt.Path);
        }
    }
}
