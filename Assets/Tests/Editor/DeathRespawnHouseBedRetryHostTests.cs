using FantasyMerchant.Player;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Death respawn has to survive the scene load back to Main. The previous attempt used
    /// SceneDeferredInvoke, whose host object lives in the scene being unloaded, so its callback never
    /// ran and the player woke up wherever the saved-position restore put them.
    ///
    /// Only the pending-state contract is covered here: the part that matters — a DontDestroyOnLoad
    /// host retrying across a real LoadScene — is runtime behaviour the PlayMode harness deliberately
    /// avoids (DeathPenaltyHandler.BlockSceneLoadForTests), so it stays a manual check.
    /// </summary>
    public class DeathRespawnHouseBedRetryHostTests
    {
        [SetUp]
        [TearDown]
        public void Reset()
        {
            DeathRespawnHouseBedRetryHost.ClearPending();
        }

        [Test]
        public void Schedule_MarksPending()
        {
            DeathRespawnHouseBedRetryHost.Schedule("Main");

            Assert.IsTrue(DeathRespawnHouseBedRetryHost.HasPending);
        }

        [Test]
        public void Schedule_WithoutASceneName_StaysIdle()
        {
            DeathRespawnHouseBedRetryHost.Schedule(string.Empty);
            Assert.IsFalse(DeathRespawnHouseBedRetryHost.HasPending);

            DeathRespawnHouseBedRetryHost.Schedule(null);
            Assert.IsFalse(DeathRespawnHouseBedRetryHost.HasPending);
        }

        [Test]
        public void ClearPending_StopsTheRetry()
        {
            DeathRespawnHouseBedRetryHost.Schedule("Main");
            DeathRespawnHouseBedRetryHost.ClearPending();

            Assert.IsFalse(DeathRespawnHouseBedRetryHost.HasPending);
        }

        [Test]
        public void RetryWindow_OutlastsASlowInteriorBuild()
        {
            // The interior is not ready on the first frames of the new scene; one frame was the bug.
            Assert.GreaterOrEqual(
                DeathRespawnHouseBedRetryHost.RetryFrames,
                45,
                "A one-shot or very short retry is what failed before.");
        }
    }
}
