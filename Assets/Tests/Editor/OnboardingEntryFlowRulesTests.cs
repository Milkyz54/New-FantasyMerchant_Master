using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OnboardingEntryFlowRulesTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
        }

        [Test]
        public void FirstSession_ShowsTitleBeforeHeroAndWelcome()
        {
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingSaveBridge.IsEntryFlowComplete());
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsTrue(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
            Assert.IsFalse(OnboardingSaveBridge.ShouldShowEntryTitle());
        }

        [Test]
        public void AfterTitle_ShowsHeroCreateOnly()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();

            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsFalse(OnboardingSaveBridge.ShouldShowEntryHeroCreate());
        }

        [Test]
        public void AfterHeroCreate_ShowsCharacterCreate()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();

            Assert.IsFalse(OnboardingSaveBridge.IsEntryFlowComplete());
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsTrue(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
        }

        [Test]
        public void AfterCharacterCreate_CompletesEntryAndMarksWelcomeSeen()
        {
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();

            Assert.IsTrue(OnboardingSaveBridge.IsEntryFlowComplete());
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowWelcomeAfterEntry);
            Assert.IsTrue(OnboardingSaveBridge.IsStepCompleted(OnboardingSaveBridge.WelcomeStepId));
            Assert.IsFalse(OnboardingEntryFlowRules.ShouldScheduleEntryFlow);
        }

        [Test]
        public void Story_IsToldOnceRightAfterTheCharacterIsMade()
        {
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryStory);
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryStory);
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryStory);
            Assert.IsTrue(OnboardingEntryWorldBackdropRules.ShouldHideWorld);

            OnboardingSaveBridge.MarkEntryStoryTold();
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryStory);
            Assert.IsFalse(OnboardingEntryWorldBackdropRules.ShouldHideWorld);
        }

        [Test]
        public void Story_PagesHavePicturesAndUseWhatThePlayerWrote()
        {
            CollectionAssert.AreEqual(new[] { "road", "town", "raid", "chairs", "letter", "asked", "arrive", "home" }, System.Array.ConvertAll(IntroStoryRules.Pages, p => p.Id));
            foreach (StoryPage page in IntroStoryRules.Pages)
            {
                foreach (StoryLayer layer in page.Layers)
                {
                    if (layer.Kind != StoryLayer.Move.Hero) Assert.IsNotEmpty(IntroStoryStage.Load(layer.Picture), $"{page.Id}: {layer.Picture}");
                }

                string told = IntroStoryRules.Tell(page, "Mali", "Sunny Farm", "tea");
                Assert.IsFalse(told.Contains("{"), page.Id);
                Assert.IsFalse(IntroStoryRules.Tell(page, "", null, " ").Contains("{"), page.Id);
            }

            StringAssert.Contains("Mali", IntroStoryRules.Tell(IntroStoryRules.Pages[4], "Mali", null, null));
            StringAssert.Contains("Sunny Farm", IntroStoryRules.Tell(IntroStoryRules.Pages[7], null, "Sunny Farm", null));
            Assert.AreEqual(0, IntroStoryRules.LettersAt("Hello", -1f));
            Assert.AreEqual(5, IntroStoryRules.LettersAt("Hello", 60f));
        }

        [Test]
        public void ExistingProfile_CanForceTitleSelectionForSession()
        {
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.ForceTitleSelectionForSession();

            Assert.IsTrue(OnboardingEntryFlowRules.WouldShowEntryTitle);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryHeroCreate);
            Assert.IsFalse(OnboardingEntryFlowRules.WouldShowEntryCharacterCreate);
        }
    }
}
