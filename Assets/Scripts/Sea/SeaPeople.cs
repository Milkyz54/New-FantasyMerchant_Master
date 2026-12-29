using System;
using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>Who is met on The Long Blue and at its beach (round 7C): names, voices, faces, and what they say (Resources/Data/LongBlue.txt).</summary>
    public static class SeaPeople
    {
        public const string File = "Data/LongBlue";
        public const string Samut = "samut", Margo = "margo", Ditto = "ditto", Carry = "carry", Tully = "tully", Wake = "wake";

        public static readonly string[] Cast = { Samut, Margo, Ditto, Carry, Tully, Wake };

        private static Dictionary<string, List<PearlLine>> talks;

        public static IReadOnlyDictionary<string, List<PearlLine>> Talks
        {
            get
            {
                if (talks != null) return talks;
                var text = Resources.Load<TextAsset>(File);
                return talks = PearlWords.Read(text ? text.text : "");
            }
        }

        public static string Name(string who) => who switch
        {
            Samut => "Samut", Margo => SeaWords.Redmargin, Ditto => "Ditto", Carry => "Carry", Tully => "Tully", Wake => SeaWords.Wake, _ => null,
        };

        /// <summary>How high somebody's soft tones are.</summary>
        public static float Voice(string who) => who switch { Samut => 1.34f, Margo => 1.12f, Ditto => .70f, Carry => 1.46f, Tully => .88f, Wake => .62f, _ => 1.05f };

        public static Sprite Face(string who, string mood)
        {
            string look = mood is "glad" or "calm" ? "_" + mood : "";
            return who switch
            {
                Samut => SeaArt.Get("sam" + look),
                Margo or Ditto or Carry => SeaArt.Get(who + (look.Length > 0 ? look : "_face")),
                Tully => WorldArt.Get(look.Length > 0 ? "tully" + look : "tully-0"),
                Wake => WorldArt.Get("lb_wake-0"),
                _ => null,
            };
        }

        /// <summary>Plays one of the talks in the box with the faces, in the game's own dark wood.</summary>
        public static void Say(string talk, Action done)
        {
            if (Talks.TryGetValue(talk, out var lines) && lines.Count > 0) PearlTalk.Play(lines, done, null, true);
            else done?.Invoke();
        }

        /// <summary>Every sentence of every talk, for the translations and their test.</summary>
        public static IEnumerable<string> Sentences()
        {
            foreach (var talk in Talks.Values)
                foreach (var line in talk)
                    yield return line.Words;
        }
    }
}
