using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>What the corgi of the house can be found doing.</summary>
    public enum CorgiDoing { Sleep, Stroll, Sniff, Look, Sit, Lie, Flop, Roll, Scratch, Play, ChaseTail, Bark, Talk }

    /// <summary>
    /// The day of the corgi who lives in the hero's house: when it sleeps, eats and plays, and what it has to say about it. Its words are
    /// in Data/HouseCorgiLines. It is company and nothing else: a stroke on the head raises its bond, and the bond pays nothing.
    /// </summary>
    public static class HouseCorgiRules
    {
        public const string Name = "Biscuit";
        public const string PlayerPrefsKey = "FantasyMerchant.HouseCorgi.v1";
        public const string LinesPath = "Data/HouseCorgiLines";
        public const int WakesAt = 6, SleepsAt = 21, FriendFrom = 61;

        private static readonly int[] Meals = { 7, 12, 18 };
        private static Dictionary<string, List<string>> lines;

        public static bool Asleep(int hour) => hour >= SleepsAt || hour < WakesAt;

        /// <summary>The bowl is filled at seven, at noon and at six, and stays full until it is eaten.</summary>
        public static bool MealAt(int hour) => Array.IndexOf(Meals, hour) >= 0;

        public static bool HungryAt(int hour) => MealAt(hour + 1);

        /// <summary>What it does next. The roll runs from 0 to 1; the same thing never comes twice in a row.</summary>
        public static CorgiDoing Next(int hour, float roll, CorgiDoing last)
        {
            if (Asleep(hour)) return CorgiDoing.Sleep;
            bool lazy = hour is 13 or 14 or 20, brisk = hour is >= 8 and <= 11 or >= 15 and <= 17;
            float total = 0f;
            foreach (CorgiDoing one in Enum.GetValues(typeof(CorgiDoing))) if (one != last) total += Weight(one, lazy, brisk);
            float at = Mathf.Clamp01(roll) * total * .9999f;
            foreach (CorgiDoing one in Enum.GetValues(typeof(CorgiDoing)))
            {
                if (one == last) continue;
                at -= Weight(one, lazy, brisk);
                if (at < 0f) return one;
            }
            return CorgiDoing.Stroll;
        }

        private static float Weight(CorgiDoing what, bool lazy, bool brisk) => what switch
        {
            CorgiDoing.Sleep => 0f,
            CorgiDoing.Stroll => lazy ? 1f : 4f,
            CorgiDoing.Talk => 3f,
            CorgiDoing.Play => brisk ? 2.5f : lazy ? 0f : 1f,
            CorgiDoing.ChaseTail or CorgiDoing.Bark => brisk ? 1.2f : lazy ? 0f : .6f,
            CorgiDoing.Lie or CorgiDoing.Flop or CorgiDoing.Roll => lazy ? 3f : 1f,
            _ => 1.4f,
        };

        /// <summary>What it talks about at this hour and in this weather when nothing else is on its mind.</summary>
        public static string Topic(int hour, bool wet, bool white, bool hot, int bond, float roll)
        {
            if (roll < .14f && bond >= FriendFrom) return "friend";
            if (roll < .34f && (wet || white || hot)) return wet ? "rain" : white ? "snow" : "hot";
            if (roll > .7f && HungryAt(hour)) return "hungry";
            return hour < 8 ? "morning" : hour >= 18 ? "evening" : "day";
        }

        public static IReadOnlyList<string> Lines(string moment)
        {
            if (lines == null) lines = Read(Resources.Load<TextAsset>(LinesPath)?.text);
            return lines.TryGetValue(moment, out List<string> known) ? known : Array.Empty<string>();
        }

        /// <summary>One line for the moment, never the same as before when there is another.</summary>
        public static string Pick(string moment, float roll, string before)
        {
            IReadOnlyList<string> all = Lines(moment);
            if (all.Count == 0) return null;
            int at = Mathf.Min(all.Count - 1, (int)(Mathf.Clamp01(roll) * all.Count));
            return all[at] == before ? all[(at + 1) % all.Count] : all[at];
        }

        /// <summary>moment,line - everything after the first comma belongs to the line.</summary>
        public static Dictionary<string, List<string>> Read(string csv)
        {
            var known = new Dictionary<string, List<string>>();
            string[] rows = (csv ?? string.Empty).Split('\n');
            for (int i = 1; i < rows.Length; i++)
            {
                int cut = rows[i].IndexOf(',');
                if (cut <= 0) continue;
                string moment = rows[i].Substring(0, cut).Trim(), words = rows[i].Substring(cut + 1).Trim();
                if (words.Length == 0) continue;
                if (!known.TryGetValue(moment, out List<string> list)) known[moment] = list = new List<string>();
                list.Add(words);
            }
            return known;
        }

        /// <summary>How fond it is of the hero, 0 to 100. Kept as text like everything a New Game puts back.</summary>
        public static int Bond
        {
            get => int.TryParse(PlayerPrefs.GetString(PlayerPrefsKey, "0"), out int kept) ? Farm.AnimalAffectionRules.ClampAffection(kept) : 0;
            private set
            {
                PlayerPrefs.SetString(PlayerPrefsKey, Farm.AnimalAffectionRules.ClampAffection(value).ToString());
                PlayerPrefs.Save();
            }
        }

        /// <summary>A stroke on the head. Tells the new bond.</summary>
        public static int Stroked()
        {
            Bond += Farm.AnimalAffectionRules.PetGain;
            return Bond;
        }
    }
}
