using FantasyMerchant.Farm;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class FarmCropDetailMinutesRulesTests
    {
        [Test]
        public void ReadyCrop_ReturnsZeroMinutes()
        {
            int minutes = FarmCropDetailMinutesRules.ResolveMinutesUntilHarvest(6f, 2f, true, 60f);
            Assert.AreEqual(0, minutes);
        }

        [Test]
        public void ThreeDaysRemaining_AtScale60_IsSeventyTwoMinutes()
        {
            int minutes = FarmCropDetailMinutesRules.ResolveMinutesUntilHarvest(6f, 3f, false, 60f);
            Assert.AreEqual(72, minutes);
        }

        [Test]
        public void FormatPrompt_Ready_ShowsHarvestLabel()
        {
            var snap = new FarmCropDetailSnapshot("Wheat", true, false, 0);
            string text = FarmCropDetailFormatRules.FormatPrompt(snap);
            Assert.IsTrue(text.Contains("Wheat"));
            Assert.IsTrue(text.Contains("ready to harvest"));
        }

        [Test]
        public void TryFormatPopup_Growing_HasMinutesInBody()
        {
            var snap = new FarmCropDetailSnapshot("Lettuce Seed", false, false, 144);
            Assert.IsTrue(FarmCropDetailFormatRules.TryFormatPopup(snap, out string title, out string body));
            Assert.AreEqual("Lettuce Seed", title);
            Assert.IsTrue(body.Contains("144"));
        }
    }
}
