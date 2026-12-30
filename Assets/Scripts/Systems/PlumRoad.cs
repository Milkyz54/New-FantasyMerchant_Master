using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public enum RoadEnding { None, Pay, Town, Sign }
    public enum PlumBeat { Tea, Loop, Lantern, Seal, Map, Drawer, Jun, Receipt, AnswerA, AnswerB, Epilogue }

    [Serializable]
    public sealed class PlumRoad
    {
        [SerializeField] private int events, shops, clues, solved, signedOn;
        [SerializeField] private RoadEnding ending;
        [SerializeField] private int[] wrong=new int[3], tried=new int[3];
        public RoadEnding Ending => ending;
        public bool Settled => ending!=RoadEnding.None;
        public bool Open(int day) => day>0 && (ending==RoadEnding.Pay || ending==RoadEnding.Town ||
            ending==RoadEnding.Sign && day>signedOn && (day-signedOn-1)%10==0);
        public int NextOpening(int day) => ending!=RoadEnding.Sign ? 0 :
            signedOn+1+Math.Max(0,(day-signedOn+8)/10)*10;
        public bool Seen(PlumBeat beat) => (events & (1<<(int)beat))!=0;
        public bool Observed(int i) => i>=0 && i<7 && (shops & (1<<i))!=0;
        public bool Evidence(int n) => n>=1 && n<=5 && (clues & (1<<n))!=0;
        public bool Solved(int q) => q>=1 && q<=3 && (solved & (1<<q))!=0;
        public bool Complete => Seen(PlumBeat.AnswerA) || Seen(PlumBeat.AnswerB);
        public bool AllShops => shops==127;
        public bool Exploring => Settled || Seen(PlumBeat.Loop);
        public int Errors(int q) => wrong[q-1];
        public bool Wait(int q,int day) => tried[q-1]>=day;
        public PlumRoad Copy()
        {
            var c=(PlumRoad)MemberwiseClone();
            c.wrong=new int[3]; c.tried=new int[3];
            if(wrong!=null) Array.Copy(wrong,c.wrong,Math.Min(3,wrong.Length));
            if(tried!=null) Array.Copy(tried,c.tried,Math.Min(3,tried.Length));
            return c;
        }
        // Called by the owner of page five, never selected in Farlight Square.
        internal bool Settle(RoadEnding result,int day)
        {
            if(Settled || day<1 || result is not (RoadEnding.Pay or RoadEnding.Town or RoadEnding.Sign)) return false;
            ending=result;
            signedOn=day;
            return true;
        }
        public bool Observe(int i)
        {
            if(!Exploring || i<0 || i>=7 || Observed(i)) return false;
            shops|=1<<i;
            return true;
        }
        public bool Available(DebtJournal book,PlumBeat beat)
        {
            if(book.Road!=this || !book.HasPage(1) || Seen(beat)) return false;
            switch(beat)
            {
                case PlumBeat.Tea: return !Settled;
                case PlumBeat.Loop: return !Settled && Seen(PlumBeat.Tea);
                case PlumBeat.Lantern:
                case PlumBeat.Seal: return AllShops && book.HasPage(2);
                case PlumBeat.Map: return Solved(1) && book.HasPage(3);
                case PlumBeat.Drawer: return Evidence(3) && !Evidence(4);
                case PlumBeat.Jun: return book.Visit.Points(7)>=80 || book.Visit.Seen(7,2);
                case PlumBeat.Receipt: return Evidence(3) && Evidence(4);
                case PlumBeat.AnswerA:
                case PlumBeat.AnswerB: return solved==14 && !Complete;
                case PlumBeat.Epilogue: return Settled;
                default: return false;
            }
        }
        public bool Finish(DebtJournal book,PlumBeat beat)
        {
            if(!Available(book,beat)) return false;
            events|=1<<(int)beat;
            int id=beat switch {
                PlumBeat.Lantern=>1, PlumBeat.Seal=>2, PlumBeat.Map=>3,
                PlumBeat.Drawer or PlumBeat.Jun=>4, PlumBeat.Receipt=>5, _=>0
            };
            if(id!=0) clues|=1<<id;
            return true;
        }
        public bool Ready(int q) => q==1 ? Evidence(1)&&Evidence(2) : (q==2 || q==3)&&Evidence(5);
        public static int FirstCard(int q) => q==1?1:q==2?3:2;
        public DebtAnswer Answer(int q,int a,int b,int choice,int day)
        {
            if(!Ready(q) || Solved(q) || choice<0 || choice>3 || a==b || !Evidence(a) || !Evidence(b) || day<1)
                return DebtAnswer.Unavailable;
            if(Wait(q,day)) return DebtAnswer.WaitUntilTomorrow;
            int first=FirstCard(q),second=q==1?2:q==2?5:4;
            if(((a==first && b==second)||(a==second && b==first)) && choice==(q==1?2:q==2?0:1))
            {
                solved|=1<<q;
                return DebtAnswer.Solved;
            }
            tried[q-1]=day;
            wrong[q-1]++;
            return DebtAnswer.Incorrect;
        }
    }
}
