using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Dungeon actor blocking — walls and trees stop the hero through the floor grid, but monsters never
    /// did. They cannot join the Ground layer (the enemy clamp would read them as walls and freeze), so
    /// the hero is pushed clear of an enemy body instead.
    /// </summary>
    public class DungeonActorBlockingRulesTests
    {
        [Test]
        public void Overlaps_HeroInsideEnemyBody_IsBlocked()
        {
            Assert.IsTrue(DungeonActorBlockingRules.Overlaps(
                new Vector2(0f, 0f),
                new Vector2(0.3f, 0f),
                DungeonActorBlockingRules.CombinedRadius));
        }

        [Test]
        public void Overlaps_HeroClearOfEnemy_IsNotBlocked()
        {
            Assert.IsFalse(DungeonActorBlockingRules.Overlaps(
                new Vector2(0f, 0f),
                new Vector2(2f, 0f),
                DungeonActorBlockingRules.CombinedRadius));
        }

        [Test]
        public void ResolvePushOut_PushesHeroToTheBodyEdge()
        {
            float combined = DungeonActorBlockingRules.CombinedRadius;

            Vector2 pushed = DungeonActorBlockingRules.ResolvePushOut(
                new Vector2(0.2f, 0f),
                Vector2.zero,
                combined);

            Assert.AreEqual(combined, pushed.magnitude, 0.0001f, "The hero should end exactly clear of the enemy.");
            Assert.Greater(pushed.x, 0f, "Push direction must stay on the side the hero came from.");
        }

        [Test]
        public void ResolvePushOut_HeroAlreadyClear_IsLeftAlone()
        {
            Vector2 hero = new Vector2(3f, 1f);

            Vector2 result = DungeonActorBlockingRules.ResolvePushOut(
                hero,
                Vector2.zero,
                DungeonActorBlockingRules.CombinedRadius);

            Assert.AreEqual(hero, result);
        }

        [Test]
        public void ResolvePushOut_ExactlyOverlappingCentres_StillEscapes()
        {
            Vector2 result = DungeonActorBlockingRules.ResolvePushOut(
                Vector2.zero,
                Vector2.zero,
                DungeonActorBlockingRules.CombinedRadius);

            Assert.AreEqual(
                DungeonActorBlockingRules.CombinedRadius,
                result.magnitude,
                0.0001f,
                "A monster spawning on the hero must slide them free, not trap them.");
        }
    }
}
