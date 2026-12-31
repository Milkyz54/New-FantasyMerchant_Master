using System.Collections.Generic;
using FantasyMerchant.Sea;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>How somebody holds themselves when they are not walking.</summary>
    public enum PawPose { Stand, Sit, Sleep }

    /// <summary>Where one of the cats is during a part of the evening.</summary>
    public readonly struct PawPlace
    {
        public readonly Vector2 At;
        public readonly float Roam;
        public readonly PawPose Pose;
        public PawPlace(float x, float y, float roam = 0f, PawPose pose = PawPose.Stand) => (At, Roam, Pose) = (new Vector2(x, y), roam, pose);
    }

    /// <summary>The cats of the harbor who are called by a name: voices, faces, and where they are in the evening.</summary>
    public static class PawPeople
    {
        public const string Tansy = "tansy", Smudge = "smudge", Biscuit = "biscuit", Purl = "purl", Kettle = "kettle", Kitten = "kitten", Nib = "nib", Oar = "oar", Sal = "sal", Pepper = "pepper", Twins = "twins", Thimble = "thimble", Small = "small";

        public static readonly string[] All = { Tansy, Smudge, Biscuit, Purl, Kettle, Kitten, Oar, Sal, Pepper, Thimble };

        public static string Name(string who) => who switch
        {
            Tansy => "Tansy", Smudge => "Smudge", Biscuit => "Biscuit", Purl => "Purl", Kettle => "Kettle", Kitten => PawWords.Kitten, Nib => PawWords.Nib, Oar => "Oar", Sal => "Sal", Pepper => "Pepper", Twins => "Sal & Pepper", Thimble => "Thimble", Small => "A small grey cat", _ => PawNeighbours.Of(who)?.Name,
        };

        /// <summary>The name over somebody's head: the little one has none until he has said it himself.</summary>
        public static string Called(string who) => who == Kitten && SeaSaveBridge.Now.Paw.nibNamed ? PawWords.Nib : Name(who);

        public static float Voice(string who) => who switch
        {
            Kitten or Nib => 1.62f, Small => 1.52f, Sal => 1.30f, Pepper => 1.22f, Twins => 1.26f, Purl => 1.06f, Thimble => .96f, Kettle => .90f, Tansy => 1.00f, Smudge => .84f, Biscuit => .74f, Oar => .62f, _ => PawNeighbours.Of(who)?.Voice ?? 1.05f,
        };

        /// <summary>The upper half of somebody, large, for the talks.</summary>
        public static Sprite Face(string who, string mood)
        {
            string id = who switch { Nib => Kitten, Twins => Sal, _ => who };
            if (id == Thimble && mood.Length == 0) mood = "asleep";
            return !string.IsNullOrEmpty(mood) && PawArt.Get("pf_" + id + "_" + mood) is { } face ? face : PawArt.Get("pf_" + id);
        }

        public static PawCat Of(string who) => who switch
        {
            Tansy => PawCat.Tansy, Smudge => PawCat.Smudge, Biscuit => PawCat.Biscuit, Purl => PawCat.Purl, Kettle => PawCat.Kettle, Kitten or Nib => PawCat.Kitten, Oar => PawCat.Oar, Sal or Pepper or Twins => PawCat.Twins, _ => PawCat.Thimble,
        };

        /// <summary>0 until seven, 1 until nine, 2 until the last boat.</summary>
        public static int PartOf(float hour) => hour < 19f ? 0 : hour < 21f ? 1 : 2;

        private static readonly Dictionary<string, PawPlace[]> Places = new()
        {
            [Tansy] = new PawPlace[] { new(-24.6f, 1.3f), new(8.6f, -32.6f, 4f), new(-24.6f, 1.3f) },
            [Smudge] = new PawPlace[] { new(-32.4f, -9.6f, 0f, PawPose.Sleep), new(-11.8f, -5.6f), new(-11.6f, -26.6f) },
            [Biscuit] = new PawPlace[] { new(-30.5f, -18.8f), new(-30.5f, -18.8f), new(-20.2f, -20f, 0f, PawPose.Sit) },
            [Purl] = new PawPlace[] { new(-30.2f, -5f), new(-30.2f, -5f), new(-7.6f, -28.3f) },
            [Kettle] = new PawPlace[] { new(-14.4f, -18.7f), new(-14.4f, -18.7f), new(-14.4f, -18.7f) },
            [Kitten] = new PawPlace[] { new(-13.1f, 13.6f), new(-18.4f, -20.9f), new(-13.1f, 13.6f) },
            [Oar] = new PawPlace[] { new(1.9f, -7.4f), new(1.9f, -7.4f), new(1.9f, -7.4f) },
            [Sal] = new PawPlace[] { new(-1.2f, 23.2f), new(-12.4f, -19.6f), new(-1.2f, 23.2f) },
            [Pepper] = new PawPlace[] { new(-15.6f, -26.2f), new(-10.8f, -19.4f), new(-15.6f, -26.2f) },
            [Thimble] = new PawPlace[] { new(21.6f, 23.8f, 0f, PawPose.Sleep), new(21.6f, 23.8f, 0f, PawPose.Sleep), new(21.6f, 23.8f, 0f, PawPose.Sleep) },
        };

        public static PawPlace Place(string who, int part) => Places[who][Mathf.Clamp(part, 0, 2)];

        /// <summary>Those who sleep somewhere high: where they are seen, while one talks to them from below.</summary>
        public static Vector2? Bed(string who, int part) => who switch { Thimble => PawMap.Houses[4].At + new Vector2(0f, 6.3f), Smudge when part == 0 => new Vector2(-32.4f, -7.1f), _ => null };

        // ---- what they like -------------------------------------------------------------------------------------------------------------

        private const string Snack = PawShop.Snack;

        /// <summary>By the names in the game's own list of things.</summary>
        public static readonly Dictionary<PawCat, string[]> Likes = new()
        {
            [PawCat.Tansy] = new[] { "CatnipTea", "CatnipHoneyTea", "MoonmilkTea", "Catnip" }, [PawCat.Smudge] = new[] { "CatchFishCommon", "Milk" }, [PawCat.Biscuit] = new[] { "CatchFishRare" }, [PawCat.Purl] = new[] { "SpecialFiber", "Water" },
            [PawCat.Kettle] = new[] { "Milk" }, [PawCat.Kitten] = new[] { "shell" }, [PawCat.Oar] = new[] { "fish_carp" }, [PawCat.Twins] = new[] { "starfish" }, [PawCat.Thimble] = System.Array.Empty<string>(),
        };

        /// <summary>What every cat accepts, if without a word.</summary>
        public static readonly string[] Plain = { "CatchFishCommon", "CatchFishRare", "fish_carp", "fish_red", "Milk", "Catnip", "shell", "starfish", "SpecialFiber", "Water", "CatnipTea", "CatnipHoneyTea", "MoonmilkTea" };

        public static int Points(PawCat cat, string thing) => thing == Snack ? PawRules.SnackPoints : System.Array.IndexOf(Likes[cat], thing) >= 0 ? 4 : System.Array.IndexOf(Plain, thing) >= 0 ? 2 : 0;
    }
}
