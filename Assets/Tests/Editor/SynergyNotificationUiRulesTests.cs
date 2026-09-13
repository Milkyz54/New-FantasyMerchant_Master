using FantasyMerchant.City;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SynergyNotificationUiRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void BuildActivateMessage_IncludesPairTitleAndBuildingNames()
        {
            var entry = new BuildingSynergyActiveEntry
            {
                SynergyId = "SY001",
                BuildingIdA = "RS001",
                BuildingIdB = "SV003",
                Pair = new BuildingSynergyPairJson
                {
                    synergyID = "SY001",
                    synergyName = "Warm Residential Block",
                    bonusType = "ResidentSpending",
                    bonusValue = 0.20f,
                    isRareSynergy = false
                }
            };

            string msg = SynergyNotificationUiRules.BuildActivateMessage(entry);
            StringAssert.Contains("Synergy Bonus unlocked!", msg);
            StringAssert.Contains("Warm Residential Block", msg);
            StringAssert.Contains("Residential House Lv.1", msg);
            StringAssert.Contains("Café", msg);
            StringAssert.Contains("+20% Resident Spending", msg);
        }

        [Test]
        public void BuildActivateMessage_ThaiData_UsesEnglishSynergyTitle()
        {
            var entry = new BuildingSynergyActiveEntry
            {
                SynergyId = "SY001",
                BuildingIdA = "RS001",
                BuildingIdB = "SV003",
                Pair = new BuildingSynergyPairJson
                {
                    synergyID = "SY001",
                    synergyName = "ย่านอยู่อาศัยอบอุ่น",
                    bonusType = "ResidentSpending",
                    bonusValue = 0.20f
                }
            };

            string msg = SynergyNotificationUiRules.BuildActivateMessage(entry);
            StringAssert.Contains("Warm Residential Block", msg);
            StringAssert.DoesNotContain("ย่าน", msg);
        }

        [Test]
        public void BuildActivateMessage_RarePair_IncludesCapNote()
        {
            var entry = new BuildingSynergyActiveEntry
            {
                SynergyId = "SY009",
                BuildingIdA = "AM003",
                BuildingIdB = "AM006",
                Pair = new BuildingSynergyPairJson
                {
                    synergyID = "SY009",
                    synergyName = "Brave Theme Park",
                    isRareSynergy = true
                }
            };

            string msg = SynergyNotificationUiRules.BuildActivateMessage(entry);
            StringAssert.Contains("Rare", msg);
            StringAssert.Contains("cap", msg);
        }

        [Test]
        public void BuildDeactivateMessage_UsesReasonSuffix()
        {
            var entry = new BuildingSynergyActiveEntry
            {
                SynergyId = "SY001",
                Pair = new BuildingSynergyPairJson { synergyName = "Warm Block" }
            };

            string sold = SynergyNotificationUiRules.BuildDeactivateMessage(
                entry, BuildingSynergyDeactivateReason.BuildingSold);
            StringAssert.Contains("Building removed", sold);

            string broken = SynergyNotificationUiRules.BuildDeactivateMessage(
                entry, BuildingSynergyDeactivateReason.BuildingBroken);
            StringAssert.Contains("Repair", broken);
        }
    }
}
