using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// What the money lender writes, and when. The words are rows of ApeWarningMessages.csv: from how many days on, the words, the occasion,
    /// the stamp and what the player may answer. Several rows for one occasion take turns.
    /// </summary>
    public static class ApeLetterRules
    {
        public const string Path = "Data/ApeWarningMessages";
        public const string Morning = "morning", Hammer = "hammer", Empty = "empty", Bedtime = "bedtime", Paid = "paid", Late = "late", Short = "short", Road = "road";

        public readonly struct Letter
        {
            public readonly int Days;
            public readonly string Words, When, Stamp, Answer;
            public Letter(int days, string words, string when, string stamp, string answer) { Days = days; Words = words; When = when; Stamp = stamp; Answer = answer; }
        }

        private static List<Letter> letters;

        public static IReadOnlyList<Letter> Letters => letters ??= Read(Resources.Load<TextAsset>(Path)?.text);

        public static List<Letter> Read(string csv)
        {
            var read = new List<Letter>();
            foreach (string line in (csv ?? "").Split('\n').Skip(1))
            {
                string[] p = line.Trim().Split(',');
                if (p.Length < 5 || !int.TryParse(p[0].Trim(), out int days) || p[1].Trim().Length == 0) continue;
                read.Add(new Letter(Mathf.Max(0, days), p[1].Trim(), p[2].Trim(), p[3].Trim(), p[4].Trim()));
            }
            return read;
        }

        /// <summary>The row for an occasion with the most days that have been reached; rows alike take turns.</summary>
        public static Letter Pick(string when, int days, int turn)
        {
            Letter[] some = Letters.Where(q => q.When == when && q.Days <= days).ToArray();
            if (some.Length == 0) return new Letter(days, "You owe me {debt} G.", when, "", "Later");
            int most = some.Max(q => q.Days);
            some = some.Where(q => q.Days == most).ToArray();
            return some[(turn % some.Length + some.Length) % some.Length];
        }

        public static string Fill(string words, int debt, int gold, string building) => words
            .Replace("{debt}", Number(debt)).Replace("{gold}", Number(gold)).Replace("{building}", string.IsNullOrEmpty(building) ? "town" : building);

        public static string Number(int n) => Mathf.Max(0, n).ToString("N0", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>How he looks: friendly on the first day, cross on the second, with his hammer from the third.</summary>
        public static string Mood(string when, int days) => when switch
        {
            Paid or Late or Short => "laugh",
            Morning when days <= 1 => "sweet",
            Morning when days <= 2 => "cross",
            _ => "hammer",
        };

        /// <summary>Days that may be missed before he comes; the letter counts them with hammers.</summary>
        public static int FreeDays => LoanDelinquencyActionRules.SabotageThresholdDays;

        public static string DaysLate(int days) => days == 1 ? "1 day late" : $"{Mathf.Max(0, days)} days late";

        /// <summary>The last evening on which paying still keeps him at home, and every evening after it.</summary>
        public static bool WarnsAtBedtime(bool loan, int days) => loan && days >= FreeDays;
    }
}
