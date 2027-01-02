using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>What is on the screen now, as far as an ear cares.</summary>
    public struct SoundScene
    {
        public string Name;
        /// <summary>The part of a place that has a tune of its own: the quarters of Pearlmere, and the sea while the Overdue Fleet is near.</summary>
        public string Part;
        public float Hour;
        public bool InHouse;
        public int Floor;
        /// <summary>Scenes that are played over the game.</summary>
        public bool Logo, Title, Story, Wedding, Summon, BossShown;
        /// <summary>The hero stands before a boss, or one is loose in the market.</summary>
        public bool BossMet, RaidBoss;

        public readonly bool Told => Logo || Title || Story || Wedding || Summon || BossShown;
        public readonly bool Outdoors => Name is "CityIndoor" or "ForestZone" or "LakeZone" or "OpenSea" or "Plumhollow" || Name == "Main" && !InHouse;
        public readonly bool Dungeon => Name == "Dungeon";
        public readonly bool Shop => Name != null && Name.StartsWith(SoundRules.ShopPrefix, StringComparison.Ordinal);
        public readonly bool Night => SoundRules.IsNight(Hour);
    }

    /// <summary>The sky, each part from 0 to 1, and what the hero stands close to: 1 beside it, 0 out of earshot.</summary>
    public struct SoundAround
    {
        public float Rain, Snow, Storm, Wind, Winter, Mist, Runoff;
        public float Falls, Brook, Shore, Fire;
        /// <summary>The waves under the boat, 1 to 4; 0 on land.</summary>
        public int Swell;
        /// <summary>How fast the boat runs, 0 at anchor to 1.</summary>
        public float Way;
    }

    /// <summary>A voice that is heard now and then: one of these, about every so many seconds.</summary>
    public readonly struct SoundCall
    {
        public readonly string[] Ids;
        public readonly float Every, Loud;

        public SoundCall(float every, float loud, params string[] ids)
        {
            Every = every;
            Loud = loud;
            Ids = ids;
        }
    }

    /// <summary>
    /// Which tune belongs to a place and an hour, and what else is in the air there. It only answers; <see cref="SoundHost"/> plays.
    /// </summary>
    public static class SoundRules
    {
        public const string ShopPrefix = "ShopInterior_";
        public const float Evening = 19f, Morning = 6f;

        public static readonly string[] Airs = { "mist_air", "flood_street", "wind", "leaves", "falls", "brook", "waves", "rain", "rain_hard", "storm", "snow", "crickets", "cave", "fire", "sea_waves", "sea_gale", "deep_air", "paw_still", "boat_wake" };

        public static bool IsNight(float hour) => hour >= Evening || hour < Morning;

        /// <summary>The tune for what is on the screen, or null where there should be none: a boss's opening and the summoning bring their own.</summary>
        public static string Tune(in SoundScene now)
        {
            if (now.Logo || now.Summon || now.BossShown) return null;
            if (now.Wedding) return "wedding";
            if (now.Story) return "story";
            if (now.Title) return "title";
            if (now.BossMet) return "boss";
            if (now.RaidBoss) return "raid";
            return now.Name switch
            {
                "Main" => now.Night ? "home_night" : now.InHouse ? "house" : "home_day",
                "CityIndoor" => now.Night ? "market_night" : "market_day",
                "ForestZone" => "forest",
                "OpenSea" when now.Part == "fleet" => "fleet",
                "OpenSea" => now.Night ? "sea_night" : "sea_day",
                "LakeZone" => "lake",
                "Plumhollow" => now.Night ? "plum_night" : "plum_day",
                "PawprintHarbor" => now.Part == "dream" ? "paw_dream" : "paw_town",
                "Barn" => now.Night ? "home_night" : "barn",
                "Dungeon" => Floor(now.Floor),
                "Pearlmere" => now.Part switch { "hall" => "pearl_hall", "old" => "pearl_old", "grey" => "pearl_grey", "day" => "pearl_day", "night" => "pearl_night", _ => now.Night ? "pearl_night" : "pearl_day" },
                _ => now.Shop ? Shop(now.Name.Substring(ShopPrefix.Length)) : null,
            };
        }

        /// <summary>The further down, the darker: caves, crypts, the hot halls, and the last door.</summary>
        public static string Floor(int floor) => floor switch
        {
            <= 3 => "dungeon_1",
            5 or 6 => "dungeon_3",
            >= 10 => "dungeon_4",
            _ => "dungeon_2",
        };

        private static string Shop(string shop) => shop switch
        {
            "ApeLoan" => "ape",
            "Fortune" => "fortune",
            "Wedding" => "boutique",
            "Cake" or "Brewery" or "Pharmacy" => "kitchen",
            "Material" or "Building" or "Construction" => "workshop",
            _ => "shop",
        };

        /// <summary>How much of an air is heard, 0 to 1, before the table's own loudness.</summary>
        public static float Air(string id, in SoundScene now, in SoundAround near)
        {
            if (now.Told || now.Name == null) return 0f;
            if (now.Name == "PawprintHarbor") return id switch { "paw_still" => now.Part == null ? 1f : .3f, "falls" => .7f * near.Falls, "fire" => now.Part == "hearth" ? .55f : 0f, _ => 0f };
            if (now.Name == "Pearlmere") return id == "deep_air" ? now.Part == "hall" ? .45f : 1f : 0f;
            if (now.Dungeon)
                return id switch
                {
                    "cave" => now.Floor is 5 or 6 ? .5f : 1f,
                    "fire" => Mathf.Max(now.Floor is 5 or 6 ? .8f : 0f, .7f * near.Fire),
                    "wind" => now.Floor == 8 ? .5f : 0f, // the Cursed Forest
                    _ => 0f,
                };
            if (!now.Outdoors)
                return now.InHouse || now.Shop || now.Name == "Barn"
                    ? id switch { "rain" => near.Storm > 0f || near.Rain > .75f ? 0f : .45f * near.Rain, "rain_hard" => near.Rain > .75f ? .45f * near.Rain : 0f, "storm" => .35f * near.Storm, "snow" => .3f * near.Snow, _ => 0f }
                    : 0f;
            bool wild = now.Name is "ForestZone" or "LakeZone" or "OpenSea";
            float still = 1f - Mathf.Max(near.Rain, near.Snow), green = 1f - .85f * near.Winter;
            return id switch
            {
                "mist_air" => near.Mist,
                "flood_street" => now.Name == "CityIndoor" ? near.Storm * near.Runoff : 0f,
                "wind" => Mathf.Clamp01((wild ? .75f : now.Name == "Main" ? .30f : .18f) + .6f * near.Wind) * (1f - .7f * near.Storm) * (1f - .55f * near.Mist),
                "leaves" => (now.Name == "ForestZone" ? .8f : now.Name == "Main" ? .35f : .2f) * green * (.35f + .65f * still),
                "falls" => near.Falls * (1f - .6f * near.Winter),
                "brook" => near.Brook * (1f - .8f * near.Winter),
                "fire" => .8f * near.Fire * (1f - .7f * near.Rain),
                "waves" => now.Name == "LakeZone" ? .30f + .70f * near.Shore : 0f,
                "sea_waves" => now.Name == "OpenSea" ? 1f : 0f,
                "boat_wake" => now.Name == "OpenSea" ? near.Way : 0f,
                "sea_gale" => now.Name == "OpenSea" && near.Swell >= 3 ? near.Swell >= 4 ? 1f : .55f : 0f,
                "rain" => near.Rain > .75f ? 0f : Mathf.Clamp01(near.Rain * 1.4f),
                "rain_hard" => near.Rain > .75f ? near.Rain : 0f,
                "storm" => near.Storm,
                "snow" => Mathf.Max(near.Snow, .25f * near.Winter),
                "crickets" => now.Night ? green * still * still * (now.Name == "CityIndoor" ? .5f : 1f) * (near.Winter > .5f ? 0f : 1f) : 0f,
                _ => 0f,
            };
        }

        private static readonly string[] Birds = { "bird_1", "bird_2", "bird_3", "bird_5", "bird_6" };
        private static readonly SoundCall[]
            ForestDay = { new(3.2f, 1f, Birds), new(5.5f, .55f, Birds), new(38f, .7f, "bird_4") },
            ForestNight = { new(19f, .8f, "owl"), new(9f, .5f, "frog") },
            HomeDay = { new(6.5f, .7f, Birds), new(17f, .4f, Birds) },
            HomeNight = { new(34f, .5f, "owl"), new(13f, .35f, "frog") },
            MarketDay = { new(10f, .5f, Birds) },
            LakeDay = { new(8f, .9f, "gull"), new(9f, .8f, "gull_far"), new(21f, .4f, "seal", "seal_low") },
            LakeNight = { new(26f, .5f, "gull_far"), new(24f, .4f, "seal_low"), new(12f, .4f, "frog") },
            SeaDay = { new(17f, .8f, "sea_gulls"), new(13f, .5f, "gull_far") },
            Offshore = { new(31f, .35f, "gull_far") },
            UnderTheSea = { new(17f, .30f, "bubbles"), new(71f, .30f, "whale") },
            Underground = { new(4.6f, .8f, "drip", "drip_low"), new(7.5f, .4f, "drip", "drip_low") },
            Quiet = Array.Empty<SoundCall>();

        /// <summary>The voices of a place. Birds keep still in the rain, and most of them are away in winter.</summary>
        public static IReadOnlyList<SoundCall> Calls(in SoundScene now, in SoundAround near)
        {
            if (now.Told) return Quiet;
            if (now.Dungeon) return now.Floor is 5 or 6 ? Quiet : Underground;
            if (now.Name == "Pearlmere") return now.Part == "hall" ? Quiet : UnderTheSea;
            if (!now.Outdoors || near.Rain > .5f || near.Snow > .5f) return Quiet;
            return now.Name switch
            {
                "ForestZone" => now.Night ? ForestNight : ForestDay,
                "LakeZone" => now.Night ? LakeNight : LakeDay,
                "OpenSea" => now.Night ? Quiet : near.Shore > .25f ? SeaDay : Offshore,
                "Plumhollow" => Quiet,                                          // no bird has found the way in
                "Main" => now.Night ? HomeNight : HomeDay,
                _ => now.Night ? Quiet : MarketDay,
            };
        }

        /// <summary>In winter there are longer pauses between the calls of birds and frogs, not between those of seals and gulls.</summary>
        public static float Pause(in SoundCall call, float winter) =>
            call.Every * (winter > .5f && Array.TrueForAll(call.Ids, id => id.StartsWith("bird", StringComparison.Ordinal) || id == "frog") ? 3f : 1f);

        /// <summary>What is heard on the way from one scene into another.</summary>
        public static string Way(string from, string to)
        {
            if (from == null || to == null || from == to) return null;
            if (to.StartsWith(ShopPrefix, StringComparison.Ordinal)) return "shop_bell";
            return from.StartsWith(ShopPrefix, StringComparison.Ordinal) || from == "Barn" || to == "Barn" ? "door" : "warp";
        }

        /// <summary>
        /// True where a short piece does not start while another one is heard: a level more and a chest wait for nothing and are not missed, and
        /// the dance with a boss's heart goes on to the music of the victory.
        /// </summary>
        public static bool GivesWay(string next, string now) => now != null && Weight(next) < Weight(now);

        private static int Weight(string piece) => piece switch
        {
            "found" or "levelup" or "skillup" => 0,
            "joy" => 1,
            _ => 2,
        };

        /// <summary>How loud something is this far away: whole beside the hero, gone at the end of its reach.</summary>
        public static float Reach(float far, float whole, float gone)
        {
            float t = Mathf.InverseLerp(gone, whole, far);
            return t * t;
        }
    }
}
