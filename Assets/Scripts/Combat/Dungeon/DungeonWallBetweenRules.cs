using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Nobody in a dungeon strikes through a wall, a tree or the closed boss door, neither the hero nor a monster (owner 2026-12-26). The walls are
    /// less than one unit thick and every blow reaches farther than that, so whoever strikes has to look first.
    /// </summary>
    public static class DungeonWallBetweenRules
    {
        /// <summary>Wider than the hair of air between two cells of a wall, far thinner than anybody's body.</summary>
        public const float Sight = .08f;

        /// <summary>Is something solid between these two spots?</summary>
        public static bool Between(Vector2 from, Vector2 to)
        {
            foreach (RaycastHit2D hit in Physics2D.LinecastAll(from, to, DungeonEnemyWallCollisionRules.BlockingLayerMask))
                if (!hit.collider.isTrigger) return true;
            return false;
        }

        /// <summary>Is something solid between these two? Neither of them counts.</summary>
        public static bool Between(Component one, Component other)
        {
            Vector2 from = one.transform.position, way = (Vector2)other.transform.position - from;
            float far = way.magnitude;
            if (far < .01f) return false;
            foreach (RaycastHit2D hit in Physics2D.CircleCastAll(from, Sight, way / far, far, DungeonEnemyWallCollisionRules.BlockingLayerMask))
                if (!hit.collider.isTrigger && !hit.transform.IsChildOf(one.transform) && !hit.transform.IsChildOf(other.transform)) return true;
            return false;
        }
    }
}
