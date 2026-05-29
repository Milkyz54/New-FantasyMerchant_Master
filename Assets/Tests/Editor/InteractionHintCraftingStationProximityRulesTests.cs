using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintCraftingStationProximityRulesTests
    {
        [Test]
        public void IsPlayerNearForHint_FalseWhenStationNull()
        {
            Assert.IsFalse(InteractionHintCraftingStationProximityRules.IsPlayerNearForHint(null));
        }
    }
}
