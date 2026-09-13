using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlacedBuildingPanelClickSuppressTests
    {
        [Test]
        public void NotifyPlacementConfirmClick_SuppressesPanelOpenSameFrame()
        {
            PlacedBuildingPanelClickSuppressBridge.NotifyPlacementConfirmClick();
            Assert.IsTrue(PlacedBuildingPanelClickSuppressBridge.ShouldSuppressPanelOpen());
        }
    }
}
