using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public enum Settlement { None, Pay, Town, Sign }

    [Serializable]
    public sealed partial class FinalAccount
    {
        [SerializeField] private Settlement result;
        [SerializeField] private int day,streak,scored,paid,next,story,storyDay;
        [SerializeField] private bool ink,face,name,tea,teaChosen;
        [SerializeField] private int lastDawn;
        [SerializeField] private string[] witnesses;
        public Settlement Result=>result;
        public bool Closed=>result!=Settlement.None;
        public int SignedOn=>day;
        public bool DawnPending(int today)=>Closed&&today>day&&(lastDawn==0||
            result!=Settlement.Sign&&(today-1)/40>(lastDawn-1)/40);
        public bool FirstDawn=>lastDawn==0;
        public void MarkDawn(int today)=>lastDawn=today;
        public int Paid=>paid;
        public int Next=>next;
        public bool Ink=>ink;
        public int Streak=>streak;
        public int Scored=>scored;
        public bool Face=>face;
        public bool Name=>name;
        public int Stories=>story;
        public bool Tea=>tea;
        public bool ChoseTea=>teaChosen;
        public string Witness(int n)=>witnesses!=null && n>=0 && n<witnesses.Length?witnesses[n]:"";
        public FinalAccount Copy()
        {
            var copy=(FinalAccount)MemberwiseClone();
            if(witnesses!=null)copy.witnesses=(string[])witnesses.Clone();
            return copy;
        }

        public static bool Pages(DebtJournal b)=>b.HasPage(1)&&b.HasPage(2)&&b.HasPage(3)&&b.HasPage(4);
        public void Observe(int today,int score)
        {
            if(Closed || today<=scored)return;
            streak=score<80?0:today==scored+1?Math.Min(streak+1,5):1;
            scored=today;
        }
        public bool Mix(DebtJournal b)
        {
            if(Closed||ink||!Pages(b))return false;
            return ink=true;
        }
        public bool Ready(DebtJournal b,int today,int tier,int owed)=>!Closed && Pages(b) && ink &&
            scored==today && streak>=5 && tier>=2 && owed==0;
        public static int Delta(Settlement choice)=>choice==Settlement.Pay?-25000:choice==Settlement.Town?-10000:choice==Settlement.Sign?20000:0;
        public bool Decide(DebtJournal b,int today,int tier,int owed,int gold,Settlement choice,string[] friends)
        {
            int amount=Delta(choice);
            if(this!=b.Final || amount==0 || gold+(long)amount<0 || gold+(long)amount>1000000000 ||
               !Ready(b,today,tier,owed))return false;
            if(choice==Settlement.Town)
            {
                if(friends==null || friends.Length<4)return false;
                for(int i=0;i<4;i++)
                {
                    if(string.IsNullOrWhiteSpace(friends[i]))return false;
                    for(int j=0;j<i;j++)if(string.Equals(friends[i],friends[j],StringComparison.OrdinalIgnoreCase))return false;
                }
            }
            if(!b.RecordPage(5))return false;
            if(choice==Settlement.Town)witnesses=new[]{friends[0],friends[1],friends[2],friends[3]};
            result=choice;day=today;ink=false;
            endingFrame=1;
            if(result!=Settlement.Sign)b.Visit.FreePass();
            if(choice==Settlement.Sign)next=today+10;
            face=b.Solved(5);name=b.Solved(6);
            if(name&&!b.Fourth.Called)b.Fourth.Call(b);
            return true;
        }
        public bool Due(int today)=>result==Settlement.Sign && next>0 && today>=next && paid<12;
        public int Collect(int today,int gold)
        {
            if(!Due(today))return 0;
            next+=((today-next)/10+1)*10;
            if(gold<2000)return 0;
            if(++paid==12)next=0;
            return -2000;
        }
        [SerializeField] private int weighedOn, weighed;
        private static readonly string[] Goods = { "Crystal", "Grape", "IronOre", "Apple", "SteelBar" };

        public bool ScaleDay(int today) => result == Settlement.Pay && today > day && (today - day) % 10 == 0;
        public string ScaleItem(int today) => ScaleDay(today) ? Goods[((today-day)/10-1)%Goods.Length] : null;
        public int ScaleLeft(int today) => !ScaleDay(today) || today < weighedOn ? 0 :
            today == weighedOn ? Mathf.Clamp(10-weighed,0,10) : 10;
        public bool Weigh(int today,string item)
        {
            if (ScaleLeft(today) == 0 || item != ScaleItem(today)) return false;
            if (today != weighedOn) { weighedOn = today; weighed = 0; }
            weighed++;
            return true;
        }

        public bool Festival(int today)=>result==Settlement.Town&&today>day&&(today-day)%120==0;
        public int RoadDay(int today)=>result!=Settlement.Sign?today:day+1+Math.Max(0,(today-day+8)/10)*10;
        public bool Open(int today)=>Closed && today>day && RoadDay(today)==today;
        public bool CatchUp(DebtJournal b,bool merchant)
        {
            if(!Closed || this!=b.Final)return false;
            if(merchant)
            {
                if(face||!b.Solved(5)||!b.Third.Tapped)return false;
                return face=true;
            }
            if(name||!b.Solved(6))return false;
            if(!b.Fourth.Called)b.Fourth.Call(b);
            return name=true;
        }
        public bool Cup(bool inside)
        {
            if(result!=Settlement.Pay || !face || teaChosen)return false;
            teaChosen=true;tea=inside;return true;
        }
        public bool CanHear(int today)=>face&&result==Settlement.Town&&story<10&&today>storyDay&&today>day;
        public bool Story(int today)
        {
            if(!CanHear(today))return false;
            storyDay=today;story++;return true;
        }
    }
}
