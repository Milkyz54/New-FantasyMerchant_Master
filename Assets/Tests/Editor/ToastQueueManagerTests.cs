using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ToastQueueManagerTests
    {
        [TearDown]
        public void TearDown()
        {
            ToastQueueManager.ResetForTests();
        }

        [Test]
        public void P0_PreemptsP3_CurrentIsP0_QueueEmpty()
        {
            ToastQueueManager.Enqueue(ToastQueuePriority.P3_Normal, "showing");
            Assert.IsTrue(ToastQueueManager.IsDisplaying);
            Assert.AreEqual(ToastQueuePriority.P3_Normal, ToastQueueManager.CurrentPriority);

            ToastQueueManager.Enqueue(ToastQueuePriority.P0_Critical, "critical");

            Assert.AreEqual(ToastQueuePriority.P0_Critical, ToastQueueManager.CurrentPriority);
            Assert.AreEqual(0, ToastQueueManager.PendingCount);
        }

        [Test]
        public void P3_WhileP1Displaying_GoesToQueue()
        {
            ToastQueueManager.Enqueue(ToastQueuePriority.P1_High, "high");
            Assert.IsTrue(ToastQueueManager.IsDisplaying);
            Assert.AreEqual(ToastQueuePriority.P1_High, ToastQueueManager.CurrentPriority);

            ToastQueueManager.Enqueue(ToastQueuePriority.P3_Normal, "norm");

            Assert.AreEqual(ToastQueuePriority.P1_High, ToastQueueManager.CurrentPriority);
            Assert.AreEqual(1, ToastQueueManager.PendingCount);
        }

        [Test]
        public void FiveToasts_Idle_PlaybackPriorityOrder()
        {
            ToastQueueManager.EnqueueAllPendingForTests(
                new ToastQueueEntry { Priority = ToastQueuePriority.P4_Low, Message = "4" },
                new ToastQueueEntry { Priority = ToastQueuePriority.P3_Normal, Message = "3" },
                new ToastQueueEntry { Priority = ToastQueuePriority.P2_Medium, Message = "2" },
                new ToastQueueEntry { Priority = ToastQueuePriority.P1_High, Message = "1" },
                new ToastQueueEntry { Priority = ToastQueuePriority.P0_Critical, Message = "0" });

            var played = ToastQueueManager.DrainPlaybackOrderForTests();
            Assert.AreEqual(5, played.Count);
            Assert.AreEqual(ToastQueuePriority.P0_Critical, played[0]);
            Assert.AreEqual(ToastQueuePriority.P1_High, played[1]);
            Assert.AreEqual(ToastQueuePriority.P2_Medium, played[2]);
            Assert.AreEqual(ToastQueuePriority.P3_Normal, played[3]);
            Assert.AreEqual(ToastQueuePriority.P4_Low, played[4]);
        }

        [Test]
        public void EnqueueAfterComplete_ProcessesNextInPriorityOrder()
        {
            ToastQueueManager.Enqueue(ToastQueuePriority.P1_High, "a");
            ToastQueueManager.NotifyDisplayComplete();
            ToastQueueManager.Enqueue(ToastQueuePriority.P3_Normal, "b");
            ToastQueueManager.NotifyDisplayComplete();

            Assert.IsFalse(ToastQueueManager.IsDisplaying);
            Assert.AreEqual(0, ToastQueueManager.PendingCount);
        }
    }
}
