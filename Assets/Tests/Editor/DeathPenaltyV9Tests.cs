using FantasyMerchant.Core;
using FantasyMerchant.Player;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>V9 R8 §7.5 — 10 % of carried gold (floor), cap 50 before loans unlock / 200 after.</summary>
    public class DeathPenaltyV9Tests
    {
        private GamePhase phaseBefore;

        [SetUp]
        public void SetUp()
        {
            phaseBefore = GamePhaseManager.Current;
        }

        [TearDown]
        public void TearDown()
        {
            GamePhaseManager.SetPhase(phaseBefore);
        }

        [TestCase(1500, true, 150)]
        [TestCase(5000, true, 200)]
        [TestCase(5000, false, 50)]
        [TestCase(40, false, 4)]
        [TestCase(40, true, 4)]
        [TestCase(0, true, 0)]
        [TestCase(-30, true, 0)]
        [TestCase(9, false, 0)] // floor: 0.9 → 0 (old rule gave a minimum of 1)
        [TestCase(499, false, 49)]
        public void Penalty_TenPercentFloor_CapByLoanUnlock(int gold, bool loanUnlocked, int expected)
        {
            Assert.AreEqual(expected, DeathPenaltyHandler.CalculateDeathPenalty(gold, loanUnlocked));
        }

        [Test]
        public void Constants_MatchSpec()
        {
            Assert.AreEqual(0.10f, DeathPenaltyHandler.DefaultPenaltyPercent, 1e-6f);
            Assert.AreEqual(50, DeathPenaltyHandler.CapBeforeLoanUnlock);
            Assert.AreEqual(200, DeathPenaltyHandler.CapAfterLoanUnlock);
        }

        [Test]
        public void LoanUnlock_FollowsPhase3()
        {
            GamePhaseManager.SetPhase(GamePhase.Phase2);
            Assert.IsFalse(DeathPenaltyHandler.IsLoanUnlocked());
            Assert.AreEqual(50, DeathPenaltyHandler.ResolveCap(DeathPenaltyHandler.IsLoanUnlocked()));

            GamePhaseManager.SetPhase(GamePhase.Phase3);
            Assert.IsTrue(DeathPenaltyHandler.IsLoanUnlocked());
            Assert.AreEqual(200, DeathPenaltyHandler.ResolveCap(DeathPenaltyHandler.IsLoanUnlocked()));
        }

        [Test]
        public void Penalty_NeverExceedsGold()
        {
            for (int g = 0; g <= 3000; g += 7)
            {
                int p = DeathPenaltyHandler.CalculateDeathPenalty(g, true);
                Assert.That(p, Is.InRange(0, g));
            }
        }
    }
}
