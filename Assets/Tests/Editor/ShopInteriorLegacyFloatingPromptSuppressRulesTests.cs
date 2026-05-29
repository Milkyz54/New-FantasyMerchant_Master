using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ShopInteriorLegacyFloatingPromptSuppressRulesTests
    {
        [Test]
        public void ShouldHideLegacyFloatingPrompt_UsesShopInteriorRegistry()
        {
            Assert.IsTrue(ShopInteriorRegistry.IsShopInteriorScene("ShopInterior_Wedding"));
            Assert.IsTrue(ShopInteriorRegistry.IsShopInteriorScene("ShopInterior_Construction"));
            Assert.IsFalse(ShopInteriorRegistry.IsShopInteriorScene("Main"));
        }
    }
}
