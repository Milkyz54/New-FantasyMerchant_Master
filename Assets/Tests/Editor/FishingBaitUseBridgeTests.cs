using FantasyMerchant.Fishing;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingBaitUseBridgeTests
    {
        [Test]
        public void BuildPreCastHintMessage_MentionsMissingBaitWhenEmpty()
        {
            Assert.IsFalse(FishingBaitUseBridge.HeroBagHasAnyBait());
            StringAssert.Contains("No bait", FishingBaitUseBridge.BuildPreCastHintMessage());
        }
    }
}
