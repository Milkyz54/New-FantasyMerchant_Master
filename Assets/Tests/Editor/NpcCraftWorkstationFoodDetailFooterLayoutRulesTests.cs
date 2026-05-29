using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftWorkstationFoodDetailFooterLayoutRulesTests
    {
        [Test]
        public void GetActionCenterY_IsAboveCloseCenter()
        {
            float halfH = 360f;
            float closeY = NpcCraftWorkstationFoodDetailFooterLayoutRules.GetCloseCenterY(halfH);
            float actionY = NpcCraftWorkstationFoodDetailFooterLayoutRules.GetActionCenterY(halfH);
            Assert.Greater(actionY, closeY);
        }

        [Test]
        public void GetHintCenterY_IsAboveActionCenter()
        {
            float halfH = 360f;
            float actionY = NpcCraftWorkstationFoodDetailFooterLayoutRules.GetActionCenterY(halfH);
            float hintY = NpcCraftWorkstationFoodDetailFooterLayoutRules.GetHintCenterY(halfH);
            Assert.Greater(hintY, actionY);
        }
    }
}
