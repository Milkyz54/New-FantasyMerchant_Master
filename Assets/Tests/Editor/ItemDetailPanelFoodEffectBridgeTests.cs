using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ItemDetailPanelFoodEffectBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            FoodBuffRuntimeBridge.ClearForTests();
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void AppendEffectLines_FriedEgg_IncludesDefBuff()
        {
            var lines = new List<string> { "Category: food" };
            ItemDetailPanelFoodEffectBridge.AppendEffectLines("FriedEgg", lines);
            Assert.IsTrue(lines.Exists(l => l.Contains("Effect:")));
            Assert.IsTrue(lines.Exists(l => l.Contains("DEF")));
        }

        [Test]
        public void AppendEffectLines_NonFood_DoesNothing()
        {
            var lines = new List<string>();
            ItemDetailPanelFoodEffectBridge.AppendEffectLines("SteelSword", lines);
            Assert.AreEqual(0, lines.Count);
        }
    }
}
