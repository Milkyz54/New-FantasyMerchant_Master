using UnityEngine;

namespace FantasyMerchant.Story
{
    public sealed partial class FinalAccount
    {
        // Zero also covers completed games saved before bookmarks were introduced.
        [SerializeField] private int endingFrame;
        public int EndingFrame=>Closed?endingFrame:0;
        internal const int PortraitFrame=10, ClerkFrame=20;
        internal bool TurnEnding(int from,int to)
        {
            if(!Closed || from<=0 || from!=endingFrame || (to!=0 && to<=from)) return false;
            endingFrame=to;
            return true;
        }
    }
}
