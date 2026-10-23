using FantasyMerchant.World;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §NC-A.5 coverage — shop NPCs spawn at runtime, after the collider bootstrap window, and no rescan
    /// covered the shop interiors. The rescan gate must fire for a fresh scene and whenever the NPC
    /// population changes, while staying quiet when there is nothing to cover.
    /// </summary>
    public class WorldMovementActorSolidRescanRulesTests
    {
        [Test]
        public void ShouldEnsureActorColliders_FirstScanWithActors_Runs()
        {
            Assert.IsTrue(WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(
                currentActorCount: 4,
                lastActorCount: WorldMovementActorSolidRescanRules.UnknownActorCount));
        }

        [Test]
        public void ShouldEnsureActorColliders_ActorsSpawnedLate_Runs()
        {
            Assert.IsTrue(
                WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(currentActorCount: 3, lastActorCount: 0),
                "Shop interiors build their NPCs after the bootstrap window — that is the walk-through case.");
        }

        [Test]
        public void ShouldEnsureActorColliders_PopulationShrank_Runs()
        {
            Assert.IsTrue(
                WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(currentActorCount: 2, lastActorCount: 5));
        }

        [Test]
        public void ShouldEnsureActorColliders_UnchangedPopulation_StaysQuiet()
        {
            Assert.IsFalse(
                WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(currentActorCount: 5, lastActorCount: 5),
                "Everyone already owns a solid — rescanning every interval would just burn frame time.");
        }

        [Test]
        public void ShouldEnsureActorColliders_NoActorsInScene_StaysQuiet()
        {
            Assert.IsFalse(WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(
                currentActorCount: 0,
                lastActorCount: WorldMovementActorSolidRescanRules.UnknownActorCount));
            Assert.IsFalse(
                WorldMovementActorSolidRescanRules.ShouldEnsureActorColliders(currentActorCount: 0, lastActorCount: 3));
        }
    }
}
