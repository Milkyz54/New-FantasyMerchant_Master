using UnityEngine;

namespace FantasyMerchant.Story
{
    public sealed partial class DebtJournal
    {
        [SerializeField] private int tideDay, tideGifts;
        [SerializeField] private bool mirrorGlimpse;
        public bool SawReflection => mirrorGlimpse;
        public bool Glimpse()
        {
            if(mirrorGlimpse) return false;
            return mirrorGlimpse=true;
        }

        // The same encounter can be reopened after loading. Midnight does not start a new game day.
        public bool CanOfferSea(int day,int recipient) => day>0 && recipient>=0 && recipient<5 &&
            (day>tideDay || day==tideDay && (tideGifts & (1<<recipient))==0);
        public bool OfferSea(int day,int recipient)
        {
            if(!CanOfferSea(day,recipient)) return false;
            if(day!=tideDay) { tideDay=day; tideGifts=0; }
            tideGifts|=1<<recipient;
            return true;
        }
    }
}
