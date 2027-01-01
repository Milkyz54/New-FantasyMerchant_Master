using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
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
            public float rain, snow, leaves, wet, white, heat, fog, cloud, rays, wind, dark, storm, winter;
            public Color tint;
        }

        private const int Drops = 210, Flakes = 360, Leaves = 34, Most = Flakes + Leaves;
        private const float Change = .45f; // of the way per second
        private const float SplashTime = .24f;

        private static readonly int Snow = Shader.PropertyToID("_WorldSnow"), Wet = Shader.PropertyToID("_WorldWet"), Heat = Shader.PropertyToID("_WorldHeat"),
            Cold = Shader.PropertyToID("_WorldWinter"), Wind = Shader.PropertyToID("_WorldWind");

        /// <summary>How much snow stays on the ground through the winter, on days when none is falling.</summary>
        public const float WinterCover = .84f;
        private static Material painted;
        private static Shader weathered;
        private static readonly Dictionary<(Texture, Cover), Material> covers = new();

        private enum Cover { Standing, Lying, Plant, Crop }

        private sealed class Drop { public SpriteRenderer sr; public Vector2 at; public float land, speed, phase, splash; public int kind; }

        private readonly List<Drop> drops = new();
        private readonly System.Random dice = new(11);
        private Look now;
        private bool begun;
        private DailyCycleSystem calendar;
        private WeatherSystem source;
        private SeasonSystem seasons;
        private float nextLook, nextFlash = 5f, flash, light = 1f;
        private WeatherVisibility visibility;
        private FloodedStreets runoff;
        private SpriteRenderer fogNear, fogFar, clouds, beams;

        /// <summary>Colour the sky adds to the hour's own light.</summary>
        public Color Tint => Color.Lerp(now.tint, new Color(1.15f, 1.2f, 1.35f), flash * .7f * UI.ReduceMotion.Light);
        public float Dark => now.dark;
        public Look Now => now;

        /// <summary>How far winter has come over the outdoors now, 0 to 1.</summary>
        public static float Winter { get; private set; }

        public static Look Of(SkyKind sky) => sky switch
        {
            SkyKind.Sunny => new Look { rays = .62f, tint = new Color(1.03f, 1.01f, .95f) },
            SkyKind.Hot => new Look { heat = 1f, rays = 1f, tint = new Color(1.04f, .97f, .80f) },
            SkyKind.Cloudy => new Look { cloud = 1f, tint = new Color(.87f, .90f, .96f), dark = .08f },
            SkyKind.Drizzle => new Look { rain = .28f, wet = .45f, cloud = .6f, tint = new Color(.84f, .88f, .95f), dark = .14f },
            SkyKind.Rain => new Look { rain = .62f, wet = .85f, cloud = .4f, tint = new Color(.71f, .78f, .90f), dark = .29f },
            SkyKind.HeavyRain => new Look { rain = .88f, wet = 1f, fog = .14f, wind = .25f, tint = new Color(.60f, .68f, .85f), dark = .45f },
            SkyKind.Storm => new Look { rain = 1f, leaves = .5f, wet = 1f, fog = .16f, wind = .70f, storm = 1f, tint = new Color(.52f, .60f, .76f), dark = .62f },
            SkyKind.ThinFog => new Look { fog = .42f, rays = .12f, tint = new Color(.95f, .97f, .99f), dark = .06f },
            SkyKind.ThickFog => new Look { fog = 1f, tint = new Color(.84f, .89f, .94f), dark = .24f },
            SkyKind.Cool => new Look { leaves = 1f, cloud = .35f, wind = .8f, rays = .15f, tint = new Color(.95f, .98f, 1f) },
            SkyKind.Cold => new Look { snow = .07f, white = .88f, rays = .28f, wind = .1f, tint = new Color(.86f, .95f, 1.08f), dark = .04f },
            SkyKind.LightSnow => new Look { snow = .32f, white = .94f, fog = .06f, wind = .08f, tint = new Color(.92f, .96f, 1.02f), dark = .07f },
            SkyKind.HeavySnow => new Look { snow = 1f, white = 1f, fog = .36f, wind = .6f, tint = new Color(.80f, .87f, .96f), dark = .22f },
            _ => new Look { tint = Color.white },
        };

        /// <summary>The same day as it looks in its season: winter keeps its snow lying and the shallows frozen.</summary>
        public static Look Of(SkyKind sky, SeasonType season)
        {
            Look look = Of(sky);
            if (season != SeasonType.Winter)
            {
                // There is always a little air in the trees, and now and then it takes a leaf along; the great heat stands still.
                if (look.rain <= 0f && look.snow <= 0f && sky != SkyKind.Hot) look.leaves = Mathf.Max(look.leaves, season == SeasonType.Rainy ? .32f : .1f);
                return look;
            }
            look.winter = 1f;
            look.white = Mathf.Max(look.white, WinterCover);
            look.tint = Color.Lerp(look.tint, new Color(.90f, .95f, 1f), .5f);
            look.heat = 0f;
            return look;
        }

        /// <summary>Lets snow, rain and heat lie on a picture. People, animals and water stay clear of it.</summary>
        internal static void Touch(SpriteRenderer picture, string id)
        {
            if (!picture || !Ready()) return;
            if (Lies(id)) picture.sharedMaterial = Over(picture, Cover.Lying);
            else if (picture.sortingOrder > WorldArt.Standing) return;
            else if (id.StartsWith("crop_", StringComparison.Ordinal)) picture.sharedMaterial = Over(picture, Cover.Crop);
            else if (Catches(id)) picture.sharedMaterial = Over(picture, Sways(id) ? Cover.Plant : Cover.Standing);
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
            "part_", "fx_", "mist", "wisp", "way_brazier", "corgi", "hero", "person", "npc_", "ape_", "ruin_", "soul_", "animal_", "mob_", "boss_", "wild_", "deer", "butterfly", "falls", "cascade", "steam", "roller", "gull", "leapfish", "surf", "splash", "sailboat", "buoy", "tidepool", "pool", "pond", "ripple", "searock", "d_", "p_", "i_", "crop_", "crab", "seal", "pier", "floe", "icehole", "campfire", "snowman",
        };

        public static bool Catches(string id) => !string.IsNullOrEmpty(id) && !Array.Exists(Clear, start => id.StartsWith(start, StringComparison.Ordinal));

        // What bends in the wind. Palms are drawn swaying, and a bed without a number is one to sleep in.
        private static readonly string[] Plants =
        {
            "tree", "grand", "fir", "pine", "birch", "willow", "bush", "hydrangea", "hibiscus", "flowers", "fern", "tallgrass", "dunegrass", "appletree", "orangetree", "wheat", "sunflowers", "g_Tree", "g_GrassBush", "d_tree",
        };

        public static bool Sways(string id) => !string.IsNullOrEmpty(id) && (id.Length == 4 && id.StartsWith("bed", StringComparison.Ordinal) && char.IsDigit(id[3])
            || id.StartsWith("crop_", StringComparison.Ordinal) || Array.Exists(Plants, start => id.StartsWith(start, StringComparison.Ordinal)));

        private static bool Ready()
        {
            if (painted) return true;
            weathered = Resources.Load<Shader>("PixelArt/WorldWeather");
            if (!weathered || !weathered.isSupported || !WorldArt.Atlas) return false;
            covers.Clear();
            painted = Make("Ground", 0f, 0f, WorldArt.Atlas);
            painted.SetFloat("_Shimmer", 1f);
            return true;
        }

        // Pictures of the same kind and sheet share one material, so they are still drawn together.
        private static Material Over(SpriteRenderer picture, Cover kind)
        {
            Texture sheet = picture.sprite ? picture.sprite.texture : WorldArt.Atlas;
            if (covers.TryGetValue((sheet, kind), out Material known) && known) return known;
            return covers[(sheet, kind)] = Make(kind.ToString(), kind == Cover.Lying ? 0f : kind == Cover.Crop ? 2f : 1f, kind >= Cover.Plant ? 1f : 0f, sheet);
        }

        private static Material Make(string name, float stands, float sway, Texture sheet)
        {
            var made = new Material(weathered) { name = "WorldWeather" + name };
            made.SetFloat("_Stands", stands);
            made.SetFloat("_Sway", sway);
            made.SetVector("_Texel", new Vector4(1f / sheet.width, 1f / sheet.height));
            return made;
        }

        /// <summary>Draws the weather over what the camera sees. <paramref name="daylight"/> runs from 0 at night to 1.</summary>
        /// <param name="own">What a place with a sky of its own looks like, instead of the weather of the day.</param>
        public void Step(Rect view, bool outdoors, float daylight, bool atOnce = false, Look? own = null)
        {
            // A previous zone can keep a live weather source. Follow the same calendar as the HUD and TV.
            var daily = DailyCycleSystem.Instance;
            if (calendar != daily || Time.unscaledTime >= nextLook)
            {
                calendar = daily;
                source = DailyCycleEnvironmentResolver.ResolveWeatherSystem(daily);
                seasons = DailyCycleEnvironmentResolver.ResolveSeasonSystem(daily);
                nextLook = Time.unscaledTime + 1f;
            }
            Look goal = own ?? (outdoors ? Of(WeatherSkyRules.Today(source), seasons ? seasons.CurrentSeason : SeasonType.Summer) : new Look { tint = Color.white });
            float step = atOnce || !begun || !outdoors ? 1f : Time.deltaTime * Change;
            begun = outdoors;
            float To(float a, float b, float pace = 1f) => Mathf.MoveTowards(a, b, step * pace);
            now.rain = To(now.rain, goal.rain); now.snow = To(now.snow, goal.snow); now.leaves = To(now.leaves, goal.leaves);
            now.wet = To(now.wet, goal.wet, step >= 1f ? 1f : .3f); now.white = To(now.white, goal.white, step >= 1f ? 1f : .22f);
            now.heat = To(now.heat, goal.heat); now.fog = To(now.fog, goal.fog); now.cloud = To(now.cloud, goal.cloud); now.rays = To(now.rays, goal.rays);
            now.wind = To(now.wind, goal.wind); now.dark = To(now.dark, goal.dark); now.storm = To(now.storm, goal.storm);
            now.winter = To(now.winter, goal.winter, step >= 1f ? 1f : .3f);
            now.tint = step >= 1f ? goal.tint : Color.Lerp(now.tint, goal.tint, 1f - Mathf.Exp(-2f * Time.deltaTime));
            Shader.SetGlobalFloat(Snow, now.white);
            Shader.SetGlobalFloat(Wet, now.wet);
            Shader.SetGlobalFloat(Heat, now.heat);
            Shader.SetGlobalFloat(Cold, Winter = now.winter);
            Shader.SetGlobalFloat(Wind, now.wind);
            Lightning();
            light = daylight;
            Fall(view, atOnce);
            Sheets(view, daylight);
            float water = outdoors && now.storm > 0f &&
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == Map.CityNavContext.CityIndoorSceneName
                ? now.storm : 0f;
            if (!runoff && water > 0f)
            {
                runoff = new GameObject("FloodedStreets").AddComponent<FloodedStreets>();
                runoff.transform.SetParent(transform, false);
            }
            if (runoff && (water > 0f || runoff.gameObject.activeSelf)) runoff.Draw(water);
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
            int rain = Mathf.RoundToInt(now.rain * Drops), snow = Mathf.RoundToInt(now.snow * Flakes), leaves = Mathf.RoundToInt(now.leaves * Leaves);
            int wanted = Mathf.Min(Most, rain + snow + leaves);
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
                    d.at += new Vector2(kind == 2 ? 2.2f + 3.4f * now.storm + sway : slant * d.speed * (kind == 0 ? .6f : 1.2f) + sway, -d.speed) * Time.deltaTime;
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
            d.speed = d.kind == 0 ? Between(15f, 20f) : d.kind == 1 ? Between(.9f, 2.1f) * (1f + now.wind * 1.7f) : Between(.5f, 1.2f);
            d.phase = Between(0f, 6f);
        }

        private void Show(Drop d, int i, float slant)
        {
            bool landed = d.splash > 0f;
            string id = d.kind switch
            {
                0 when landed => "w_splash-" + Mathf.Clamp((int)((1f - d.splash / SplashTime) * 3f), 0, 2),
                0 => slant > .2f ? "w_rainblown" : slant > .08f ? "w_rainslant" : "w_rain",
                1 => "w_flake" + (i % 6 == 0 || now.snow > .7f && i % 3 == 0 ? 2 : i % 2 == 0 ? 1 : 0),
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
            if (!visibility && (now.rain > 0 || now.fog > 0))
            {
                visibility = new GameObject("WeatherVisibility").AddComponent<WeatherVisibility>();
                visibility.transform.SetParent(transform, false);
            }
            if (visibility) visibility.Draw(view, now);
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
