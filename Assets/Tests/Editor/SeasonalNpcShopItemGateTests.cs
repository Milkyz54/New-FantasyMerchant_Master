using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SeasonalNpcShopItemGateTests
    {
        [Test]
        public void Fungicide_OnlyAvailableInRainySeason()
        {
            Assert.IsTrue(SeasonalNpcShopItemGate.IsAvailableForPurchase(
                SeasonalNpcShopItemGate.FungicideItemId,
                SeasonType.Rainy));
            Assert.IsFalse(SeasonalNpcShopItemGate.IsAvailableForPurchase(
                SeasonalNpcShopItemGate.FungicideItemId,
                SeasonType.Summer));
            Assert.IsFalse(SeasonalNpcShopItemGate.IsAvailableForPurchase(
                SeasonalNpcShopItemGate.FungicideItemId,
                SeasonType.Winter));
        }
    }
}
