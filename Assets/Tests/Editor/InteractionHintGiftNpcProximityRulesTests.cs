using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintGiftNpcProximityRulesTests
    {
        [Test]
        public void IsPlayerNearTransform_FalseWhenTargetNull()
        {
            Assert.IsFalse(InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(null));
        }
    }
}
