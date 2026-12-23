using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// What the day's weather looks like: rain and its splashes, wet ground, lightning, drifting fog and cloud shadows,
    /// sunbeams and heat, falling snow and the white it leaves behind. It only draws. Walking speed, stamina and
    /// prices keep reading <see cref="WeatherSystem"/> themselves.
    /// </summary>
    public sealed class WorldWeather : MonoBehaviour
    {
        /// <summary>How strongly each part shows, 0 to 1.</summary>
        public struct Look
        {
            public float rain, snow, leaves, wet, white, heat, fog, cloud, rays, wind, dark, storm;
            public Color tint;
        }

        private const int Drops = 210;
        private const float Change = .45f; // of the way per second
        private const float SplashTime = .24f;

        private static readonly int Snow = Shader.PropertyToID("_WorldSnow"), Wet = Shader.PropertyToID("_WorldWet"), Heat = Shader.PropertyToID("_WorldHeat");
        private static Material standing, lying, painted;

        private sealed class Drop { public SpriteRenderer sr; public Vector2 at; public float land, speed, phase, splash; public int kind; }

        private readonly List<Drop> drops = new();
        private readonly System.Random dice = new(11);
        private Look now;
        private bool begun;
        private WeatherSystem source;
        private float nextLook, nextFlash = 5f, flash, light = 1f;
        private SpriteRenderer fogNear, fogFar, clouds, beams;

        /// <summary>Colour the sky adds to the hour's own light.</summary>
        public Color Tint => Color.Lerp(now.tint, new Color(1.15f, 1.2f, 1.35f), flash * .7f);
        public float Dark => now.dark;
        public Look Now => now;

        public static Look Of(WeatherType weather) => weather switch
        {
            WeatherType.Sunny => new Look { rays = .40f, tint = Color.white },
            WeatherType.Cloudy => new Look { cloud = 1f, tint = new Color(.87f, .90f, .96f), dark = .08f },
            WeatherType.Drizzle => new Look { rain = .28f, wet = .45f, cloud = .6f, tint = new Color(.84f, .88f, .95f), dark = .14f },
            WeatherType.Rainy => new Look { rain = .55f, wet = .75f, cloud = .5f, tint = new Color(.74f, .80f, .92f), dark = .26f },
            WeatherType.SteadyRain => new Look { rain = .70f, wet = .85f, cloud = .4f, tint = new Color(.70f, .77f, .90f), dark = .30f },
            WeatherType.HeavyRain => new Look { rain = .85f, wet = 1f, fog = .12f, wind = .25f, tint = new Color(.60f, .68f, .85f), dark = .45f },
            WeatherType.Storm => new Look { rain = 1f, wet = 1f, fog = .16f, wind = .60f, storm = 1f, tint = new Color(.52f, .60f, .76f), dark = .62f },
            WeatherType.Scorching => new Look { heat = 1f, rays = 1f, tint = new Color(1f, .97f, .84f) },
            WeatherType.Foggy => new Look { fog = .74f, tint = new Color(.89f, .93f, .97f), dark = .16f },
            WeatherType.Brisk => new Look { leaves = 1f, cloud = .35f, wind = .8f, rays = .15f, tint = new Color(.95f, .98f, 1f) },
            WeatherType.Freezing => new Look { snow = 1f, white = 1f, fog = .16f, wind = .15f, tint = new Color(.88f, .94f, 1f), dark = .12f },
            _ => new Look { tint = Color.white },
        };

        /// <summary>Lets snow, rain and heat lie on a picture. People, animals and water stay clear of it.</summary>
        internal static void Touch(SpriteRenderer picture, string id)
        {
            if (!picture || !Ready()) return;
            if (Lies(id)) picture.sharedMaterial = lying;
            else if (picture.sortingOrder <= WorldArt.Standing && Catches(id)) picture.sharedMaterial = standing;
        }

        internal static void TouchGround(SpriteRenderer ground)
        {
            if (!ground || !Ready()) return;
            var own = new Material(painted) { name = "WorldWeatherGround" };
            own.SetVector("_Texel", new Vector4(1f / ground.sprite.texture.width, 1f / ground.sprite.texture.height));
            ground.sharedMaterial = own;
        }

        public static bool Lies(string id) => id != null && (id.StartsWith("t_", StringComparison.Ordinal) || id.StartsWith("plot_", StringComparison.Ordinal) || id.StartsWith("soil_", StringComparison.Ordinal))
            && !id.StartsWith("t_dungeon", StringComparison.Ordinal);

        private static readonly string[] Clear =
        {
            "hero", "person", "npc_", "animal_", "mob_", "boss_", "wild_", "deer", "butterfly", "falls", "roller", "gull", "leapfish", "surf", "splash", "sailboat", "buoy", "tidepool", "pool", "pond", "ripple", "searock", "d_", "p_", "i_", "crop_", "crab", "seal",
        };

        public static bool Catches(string id) => !string.IsNullOrEmpty(id) && !Array.Exists(Clear, start => id.StartsWith(start, StringComparison.Ordinal));

        private static bool Ready()
        {
            if (standing) return true;
            var shader = Resources.Load<Shader>("PixelArt/WorldWeather");
            if (!shader || !shader.isSupported || !WorldArt.Atlas) return false;
            var texel = new Vector4(1f / WorldArt.Atlas.width, 1f / WorldArt.Atlas.height);
            Material Make(string name, float stands, float shimmer)
            {
                var made = new Material(shader) { name = name };
                made.SetFloat("_Stands", stands);
                made.SetFloat("_Shimmer", shimmer);
                made.SetVector("_Texel", texel);
                return made;
            }
            standing = Make("WorldWeatherStanding", 1f, 0f);
            lying = Make("WorldWeatherLying", 0f, 0f);
            painted = Make("WorldWeatherGround", 0f, 1f);
            return true;
        }

        /// <summary>Draws the weather over what the camera sees. <paramref name="daylight"/> runs from 0 at night to 1.</summary>
        public void Step(Rect view, bool outdoors, float daylight, bool atOnce = false)
        {
            if (!source && Time.unscaledTime >= nextLook)
            {
                source = FindFirstObjectByType<WeatherSystem>();
                nextLook = Time.unscaledTime + 1f;
            }
            Look goal = outdoors ? Of(source ? source.CurrentWeather : WeatherType.Sunny) : new Look { tint = Color.white };
            float step = atOnce || !begun || !outdoors ? 1f : Time.deltaTime * Change;
            begun = outdoors;
            float To(float a, float b, float pace = 1f) => Mathf.MoveTowards(a, b, step * pace);
            now.rain = To(now.rain, goal.rain); now.snow = To(now.snow, goal.snow); now.leaves = To(now.leaves, goal.leaves);
            now.wet = To(now.wet, goal.wet, step >= 1f ? 1f : .3f); now.white = To(now.white, goal.white, step >= 1f ? 1f : .22f);
            now.heat = To(now.heat, goal.heat); now.fog = To(now.fog, goal.fog); now.cloud = To(now.cloud, goal.cloud); now.rays = To(now.rays, goal.rays);
            now.wind = To(now.wind, goal.wind); now.dark = To(now.dark, goal.dark); now.storm = To(now.storm, goal.storm);
            now.tint = step >= 1f ? goal.tint : Color.Lerp(now.tint, goal.tint, 1f - Mathf.Exp(-2f * Time.deltaTime));
            Shader.SetGlobalFloat(Snow, now.white);
            Shader.SetGlobalFloat(Wet, now.wet);
            Shader.SetGlobalFloat(Heat, now.heat);
            Lightning();
            light = daylight;
            Fall(view, atOnce);
            Sheets(view, daylight);
        }

        // One soft glow now and then, never a flicker.
        private void Lightning()
        {
            flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 1.6f);
            if (now.storm < .9f) return;
            nextFlash -= Time.deltaTime;
            if (nextFlash > 0f) return;
            flash = 1f;
            nextFlash = Between(7f, 15f);
        }

        private float Between(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());

        private void Fall(Rect view, bool afresh)
        {
            int rain = Mathf.RoundToInt(now.rain * Drops), snow = Mathf.RoundToInt(now.snow * 110f), leaves = Mathf.RoundToInt(now.leaves * 34f);
            int wanted = Mathf.Min(Drops, rain + snow + leaves);
            while (drops.Count < wanted)
            {
                var sr = new GameObject("Drop").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(transform, false);
                drops.Add(new Drop { sr = sr, kind = -1 });
            }
            float slant = now.wind * .55f;
            for (int i = 0; i < drops.Count; i++)
            {
                Drop d = drops[i];
                d.sr.enabled = i < wanted;
                if (i >= wanted) { d.kind = -1; continue; }
                int kind = i < rain ? 0 : i < rain + snow ? 1 : 2;
                bool away = d.at.x < view.xMin - 6f || d.at.x > view.xMax + 6f || d.at.y < view.yMin - 3f || d.at.y > view.yMax + view.height;
                if (d.kind != kind || away || afresh)
                {
                    d.kind = kind;
                    Again(d, view);
                    d.at.y = Between(d.land, d.land + view.height * .8f);  // already on its way when the weather begins
                }
                if (d.splash > 0f)
                {
                    d.splash -= Time.deltaTime;
                    if (d.splash <= 0f) Again(d, view);
                }
                else
                {
                    d.phase += Time.deltaTime;
                    float sway = kind == 0 ? 0f : Mathf.Sin(d.phase * (kind == 1 ? 1.3f : 2.4f) + i) * (kind == 1 ? .5f : 1.4f);
                    d.at += new Vector2(kind == 2 ? 2.2f + sway : slant * d.speed * (kind == 0 ? .6f : 1.2f) + sway, -d.speed) * Time.deltaTime;
                    if (d.at.y <= d.land)
                    {
                        d.at.y = d.land;
                        if (kind == 0) d.splash = SplashTime; else Again(d, view);
                    }
                }
                Show(d, i, slant);
            }
        }

        private void Again(Drop d, Rect view)
        {
            d.splash = 0f;
            d.land = Between(view.yMin - 1f, view.yMax);
            d.at = new Vector2(Between(view.xMin - 5f, view.xMax + 1f), d.land + Between(view.height * .35f, view.height * .8f));
            d.speed = d.kind == 0 ? Between(15f, 20f) : d.kind == 1 ? Between(.9f, 2.1f) : Between(.5f, 1.2f);
            d.phase = Between(0f, 6f);
        }

        private void Show(Drop d, int i, float slant)
        {
            bool landed = d.splash > 0f;
            string id = d.kind switch
            {
                0 when landed => "w_splash-" + Mathf.Clamp((int)((1f - d.splash / SplashTime) * 3f), 0, 2),
                0 => slant > .2f ? "w_rainblown" : slant > .08f ? "w_rainslant" : "w_rain",
                1 => "w_flake" + (i % 7 == 0 ? 2 : i % 3 == 0 ? 1 : 0),
                _ => "w_leaf" + i % 3 + "-" + (int)(d.phase * 5f) % 2,
            };
            d.sr.sprite = WorldArt.Get(id);
            d.sr.sortingOrder = landed ? WorldArt.Standing - 1 : WorldMood.Order + 4;
            // In front of the hour's own shade, so its brightness follows the daylight here.
            Color lit = Color.Lerp(new Color(.45f, .50f, .68f), Color.white, light);
            lit.a = d.kind == 0 ? .85f : .95f;
            d.sr.color = lit;
            d.sr.transform.position = new Vector3(Snap(d.at.x), Snap(d.at.y), 0f);
        }

        private static float Snap(float v) => Mathf.Round(v * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit;

        private void Sheets(Rect view, float daylight)
        {
            float t = Time.time;
            Sheet(ref clouds, "Clouds", WorldMood.Order - 8, view, new Vector2(t * .55f, -t * .16f), now.cloud * .34f * daylight, Color.black);
            Sheet(ref fogFar, "Fog", WorldMood.Order - 5, view, new Vector2(t * .32f, 0f), now.fog * .62f, new Color(.80f, .87f, .93f));
            Sheet(ref fogNear, "Fog", WorldMood.Order - 4, view, new Vector2(-t * .55f + 5f, 2.6f), now.fog * .50f, new Color(.92f, .95f, .98f));
            float strong = now.rays * daylight * (.80f + .20f * Mathf.Sin(t * .7f));
            if (!beams && strong > .01f && WorldGlow.Shining && Load("Rays", new Vector2(0f, 1f)) is { } picture)
            {
                beams = Node("Rays", picture, WorldMood.Order + 12);
                beams.sharedMaterial = WorldGlow.Shining;
            }
            if (!beams) return;
            beams.enabled = strong > .01f;
            beams.color = new Color(1f, .90f, .62f, strong * .42f);
            beams.transform.position = new Vector3(Snap(view.xMin + Mathf.Sin(t * .11f) * .6f - .7f), Snap(view.yMax), 0f);
        }

        // A repeating picture that drifts over the land rather than along with the camera.
        private void Sheet(ref SpriteRenderer sheet, string name, int order, Rect view, Vector2 drift, float alpha, Color tone)
        {
            if (!sheet)
            {
                if (alpha <= .005f || Load(name, Vector2.one * .5f) is not { } picture) return;
                sheet = Node(name, picture, order);
                sheet.drawMode = SpriteDrawMode.Tiled;
                sheet.tileMode = SpriteTileMode.Continuous;
            }
            sheet.enabled = alpha > .005f;
            if (!sheet.enabled) return;
            Vector2 one = sheet.sprite.bounds.size;
            // An odd number of tiles, so the middle one stays centred on the sheet.
            float Odd(float need) { int n = Mathf.CeilToInt(need) + 1; return n % 2 == 0 ? n + 1 : n; }
            sheet.size = new Vector2(Odd(view.width / one.x) * one.x, Odd(view.height / one.y) * one.y);
            Vector2 at = view.center - drift;
            at = drift + new Vector2(Mathf.Round(at.x / one.x) * one.x, Mathf.Round(at.y / one.y) * one.y);
            sheet.transform.position = new Vector3(Snap(at.x), Snap(at.y), 0f);
            tone.a = alpha;
            sheet.color = tone;
        }

        private static Sprite Load(string name, Vector2 pivot)
        {
            var picture = Resources.Load<Texture2D>("PixelArt/" + name);
            return picture ? Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height), pivot, WorldArt.PixelsPerUnit, 0, SpriteMeshType.FullRect) : null;
        }

        private SpriteRenderer Node(string name, Sprite picture, int order)
        {
            var sr = new GameObject(name).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = picture;
            sr.sortingOrder = order;
            return sr;
        }
    }
}
