using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LoanSharkShopLayoutRulesTests
    {
        [Test]
        public void ShopLocalOnCommercial_IsOnBrownPadLeftShopLane()
        {
            Vector3 p = LoanSharkShopLayoutRules.ShopLocalOnCommercial;
            Assert.Less(p.x, 0f);
            Assert.Less(p.y, 0f);
        }

        [Test]
        public void FacadeLabelCharacterSize_IsSmallerThanOldDefault()
        {
            Assert.Less(LoanSharkShopLayoutRules.FacadeLabelCharacterSize, 0.08f);
        }
    }
}
