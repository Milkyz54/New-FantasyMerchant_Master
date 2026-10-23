using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §A1 — the dungeon must cost something to enter. StaminaCost.csv carried a Dungeon=30 row that no
    /// code ever read, so runs were unlimited and free; charging on entry is what turns "go again" into
    /// a decision and gives the city's hourly stamina regen something to matter to.
    /// </summary>
    public class DungeonEntryStaminaRulesTests
    {
        [Test]
        public void ResolveEntryCost_UsesTheCsvRowWhenPresent()
        {
            Assert.AreEqual(30f, DungeonEntryStaminaRules.ResolveEntryCost(30f), 0.0001f);
        }

        [Test]
        public void ResolveEntryCost_TableMissingOrUninitialised_FallsBackInsteadOfFree()
        {
            Assert.AreEqual(
                DungeonEntryStaminaRules.DefaultEntryCost,
                DungeonEntryStaminaRules.ResolveEntryCost(0f),
                0.0001f,
                "A missing table must not silently remove the gate — that is the bug this fixes.");

            Assert.AreEqual(
                DungeonEntryStaminaRules.DefaultEntryCost,
                DungeonEntryStaminaRules.ResolveEntryCost(-5f),
                0.0001f);
        }

        [Test]
        public void CanAfford_ExactlyEnoughStamina_IsAllowed()
        {
            Assert.IsTrue(DungeonEntryStaminaRules.CanAfford(30f, 30f));
        }

        [Test]
        public void CanAfford_ShortByAnything_IsRefused()
        {
            Assert.IsFalse(DungeonEntryStaminaRules.CanAfford(29.9f, 30f));
            Assert.IsFalse(DungeonEntryStaminaRules.CanAfford(0f, 30f));
        }

        [Test]
        public void RunsAffordable_FullBar_GivesThreeRunsPerDay()
        {
            Assert.AreEqual(
                3,
                DungeonEntryStaminaRules.RunsAffordable(100f, DungeonEntryStaminaRules.DefaultEntryCost),
                "100 stamina against a 30 cost is the intended three-runs-a-day budget.");
        }

        [Test]
        public void RunsAffordable_ZeroCost_DoesNotDivideByZero()
        {
            Assert.AreEqual(0, DungeonEntryStaminaRules.RunsAffordable(100f, 0f));
        }
    }
}
