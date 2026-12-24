using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>One shot of the wedding: a picture, how long it lasts, and the words under it with the second each begins.</summary>
    public sealed class WeddingShot
    {
        public StoryPage Page;
        public float Seconds;
        public (float at, string line)[] Words;
    }

    /// <summary>
    /// The wedding in the market square: the walk to the arch, the vows, the ring, the kiss. It plays by itself in a little over half a
    /// minute. {0} is the hero, {1} the one who said yes.
    /// </summary>
    public static class WeddingRules
    {
        public const string SkipLabel = "Skip  (Esc)";
        public const string Title = "Just Married";
        public const int Square = 0, Vows = 1, Ring = 2, Kiss = 3;

        // The walk: along the carpet, up the steps, then face to face.
        public const float WalkSpeed = 38f, CarpetY = 215f, ArchX = 240f, ArchY = 199f, WalkFrom = -26f;
        // The ring: hands come in, the ring slides on, the giving hand draws back.
        public const float HandsMeet = 1.5f, RingStarts = 2.0f, RingOn = 3.8f, HandOpens = 3.95f, HandLeaves = 4.35f, HandGone = 6.2f;
        private const float HeldOutFrom = .5f, HeldOutBy = 1.8f, HandOpen = 4.75f, RestsFrom = 4.9f, RestsBy = 6.3f;
        /// <summary>The middle of the ring on the stage: at the tip of the finger, and where it stays (hands.py: START and band_of).</summary>
        public static readonly Vector2 RingAtTip = new(192f, 136f), RingAtHome = new(265.1f, 131.2f);
        /// <summary>The stone sits this much above the middle of the ring.</summary>
        public const float StoneUp = 12.6f;
        // The kiss: they look, turn and lean in, stay, and rest brow against brow.
        public const float LeanStarts = 1.3f, LipsMeet = 3.7f, ClosestAt = 4.7f, PartFrom = 7.2f, PartedBy = 8.8f, TitleAt = 5.6f;
        /// <summary>Drawn pixels between the lips while they look at each other, and while they kiss.</summary>
        private const float Apart = 64f, Together = -1f, BrowToBrow = 1f;

        private const StoryLayer.Move Still = StoryLayer.Move.Still, Wrap = StoryLayer.Move.Wrap, Fly = StoryLayer.Move.Fly, Light = StoryLayer.Move.Light, Actor = StoryLayer.Move.Actor, Sway = StoryLayer.Move.Sway;
        private static readonly Color Gold = new(1f, .93f, .66f, .85f);

        /// <summary>Where the guests stand, the back row first.</summary>
        public static readonly Vector2[] Guests =
        {
            new(52, 194), new(73, 193), new(137, 194), new(338, 195), new(371, 194), new(404, 195), new(434, 194), new(38, 203), new(62, 202), new(86, 203), new(122, 202), new(154, 203), new(322, 206), new(354, 205), new(388, 207), new(420, 205),
        };

        /// <summary>Who may be a guest, best friends first; the one who marries is left out.</summary>
        public static readonly string[] GuestList =
        {
            "npc_niko", "npc_puri", "npc_marin", "npc_namisa", "npc_ayumi", "npc_astra", "npc_marisa", "npc_set", "npc_rawin", "npc_mawinie", "npc_tina", "npc_noland", "npc_robin", "npc_millie", "npc_smith", "person1", "person5", "person10",
        };

        private static readonly Dictionary<string, string> Answers = new(StringComparer.OrdinalIgnoreCase)
        {
            ["puri"] = "\"Are you SERIOUS right now?! ...Yes. Obviously yes. I brought bandages in case I faint.\"",
            ["marisa"] = "\"I saw this evening in the cards, long ago. I kept quiet. I wanted it to find us by itself.\"",
            ["marin"] = "\"The dogs took a vote. It was unanimous. ...Mine was the first paw up.\"",
            ["namisa"] = "\"I baked the cake myself. Then I ate a corner, because I was nervous. I am not nervous now.\"",
            ["ayumi"] = "\"I have drawn this moment a hundred times. Not one of them was as good as this.\"",
            ["astra"] = "\"I wrote a toast for tonight. Forget the toast. It's you. It was always going to be you.\"",
            ["rawin"] = "\"I planted a tree for us this morning. It will take years. Good. So will we.\"",
            ["set"] = "\"The lake is calm tonight. So am I. That only happens when you are here.\"",
            ["mawinie"] = "\"YES! Sorry, was that loud? I don't care. YES! And once more, for the fish!\"",
        };

        public static string Answer(string npcId) => npcId != null && Answers.TryGetValue(npcId.Trim(), out string line) ? line : "\"Yes. Today, and every morning after.\"";

        public static WeddingShot[] Shots(string npcId)
        {
            var square = new List<StoryLayer> { new("wed_square_sky", Still, 0, 0), new("wed_square_clouds", Wrap, -120, 0, -3f), new("wed_square_shore", Still, 0, 0), new("bird", Fly, 60, 52, 11f, 5f, 3f), new("bird", Fly, 84, 60, 11f, 6f, 3f), new("wed_square", Still, 0, 0) };
            for (int i = 0; i < Guests.Length; i++) square.Add(new("guest:" + i, Actor, 0, 0));
            square.Add(new("walk:spouse", Actor, 0, 0));
            square.Add(new("walk:hero", Actor, 0, 0));
            square.Add(new("wed_square_front", Still, 0, 136));
            var kiss = new List<StoryLayer> { new("wed_kiss_sky", Still, 0, 0), new("wed_kiss_clouds", Wrap, -90, 0, -5f), new("wed_kiss_rays", Light, 0, 0), new("wed_dove", Fly, -60, 40, 34f, 7f, 5f), new("wed_dove", Fly, -96, 58, 34f, 8f, 5f), new("wed_dove", Fly, -140, 34, 31f, 7f, 6f), new("close:spouse", Actor, 0, 0), new("close:hero", Actor, 0, 0) };
            for (int i = 0; i < 12; i++) kiss.Add(new("heart:" + i, Actor, 0, 0));
            kiss.Add(new("wed_kiss_front", Sway, 0, 142));
            return new WeddingShot[]
            {
                new()
                {
                    Seconds = 10.5f, Words = new[] { (.8f, "That evening every shop in Amberlake closed early. Nobody wanted to miss it.") },
                    Page = new StoryPage { Id = "wed_square", Petals = IntroStoryRules.Blossom, PetalCount = 44, Dust = Gold, Rise = 5f, Layers = square.ToArray() },
                },
                new()
                {
                    Seconds = 12.5f, Words = new[] { (.7f, "{0}: \"I came here with one bag. Will you keep shop with me, {1}, all our days?\""), (6.2f, "{1}: " + Answer(npcId)) },
                    Page = new StoryPage
                    {
                        Id = "wed_vows", Petals = IntroStoryRules.Blossom, PetalCount = 26, Dust = Gold, Rise = 6f,
                        Layers = new StoryLayer[] { new("wed_vows_sky", Still, 0, 0), new("wed_vows_clouds", Wrap, -60, 0, -3f), new("wed_vows_shore", Still, 0, 0), new("wed_vows", Still, 0, 0), new("wed_vows_lights", Sway, 0, 20), new("stand:spouse", Actor, 0, 0), new("stand:hero", Actor, 0, 0) },
                    },
                },
                new()
                {
                    Seconds = 7.6f, Words = new[] { (.6f, "With this ring, one lamp in the window for the two of us.") },
                    Page = new StoryPage
                    {
                        Id = "wed_ring", Petals = IntroStoryRules.Blossom, PetalCount = 14, Dust = Gold, Rise = 9f,
                        Layers = new StoryLayer[] { new("wed_ring_back", Still, 0, 0), new("ring:back", Actor, 0, 0), new("hand:taking", Actor, 0, 0), new("ring:front", Actor, 0, 0), new("hand:giving", Actor, 0, 0), new("flash:0", Actor, 0, 0), new("flash:1", Actor, 0, 0) },
                    },
                },
                new()
                {
                    Seconds = 11f, Words = Array.Empty<(float, string)>(),
                    Page = new StoryPage { Id = "wed_kiss", Petals = IntroStoryRules.Blossom, PetalCount = 40, Dust = Gold, Rise = 10f, Layers = kiss.ToArray() },
                },
            };
        }

        public static string Tell(string line, string hero, string spouse) => line.Replace("{0}", string.IsNullOrWhiteSpace(hero) ? "You" : hero.Trim()).Replace("{1}", spouse);

        /// <summary>The walk at a moment: feet of the pair's middle, and whether they still walk.</summary>
        public static (Vector2 at, bool walking) Walk(float age)
        {
            float along = (ArchX - WalkFrom) / WalkSpeed;
            if (age < along) return (new Vector2(WalkFrom + age * WalkSpeed, CarpetY), true);
            float up = (CarpetY - ArchY) / 14f, k = Mathf.Clamp01((age - along) / up);
            return (new Vector2(ArchX, Mathf.Lerp(CarpetY, ArchY, k)), k < 1f);
        }

        /// <summary>The middle of the ring, and how far either hand is from the place it was painted for.</summary>
        public static (Vector2 ring, Vector2 giving, Vector2 taking) RingAt(float age)
        {
            float apart = 1f - Soft(0f, HandsMeet, age), slide = Soft(RingStarts, RingOn, age), leave = Soft(HandLeaves, HandGone, age);
            Vector2 carried = (RingAtHome - RingAtTip) * slide + new Vector2(-200f, 34f) * apart;
            return (RingAtTip + carried, carried + new Vector2(-365f, 84f) * leave, new Vector2(190f, -12f) * apart);
        }

        /// <summary>Which frame of either hand is seen. The bends are eased in the pictures, so the frames follow each other evenly.</summary>
        public static (int giving, int taking) HandFrames(float age)
        {
            int last = World.WeddingLook.HandFrames - 1;
            int taking = age < RingOn ? Mathf.RoundToInt(last * Mathf.InverseLerp(HeldOutFrom, HeldOutBy, age)) : last + 1 + Mathf.RoundToInt(last * Mathf.InverseLerp(RestsFrom, RestsBy, age));
            return (Mathf.RoundToInt(last * Mathf.InverseLerp(HandOpens, HandOpen, age)), taking);
        }

        /// <summary>The kiss at a moment: which picture both are in, and how far their lips are from each other.</summary>
        public static (int frame, float gap) KissAt(float age)
        {
            const float touch = World.WeddingLook.KissTouch, closest = World.WeddingLook.KissClosest, stays = World.WeddingLook.KissStays, parted = World.WeddingLook.KissParted;
            float breath = .5f - .5f * Mathf.Cos((age - ClosestAt) * Mathf.PI / ((PartFrom - ClosestAt) * .5f));                      // once closer, once easier, and back
            float frame = age < LipsMeet ? touch * Mathf.InverseLerp(LeanStarts, LipsMeet, age) : age < ClosestAt ? Mathf.Lerp(touch, closest, Mathf.InverseLerp(LipsMeet, ClosestAt, age))
                : age < PartFrom ? Mathf.Lerp(closest, stays, breath) : Mathf.Lerp(closest, parted, Mathf.InverseLerp(PartFrom, PartedBy, age));
            float gap = Mathf.Lerp(Apart, Together, Soft(LeanStarts, LipsMeet, age)) + (BrowToBrow - Together) * Soft(PartFrom, PartedBy, age);
            return (Mathf.RoundToInt(frame), gap);
        }

        /// <summary>From 0 to 1 without a jolt at either end.</summary>
        private static float Soft(float from, float to, float age)
        {
            float k = Mathf.InverseLerp(from, to, age);
            return k * k * k * (k * (k * 6f - 15f) + 10f);
        }

        public static string BondWord(string gender) => string.Equals(gender, "male", StringComparison.OrdinalIgnoreCase) ? "Husband" : string.Equals(gender, "female", StringComparison.OrdinalIgnoreCase) ? "Wife" : "Married";
    }
}
