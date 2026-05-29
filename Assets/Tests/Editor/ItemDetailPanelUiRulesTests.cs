using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class ItemDetailPanelUiRulesTests
    {
        [Test]
        public void FormatBody_CucumberSeed_IncludesCategory()
        {
            string body = ItemDetailPanelUiRules.FormatBody("CucumberSeed", 3);
            StringAssert.Contains("Cucumber", ItemDetailPanelUiRules.FormatTitle("CucumberSeed"));
            StringAssert.Contains("Quantity: x3", body);
        }

        [Test]
        public void FormatBody_UnknownId_ShowsIdLine()
        {
            string body = ItemDetailPanelUiRules.FormatBody("UNKNOWN_ITEM_XYZ", 1);
            StringAssert.Contains("UNKNOWN_ITEM_XYZ", body);
        }

        [Test]
        public void FormatTitle_UtilityBlueprint_UsesBuildingNameEn()
        {
            string title = ItemDetailPanelUiRules.FormatTitle("UT002");
            StringAssert.Contains("Blueprint", title);
            StringAssert.DoesNotContain("UT002", title);
        }
    }
}
