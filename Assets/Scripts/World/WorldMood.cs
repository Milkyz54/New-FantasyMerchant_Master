using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The light over a whole scene: the colour of the hour, the dark corners of the picture and what drifts in the air.
    /// It only draws; the clock and every rule stay as they are.
    /// </summary>
    // Fit the tint and weather after CameraFollow2D (500) and the sea and town cameras (510).
    [DefaultExecutionOrder(520)]
    [DisallowMultipleComponent]
    public sealed class WorldMood : MonoBehaviour
    {
        public const int Order = 400;
        private const int Motes = 34;

        public enum Place { None, Outdoors, Indoors, Dungeon, Deep, Harbor }

        private static readonly (float hour, Color tint)[] Day =
        {
            (0f, new Color(.36f, .42f, .70f)), (4.5f, new Color(.40f, .45f, .72f)), (6f, new Color(.92f, .82f, .80f)), (7.5f, new Color(1f, .95f, .86f)), (11f, new Color(1f, 1f, .95f)),
            (15f, new Color(1f, .98f, .90f)), (17f, new Color(1f, .87f, .70f)), (18.5f, new Color(.93f, .66f, .58f)), (20f, new Color(.52f, .50f, .76f)), (21.5f, new Color(.38f, .43f, .71f)), (24f, new Color(.36f, .42f, .70f)),
        };

        private sealed class Mote { public SpriteRenderer dot; public Vector2 at, drift; public float age, life, size; }

        private static WorldMood live;
        private readonly List<Mote> motes = new();
        private readonly System.Random dice = new(7);
        private SpriteRenderer veil;
        private Place place;
        private Camera seen;
        private GameClock clock;
        private WorldWeather weather;
        private float nextLook;

        /// <summary>0 in full daylight, 1 at night and underground.</summary>
        public static float Darkness { get; private set; }

        public static Place Of(string scene) => scene switch
        {
            "Main" or "CityIndoor" or "ForestZone" or "LakeZone" or "OpenSea" or Plumhollow.PlumTown.Scene => Place.Outdoors,
            "Dungeon" => Place.Dungeon,
            "Barn" => Place.Indoors,
            Pearlmere.PearlCity.Scene => Place.Deep,
            Pawprint.PawHarbor.Scene => Place.Harbor,
            _ => scene != null && scene.StartsWith("ShopInterior_", System.StringComparison.Ordinal) ? Place.Indoors : Place.None,
        };

        public static Color TintAt(float hour)
        {
            hour = Mathf.Repeat(hour, 24f);
            for (int i = 1; i < Day.Length; i++)
                if (hour <= Day[i].hour) return Color.Lerp(Day[i - 1].tint, Day[i].tint, Mathf.InverseLerp(Day[i - 1].hour, Day[i].hour, hour));
            return Day[0].tint;
        }

        public static float DarknessAt(float hour) => Mathf.InverseLerp(.93f, .55f, TintAt(hour).grayscale);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            if (live) return;
            live = new GameObject("WorldMood").AddComponent<WorldMood>();
            DontDestroyOnLoad(live.gameObject);
        }

        private void Awake()
        {
            var shader = Resources.Load<Shader>("PixelArt/WorldTint");
            if (!shader || !shader.isSupported) { enabled = false; return; }
            veil = new GameObject("Veil").AddComponent<SpriteRenderer>();
            veil.transform.SetParent(transform, false);
            veil.sharedMaterial = new Material(shader) { name = "WorldTint" };
            veil.sprite = Corners(160, 90);
            veil.sortingOrder = Order;
        }

        private void LateUpdate()
        {
            if (!seen || !seen.isActiveAndEnabled) seen = Camera.main;
            Frame(seen, false);
        }

        /// <summary>Fits the light to what a camera sees.</summary>
        public void Frame(Camera cam, bool atOnce)
        {
            place = Of(SceneManager.GetActiveScene().name);
            // The house is built inside the home scene, so the scene's name alone would put the sky over its rooms.
            if (place == Place.Outdoors && HouseInteriorManager.Instance && HouseInteriorManager.Instance.IsInsideHouse) place = Place.Indoors;
            bool shown = place != Place.None && cam && cam.orthographic && veil;
            if (veil) veil.enabled = shown;
            if (!shown)
            {
                Darkness = 0f;
                if (weather) weather.Step(default, false, 0f);
                foreach (Mote m in motes) m.dot.enabled = false;
                return;
            }
            if (!clock && Time.unscaledTime >= nextLook)
            {
                clock = FindFirstObjectByType<GameClock>();
                nextLook = Time.unscaledTime + 1f;
            }
            float hour = clock ? clock.Hour + clock.Minute / 60f : 12f;
            Color tint = place switch
            {
                Place.Outdoors => TintAt(hour),
                Place.Indoors => Color.Lerp(new Color(1f, .95f, .86f), new Color(.88f, .74f, .66f), DarknessAt(hour)),
                Place.Deep => Pearlmere.PearlCity.Tint(hour) * Pearlmere.PearlCity.Murk,
                Place.Harbor => Pawprint.PawHarbor.Tint(hour),
                _ => DungeonFloorScenery.Tint,
            };
            Darkness = place == Place.Dungeon ? .85f : place == Place.Deep ? Pearlmere.PearlCity.Dark(hour) : place == Place.Harbor ? Pawprint.PawHarbor.Dark(hour) : place == Place.Indoors ? .35f + .5f * DarknessAt(hour) : DarknessAt(hour);
            var view = new Vector2(cam.orthographicSize * 2f * cam.aspect, cam.orthographicSize * 2f);
            Vector3 middle = cam.transform.position;
            var sight = new Rect((Vector2)middle - view * .5f, view);
            if (!weather) weather = gameObject.AddComponent<WorldWeather>();
            WorldWeather.Look? own = place == Place.Harbor ? Pawprint.PawSky.Tonight : null;
            weather.Step(sight, place == Place.Outdoors || own.HasValue, own.HasValue ? 1f - .6f * Darkness : 1f - DarknessAt(hour), atOnce, own);
            if (place == Place.Outdoors || own.HasValue)
            {
                tint *= weather.Tint;
                if (Plumhollow.PlumTown.Live) tint *= Plumhollow.PlumTown.Live.Smog;
                Darkness = Mathf.Clamp01(Darkness + weather.Dark);
            }
            veil.color = tint;
            Lay(middle, view);
            Drift(sight);
        }

        private void Lay(Vector2 middle, Vector2 view)
        {
            veil.transform.position = middle;
            Vector2 own = veil.sprite.bounds.size;
            veil.transform.localScale = new Vector3(view.x / own.x * 1.01f, view.y / own.y * 1.01f, 1f);
        }

        /// <summary>Takes the light along with a view that glided on after it was laid: the light alone, so that the rain does not begin anew.</summary>
        public static void Cover(Camera cam)
        {
            if (live && live.veil && live.veil.enabled) live.Lay(cam.transform.position, new Vector2(cam.orthographicSize * 2f * cam.aspect, cam.orthographicSize * 2f));
        }

        public static void FrameFor(Camera cam)
        {
            if (!live) return;
            live.seen = cam;
            live.Frame(cam, true);
        }

        private float Between(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());

        // Pollen by day, fireflies after dark, sparks underground, dust indoors, small bubbles in the deep.
        private void Drift(Rect view)
        {
            Material light = WorldGlow.Shining;
            if (!light) return;
            while (motes.Count < Motes)
            {
                var dot = new GameObject("Mote").AddComponent<SpriteRenderer>();
                dot.transform.SetParent(transform, false);
                dot.sharedMaterial = light;
                dot.sprite = Dot();
                dot.sortingOrder = Order + 20;
                motes.Add(new Mote { dot = dot, age = 1f, life = 0f });
            }
            for (int i = 0; i < motes.Count; i++)
            {
                Mote m = motes[i];
                m.age += Time.deltaTime;
                if (m.age >= m.life || !view.Contains(m.at))
                {
                    m.at = new Vector2(Between(view.xMin, view.xMax), Between(view.yMin, view.yMax));
                    m.life = Between(3f, 8f);
                    m.age = Between(0f, m.life * .5f);
                    m.size = i % 4 == 0 ? 2f : 1f;
                    m.drift = place == Place.Deep ? new Vector2(Between(-.1f, .1f), Between(.35f, .9f)) : place == Place.Dungeon ? new Vector2(Between(-.2f, .2f), Between(.3f, .9f) * DungeonFloorScenery.Rise) : new Vector2(Between(-.45f, .15f), Between(-.16f, .12f));
                }
                m.at += (m.drift + new Vector2(Mathf.Sin(m.age * 1.7f + i), Mathf.Cos(m.age * 1.3f + i)) * .18f) * Time.deltaTime;
                float fade = Mathf.Sin(Mathf.PI * Mathf.Clamp01(m.age / m.life));
                bool night = Darkness > .5f;
                Color tone = place == Place.Deep ? new Color(.66f, 1f, .96f) : place == Place.Dungeon ? DungeonFloorScenery.Spark : place == Place.Indoors ? new Color(1f, .85f, .6f) : place == Place.Harbor && WorldWeather.Winter > .5f ? new Color(.86f, .95f, 1f) : night ? new Color(.78f, 1f, .35f) : new Color(1f, .95f, .70f);
                float blink = night && place == Place.Outdoors ? Mathf.Clamp01(Mathf.Sin(m.age * 3f + i) + .35f) : 1f;
                tone.a = (weather ? 1f - Mathf.Max(weather.Now.rain, weather.Now.snow) : 1f) * fade * blink * (place == Place.Indoors ? .22f : place == Place.Deep ? .5f : place == Place.Dungeon ? .85f : night ? .95f : .42f);
                m.dot.enabled = true;
                m.dot.color = tone;
                m.dot.transform.localScale = Vector3.one * m.size;
                // On the picture's own pixel grid.
                m.dot.transform.position = new Vector3(Mathf.Round(m.at.x * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit, Mathf.Round(m.at.y * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit, 0f);
            }
        }

        private static Sprite dot;

        private static Sprite Dot()
        {
            if (dot) return dot;
            var tex = new Texture2D(5, 5, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, name = "Mote" };
            for (int y = 0; y < 5; y++)
                for (int x = 0; x < 5; x++)
                {
                    int d = Mathf.Abs(x - 2) + Mathf.Abs(y - 2);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, d == 0 ? 1f : d == 1 ? .34f : d == 2 ? .10f : 0f));
                }
            tex.Apply(false, true);
            return dot = Sprite.Create(tex, new Rect(0, 0, 5, 5), Vector2.one * .5f, WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect);
        }

        // White in the middle, deep blue-green in the corners.
        private static Sprite Corners(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "Corners" };
            var edge = new Color(.36f, .46f, .56f);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float u = (x + .5f) / w * 2f - 1f, v = (y + .5f) / h * 2f - 1f;
                    tex.SetPixel(x, y, Color.Lerp(Color.white, edge, Mathf.SmoothStep(0f, 1f, (Mathf.Sqrt(u * u + v * v) - .72f) / .72f)));
                }
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * .5f, 16f, 0, SpriteMeshType.FullRect);
        }
    }
}
