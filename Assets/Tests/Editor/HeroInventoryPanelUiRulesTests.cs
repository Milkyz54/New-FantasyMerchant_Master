using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroInventoryPanelUiRulesTests
    {
        [Test]
        public void TotalSlots_IsTwentyInFiveByFourGrid()
        {
            Assert.AreEqual(20, HeroInventoryPanelUiRules.TotalSlots);
            Assert.AreEqual(20, HeroInventoryPanelUiRules.GridColumns * HeroInventoryPanelUiRules.GridRows);
        }

        [Test]
        public void FormatHeader_IncludesNameAndId()
        {
            string text = HeroInventoryPanelUiRules.FormatHeader("HR000", "Merchant");
            StringAssert.Contains("HR000", text);
            StringAssert.Contains("Merchant", text);
        }
    }
}
