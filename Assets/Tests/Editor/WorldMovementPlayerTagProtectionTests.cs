using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC regression — the open-world tag bootstrap must never overwrite the player's "Player" tag
    /// with "Solid". Doing so breaks IsActorRoot (CompareTag("Player")), tag-based player lookups,
    /// and movement-bridge attachment, which let the player walk through every obstacle.
    /// </summary>
    public class WorldMovementPlayerTagProtectionTests
    {
        [Test]
        public void ResolveTag_PlayerObject_ReturnsEmpty()
        {
            var go = new GameObject("Player");
            go.tag = "Player";
            go.AddComponent<PlayerController>();

            string tag = WorldMovementTagApplyRules.ResolveTag(go);

            Assert.AreEqual(string.Empty, tag,
                "Player object must not receive an NC tag (its 'Player' tag must be preserved).");

            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResolveTag_PlayerObject_PlayerTagSurvivesApply()
        {
            var go = new GameObject("Player");
            go.tag = "Player";
            go.AddComponent<PlayerController>();

            string tag = WorldMovementTagApplyRules.ResolveTag(go);
            if (!string.IsNullOrEmpty(tag))
            {
                WorldMovementTagApplyRules.TrySetTag(go, tag);
            }

            Assert.IsTrue(go.CompareTag("Player"),
                "Player must still be tagged 'Player' after the tag bootstrap resolves its tag.");

            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResolveTag_NonPlayerWall_StillSolid()
        {
            var go = new GameObject("Wall_North");

            string tag = WorldMovementTagApplyRules.ResolveTag(go);

            Assert.AreEqual(WorldMovementTagDefinitions.Solid, tag,
                "Non-player Wall_ objects must keep resolving to Solid (fix is scoped to the player only).");

            Object.DestroyImmediate(go);
        }
    }
}
