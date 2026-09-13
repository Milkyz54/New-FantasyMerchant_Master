using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CityIndoorShopInteractPriorityRulesTests
    {
        [Test]
        public void LoanFacadePriority_BeatsShopInteriorDoor()
        {
            Assert.Greater(
                CityIndoorShopInteractPriorityRules.LoanSharkFacadePriority,
                CityIndoorShopInteractPriorityRules.ShopInteriorDoorPriority);
        }

        [Test]
        public void InteriorNpcPriority_BeatsExitPortal()
        {
            Assert.Greater(
                CityIndoorShopInteractPriorityRules.LoanSharkInteriorNpcPriority,
                CityIndoorShopInteractPriorityRules.LoanSharkInteriorExitPriority);
        }
    }
}
