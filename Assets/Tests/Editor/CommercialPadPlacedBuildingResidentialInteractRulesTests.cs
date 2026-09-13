using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CommercialPadPlacedBuildingResidentialInteractRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void IsInteractiveOnCommercialPad_IncludesResidentialAndService()
        {
            Assert.IsTrue(CommercialPadPlacedBuildingResidentialInteractRules.IsInteractiveOnCommercialPad("RS001"));
            Assert.IsTrue(CommercialPadPlacedBuildingResidentialInteractRules.IsInteractiveOnCommercialPad("SV003"));
            Assert.IsTrue(CommercialPadPlacedBuildingPickRules.IsStorableCommercialPadBuilding("RS001"));
        }
    }
}
