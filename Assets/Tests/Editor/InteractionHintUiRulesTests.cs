using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintUiRulesTests
    {
        [Test]
        public void ShouldShowHint_FalseWhenPanelBlocks()
        {
            Assert.IsFalse(InteractionHintUiRules.ShouldShowHint(true, true, true));
        }

        [Test]
        public void ShouldShowHint_TrueWhenNearAndNoPanel()
        {
            Assert.IsTrue(InteractionHintUiRules.ShouldShowHint(true, true, false));
        }

        [Test]
        public void IsWithinDistance_RespectsMax()
        {
            Vector3 a = Vector3.zero;
            Vector3 b = new Vector3(3f, 0f, 0f);
            Assert.IsTrue(InteractionHintUiRules.IsWithinDistance(a, b, 4f));
            Assert.IsFalse(InteractionHintUiRules.IsWithinDistance(a, b, 2f));
        }

        [Test]
        public void FormatHintLine_IncludesKeyAndLabel()
        {
            string line = InteractionHintUiRules.FormatHintLine(
                "E",
                "Open shop",
                InputKeyLabelBridge.InteractionInputDevice.Keyboard);
            StringAssert.Contains("[E]", line);
            StringAssert.Contains("Open shop", line);
        }

        [Test]
        public void FormatHintLine_IncludesNpcTitleOnFirstLine()
        {
            string line = InteractionHintUiRules.FormatHintLine(
                "E",
                "Open shop",
                InputKeyLabelBridge.InteractionInputDevice.Keyboard,
                "MikChang");
            StringAssert.Contains("MikChang", line);
            StringAssert.Contains("[E]", line);
        }
    }
}
