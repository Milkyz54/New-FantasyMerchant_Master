#if UNITY_EDITOR
using System;
using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Where a hero has room: half a unit round, and stopped by whatever stops them in the game. A hero who is set down in a wall is taken back at once to where they
    /// came from, so a test that puts them beside something has to put them where somebody who walks could stand.
    /// </summary>
    internal static class HeroRoom
    {
        public static bool Fits(Vector2 middle)
        {
            var hero = PlayerStats.Instance.GetComponentInChildren<Rigidbody2D>();
            var own = hero.GetComponentInChildren<Collider2D>();
            return !WorldMovementBlockingRules.WouldBlockPosition(middle, WorldMovementBlockingRules.ResolveBodyRadius(hero, own), 0, own);
        }

        /// <summary>This place, or the nearest one with room.</summary>
        public static Vector2 Near(Vector2 middle, float within = 3f)
        {
            Physics2D.SyncTransforms();
            if (Fits(middle)) return middle;
            for (float far = .05f; far <= within; far += .05f)
                for (int i = 0; i < 32; i++)
                {
                    float turn = (i - 8) * Mathf.PI / 16f;              // from below, as one comes up to a door or to somebody
                    Vector2 at = middle + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far;
                    if (Fits(at)) return at;
                }
            Assert.Fail($"a hero has no room within {within} of {middle} in {SceneManager.GetActiveScene().name}");
            return middle;
        }

        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        public static readonly FieldInfo ReachOf = typeof(SeaSpot).GetField("reach", Any), OpenOf = typeof(SeaSpot).GetField("open", Any);
        public static readonly PropertyInfo RankOf = typeof(SeaSpot).GetProperty("Rank", Any);

        /// <summary>Whether E would be for this one, were the hero there: the weightiest within reach and, among equals, the nearest. Doors count as much as people.</summary>
        public static bool Answers(SeaSpot whose, Vector2 middle)
        {
            float away = Vector2.Distance(whose.transform.position, middle);
            int rank = (int)RankOf.GetValue(whose);
            if (away > (float)ReachOf.GetValue(whose)) return false;
            foreach (var one in Object.FindObjectsByType<SeaSpot>(FindObjectsSortMode.None))
            {
                float theirs = Vector2.Distance(one.transform.position, middle);
                int other = (int)RankOf.GetValue(one);
                if (one == whose || theirs > (float)ReachOf.GetValue(one) || other < rank || other == rank && theirs > away) continue;
                if (OpenOf.GetValue(one) is not Func<bool> open || open()) return false;
            }
            return true;
        }
    }
}
#endif
