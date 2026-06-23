using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>§P5-B — hero speech bubble pool + duration rules.</summary>
    public sealed class HeroSpeechBubbleRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroSpeechPoolCatalog.ResetForTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroSpeechPoolCatalog.ResetForTests();
            HeroSpeechBubbleSingleActiveGuardRules.ResetForTests();
        }

        [Test]
        public void SynergyDeactivatePool_DoesNotRepeatThreeTimesConsecutively()
        {
            System.Random rng = new System.Random(5150);
            string prev1 = null;
            string prev2 = null;

            for (int i = 0; i < 30; i++)
            {
                string line = HeroSpeechPoolCatalog.PickLine("synergyDeactivate", string.Empty, rng);
                Assert.IsFalse(string.IsNullOrWhiteSpace(line));
                if (prev1 != null && prev2 != null)
                {
                    Assert.IsFalse(prev1 == prev2 && prev2 == line,
                        "synergyDeactivate pool must not repeat the same line 3 times in a row.");
                }

                prev2 = prev1;
                prev1 = line;
            }
        }

        [Test]
        public void DefaultDuration_IsTwoPointFiveSeconds()
        {
            Assert.AreEqual(2.5f, HeroSpeechBubble.DefaultDurationSeconds, 0.001f);
            Assert.AreEqual(2.5f, HeroSpeechBubbleVisualRules.DefaultDurationSeconds, 0.001f);
        }

        [Test]
        public void SynergyActivatePool_HasLines()
        {
            Assert.IsTrue(HeroSpeechPoolCatalog.TryGetLines("synergyActivate", string.Empty, out string[] lines));
            Assert.Greater(lines.Length, 0);
        }

        [Test]
        public void SingleActiveGuard_ReplacesPreviousRegistration()
        {
            HeroSpeechBubbleSingleActiveGuardRules.ResetForTests();
            GameObject first = new GameObject("HeroSpeechBubble_Test1");
            GameObject second = new GameObject("HeroSpeechBubble_Test2");

            HeroSpeechBubbleSingleActiveGuardRules.Register(first);
            Assert.IsTrue(HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble);

            HeroSpeechBubbleSingleActiveGuardRules.Register(second);
            Assert.IsTrue(HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble);
            Assert.IsTrue(first == null);

            Object.DestroyImmediate(second);
            HeroSpeechBubbleSingleActiveGuardRules.ResetForTests();
        }
    }
}
