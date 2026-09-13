using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LoanSharkShopInteriorAnchorBridgeTests
    {
        [Test]
        public void ResolveCommercialAnchor_ReturnsNull_WhenCityIndoorNotLoaded()
        {
            Assert.IsNull(LoanSharkShopInteriorAnchorBridge.ResolveCommercialAnchor());
        }
    }
}
