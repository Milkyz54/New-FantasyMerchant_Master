using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>How much is made of it when it is earned: a plain notice, one with a crown, or the great one for the last of all.</summary>
    public enum TrophyShow { Plain, Loud, Last }

    /// <summary>One of the eighty achievements as it stands in the list. Who has earned it is another matter: <see cref="ITrophyRecord"/>.</summary>
    public sealed class Trophy
    {
        public readonly int Number;
        /// <summary>Its name for the shop it will be registered in one day. The player never sees it.</summary>
        public readonly string Id;
        public readonly bool Hidden;
        public readonly long Goal;
        public readonly TrophyShow Show;
        public readonly string Name, Tale;

        public Trophy(int number, string id, bool hidden, long goal, TrophyShow show, string name, string tale)
        {
            Number = number;
            Id = id;
            Hidden = hidden;
            Goal = goal;
            Show = show;
            Name = name;
            Tale = tale;
        }

        /// <summary>1 to 10; eight to a group.</summary>
        public int Group => (Number - 1) / TrophyList.PerGroup + 1;

        /// <summary>It is earned by doing something many times.</summary>
        public bool Counted => Goal > 1;
    }

    /// <summary>The eighty achievements in their order, from Resources/Achievements/List.txt (made and checked by Doc/Dev/Achievements/Data/make.py).</summary>
    public static class TrophyList
    {
        public const string Path = "Achievements/List";
        public const int Groups = 10, PerGroup = 8;

        /// <summary>The groups as the list on the left calls them, and as they are written over the niches. The first stands for all of them.</summary>
        public static readonly string[] Short = { "All Trophies", "Trading", "Farm & Fish", "My Town", "Battle", "Hearts & Rings", "Plumhollow", "Pearlmere", "Pawprint Harbor", "The Forgotten Debt", "Secrets" };
        public static readonly string[] Full =
        {
            "All Trophies", "Trade and Income", "Farming and Fishing", "Building a Town", "Battles and Dungeons", "Friendship and Marriage", "Plumhollow", "Pearlmere and the Long Blue", "Pawprint Harbor",
            "The Forgotten Debt and The Empty Seat", "Secrets and Laughter",
        };

        private static Trophy[] all;

        public static IReadOnlyList<Trophy> All => all ??= Read(Resources.Load<TextAsset>(Path));

        /// <summary>The one with this number, or nothing.</summary>
        public static Trophy Get(int number) => number >= 1 && number <= All.Count ? All[number - 1] : null;

        private static Trophy[] Read(TextAsset list)
        {
            if (!list) return Array.Empty<Trophy>();
            var read = new List<Trophy>();
            foreach (string line in list.text.Split('\n'))
            {
                string[] p = line.Trim().Split('|');
                if (p.Length != 7) continue;
                read.Add(new Trophy(int.Parse(p[0]), p[1], p[2] == "hidden", long.Parse(p[3]), p[4] switch { "last" => TrophyShow.Last, "loud" => TrophyShow.Loud, _ => TrophyShow.Plain }, p[5], p[6]));
            }

            return read.ToArray();
        }
    }
}
