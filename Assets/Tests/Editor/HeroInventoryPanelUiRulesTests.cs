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
        public void FormatHeader_SaysWhoseBagItIs_WithoutACode()
        {
            Assert.AreEqual("Hero Bag — Merchant", HeroInventoryPanelUiRules.FormatHeader("HR000", "Merchant"));
        }
    }
}
