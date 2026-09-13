using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingDayUnlockCurveRulesTests
    {
        [Test]
        public void HeroSwapProgress_Day2Level2_Unlocks()
        {
            var entry = new OnboardingDayUnlockJson
            {
                day = 3,
                panelKey = ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                conditionType = OnboardingDayUnlockCurveRules.ConditionProgress,
                progressKey = "heroLevel>=2"
            };

            Assert.IsTrue(OnboardingDayUnlockCurveRules.TryEvaluatePanelUnlock(entry, 2, 2));
        }

        [Test]
        public void HeroSwapProgress_Day8Level1_UnlocksByDay()
        {
            var entry = new OnboardingDayUnlockJson
            {
                day = 3,
                panelKey = ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                conditionType = OnboardingDayUnlockCurveRules.ConditionProgress,
                progressKey = "heroLevel>=2"
            };

            Assert.IsTrue(OnboardingDayUnlockCurveRules.TryEvaluatePanelUnlock(entry, 8, 1));
        }

        [Test]
        public void Narrative_Day10_FiresOnDay10Only()
        {
            var entry = new OnboardingDayUnlockJson
            {
                day = 10,
                conditionType = OnboardingDayUnlockCurveRules.ConditionNarrative,
                eventId = "narrative_phase2_city_hint"
            };

            Assert.IsFalse(OnboardingDayUnlockCurveRules.TryShouldFire(entry, 9, 1, out _, out _));
            Assert.IsTrue(OnboardingDayUnlockCurveRules.TryShouldFire(entry, 10, 1, out _, out bool narrative));
            Assert.IsTrue(narrative);
        }

        [Test]
        public void NarrativeToastRules_PrefixesDay()
        {
            string msg = DayUnlockCurveNarrativeToastRules.FormatMessage("Build the city.", 10);
            Assert.IsTrue(msg.Contains("Day 10"));
            Assert.IsTrue(msg.Contains("Build the city."));
        }
    }
}
