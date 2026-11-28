using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// A failed run has to cost something. Dying took 5% of gold capped at 50 and missing midnight took
    /// nothing at all, so neither was worth avoiding. Income now comes from the haul, so the haul is what
    /// is lost — half of it, rounded down, which is the forgiving side of that choice.
    /// </summary>
    public class DungeonHaulPenaltyRulesTests
    {
        [Test]
        public void ResolveLostQuantity_TakesHalfRoundedDown()
        {
            Assert.AreEqual(1, DungeonHaulPenaltyRules.ResolveLostQuantity(2));
            Assert.AreEqual(2, DungeonHaulPenaltyRules.ResolveLostQuantity(5));
            Assert.AreEqual(5, DungeonHaulPenaltyRules.ResolveLostQuantity(10));
            Assert.AreEqual(14, DungeonHaulPenaltyRules.ResolveLostQuantity(29));
        }

        [Test]
        public void ResolveLostQuantity_ASingleRareItemSurvives()
        {
            Assert.AreEqual(
                0,
                DungeonHaulPenaltyRules.ResolveLostQuantity(1),
                "Losing the only Crystal of a twenty-floor run would read as the game cheating.");
        }

        [Test]
        public void ResolveLostQuantity_EmptyBagCostsNothing()
        {
            Assert.AreEqual(0, DungeonHaulPenaltyRules.ResolveLostQuantity(0));
            Assert.AreEqual(0, DungeonHaulPenaltyRules.ResolveLostQuantity(-3));
        }

        [Test]
        public void ResolveLostQuantity_NeverTakesMoreThanIsCarried()
        {
            for (int carried = 0; carried <= 60; carried++)
            {
                int lost = DungeonHaulPenaltyRules.ResolveLostQuantity(carried);
                Assert.GreaterOrEqual(lost, 0, "carried=" + carried);
                Assert.LessOrEqual(lost, carried, "carried=" + carried);
            }
        }

        [Test]
        public void IsPenalisedCategory_MatchesWhatMerchantsBuy()
        {
            // Risk and reward are driven off one list: what can be cashed in is what can be dropped.
            Assert.IsTrue(DungeonHaulPenaltyRules.IsPenalisedCategory("mineral"));
            Assert.IsTrue(DungeonHaulPenaltyRules.IsPenalisedCategory("material"));
            Assert.IsTrue(DungeonHaulPenaltyRules.IsPenalisedCategory("natural"));
        }

        [Test]
        public void IsPenalisedCategory_SparesWhatThePlayerPacked()
        {
            Assert.IsFalse(
                DungeonHaulPenaltyRules.IsPenalisedCategory("tool"),
                "Losing tools would punish preparation rather than greed.");
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory("weapon"));
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory("armor"));
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory("food"));
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory("food_stamina"));
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory("seed"));
        }

        [Test]
        public void IsPenalisedCategory_MissingCategoryIsNotPenalised()
        {
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory(null));
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory(""));
            Assert.IsFalse(DungeonHaulPenaltyRules.IsPenalisedCategory("   "));
        }

        [Test]
        public void BuildLossMessage_SaysHowMuchWasLost()
        {
            string msg = DungeonHaulPenaltyRules.BuildLossMessage("You went down", 7);

            StringAssert.Contains("You went down", msg);
            StringAssert.Contains("7", msg);
        }

        [Test]
        public void BuildLossMessage_LosingNothingDoesNotClaimALoss()
        {
            string msg = DungeonHaulPenaltyRules.BuildLossMessage("Midnight caught you", 0);

            StringAssert.Contains("Midnight caught you", msg);
            Assert.IsFalse(
                msg.Contains("dropped"),
                "An empty-handed player must not be told they lost loot.");
        }
    }
}
