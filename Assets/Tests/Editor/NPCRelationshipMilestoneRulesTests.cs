using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NPCRelationshipMilestoneRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            NPCRelationshipMilestoneHeartTrackRules.ResetForTests();
        }

        [Test]
        public void HeartMilestone_FormatsEnglishCopyWithHeartCount()
        {
            string message = NPCRelationshipMilestoneRules.FormatHeartMilestone("Puri", 7);

            Assert.IsTrue(message.Contains("Relationship improved"));
            Assert.IsTrue(message.Contains("Puri"));
            Assert.IsTrue(message.Contains("7/10"));
        }

        [Test]
        public void MarriageAccepted_FormatsEnglishCopy()
        {
            string message = NPCRelationshipMilestoneRules.FormatMarriageAccepted("Puri");

            Assert.IsTrue(message.Contains("said yes"));
            Assert.IsTrue(message.Contains("Puri"));
        }

        [Test]
        public void MarriageRejected_FormatsPinkHeartGap()
        {
            string message = NPCRelationshipMilestoneRules.FormatMarriageRejected("Puri", 6);

            Assert.IsTrue(message.Contains("Too soon"));
            Assert.IsTrue(message.Contains("6"));
            Assert.IsTrue(message.Contains("4 more"));
        }

        [Test]
        public void HeartTrack_DetectsIncreaseOnlyOncePerLevel()
        {
            Assert.IsFalse(NPCRelationshipMilestoneHeartTrackRules.TryConsumeHeartIncrease("puri", 1, out _));
            Assert.IsTrue(NPCRelationshipMilestoneHeartTrackRules.TryConsumeHeartIncrease("puri", 2, out int level));
            Assert.AreEqual(2, level);
            Assert.IsFalse(NPCRelationshipMilestoneHeartTrackRules.TryConsumeHeartIncrease("puri", 2, out _));
            Assert.IsTrue(NPCRelationshipMilestoneHeartTrackRules.TryConsumeHeartIncrease("puri", 3, out level));
            Assert.AreEqual(3, level);
        }
    }
}
