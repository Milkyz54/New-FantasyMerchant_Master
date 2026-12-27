using System;
using System.Collections.Generic;
using System.Globalization;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Reads what the detail windows say about a thing and finds every line its place on the card: the kind of thing under its name, the grade on
    /// the ribbon, the number of pieces on the tag, and all the rest as rows. The words themselves are written where they always were.
    /// </summary>
    public static class ItemCardRules
    {
        public enum Shape { Fact, Bar, Head, Point, Note, Warning }

        public sealed class Row
        {
            public Shape Shape;
            public string Icon, Words, Value = string.Empty;
            public float Share;                         // how much of a bar is full
        }

        public sealed class Card
        {
            public string Sort = string.Empty, Grade = string.Empty, Count = string.Empty;
            public int Level;                           // 0 no grade, 1 common to 5 legendary
            public readonly List<Row> Rows = new();
        }

        private const string Between = " · ", Bullet = "• ", Restore = "Restore ";
        private static readonly string[] Grades = { "Common", "Uncommon", "Rare", "Epic", "Legendary" };

        public static Card Read(string words)
        {
            var card = new Card();
            foreach (string line in (words ?? string.Empty).Split('\n'))
            {
                string[] parts = line.Trim().Split(new[] { Between }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string part in parts) Put(card, part.Trim(), parts.Length > 1);
            }

            // A meal says twice what it gives back, once as a number and once as what happens. Once is enough, and needs no headline.
            foreach (Row told in card.Rows.FindAll(r => r.Words.StartsWith(Restore, StringComparison.Ordinal)))
                card.Rows.RemoveAll(r => Restore + r.Words == told.Words && told.Value.StartsWith(r.Value + " ", StringComparison.Ordinal));
            card.Rows.RemoveAll(r => r.Shape == Shape.Head && r.Words == "Effect");
            return card;
        }

        private static void Put(Card card, string text, bool several)
        {
            bool point = text.StartsWith(Bullet, StringComparison.Ordinal);
            if (point) text = text.Substring(Bullet.Length);
            if (text.Length == 0) return;
            if (text[text.Length - 1] == ':')
            {
                Add(card, Shape.Head, text.Contains("caps") ? "cap" : "flag", text.TrimEnd(':'));
                return;
            }
            if (char.IsDigit(text[0]) && text.EndsWith(" min", StringComparison.Ordinal) && card.Rows.Count > 0)
            {
                card.Rows[card.Rows.Count - 1].Value += ", " + text;                            // how long the effect before it lasts
                return;
            }

            int at = text.IndexOf(": ", StringComparison.Ordinal), gap = 2;
            if (at < 0) { at = SignedNumber(text); gap = 1; }
            if (at < 0 && several) at = text.IndexOf(' ');
            if (at <= 0)
            {
                if (card.Sort.Length == 0 && card.Rows.Count == 0) card.Sort = text;
                else Add(card, Shape.Note, "note", text);
                return;
            }

            string name = text.Substring(0, at), value = text.Substring(at + gap).Trim();
            switch (name)
            {
                case "ID": break;                                                              // a code tells the player nothing
                case "Category": card.Sort = card.Sort.Length == 0 ? value : card.Sort + Between + value; break;
                case "Grade": card.Grade = value; card.Level = Math.Max(1, Array.IndexOf(Grades, value) + 1); break;
                case "Quantity" or "Owned": card.Count = value; break;
                case "Status": Add(card, Shape.Warning, "warn", value); break;
                case "Durability": Add(card, Shape.Bar, IconOf(name), name, value).Share = Share(value); break;
                case "Payback" when value == "no payback": Add(card, Shape.Fact, IconOf(name), name, "none"); break;
                default: Add(card, point ? Shape.Point : Shape.Fact, IconOf(name), name, value); break;
            }
        }

        private static Row Add(Card card, Shape shape, string icon, string words, string value = "")
        {
            var row = new Row { Shape = shape, Icon = icon, Words = words, Value = value };
            card.Rows.Add(row);
            return row;
        }

        /// <summary>Where the space before a number with its sign is: "Crit +5%", "Swap cooldown -10% max".</summary>
        private static int SignedNumber(string text)
        {
            for (int i = 1; i < text.Length - 2; i++) if (text[i] == ' ' && text[i + 1] is '+' or '-' && char.IsDigit(text[i + 2])) return i;
            return -1;
        }

        private static float Share(string value)
        {
            string[] of = value.Split('/');
            return of.Length == 2 && float.TryParse(of[0], NumberStyles.Any, CultureInfo.InvariantCulture, out float now)
                && float.TryParse(of[1], NumberStyles.Any, CultureInfo.InvariantCulture, out float full) && full > 0f ? Math.Clamp(now / full, 0f, 1f) : 1f;
        }

        private static string IconOf(string words) => words switch
        {
            "Sell price" => "coin",
            "NPC price" or "Shop price" => "price",
            "Upgrade tier" or "Buff Crit" => "star",
            "Durability" => "hammer",
            "Footprint" => "plan",
            "Income/day" or "Goods/day" => "up",
            "Opex/day" => "down",
            "Payback" => "days",
            "Effect" or "Also" => "plus",
            "HP" or "Restore HP" => "heart",
            "Stamina" or "Restore Stamina" => "bolt",
            "Buff ATK" => "sword",
            "Buff DEF" => "shield",
            "Buff Speed" => "boot",
            "Product" => "basket",
            "Feed" => "wheat",
            _ => "note",
        };
    }
}
