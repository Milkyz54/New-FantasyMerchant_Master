using System;
using System.Collections.Generic;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Sea
{
    public enum SeaTier { Common, Uncommon, Rare, Special, Trash }

    /// <summary>The water under the boat at this moment, as far as a fish cares.</summary>
    public struct SeaWater
    {
        /// <summary>The place whose water this is (<see cref="SeaPlaces"/>), or null far out.</summary>
        public string Place;
        public SkyKind Sky;
        public SeasonType Season;
        public float Hour;
        /// <summary>Yesterday's sky was a storm; tomorrow's brings rain; the seventh day, on which a receipt swims by.</summary>
        public bool AfterStorm, RainComes, SeventhDay;
        /// <summary>The town's carbon, as the city's own board shows it.</summary>
        public int Carbon;

        public readonly int Waves => SeaRules.Waves(Sky);
        public readonly bool Night => Hour >= SeaFish.NightFrom || Hour < 5f;
        public readonly bool Rain => Sky is SkyKind.Drizzle or SkyKind.Rain or SkyKind.HeavyRain or SkyKind.Storm;
        public readonly bool Downpour => Sky is SkyKind.HeavyRain or SkyKind.Storm;
    }

    /// <summary>One of the twenty-four that live in The Long Blue: what it is called, what Noland pays, how long it grows, and when and where it bites.</summary>
    public sealed class SeaFish
    {
        public const float NightFrom = 19f;
        public const int Kinds = 24;

        public readonly string Id, Name, About, Where;
        public readonly SeaTier Tier;
        public readonly int Price, Least, Most;
        /// <summary>The only place it lives, or null.</summary>
        public readonly string Place;
        private readonly Func<SeaWater, bool> when;

        private SeaFish(SeaTier tier, string id, string name, int price, int least, int most, string place, string where, string about, Func<SeaWater, bool> when = null) =>
            (Tier, Id, Name, Price, Least, Most, Place, Where, About, this.when) = (tier, "sea_" + id, name, price, least, most, place, where, about, when);

        /// <summary>The name of its large picture.</summary>
        public string Art => Id.Substring(4);

        public bool Bites(in SeaWater water) => (Place == null || Place == water.Place) && (when == null || when(water));

        /// <summary>The same, wherever the boat is: only the hour, the sky and the season.</summary>
        public bool Awake(in SeaWater water) => when == null || when(water);

        public static readonly SeaFish[] All =
        {
            new(SeaTier.Common, "kelp", "Ribbon Kelp", 12, 30, 90, null, "Everywhere", "It tied the bow itself."),
            new(SeaTier.Common, "shrimp", "Lantern Shrimp", 14, 6, 18, "coral", "Coral Crown, at night", "Carries a light. Afraid of the dark.", w => w.Night),
            new(SeaTier.Common, "sardine", "Tin Sardine", 16, 9, 22, null, "Everywhere", "Not in the tin yet. Practising."),
            new(SeaTier.Common, "jelly", "Button Jelly", 18, 8, 26, null, "At night, in calm water", "Comes undone a lot.", w => w.Night && w.Waves <= 2),
            new(SeaTier.Common, "squid", "Pebble Squid", 24, 10, 28, null, "On rainy days", "Collects pebbles. Has a favourite.", w => w.Rain),
            new(SeaTier.Common, "crab", "Grumble Crab", 30, 12, 30, "cat", "Cat’s Nap", "Has complained about the waves since breakfast."),

            new(SeaTier.Uncommon, "seahorse", "Candy Seahorse", 45, 8, 21, "blossom", "Blossom Isle", "They sleep holding tails, so nobody floats off."),
            new(SeaTier.Uncommon, "inkcap", "Inkcap Octopus", 52, 25, 60, "whale", "The Whale Road", "Inks when it is shy. It is shy."),
            new(SeaTier.Uncommon, "moonray", "Moon Ray", 58, 40, 95, null, "On clear nights", "The spots on its back follow the moon.", w => w.Night && SeaRules.Clear(w.Sky)),
            new(SeaTier.Uncommon, "nautilus", "Clockshell Nautilus", 66, 12, 24, "teapot", "Teapot Isle", "Always one minute slow."),
            new(SeaTier.Uncommon, "betta", "Fan-dancer Betta", 72, 7, 16, "blossom", "Blossom Isle, in summer", "Will not leave the hook until somebody claps.", w => w.Season == SeasonType.Summer),
            new(SeaTier.Uncommon, "snail", "Teapot Snail", 80, 10, 25, "teapot", "Teapot Isle", "There is warm tea in it. Nobody asks."),

            new(SeaTier.Rare, "angler", "Lamp Angler", 120, 35, 80, "whale", "The Whale Road, at night", "Looks fierce. Reads before bed.", w => w.Night),
            new(SeaTier.Rare, "oarfish", "Ribbon Oarfish", 140, 210, 640, null, "In winter, and before rain", "Comes up when the weather is about to turn.", w => w.Season == SeasonType.Winter || w.RainComes),
            new(SeaTier.Rare, "umbrella", "Umbrella Squid", 155, 45, 110, null, "In heavy rain", "Opens when it rains. It lives under water.", w => w.Downpour),
            new(SeaTier.Rare, "isopod", "Mailbag Isopod", 170, 20, 48, "margin", "Red Margin Waters", "The post of the sea bed. Nothing has ever arrived."),
            new(SeaTier.Rare, "uncle", "Old Uncle Coelacanth", 190, 110, 195, "pine", "Pine Rest", "Calls everybody “grandchild”."),
            new(SeaTier.Rare, "carpenter", "Carpenter Shark", 220, 140, 310, "margin", "Red Margin Waters", "Mends boats. Is paid in nails."),

            new(SeaTier.Special, "manta", "Starlit Manta", 320, 280, 620, null, "On clear nights", "Its stars match tonight’s sky. All but one.", w => w.Night && SeaRules.Clear(w.Sky)),
            new(SeaTier.Special, "receipt", "Receipt Fish", 360, 24, 41, null, "Every seventh day", "There is writing on it. One line at a time.", w => w.SeventhDay),
            new(SeaTier.Special, "mirror", "Mirrorfish", 400, 30, 66, null, "On foggy days", "Its reflection is half a second late.", w => SeaRules.Foggy(w.Sky)),
            new(SeaTier.Special, "sailfish", "Sunset Sailfish", 440, 170, 330, null, "Summer evenings, 17:00–19:00", "It keeps yesterday’s evening in its fin.", w => w.Season == SeasonType.Summer && w.Hour >= SeaRules.SunsetFrom && w.Hour < SeaRules.SunsetUntil),
            new(SeaTier.Special, "dragon", "Aurora Dragonfish", 520, 90, 240, null, "Winter nights", "Northern lights with a face. Very shy.", w => w.Season == SeasonType.Winter && w.Night),
            new(SeaTier.Special, "oyster", "King Pearl Oyster", 600, 38, 72, "coral", "Coral Crown, the day after a storm", "Wears a crown. Will not say of where.", w => w.Season == SeasonType.Rainy && w.AfterStorm),
        };

        /// <summary>What a dirty town sends out to sea.</summary>
        public static readonly SeaFish[] Litter =
        {
            new(SeaTier.Trash, "invoice", "Soggy Invoice", 0, 20, 30, null, "Where the town is dirty", "Overdue. And now also wet."),
            new(SeaTier.Trash, "tin", "Dented Tin", 0, 8, 12, null, "Where the town is dirty", "A sardine moved out of it."),
            new(SeaTier.Trash, "boot", "Right Boot", 0, 26, 31, null, "Where the town is dirty", "Noland collects the left ones."),
        };

        private static Dictionary<string, SeaFish> byId;

        public static SeaFish Of(string id)
        {
            if (byId == null)
            {
                byId = new Dictionary<string, SeaFish>(StringComparer.OrdinalIgnoreCase);
                foreach (var one in All) byId[one.Id] = one;
                foreach (var one in Litter) byId[one.Id] = one;
            }
            return id != null && byId.TryGetValue(id.Trim(), out var fish) ? fish : null;
        }

        /// <summary>Its number in the Sea Book, from 0; -1 for what is not in it.</summary>
        public static int Page(string id) => Array.FindIndex(All, one => string.Equals(one.Id, id, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The waters that have fish of their own.</summary>
    public static class SeaPlaces
    {
        public const string Whale = "whale", Margin = "margin";
        private const float Near = 9f;

        /// <summary>Whose water the boat is in; null far out. The Whale Road and the Red Margin have no island and are named after themselves.</summary>
        public static string At(UnityEngine.Vector2 boat, bool noNameThere)
        {
            string found = null;
            float best = Near;
            foreach (var isle in SeaMap.Isles)
            {
                if (isle.IsCoast || isle.Id == SeaMap.NoName && !noNameThere) continue;
                var off = boat - isle.Middle;
                float far = new UnityEngine.Vector2(UnityEngine.Mathf.Max(0f, UnityEngine.Mathf.Abs(off.x) - isle.Half.x), UnityEngine.Mathf.Max(0f, UnityEngine.Mathf.Abs(off.y) - isle.Half.y)).magnitude;
                if (far >= best) continue;
                best = far;
                found = isle.Id;
            }
            if (found != null) return found;
            var red = boat - SeaMap.RedMargin;
            if (UnityEngine.Mathf.Abs(red.x) <= SeaMap.RedMarginHalf.x && UnityEngine.Mathf.Abs(red.y) <= SeaMap.RedMarginHalf.y) return Margin;
            var road = boat - SeaMap.WhaleRoad;
            return UnityEngine.Mathf.Abs(road.x) <= 24f && UnityEngine.Mathf.Abs(road.y) <= 9f ? Whale : null;
        }

        /// <summary>Its name as the map writes it.</summary>
        public static string Name(string id)
        {
            if (id == Whale) return SeaWords.WhaleRoad;
            if (id == Margin) return SeaWords.RedMargin;
            foreach (var isle in SeaMap.Isles) if (isle.Id == id) return isle.Name;
            return SeaWords.OpenWater;
        }

        /// <summary>Where on the chart it is.</summary>
        public static UnityEngine.Vector2 Middle(string id)
        {
            if (id == Whale) return SeaMap.WhaleRoad;
            if (id == Margin) return SeaMap.RedMargin;
            foreach (var isle in SeaMap.Isles) if (isle.Id == id) return isle.Middle;
            return default;
        }
    }
}
