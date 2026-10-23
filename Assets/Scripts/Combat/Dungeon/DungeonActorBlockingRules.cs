using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Dungeon actor blocking — walls, trees and locked doors already stop the hero through the floor grid
    /// and the Ground layer, but monsters were never part of either, so the hero walked straight through
    /// them. They cannot simply be moved onto the Ground layer: the enemy clamp overlaps that same mask at
    /// its own position, so an enemy wearing a Ground collider would read itself as a wall and freeze in
    /// place. Instead the hero is pushed back out of an enemy body, which keeps the two clamps untouched.
    /// Pushing out rather than hard-blocking also means a monster that spawns or charges on top of the
    /// hero slides them free instead of trapping them.
    /// </summary>
    public static class DungeonActorBlockingRules
    {
        /// <summary>Matches the hero body collider used by the world movement bridges.</summary>
        public const float HeroBodyRadius = 0.4f;

        /// <summary>Matches the actor solid radius the open-world bridge gives NPCs and monsters.</summary>
        public const float EnemyBodyRadius = 0.3f;

        public static float CombinedRadius => HeroBodyRadius + EnemyBodyRadius;

        public static bool Overlaps(Vector2 heroPosition, Vector2 enemyPosition, float combinedRadius)
        {
            return (heroPosition - enemyPosition).sqrMagnitude < combinedRadius * combinedRadius;
        }

        /// <summary>
        /// Returns where the hero belongs once pushed clear of the enemy. When the two centres coincide
        /// there is no direction to push along, so a fixed axis is used rather than leaving the hero stuck.
        /// </summary>
        public static Vector2 ResolvePushOut(Vector2 heroPosition, Vector2 enemyPosition, float combinedRadius)
        {
            Vector2 away = heroPosition - enemyPosition;
            float distance = away.magnitude;
            if (distance >= combinedRadius)
            {
                return heroPosition;
            }

            Vector2 direction = distance > 0.0001f ? away / distance : Vector2.left;
            return enemyPosition + direction * combinedRadius;
        }
    }
}
