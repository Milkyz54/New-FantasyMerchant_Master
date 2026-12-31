using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public sealed partial class DebtJournal
    {
        /// <summary>The carter's news about the forest road; the last of them, so that the numbers of the others stay what they are in old saves.</summary>
        public const int CarterRumor = 40, Rumors = 41;
        [SerializeField] private int rumorDay, rumorId;
        [SerializeField] private int[] lastHeard = new int[Rumors];

        public int DailyRumor(int today, bool mist = false)
        {
            if (today < 1) return -1;
            if (today == rumorDay && rumorId >= 0 && rumorId < Rumors) return rumorId;
            if (lastHeard == null || lastHeard.Length != Rumors) Array.Resize(ref lastHeard,Rumors);
            int first = Wagon.Arrives(today) ? 0 : Third.Witch(today) ? 5 : Third.Mermaid(today) ? 10 :
                Fourth.Coming(today) ? 15 : mist ? 20 : 25;
            int pick = Choose(first, first == 25 ? 16 : 5, today);
            if (pick < 0) pick = Choose(25,16,today);
            if (pick < 0) pick = Choose(20,5,today);
            if (pick < 0) return -1;
            rumorDay = lastHeard[pick] = today;
            return rumorId = pick;
        }

        private int Choose(int start,int count,int day)
        {
            int next=-1;
            for(int i=0;i<count;i++)
            {
                int id=start+(day%count+i)%count;
                if(lastHeard[id]>0 && day-lastHeard[id]<=15) continue;
                if(next<0 || lastHeard[id]<lastHeard[next]) next=id;
            }
            return next;
        }
    }
}
