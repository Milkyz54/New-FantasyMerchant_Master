using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The Ape loan broker showed its prompt and did nothing when E was pressed.
    ///
    /// Its duplicate-press gate stored the last interact time in a static, and domain reload is off
    /// in this project, so that value survived leaving play mode while Time.unscaledTime restarted at
    /// zero. A session that talked to the Ape at t=300 left 300 behind; in the next session every
    /// press read as a duplicate until the clock climbed past 300 again.
    ///
    /// Two things were wrong and both are covered here: the static was never reset, and the window
    /// check treated time running backwards as a second keypress.
    /// </summary>
    public class LoanSharkApeInteractFlowGateBridgeTests
    {
        private const float Window = 0.4f;

        [SetUp]
        public void SetUp()
        {
            LoanSharkApeInteractFlowGateBridge.ResetForTests();
        }

        [Test]
        public void TwoPressesInTheSameInstantAreOnePress()
        {
            Assert.IsTrue(LoanSharkApeInteractFlowGateBridge.IsDuplicate(10.0f, 10.0f, Window));
            Assert.IsTrue(LoanSharkApeInteractFlowGateBridge.IsDuplicate(10.3f, 10.0f, Window));
        }

        [Test]
        public void PressingAgainAfterTheWindowIsANewPress()
        {
            // Deliberately clear of the boundary: 10.4f - 10.0f lands a hair under 0.4 in float, so
            // asserting on the exact edge would be testing float precision rather than the rule.
            Assert.IsFalse(LoanSharkApeInteractFlowGateBridge.IsDuplicate(10.5f, 10.0f, Window));
            Assert.IsFalse(LoanSharkApeInteractFlowGateBridge.IsDuplicate(99.0f, 10.0f, Window));
        }

        [Test]
        public void AClockThatRestartedIsNotADuplicatePress()
        {
            // The actual failure: a new play session starts at 0 with 300 left in the static.
            Assert.IsFalse(
                LoanSharkApeInteractFlowGateBridge.IsDuplicate(0f, 300f, Window),
                "Time running backwards is a restarted clock, not a second keypress.");

            Assert.IsFalse(LoanSharkApeInteractFlowGateBridge.IsDuplicate(0.1f, 300f, Window));
        }

        [Test]
        public void TheFirstInteractOfASessionAlwaysGoesThrough()
        {
            Assert.IsTrue(LoanSharkApeInteractFlowGateBridge.TryEnterInteract());
        }

        [Test]
        public void ASecondInteractInTheSameFrameIsStillSuppressed()
        {
            Assert.IsTrue(LoanSharkApeInteractFlowGateBridge.TryEnterInteract());
            Assert.IsFalse(
                LoanSharkApeInteractFlowGateBridge.TryEnterInteract(),
                "The gate still has to do the job it was written for.");
        }
    }
}
