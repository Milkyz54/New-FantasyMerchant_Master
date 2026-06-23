using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DayUnlockCurveSystemTests
    {
        [TearDown]
        public void TearDown()
        {
            OnboardingSaveBridge.ResetForTests();
            OnboardingDataCatalog.ResetForTests();
            OnboardingEventBus.ResetForTests();
        }

        [Test]
        public void CatchUp_Day8_PersistsHeroSwapUnlock()
        {
            OnboardingDataCatalog.EnsureLoaded();
            DayUnlockCurveSystem.ApplyCatchUp(8);

            Assert.IsTrue(OnboardingSaveBridge.IsPanelUnlocked(ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey));
        }

        [Test]
        public void CatchUp_Day2Level2_PersistsHeroSwapBeforeDay3()
        {
            OnboardingDataCatalog.EnsureLoaded();
            OnboardingDayUnlockJson entry = FindHeroSwapEntry();
            Assert.IsNotNull(entry);
            Assert.IsTrue(OnboardingDayUnlockCurveRules.TryEvaluatePanelUnlock(entry, 2, 2));

            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey);
            var file = new GameSaveFile();
            OnboardingSaveBridge.PopulateCaptureFields(file);

            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.ApplyFromSaveFile(file);
            DayUnlockCurveSystem.ApplyCatchUp(8);

            Assert.IsTrue(OnboardingSaveBridge.IsPanelUnlocked(ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey));
        }

        [Test]
        public void NewProfile_RoundTrip_IsFirstSessionTrue()
        {
            var fresh = new GameSaveFile { isFirstSession = true };
            OnboardingSaveBridge.ApplyFromSaveFile(fresh);
            Assert.IsTrue(OnboardingSaveBridge.IsFirstSession);

            OnboardingSaveBridge.PopulateCaptureFields(fresh);
            Assert.IsTrue(fresh.isFirstSession);
        }

        [Test]
        public void PersistedUnlock_BypassesGatekeeperDayBlock()
        {
            ProgressiveUIGatekeeperRegisterBridge.EnsureDefaultsRegistered();
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.EconomyDashboardKey);

            Assert.IsTrue(ProgressiveUIGatekeeper.TryCanOpen(
                ProgressiveUIGatekeeperRules.EconomyDashboardKey,
                out _,
                out _));
        }

        private static OnboardingDayUnlockJson FindHeroSwapEntry()
        {
            var entries = OnboardingDataCatalog.GetDayUnlocks();
            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(
                        entries[i].panelKey,
                        ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    return entries[i];
                }
            }

            return null;
        }
    }
}
