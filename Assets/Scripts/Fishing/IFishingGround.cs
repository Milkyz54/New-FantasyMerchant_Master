using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>
    /// Water with fish of its own, on the same object as its <see cref="FishingSpot"/>: the open sea. Rod, bait, wear, the bar and the pull stay
    /// the lake's; the ground only says what takes the bait and what the waves do to the bar.
    /// </summary>
    public interface IFishingGround
    {
        /// <summary>How the waiting and the speed of the bar differ from the lake's, 1 for not at all.</summary>
        float Wait { get; }
        float Pace { get; }

        /// <summary>Where the float lands for somebody who stands here and looks to this side.</summary>
        Vector2 Float(Vector2 hero, float facing);

        /// <summary>Something takes the bait. The answer says how hard it is to land.</summary>
        FishRarity Bites(string bait);

        /// <summary>Where the green part of the bar begins at this moment.</summary>
        float Green(float start, float width, float seconds);

        void Escapes();

        /// <summary>It is out of the water: puts it into the bag and names it, or null when there is no room.</summary>
        string Caught();

        /// <summary>The hero holds it up. False when the ground has nothing to say about it and the usual line will do.</summary>
        bool Shown(string itemId);
    }
}
