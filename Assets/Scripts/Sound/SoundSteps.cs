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
        private const int Pictures = 8, StepsOut = 2;                           // whoever has stood begins behind the second (WorldArtSkin.StepsOut)
        public const string Grass = "step_grass", Sand = "step_sand", Wood = "step_wood", Stone = "step_stone", Snow = "step_snow";
        private const float FarLoud = .6f;                                      // tip, tap: two that are the same would drum
        private const float Leap = 1.5f;                                        // farther than that in one picture is no step: a gate, a door, a bed

        private static readonly Vector2[] Footbridges = { ForestScenery.BridgeCenter, ForestScenery.FootbridgeCenter };
        private readonly System.Random dice = new();                            // its own: the game's dice must not roll differently because of a noise
        private WorldArtSkin hero;
        private Vector2 stood;
        private int seen, leapt;

        public void Update(in SoundScene now, in SoundAround near)
        {
            if (!hero)
            {
                if (PlayerStats.Instance) hero = WorldArtSkin.Of(PlayerStats.Instance.gameObject);
                if (!hero) return;
                leapt = Time.frameCount;
            }
            Vector2 foot = hero.transform.parent.position + Vector3.up * hero.Feet;
            if ((foot - stood).sqrMagnitude > Leap * Leap) leapt = Time.frameCount;
            stood = foot;
            if (hero.Frame == seen) return;
            int heel = Down(seen, hero.Frame);
            seen = hero.Frame;
            if (heel == 0 || now.Told || Time.frameCount - leapt < 3) return;
            if (Under(now, near.Winter, foot) is { } ground) SoundHost.Noise(ground, heel == NearFoot ? 1f : FarLoud, .93f + .14f * (float)dice.NextDouble());
        }

        /// <summary>The foot that has come down since the picture that was seen before, or 0. A slow machine leaves pictures of a walk out, but no step.</summary>
        public static int Down(int before, int now)
        {
            int heel = 0;
            if (now is < 1 or > Pictures) return heel;                          // whoever stands still puts no foot down
            for (int at = before is < 1 or > Pictures ? StepsOut : before; at != now;)
            {
                at = at % Pictures + 1;
                if (at is NearFoot or FarFoot) heel = at;
            }
            return heel;
        }

        /// <summary>What lies under a foot. The rules that lay out a place know its lanes, bridges and beaches already.</summary>
        public static string Under(in SoundScene now, float winter, Vector2 at)
        {
            if (now.Dungeon) return Stone;
            if (now.Name == "Barn") return Grass;                               // straw
            if (now.Name == "Pearlmere") return Pearlmere.PearlMap.Paved(at) ? Stone : Sand;
            if (now.Name == "PawprintHarbor") return at.y > 60f ? Wood : Pawprint.PawMap.Under(at) switch { Pawprint.PawUnder.Grass => Grass, Pawprint.PawUnder.Stone => Stone, Pawprint.PawUnder.Sand => Sand, _ => Wood };
            if (!now.Outdoors) return now.InHouse || now.Shop ? Wood : null;
            bool plank = false, lane = false, sand = false;
            switch (now.Name)
            {
                case "ForestZone":
                    plank = WorldStream.OnDeck(at, 0f, Footbridges) || WorldStream.OnDeck(at, 0f, ForestHillLayoutRules.Bridges);
                    lane = ForestHillLayoutRules.OnWay(at);
                    break;
                case "Plumhollow":
                    plank = Plumhollow.PlumMap.DeckAt(at) > 0f;
                    lane = Plumhollow.PlumMap.StreetAt(at) < .1f;
                    break;
                case "OpenSea":
                    return Wood;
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
