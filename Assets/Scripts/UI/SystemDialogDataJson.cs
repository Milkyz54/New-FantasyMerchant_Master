using System;

namespace FantasyMerchant.UI
{
    [Serializable]
    public sealed class SystemDialogDataRootJson
    {
        public int version;
        public SystemConfirmDialogJson[] confirmDialogs;
        public SystemInfoDialogJson[] infoDialogs;
        public MarriageResultDialogJson[] marriageResults;
    }

    [Serializable]
    public sealed class SystemConfirmDialogJson
    {
        public string id;
        public string title;
        public string messageTemplate;
        public string confirmLabel;
        public string cancelLabel;
        public string secondaryLabel;
    }

    [Serializable]
    public sealed class SystemInfoDialogJson
    {
        public string id;
        public string message;
        public string messageTemplate;
    }

    [Serializable]
    public sealed class MarriageResultDialogJson
    {
        public string npcId;
        public string title;
        public string acceptLine;
        public string[] benefitLines;
        public string buttonLabel;
    }
}
