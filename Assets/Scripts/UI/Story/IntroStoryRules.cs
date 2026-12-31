using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>One picture of a page. Units are drawn pixels: the stage is 480 by 270, counted from the top left.</summary>
    public readonly struct StoryLayer
    {
        public enum Move { Still, Wrap, Slide, Fly, Hero, Sway, Light, Actor }

        public readonly string Picture;
        public readonly Move Kind;
        public readonly Vector2 At;
        public readonly float Speed;      // pixels a second, to the right
        public readonly float Fps, Bob;   // pictures a second when there are several, pixels up and down

        public StoryLayer(string picture, Move kind, float x, float y, float speed = 0f, float fps = 0f, float bob = 0f)
        {
            Picture = picture;
            Kind = kind;
            At = new Vector2(x, y);
            Speed = speed;
            Fps = fps;
            Bob = bob;
        }
    }

    public sealed class StoryPage
    {
        public string Id, Text;
        /// <summary>The noise that is heard when the page opens; none when empty.</summary>
        public string Sound;
        public StoryLayer[] Layers;
        public Color Dust;
        /// <summary>How fast the specks in the air rise, in pixels a second.</summary>
        public float Rise;
        /// <summary>Leaves or petals that sail down through the picture; none when empty.</summary>
        public Color32[] Petals;
        public int PetalCount = 16;
    }

    /// <summary>
    /// The opening story: why the hero became a merchant and came to this town. Eight short pages between creating the character and the
    /// first morning. The pictures are painted by Doc/Dev/PixelArt/story.py and empty_seat.py.
    /// </summary>
    public static class IntroStoryRules
    {
        public const int StageWidth = 480, StageHeight = 270;
        public const float LettersPerSecond = 42f;
        public const string TownName = "Amberlake";
        public const string TitlePageId = "title";
        public const string NextHint = "Space / Click";
        public const string BeginHint = "Press any key to begin Day 1";
        public const string SkipLabel = "Skip  (Esc)";

        private const StoryLayer.Move Still = StoryLayer.Move.Still, Wrap = StoryLayer.Move.Wrap, Slide = StoryLayer.Move.Slide, Fly = StoryLayer.Move.Fly, Hero = StoryLayer.Move.Hero,
            Sway = StoryLayer.Move.Sway, Light = StoryLayer.Move.Light;

        private static readonly Color32[] GreenLeaves = { new(134, 180, 80, 255), new(79, 138, 69, 255), new(200, 212, 110, 255) };
        internal static readonly Color32[] Blossom = { new(255, 214, 224, 255), new(246, 160, 184, 255), new(255, 244, 236, 255) };
        private static readonly Color32[] DuskLeaves = { new(220, 148, 88, 255), new(160, 96, 74, 255), new(244, 190, 110, 255) };

        private static readonly StoryLayer[] Valley =
        {
            new("arrive_sky", Still, 0, 0), new("arrive_far", Wrap, 0, 14, -2f), new("arrive_near", Wrap, -160, 10, -4f), new("arrive_valley", Still, 0, 0), new("arrive_glint", Still, 0, 146, 0f, 3f),
            new("bird", Fly, 60, 66, 11f, 5f, 3f), new("bird", Fly, 86, 74, 11f, 6f, 3f), new("bird", Fly, 300, 40, 14f, 5f, 4f), new("arrive_hill", Still, 0, 0), new("arrive_oak", Still, 0, 0), new("arrive_leaves", Sway, -6, 0),
        };

        // The letter lies there until the last words about it are said, so both pages show the same layers.
        private static readonly StoryLayer[] Letter =
        {
            new("letter_sky", Still, 0, 0), new("bird", Fly, 150, 60, 10f, 5f, 3f), new("bird", Fly, 172, 66, 10f, 6f, 3f), new("letter_room", Still, 0, 0), new("letter_light", Light, 0, 0), new("candle", Still, 361, 122, 0f, 7f),
        };

        public static readonly StoryPage[] Pages =
        {
            new()
            {
                Id = "road", Petals = GreenLeaves, Dust = new Color(1f, 1f, .85f, .7f), Rise = 4f,
                Text = "You grew up on the road. Grandfather's wagon was your home, and every market town was your playground.",
                Layers = new StoryLayer[]
                {
                    new("road_sky", Still, 0, 0), new("road_far", Wrap, 0, 10, -2f), new("road_near", Wrap, -60, 18, -4f), new("bird", Fly, 90, 50, 12f, 5f, 3f), new("bird", Fly, 112, 58, 12f, 6f, 3f),
                    new("road_mountains", Wrap, -40, 48, -7f), new("road_hills", Wrap, -120, 92, -17f), new("road_ground", Wrap, 0, 148, -42f), new("wagon", Still, 106, 76, 0f, 7f), new("road_trees", Wrap, -330, 0, -66f),
                    new("road_front", Wrap, -30, 220, -84f),
                },
            },
            new()
            {
                Id = "town", Petals = DuskLeaves, Dust = new Color(1f, .86f, .45f, .9f), Rise = 5f,
                Text = "Of all those towns he loved one best: " + TownName + ", where the forest meets the water. \"Honest scales and warm lamps,\" he used to say. \"One day we will stop here for good.\"",
                Layers = new StoryLayer[]
                {
                    new("town_sky", Still, 0, 0), new("town_clouds", Wrap, 0, 0, -3f), new("bird", Fly, 200, 60, 9f, 5f, 3f), new("bird", Fly, 220, 66, 9f, 6f, 3f), new("town_mountains", Slide, -60, 0, -1.5f), new("town_street", Slide, -40, 0, -4f),
                    new("glow", Slide, 8, 110, -4f, 2.2f), new("glow", Slide, 132, 110, -4f, 1.7f), new("glow", Slide, 310, 110, -4f, 2.6f), new("glow", Slide, 440, 110, -4f, 2f), new("town_front", Slide, -20, 0, -7f),
                },
            },
            new()
            {
                Id = "raid", Dust = new Color(1f, .52f, .20f, .95f), Rise = 26f,
                Text = "But something woke beneath the old dungeon. First came goblins, then worse. One by one the traders packed up, and the market went dark.",
                Layers = new StoryLayer[]
                {
                    new("raid_sky", Still, 0, 0), new("raid_clouds", Wrap, 0, 20, 5f), new("raid_mountains", Slide, -60, 30, -1f), new("dragon", Still, 176, -6, 0f, 5f, 4f), new("raid_smoke", Slide, 330, 60, -2f, 5f), new("raid_gate", Slide, -10, 0, -2f),
                    new("raid_fire", Slide, 31, 91, -2f, 8f), new("raid_town", Slide, 200, 0, -2f), new("raiders", Slide, 96, 130, 2.5f, 5f),
                },
            },
            new()
            {
                Id = "chairs", Petals = DuskLeaves, PetalCount = 9, Dust = new Color(1f, .80f, .50f, .8f), Rise = 3f, Sound = "seat_wheels",
                Text = "The wheelwright was the first to close. You remember, because that day Grandfather had to mend the wheel himself. When the two of you came by again, the chairs outside the shop were gone.",
                Layers = new StoryLayer[] { new("chairs_sky", Still, 0, 0), new("chairs_lane", Still, 0, 0), new("chairs_wagon", Slide, 366, 138, 4f, 6f), new("chairs_shop", Still, 0, 0), new("chairs_light", Light, 0, 0) },
            },
            new()
            {
                Id = "letter", Sound = "paper", Dust = new Color(1f, .95f, .75f, .6f), Rise = -3f,
                Text = "Years later, a letter. \"{0}, my house in " + TownName + " is yours now. The town has heroes enough. What it needs is a merchant, to give people a reason to stay.\"",
                Layers = Letter,
            },
            new()
            {
                Id = "asked", Dust = new Color(1f, .95f, .75f, .6f), Rise = -3f,
                Text = "He left one thing out. If the first person through the door asks for him, what do you say?",
                Layers = Letter,
            },
            new()
            {
                Id = "arrive", Petals = GreenLeaves, Dust = new Color(1f, 1f, .85f, .75f), Rise = 3f,
                Text = "So you came, with one bag, a purse of coins and {2}. The lake was as blue as he had promised.",
                Layers = With(Valley, new StoryLayer("hero", Hero, 226, 198)),
            },
            new()
            {
                Id = "home", Petals = Blossom, Dust = new Color(1f, .96f, .70f, .8f), Rise = 4f,
                Text = "This is {1} now. Grow it, craft it, sell it, and light the windows of the town again, one by one. It is six in the morning.",
                Layers = new StoryLayer[]
                {
                    new("home_sky", Still, 0, 0), new("home_clouds", Wrap, 0, 4, -3f), new("bird", Fly, 240, 40, 13f, 5f, 3f), new("bird", Fly, 262, 47, 13f, 6f, 3f), new("home_hills", Still, 0, 0), new("smoke", Still, 84, -44, 0f, 5f), new("home_yard", Still, 0, 0),
                    new("hero", Hero, 150, 207), new("home_light", Light, 0, 0), new("home_front", Still, 0, 0), new("home_leaves", Sway, -6, 0),
                },
            },
        };

        /// <summary>The valley behind the title, with the name of the game over it.</summary>
        public static readonly StoryPage Title = new()
        {
            Id = TitlePageId, Petals = GreenLeaves, Dust = new Color(1f, 1f, .85f, .7f), Rise = 3f, Text = string.Empty, Layers = With(Valley, new StoryLayer("logo", Still, 30, 26, 0f, 0f, 2f)),
        };

        private static StoryLayer[] With(StoryLayer[] layers, StoryLayer last)
        {
            var all = new List<StoryLayer>(layers) { last };
            return all.ToArray();
        }

        /// <summary>The page's words with what the player wrote on the character screen.</summary>
        public static string Tell(StoryPage page, string name, string farm, string favourite)
        {
            string who = string.IsNullOrWhiteSpace(name) ? "My dear" : name.Trim();
            string place = string.IsNullOrWhiteSpace(farm) || string.Equals(farm.Trim(), "Farm", StringComparison.OrdinalIgnoreCase) ? "your farm" : farm.Trim();
            string love = string.IsNullOrWhiteSpace(favourite) ? "a head full of prices" : "your love of " + favourite.Trim();
            return page.Text.Replace("{0}", who).Replace("{1}", place).Replace("{2}", love);
        }

        /// <summary>True when a page only says more about the picture before it; then nothing fades in between.</summary>
        public static bool StaysOn(int page) => page > 0 && page < Pages.Length && ReferenceEquals(Pages[page].Layers, Pages[page - 1].Layers);

        /// <summary>How many letters can be read after so many seconds.</summary>
        public static int LettersAt(string text, float seconds) => Mathf.Clamp(Mathf.FloorToInt(seconds * LettersPerSecond), 0, text?.Length ?? 0);
    }
}
