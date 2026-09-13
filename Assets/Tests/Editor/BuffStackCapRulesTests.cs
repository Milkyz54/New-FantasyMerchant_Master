using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuffStackCapRulesTests
    {
        [Test]
        public void TryGetStackCap_Am001AndAm003()
        {
            Assert.IsTrue(BuffStackCapRules.TryGetStackCap("AM001", out int am001));
            Assert.AreEqual(4, am001);
            Assert.IsTrue(BuffStackCapRules.TryGetStackCap("AM003", out int am003));
            Assert.AreEqual(3, am003);
        }

        [Test]
        public void ShouldNotifyCapReached_OnlyOnExactCap()
        {
            Assert.IsFalse(BuffStackCapRules.ShouldNotifyCapReached(3, 4));
            Assert.IsTrue(BuffStackCapRules.ShouldNotifyCapReached(4, 4));
            Assert.IsFalse(BuffStackCapRules.ShouldNotifyCapReached(5, 4));
        }

        [Test]
        public void TryBuildCopy_Am001_HasTitleAndHeroLine()
        {
            Assert.IsTrue(BuffStackCapDialogueCopyRules.TryBuild("AM001", 4, out string title, out string summary, out string hero));
            StringAssert.Contains("Carousel", title);
            Assert.IsFalse(string.IsNullOrWhiteSpace(summary));
            Assert.IsFalse(string.IsNullOrWhiteSpace(hero));
        }
    }
}
