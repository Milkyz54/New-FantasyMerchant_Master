using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ShopInteriorServiceNpcPlacementRulesTests
    {
        [Test]
        public void ApplyForScene_InvalidScene_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => ShopInteriorServiceNpcPlacementRules.ApplyForScene(default));
        }

        [Test]
        public void ApplyForScene_MainScene_DoesNotThrow()
        {
            Scene scene = SceneManager.GetActiveScene();
            Assert.DoesNotThrow(() => ShopInteriorServiceNpcPlacementRules.ApplyForScene(scene));
        }
    }
}
