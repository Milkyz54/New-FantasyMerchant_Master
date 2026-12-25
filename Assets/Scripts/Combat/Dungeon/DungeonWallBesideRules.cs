using FantasyMerchant.Hero;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Nobody in the dungeon walks on a wall (owner 2026-12-26). What collides with the walls is narrower than the figure one sees, so that doors
    /// and passages stay open; half of the figure then stood on the wall beside it. This keeps the whole figure off a wall where there is room,
    /// and in the middle of a door or passage that is narrower than the figure.
    /// </summary>
    public static class DungeonWallBesideRules
    {
        /// <summary>From the hero's middle to the shoulder.</summary>
        public const float HeroHalf = .42f;

        /// <summary>From a monster's middle to its side, of its picture's width; the rest is ears, tails and the tip of a weapon.</summary>
        private const float OfPicture = .42f;

        /// <summary>No wider than its blow reaches to a hero in a corner, so that nobody is safe there.</summary>
        public const float WidestMonster = 1.4f, WidestBoss = 1.9f;

        /// <summary>How tall the part of a body is that walls beside it are looked for. A wall above or below stops the solid body itself.</summary>
        private const float Tall = .9f;

        public static bool Here => SceneManager.GetActiveScene().name == HeroSwapContextRules.DungeonSceneName;

        public static float HalfOf(GameObject monster)
        {
            float half = WorldArtSkin.Of(monster) is { } skin ? skin.Width * OfPicture : 0f;
            return Mathf.Min(half, monster.TryGetComponent(out SimpleEnemy enemy) && enemy.FloorBoss != null ? WidestBoss : WidestMonster);
        }

        /// <summary>The same step, but no nearer to a wall on either side than this; it goes aside no faster than it walks.</summary>
        public static Vector2 Keep(Vector2 from, Vector2 to, float half)
        {
            float step = (to - from).magnitude;
            if (step <= 0f || half <= 0f) return to;
            // Looked for from the height it stands at: a wall straight ahead is none beside it.
            Vector2 at = new(to.x, from.y);
            float left = Free(at, Vector2.left, half * 2f), right = Free(at, Vector2.right, half * 2f);
            float aside = left + right < half * 2f ? (right - left) * .5f : Mathf.Max(0f, half - left) - Mathf.Max(0f, half - right);
            return aside == 0f ? to : new Vector2(Mathf.Clamp(to.x + aside, from.x - step, from.x + step), to.y);
        }

        private static float Free(Vector2 at, Vector2 way, float far)
        {
            float free = far;
            foreach (RaycastHit2D hit in Physics2D.BoxCastAll(at, new Vector2(.02f, Tall), 0f, way, far, DungeonEnemyWallCollisionRules.BlockingLayerMask))
                if (!hit.collider.isTrigger) free = Mathf.Min(free, hit.distance);
            return free;
        }
    }
}
