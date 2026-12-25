using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The drawing of a hero: when things happen, who may answer, and what Zincrae says. The odds and the price are not here: the draw is
    /// already decided and saved (ZincraeBossHeartGachaFlowBridge) when the scene begins.
    /// </summary>
    public static class SummonRules
    {
        public const string SkipLabel = "Skip  (Esc)", CloseLabel = "Continue", SwapHint = "Press J to choose your hero";
        public const string Calling = "Who will answer the call?", QuietTitle = "Nobody came", Quiet = "...It went quiet. I am sorry, little merchant.";

        /// <summary>Zincrae listens to the heart; the heart rises and bursts into light; the shapes run past until one stays; it stands there for a breath.</summary>
        public const float Listening = 5.6f, Rising = 1.1f, Running = 4.4f, Holding = .7f;
        public const float CallSeconds = Rising + Running + Holding, FlashSeconds = .5f;
        /// <summary>First only the eyes of the one who comes: a slit that opens, a long look, and it bursts.</summary>
        public const float Eyes = 1.25f, EyesOpen = .16f, EyesHigh = 92f;
        /// <summary>An answer to the result is heard from here on, so that one press too many does not close it.</summary>
        public const float ReadAfter = .8f;
        /// <summary>At least this many shapes run past.</summary>
        public const int Least = 15;

        public static readonly string[] Grades = { "Common", "Rare", "Epic", "Legendary" };
        /// <summary>The light of each grade, and last the light that goes out.</summary>
        public static readonly Color[] Lights = { new(.74f, .88f, 1f), new(.36f, .66f, 1f), new(.80f, .48f, 1f), new(1f, .80f, .34f), new(.42f, .40f, .56f) };
        private static readonly float[] LightAt = { 0f, .30f, .56f, .78f };                       // parts of the run

        public static readonly (float at, string line)[] Words =
        {
            (.5f, "...It is still beating. What a strange little thing."), (3.5f, "Wait... I hear something.")
        };

        public static int GradeOf(string grade) => Mathf.Max(0, Array.FindIndex(Grades, g => string.Equals(g, grade?.Trim(), StringComparison.OrdinalIgnoreCase)));

        public static string Welcome(string hero) => $"Come on out, {hero}! Welcome to the team.";

        public static string RollsLeft(int left) => left <= 0 ? "Boss Heart used  -  no more calls this visit" : left == 1 ? "Boss Heart used  -  1 more call this visit" : $"Boss Heart used  -  {left} more calls this visit";

        /// <summary>Everybody the heart could have called: all who had not been met when it was handed over.</summary>
        public static List<string> Callers(IReadOnlyList<HeroRosterEntryJson> roster, Func<string, bool> met, string answers)
        {
            var callers = new List<string>();
            for (int i = 0; roster != null && i < roster.Count; i++)
            {
                HeroRosterEntryJson hero = roster[i];
                if (hero == null || hero.gacha_weight <= 0 || string.IsNullOrWhiteSpace(hero.id)) continue;
                if (hero.id == answers || !met(hero.id)) callers.Add(hero.id);
            }

            return callers;
        }

        /// <summary>The number of the shape that stays, counted from the first that ran past; it is the one at this place in the list.</summary>
        public static int Stays(int callers, int place)
        {
            if (callers <= 0) return Least;
            int n = Least;
            while (n % callers != Mathf.Clamp(place, 0, callers - 1)) n++;
            return n;
        }

        /// <summary>How many shapes have gone by after this many seconds of running: fast at first, then slower and slower, and at rest on the last.</summary>
        public static float Gone(float seconds, int stays)
        {
            float t = Mathf.Clamp01(seconds / Running);
            return stays * (1f - Mathf.Pow(1f - t, 2.7f));
        }

        /// <summary>The light climbs from grade to grade and stays at the one it belongs to.</summary>
        public static int Light(float seconds, int highest)
        {
            int light = 0;
            for (int i = 1; i < LightAt.Length && i <= highest; i++) if (seconds >= LightAt[i] * Running) light = i;
            return light;
        }

        /// <summary>A heart: a strong beat and a weak one after it, from 0 to 1.</summary>
        public static float Beat(float seconds, float every)
        {
            float t = Mathf.Repeat(seconds, every) / every;
            return Mathf.Clamp01(Bump(t, .12f, .10f) + .6f * Bump(t, .34f, .09f));
        }

        /// <summary>How large the one who comes is drawn, this long after stepping out: far too near at first, then a little too small, then right.</summary>
        public static float Landing(float seconds)
        {
            float t = Mathf.Clamp01(seconds / .42f) - 1f;
            return 1f - .9f * (t * t * (2.4f * t + 1.4f));
        }

        /// <summary>What drifts past each of them: how fast to the right and down (pictures' pixels a second), and how far it sways.</summary>
        public static (float right, float down, float sway) Drift(string hero) => hero switch
        {
            "HR001" => (10f, -46f, 5f),       // sparks fly up
            "HR002" => (-34f, 26f, 16f),      // leaves on the wind
            "HR003" => (4f, -9f, 3f),         // stars hang in the air
            "HR004" => (-7f, 21f, 18f),       // feathers sink
            "HR005" => (62f, 17f, 9f),        // petals are swept along
            "HR006" => (6f, -66f, 7f),        // flames leap
            _ => (0f, -20f, 9f)
        };

        private static float Bump(float t, float at, float wide) => Mathf.Clamp01(1f - Mathf.Abs(t - at) / wide);
    }
}
