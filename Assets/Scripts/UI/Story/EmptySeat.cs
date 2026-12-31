using System;
using FantasyMerchant.Sounds;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The Empty Seat: small pages between the scenes that were there already, about whoever keeps a place free for somebody. They change no account, give
    /// nothing and ask for nothing; what is remembered of them is the page they belong to. Doc/Dev/Empty_Seat_Audit.md says where each of them stands.
    /// </summary>
    public sealed partial class DebtJournalPanel
    {
        /// <summary>Several pages of one scene, each a picture, whoever speaks, and the words; then the story goes on.</summary>
        private void Beats(Action then,Action back,params (string art,string who,string words)[] beats)
        {
            void Show(int n)
            {
                var (art,who,words)=beats[n];
                SceneArt(art,who,words);
                if(back!=null) SealBack(back);
                ContinueEnd(()=>{ if(n+1<beats.Length) Show(n+1); else then(); });
            }
            Show(0);
        }

        /// <summary>News of the forest road, for somebody who has not been under the ground yet.</summary>
        private void Carter()
        {
            void Home()=>ShowTab(0);
            Beats(Home,Home,
                ("seatFlour","A carter","The first day there was a noise under the ground, I put off one trip. The next day the baker let his oven go out. He had been waiting for my flour."),
                ("seatFlour","You","If anybody asks why I sell flour in small bags too: a shop can open again with a single oven of bread."));
            SoundHost.Noise("seat_leaves",.55f);
        }
    }
}
