using System;

namespace FantasyMerchant.UI
{
    [Serializable]
    public sealed class OnboardingDataRootJson
    {
        public OnboardingDayUnlockJson[] dayUnlocks;
    }

    [Serializable]
    public sealed class OnboardingDayUnlockJson
    {
        public int day;
        public string panelKey;
        public string conditionType;
        public string progressKey;
        public string eventId;
        public string hintMessage;
    }
}
