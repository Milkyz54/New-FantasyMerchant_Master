using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC regression — warps/doors/pickups filter OnTriggerEnter2D with other.CompareTag("Player").
    /// Hosting the hero body collider on an untagged child made every one of those checks fail, so
    /// [E]/[F] stopped working. The body shape must stay on the tagged player root.
    /// </summary>
    public class WorldMovementPlayerBodyColliderHostRulesTests
    {
        private GameObject player;

        [SetUp]
        public void SetUp()
        {
            player = new GameObject("Player");
            player.tag = "Player";
            BoxCollider2D box = player.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.8f, 0.8f);
        }

        [TearDown]
        public void TearDown()
        {
            if (player != null)
            {
                Object.DestroyImmediate(player);
            }
        }

        [Test]
        public void EnsureBodyColliderOnRoot_PutsBodyOnTaggedRoot()
        {
            CircleCollider2D circle = WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(player);

            Assert.IsNotNull(circle);
            Assert.AreSame(player, circle.gameObject, "The body collider must sit on the tagged player root.");
            Assert.IsTrue(circle.enabled);
            Assert.IsFalse(circle.isTrigger, "The body collider still has to block against Solid geometry.");
            Assert.AreEqual(WorldMovementPlayerBodyColliderHostRules.BodyRadius, circle.radius, 0.0001f);
        }

        [Test]
        public void EnsureBodyColliderOnRoot_DisablesBoxToKeepRoundShape()
        {
            WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(player);

            Assert.IsFalse(player.GetComponent<BoxCollider2D>().enabled,
                "The box must stay off so corners do not snag on obstacles.");
        }

        [Test]
        public void EnsureBodyColliderOnRoot_CalledTwice_KeepsSingleBody()
        {
            WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(player);
            WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(player);

            Assert.AreEqual(1, player.GetComponents<CircleCollider2D>().Length);
        }

        [Test]
        public void EnsureBodyColliderOnRoot_DisablesLegacyChildCollider()
        {
            var legacy = new GameObject(WorldMovementPlayerBodyColliderHostRules.LegacyBodyChildName);
            legacy.transform.SetParent(player.transform, false);
            CircleCollider2D legacyCircle = legacy.AddComponent<CircleCollider2D>();

            WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(player);

            Assert.IsFalse(legacyCircle.enabled,
                "Two active body colliders would double-block; the legacy child must go quiet.");
        }

        [Test]
        public void IsInteractionVisibleHost_ChildCollider_IsNotVisible()
        {
            var child = new GameObject("MovementBodyCircle");
            child.transform.SetParent(player.transform, false);
            CircleCollider2D childCircle = child.AddComponent<CircleCollider2D>();

            Assert.IsFalse(WorldMovementPlayerBodyColliderHostRules.IsInteractionVisibleHost(player, childCircle),
                "A child collider carries the child's tag, so CompareTag(\"Player\") fails.");
        }

        [Test]
        public void IsInteractionVisibleHost_RootCollider_IsVisible()
        {
            CircleCollider2D circle = WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(player);

            Assert.IsTrue(WorldMovementPlayerBodyColliderHostRules.IsInteractionVisibleHost(player, circle));
        }
    }
}
