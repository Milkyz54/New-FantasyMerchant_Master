using System;
using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The scene that opens a boss fight, as plain functions of the seconds since it began: the boss stands in the dark, comes
    /// into the light, winds up and roars, and its name is written. Titles and distances come from Data/BossIntros.csv.
    /// </summary>
    public static class BossIntroRules
    {
        public const string CsvPath = "Data/BossIntros";
        public const float Seconds = 4.6f, Fade = .3f, SkipAfter = .8f;
        public const float LightFrom = .45f, LightBy = 1.05f, WindUpAt = 1.2f, RoarAt = 1.62f, RoarEnds = 2.85f, NameAt = 1.75f, TitleAt = 2.45f;
        public const float NameLettersPerSecond = 22f;
        private const float BreathsPerSecond = 5.5f, GatherSeconds = .1f, LooseSeconds = .07f, TremblesPerSecond = 15f;
        /// <summary>Where its feet stand on the 480 by 270 stage.</summary>
        public const float FootX = 240f, FootY = 224f;
        /// <summary>Where the hero stands before it, seen from behind, and when the few steps up to there are done.</summary>
        public const float HeroX = 98f, HeroY = 249f, HeroStops = 1.1f;
        private const float HeroWay = 40f, HeroPushed = 11f, StepsPerSecond = 10f;
        public const int HeroSteps = 8;
        private const float DefaultNear = 5f, DefaultLeave = 9f;

        private static Dictionary<string, (string title, float near, float leave)> rows;

        private static Dictionary<string, (string title, float near, float leave)> Rows => rows ??= Parse(Resources.Load<TextAsset>(CsvPath) is { } csv ? csv.text : null);

        public static string Title(string id) => id != null && Rows.TryGetValue(id, out var row) ? row.title : string.Empty;

        /// <summary>How close the hero must come for the scene, and how far away counts as having left.</summary>
        public static (float near, float leave) Radii(string id) => id != null && Rows.TryGetValue(id, out var row) ? (row.near, row.leave) : (DefaultNear, DefaultLeave);

        /// <summary>The raid bosses are known by their picture, whatever their tier is called.</summary>
        public static string RaidId(string bossId) => WorldArtCatalog.RaidBoss(bossId).Substring("boss_".Length);

        public static Dictionary<string, (string title, float near, float leave)> Parse(string csv)
        {
            var found = new Dictionary<string, (string, float, float)>(StringComparer.Ordinal);
            string[] lines = (csv ?? string.Empty).Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string[] c = lines[i].Trim().Split(',');
                if (c.Length < 4 || !float.TryParse(c[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float near) || !float.TryParse(c[3], NumberStyles.Float, CultureInfo.InvariantCulture, out float leave)) continue;
                near = Mathf.Max(1f, near);
                found[c[0].Trim()] = (c[1].Trim(), near, Mathf.Max(near + 1f, leave));
            }

            return found;
        }

        private static float Soft(float from, float to, float age) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, age));

        /// <summary>How much of the boss the light has reached: 0 a black shape, 1 plain to see.</summary>
        public static float Light(float age) => Soft(LightFrom, LightBy, age);

        /// <summary>How far to the side it still is as it steps in, in drawn pixels.</summary>
        public static float Aside(float age) => 54f * (1f - Soft(0f, LightBy, age));

        /// <summary>The hero walks up to it, is driven back by the roar and steps forward again when it is over.</summary>
        public static Vector2 HeroAt(float age)
        {
            float since = age - RoarAt, back = since <= 0f ? 0f : HeroPushed * (1f - Mathf.Exp(-since * 9f)) * (1f - Soft(RoarEnds, RoarEnds + .7f, age));
            return new Vector2(HeroX - back * .8f, HeroY + HeroWay * (1f - Mathf.Clamp01(age / HeroStops)) + back * .6f);
        }

        /// <summary>Which picture of the walk away from us it is; 0 stands.</summary>
        public static int HeroStep(float age) => age < HeroStops ? 1 + (int)(age * StepsPerSecond) % HeroSteps : 0;

        /// <summary>How far the ribbon with its name has opened, and how far the board with its title has come down from behind it.</summary>
        public static float Ribbon(float age) => Soft(NameAt - .12f, NameAt + .25f, age);
        public static float Board(float age) => Soft(TitleAt, TitleAt + .3f, age);

        /// <summary>It breathes, gathers itself in three steps, breaks loose, trembles in the roar and sinks back.</summary>
        public static int Frame(float age)
        {
            const int gather = BossLook.Loose - BossLook.Ready;
            if (age >= WindUpAt && age < RoarAt) return BossLook.Ready + Mathf.Min(gather - 1, (int)((age - WindUpAt) / GatherSeconds));
            if (age < RoarAt || age >= RoarEnds) return (int)(age * BreathsPerSecond) % BossLook.Breaths;
            return age < RoarAt + LooseSeconds || age >= RoarEnds - LooseSeconds ? BossLook.Loose : BossLook.Roar + (int)((age - RoarAt - LooseSeconds) * TremblesPerSecond) % 2;
        }

        /// <summary>Its width and height against the picture: it breathes, gathers itself, shoots up with the roar and settles.</summary>
        public static Vector2 Shape(float age)
        {
            float tall = 1f + .008f * Mathf.Sin(age * 3.4f) - .07f * Soft(WindUpAt, RoarAt - .1f, age) * (1f - Soft(RoarAt - .1f, RoarAt + .06f, age));
            float since = age - RoarAt;
            if (since > 0f) tall += .06f * Mathf.Exp(-since * 4.2f) * Mathf.Cos(since * 17f) * Mathf.Clamp01(since * 14f);
            return new Vector2(1f + (1f - tall) * .7f, tall);
        }

        /// <summary>The ground shakes under the roar and calms down.</summary>
        public static Vector2 Shake(float age)
        {
            float since = age - RoarAt;
            if (since < 0f) return Vector2.zero;
            float strong = 4.2f * ReduceMotion.Shaking * Mathf.Exp(-since * 2.8f);
            return new Vector2(Mathf.Sin(since * 61f), Mathf.Sin(since * 47f + 1f)) * strong;
        }

        /// <summary>The view goes in slowly, with a nudge at the roar. Never so little that the shaking shows an edge.</summary>
        public static float Zoom(float age)
        {
            float since = age - RoarAt;
            return 1.04f + ReduceMotion.Shaking * (.03f * Soft(0f, Seconds, age) + (since > 0f ? .03f * Mathf.Exp(-since * 3.2f) * Mathf.Clamp01(since * 14f) : 0f));
        }

        /// <summary>One pale flash with the roar, not a flicker.</summary>
        public static float Flash(float age) => age < RoarAt ? 0f : .09f * ReduceMotion.Light * Mathf.Clamp01(1f - (age - RoarAt) / .4f);

        public static float Dark(float age) => Mathf.Max(1f - Mathf.Clamp01(age / Fade), Mathf.Clamp01((age - Seconds + Fade) / Fade));

        /// <summary>The bars above and below slide in and out with the scene.</summary>
        public static float Bars(float age) => Soft(0f, .4f, age) * (1f - Soft(Seconds - .35f, Seconds, age));

        /// <summary>What hangs in the air of each place.</summary>
        public static StoryPage Page(string id)
        {
            var layers = new List<StoryLayer> { Actor("back") };
            for (int i = 0; i < BossLook.Lights(id).Count; i++) layers.Add(Actor("light" + i));
            foreach (string name in new[] { "shade", "wave0", "wave1", "boss", "heroshade", "hero" }) layers.Add(Actor(name));
            var page = new StoryPage { Id = id, Dust = new Color(1f, .9f, .7f, .7f), Rise = 5f, Layers = layers.ToArray() };
            switch (id)
            {
                case "SLIME_KING": page.Dust = new Color(.65f, 1f, .6f, .85f); page.Rise = 12f; break;
                case "ALPHA_WOLF": Fall(page, 34, new Color32(255, 255, 255, 255), new Color32(207, 228, 255, 255)); break;
                case "CURSED_ALPHA": Fall(page, 18, new Color32(150, 84, 170, 255), new Color32(208, 90, 255, 255), new Color32(96, 48, 110, 255)); break;
                case "LICH": page.Dust = new Color(.5f, 1f, .62f, .9f); page.Rise = 16f; break;
                case "ELDER_ELEMENTAL": page.Dust = new Color(.75f, .92f, 1f, .9f); page.Rise = 9f; break;
                case "PHANTOM_KNIGHT": page.Dust = new Color(.8f, .77f, 1f, .85f); page.Rise = 7f; break;
                case "BS004": page.Dust = new Color(.85f, .55f, 1f, .9f); page.Rise = 14f; break;
                case "BS005": page.Dust = new Color(.8f, 1f, .85f, .8f); break;
                case "ORC_WARLORD": case "ABYSS_LORD": case "BS001": case "BS003": page.Dust = new Color(1f, .6f, .22f, .95f); page.Rise = 28f; break;
            }

            return page;
        }

        private static StoryLayer Actor(string name) => new(name, StoryLayer.Move.Actor, 0f, 0f);

        private static void Fall(StoryPage page, int count, params Color32[] colours)
        {
            page.Petals = colours;
            page.PetalCount = count;
        }
    }
}
