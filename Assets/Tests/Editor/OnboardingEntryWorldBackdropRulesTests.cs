using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingEntryWorldBackdropRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
        }

        [Test]
        public void FirstSession_HidesWorldUntilTheStoryIsTold()
        {
            Assert.IsTrue(OnboardingEntryWorldBackdropRules.ShouldHideWorld);

            OnboardingSaveBridge.MarkEntryTitleSeen();
            Assert.IsTrue(OnboardingEntryWorldBackdropRules.ShouldHideWorld);

            OnboardingSaveBridge.MarkEntryHeroCreated();
            Assert.IsTrue(OnboardingEntryWorldBackdropRules.ShouldHideWorld);

            OnboardingSaveBridge.MarkEntryCharacterCreated();
            Assert.IsTrue(OnboardingEntryWorldBackdropRules.ShouldHideWorld, "the opening story comes first");

            OnboardingSaveBridge.MarkEntryStoryTold();
            Assert.IsFalse(OnboardingEntryWorldBackdropRules.ShouldHideWorld);
        }

        [Test]
        public void PlayOldFlow_HidesWorldUntilHeroConfirmed()
        {
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.ForceHeroSelectionForSession();

            Assert.IsTrue(OnboardingEntryWorldBackdropRules.ShouldHideWorld);

            OnboardingSaveBridge.MarkEntryHeroCreated();
            Assert.IsFalse(OnboardingEntryWorldBackdropRules.ShouldHideWorld);
        }
    }
}
