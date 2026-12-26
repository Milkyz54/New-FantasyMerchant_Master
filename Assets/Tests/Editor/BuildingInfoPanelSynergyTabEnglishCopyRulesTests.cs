using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingInfoPanelSynergyTabEnglishCopyRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void FormatRequiresHint_AM006_UsesEnglishThemeParkLabel()
        {
            string hint = BuildingInfoPanelSynergyTabEnglishCopyRules.FormatRequiresHint("AM006");
            StringAssert.Contains("Theme Park", hint);
            StringAssert.DoesNotContain("AM006", hint);       // names, not codes (owner, 2026-12-26)
        }

        [Test]
        public void FormatBonusSummary_ResidentSpending_UsesReadableEnglish()
        {
            var pair = new BuildingSynergyPairJson
            {
                bonusType = "ResidentSpending",
                bonusValue = 0.20f
            };

            string line = BuildingInfoPanelSynergyTabEnglishCopyRules.FormatBonusSummary(pair);
            Assert.AreEqual("+20% Resident Spending", line);
        }
    }
}
