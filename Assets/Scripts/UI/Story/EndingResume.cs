using System;
using FantasyMerchant.Story;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        // Only the first viewing writes a bookmark. Replays never run settlement again.
        private void AdvanceScene(int to,Action next)
        {
            int from=Account.EndingFrame;
            if(from==0 || new ThirdTrade().Commit(world,book,()=>Account.TurnEnding(from,to))) next();
        }

        private int BeforeClerk=>Account.Name?FinalAccount.ClerkFrame:0;
        private void ReadClosingScene()
        {
            int frame=Account.EndingFrame;
            if(frame==FinalAccount.ClerkFrame && Account.Name) { ClerkEnd(); return; }
            if(frame>=FinalAccount.PortraitFrame && frame<FinalAccount.PortraitFrame+4 && Account.Face)
            {
                Portrait(frame-FinalAccount.PortraitFrame,ClerkEnd);
                return;
            }
            int route=(int)Account.Result;
            if(route>0 && route<LastWords.Length && frame>0 && frame<=LastWords[route].Length)
                Ending(frame-1);
            else Aftercare();
        }
    }
}
