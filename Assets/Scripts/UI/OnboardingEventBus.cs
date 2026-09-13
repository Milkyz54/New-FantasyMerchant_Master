using System;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-D — onboarding day-curve dispatch (panel unlock + narrative hints).</summary>
    public static class OnboardingEventBus
    {
        public static event Action<OnboardingDayUnlockDispatchArgs> OnDayUnlockDispatched;

        public static void Dispatch(OnboardingDayUnlockDispatchArgs args)
        {
            if (args == null)
            {
                return;
            }

            OnDayUnlockDispatched?.Invoke(args);
        }

        public static void ResetForTests()
        {
            OnDayUnlockDispatched = null;
        }
    }

    public sealed class OnboardingDayUnlockDispatchArgs
    {
        public int Day;
        public string EventId;
        public string PanelKey;
        public string ConditionType;
        public string HintMessage;
        public bool IsCatchUp;
    }
}
