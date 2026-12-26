using System;
using FantasyMerchant.Economy;
using FantasyMerchant.World;
using UnityEngine.UI;

namespace FantasyMerchant.Sounds
{
    /// <summary>What the noise of something is called in the table. Whoever wears a picture is known by the name of the picture.</summary>
    public static class SoundNames
    {
        public const string Lender = "ape_wreck";
        private static readonly string[] Drinks = { "Drink", "Juice", "Smoothie", "Tea", "Milk", "Beer", "Wine", "Cider", "Coffee", "Potion" };
        private static readonly string[] Never = { "not enough", "is broken", "is full", "is empty", "bag full", "can't", "cannot", "could not", "failed", "not ready", "unavailable", "cooldown" };
        private static readonly string[] First = { "Need ", "No ", "Nothing ", "Invalid ", "Already ", "You don't ", "Enter your house", "Exit your house" };
        private const string Mob = "mob_", Boss = "boss_", Raider = "boss_BS0", Tool = "i_";

        public static bool IsBoss(string picture) => picture != null && picture.StartsWith(Boss, StringComparison.Ordinal);

        /// <summary>As tall as a house: the bosses that come to the town, and the money lender when he comes for it.</summary>
        public static bool IsGiant(string picture) => picture == Lender || picture != null && picture.StartsWith(Raider, StringComparison.Ordinal);

        /// <summary>The cry of a monster that is struck. The hero has none here: see <see cref="SoundDeeds.Hurt"/>.</summary>
        public static string Pain(string picture) => IsBoss(picture) ? "ouch_boss" : Of("ouch_", picture);

        /// <summary>What is heard when it falls.</summary>
        public static string[] End(string picture) =>
            IsBoss(picture) ? new[] { "ouch_boss", Roar(picture) } : Of("gone_", picture) is { } last ? new[] { last, "puff" } : Array.Empty<string>();

        /// <summary>Every boss roars in its own way; one that is new here borrows a voice.</summary>
        public static string Roar(string picture)
        {
            if (picture == Lender) return "roar_APE";
            if (!IsBoss(picture)) return null;
            string own = "roar_" + picture.Substring(Boss.Length);
            return SoundTable.Find(own) != null ? own : "roar_BS002";
        }

        private static string Of(string kind, string picture)
        {
            if (picture == null || !picture.StartsWith(Mob, StringComparison.Ordinal)) return null;
            string own = kind + picture.Substring(Mob.Length);
            return SoundTable.Find(own) != null ? own : kind + "MS001";
        }

        /// <summary>Drinks are known by the end of their names; everything else is chewed.</summary>
        public static bool IsDrink(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return false;
            foreach (string word in Drinks)
                if (itemId.TrimEnd().EndsWith(word, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        /// <summary>What a piece of work sounds like; null for one that is silent or has a sound of another kind.</summary>
        /// <param name="soil">The tool goes into earth, not into wood or stone.</param>
        public static string Toil(WorldToil how, string thing, bool soil = false) => how switch
        {
            WorldToil.Reap => "sickle",
            WorldToil.Pour => "pour",
            WorldToil.Sow => "sow",
            WorldToil.Pick => Grew(thing) ? "harvest" : null,                       // an egg only goes into the bag
            WorldToil.Pat => "yip",
            WorldToil.Chop => soil ? "hoe" : Kind(thing) switch { FarmToolSubType.Axe => "chop", FarmToolSubType.Shovel => "mine", _ => "hoe" },
            _ => null,
        };

        private static bool Grew(string thing) =>
            thing == null || !thing.StartsWith(Tool, StringComparison.Ordinal) || !ItemDatabase.TryGetItem(thing.Substring(Tool.Length), out ItemDbEntry what) || what.category != "animal_product";

        private static FarmToolSubType Kind(string thing) =>
            thing != null && thing.StartsWith(Tool, StringComparison.Ordinal) && ItemTypeRules.TryGetFarmToolSubType(thing.Substring(Tool.Length), out FarmToolSubType kind) ? kind : FarmToolSubType.None;

        /// <summary>True for a message that says no: not enough gold, a full bag, a broken tool, or something else first.</summary>
        public static bool Refuses(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            if (message.IndexOf('\u26A0') >= 0) return true;
            foreach (string word in Never)
                if (message.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            foreach (string word in First)
                if (message.StartsWith(word, StringComparison.OrdinalIgnoreCase)) return true;
            return Before(message);
        }

        // "Water the crop first" says no, "after the first heart" does not: the word closes what has to be done.
        private static bool Before(string message)
        {
            const string Word = " first";
            for (int at = message.IndexOf(Word, StringComparison.OrdinalIgnoreCase); at >= 0; at = message.IndexOf(Word, at + 1, StringComparison.OrdinalIgnoreCase))
            {
                string rest = message.Substring(at + Word.Length);
                if (rest.Length == 0 || ".,!)".IndexOf(rest[0]) >= 0 || rest.StartsWith(" (", StringComparison.Ordinal)) return true;
            }
            return false;
        }

        /// <summary>What is heard when this is pressed: a button, one that cannot be pressed now, or a small step for all that is set and not pressed.</summary>
        public static string Press(Selectable what) => !what ? null : !what.IsInteractable() ? "deny" : what is Button ? "press" : "tick";
    }
}
