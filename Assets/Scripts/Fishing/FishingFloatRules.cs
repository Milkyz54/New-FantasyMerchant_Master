using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>
    /// Where the float lies for somebody who fishes from the lake's pier (owner 2026-12-26): in open water within reach of the rod, clear of the planks
    /// and posts, the buoys, the rocks and the beach. Counted in world units on the picture of the pier (Doc/Dev/PixelArt/pier.py, Map/LakeShoreLife.cs).
    /// </summary>
    public static class FishingFloatRules
    {
        /// <summary>From here on there is water south of the walk, and the deck with its posts begins.</summary>
        public const float WaterFrom = 8.6f, DeckFrom = 16f;
        /// <summary>South of the walk, below its beam and the foam at its posts.</summary>
        public const float BesideWalk = -7.75f;
        private const float Reach = 2f, DeckMiddle = 18.3f, FromDeck = 22.2f, FarFromDeck = 22.9f, BuoyRoom = .8f;
        private static readonly Vector2 Buoy = new(11.6f, -8.4f);

        /// <param name="facing">Below 0 when the hero looks to the left.</param>
        public static Vector2 WaterFor(Vector2 hero, float facing, bool atLake = true)
        {
            float side = facing < 0f ? -1f : 1f;
            if (!atLake) return hero + new Vector2(side * Reach, -1.2f);
            if (hero.x >= DeckMiddle) return new Vector2(Mathf.Clamp(hero.x + 2.4f, FromDeck, FarFromDeck), Mathf.Clamp(hero.y - .8f, -6.3f, -3.6f));
            float x = hero.x + side * Reach;
            if (x < WaterFrom || x > DeckFrom) x = hero.x - side * Reach;       // the other side, where there is open water
            x = Mathf.Clamp(x, WaterFrom, DeckFrom);
            if (Mathf.Abs(x - Buoy.x) < BuoyRoom) x = Buoy.x + (x < Buoy.x ? -BuoyRoom : BuoyRoom);
            return new Vector2(x, BesideWalk);
        }

        public static bool AtLake(GameObject spot) => spot && spot.scene.name == LakeNavContext.LakeSceneName;
    }
}
