using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>The hero's steps. A foot is heard when it comes down in the picture, and it sounds like what it comes down on.</summary>
    public sealed class SoundSteps
    {
        /// <summary>The two of the eight pictures of a walk in which a heel comes down (Doc/Dev/PixelArt/folk.py: GAIT).</summary>
        public const int NearFoot = 1, FarFoot = 5;
        public const string Grass = "step_grass", Sand = "step_sand", Wood = "step_wood", Stone = "step_stone", Snow = "step_snow";
        private const float FarLoud = .6f;                                      // tip, tap: two that are the same would drum

        private static readonly Vector2[] Footbridges = { ForestScenery.BridgeCenter, ForestScenery.FootbridgeCenter };
        private readonly System.Random dice = new();                            // its own: the game's dice must not roll differently because of a noise
        private WorldArtSkin hero;
        private int seen;

        public void Update(in SoundScene now, in SoundAround near)
        {
            if (!hero && PlayerStats.Instance) hero = WorldArtSkin.Of(PlayerStats.Instance.gameObject);
            if (!hero || hero.Frame == seen) return;
            seen = hero.Frame;
            if (seen is not (NearFoot or FarFoot) || now.Told) return;
            Vector2 foot = hero.transform.parent.position + Vector3.up * hero.Feet;
            if (Under(now, near.Winter, foot) is { } ground) SoundHost.Noise(ground, seen == NearFoot ? 1f : FarLoud, .93f + .14f * (float)dice.NextDouble());
        }

        /// <summary>What lies under a foot. The rules that lay out a place know its lanes, bridges and beaches already.</summary>
        public static string Under(in SoundScene now, float winter, Vector2 at)
        {
            if (now.Dungeon) return Stone;
            if (now.Name == "Barn") return Grass;                               // straw
            if (!now.Outdoors) return now.InHouse || now.Shop ? Wood : null;
            bool plank = false, lane = false, sand = false;
            switch (now.Name)
            {
                case "ForestZone":
                    plank = WorldStream.OnDeck(at, 0f, Footbridges) || WorldStream.OnDeck(at, 0f, ForestHillLayoutRules.Bridges);
                    lane = ForestHillLayoutRules.OnWay(at);
                    break;
                case "LakeZone":
                    plank = WorldStream.OnDeck(at, 0f, LakeHillLayoutRules.Bridges) || LakeBridgeWalkableRules.IsOnBridgeAtWorld(at);
                    lane = LakeHillLayoutRules.Land.OnLane(at) || LakeHillLayoutRules.Land.OnFlight(at);
                    sand = !LakeHillLayoutRules.Grassy(at);
                    break;
                case "CityIndoor":
                    lane = MarketHillLayoutRules.Paved(at) || MarketHillLayoutRules.OnFlight(at);
                    break;
                case "Main":
                    lane = HomeHillLayoutRules.OnWay(at) || System.Array.Exists(HomeYardLayoutRules.Paths, path => path.Wide && path.Near(at, 0f));
                    break;
            }
            return plank ? Wood : winter > .5f ? Snow : lane ? Stone : sand ? Sand : Grass;
        }
    }
}
