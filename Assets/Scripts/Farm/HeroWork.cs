using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// Lets the hero's arms be seen doing a piece of work, each in its own way. Changes nothing but the picture: the plant, the water and
    /// the animal's hearts are shown when the hands get there, though all of it has already happened.
    /// </summary>
    public static class HeroWork
    {
        /// <summary>The tool in hand is used on this spot. Tells after how many seconds it gets there.</summary>
        public static float With(string toolId, Vector2 at) => Do(Motion(toolId), "i_" + toolId, at);

        /// <summary>Something is picked up from the ground.</summary>
        public static void ByHand(Vector2 at) => Do(WorldToil.Reach, null, at);

        /// <summary>On one knee: a hole, the seeds, the soil patted down. The sprout shows when that is done.</summary>
        public static void Sow(GameObject plot) => WorldCrop.Wait(plot, Do(WorldToil.Sow, null, WorldCrop.FootNear(plot, HeroAt)));

        /// <summary>On one knee, a good pull, and the fruit is held up high. The plant stands until it is pulled.</summary>
        public static void Harvest(GameObject plot, string itemId) => WorldCrop.Wait(plot, Do(WorldToil.Pick, "i_" + itemId, WorldCrop.FootNear(plot, HeroAt)));

        /// <summary>What an animal has made is picked up and held up high.</summary>
        public static void Collect(string itemId, Vector2 at) => Do(WorldToil.Pick, "i_" + itemId, at);

        /// <summary>The can is tipped over the plant; the soil is wet when the water gets there. Tells after how many seconds that is.</summary>
        public static float Water(string canId, GameObject plot)
        {
            float wet = Do(WorldToil.Pour, "i_" + canId, WorldCrop.FootNear(plot, HeroAt));
            WorldCrop.Wait(plot, wet);
            return wet;
        }

        /// <summary>The animal turns to the hero, who strokes it. Tells after how many seconds the hand is on it.</summary>
        public static float Stroke(GameObject animal) => Kind(animal, WorldToil.Stroke, null, 1.4f);

        /// <summary>The animal eats out of the hero's hands.</summary>
        public static float Feed(GameObject animal, string feedId) => Kind(animal, WorldToil.Feed, feedId, 1.2f);

        /// <summary>The hero kneels down and strokes the head of a small pet at this spot. Tells after how many seconds the hand is on it.</summary>
        public static float Pat(Vector2 at) => Do(WorldToil.Pat, null, at);

        private static float Kind(GameObject animal, WorldToil how, string thing, float lasts)
        {
            if (WorldArtSkin.Of(animal) is not { } skin) return 0f;
            float begins = Do(how, thing, skin.transform.position, skin.Front);
            if (begins <= 0f) return 0f;
            float side = WorldArtSkin.Of(Hero).GetComponent<WorldArms>().Side;
            WorldArtSkin.Enjoy(animal, animal.transform.position.x - side, begins, lasts, how == WorldToil.Feed);
            if (animal.TryGetComponent<AnimalNpc>(out var housed)) housed.StandStill(begins + lasts);
            return begins;
        }

        private static float Do(WorldToil how, string thing, Vector2 at, float front = 0f)
        {
            float begins = Hero is { } hero ? WorldArms.Work(hero, how, thing, at, front) : 0f;
            if (begins > 0f) Sounds.SoundDeeds.Works(how, thing, at, begins);
            return begins;
        }

        public static WorldToil Motion(string toolId) => !ItemTypeRules.TryGetFarmToolSubType(toolId, out FarmToolSubType kind) ? WorldToil.Reach : kind switch
        {
            FarmToolSubType.Sickle => WorldToil.Reap,
            FarmToolSubType.WateringCan => WorldToil.Pour,
            FarmToolSubType.FishingRod => WorldToil.Cast,
            _ => WorldToil.Chop,
        };

        private static GameObject Hero => PlayerStats.Instance ? PlayerStats.Instance.gameObject : null;
        private static Vector2 HeroAt => Hero is { } hero ? hero.transform.position : Vector2.zero;
    }
}
