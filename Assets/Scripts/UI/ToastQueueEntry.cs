namespace FantasyMerchant.UI
{
    public sealed class ToastQueueEntry
    {
        public ToastQueuePriority Priority;
        public string Message;
        public ToastQueuePlacement Placement;
        public ToastQueueStyle Style;
        public float DurationOverrideSeconds;
        public int Sequence;
    }
}
