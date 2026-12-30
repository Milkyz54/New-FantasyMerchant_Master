using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    // The trading date starts at dawn. Reopening the journal never rolls another stall.
    [Serializable]
    public sealed partial class LanternFair
    {
        public static readonly string[] Names={"Sela","Bram","Odette","Finn","Iris","Caspian","Moth","Rook"};
        private static readonly int[] Weights={15,15,15,15,12,10,9,9};
        public static readonly (string item,int amount,int gold)[] Requests={
            ("Grape",10,780),("Lettuce",8,780),("BellPepper",10,780),("Cucumber",14,728),("RedBean",25,650),
            ("IronOre",10,260),("Coal",20,390),("SteelBar",8,520),("BrassGear",6,468),("SilverOre",10,585),
            ("DragonGrillSteak",2,832),("HoneyBread",5,650),("MeatStew",2,676),("ChickenEgg",15,585),("Milk",7,728),
            ("CatchFishRare",3,312),("fish_gold",8,468),("fish_carp",20,338),("IceFish",3,546),("SalmonMeat",6,702),
            ("Catnip",20,390),("Honey",8,520),("Grass",25,488),("starfish",4,468),("CatnipHoneyTea",5,585),
            ("RareWood",4,624),("SpecialFiber",5,520),("Clay",30,390),("WoodLog",50,390),("shell",25,422),
            ("Crystal",3,468),("AnimalFur",25,390),("MT009",30,390),("StoneOre",10,520),("fish_sword",2,585),
            ("DeerMeatSoup",2,338),("Apple",5,650),("GrapeJuice",8,624),("WarriorMeal",2,715),("TomatoSauce",2,780)
        };
        [SerializeField] private int day,mask,missed,nextMask,delivered,previous;
        [SerializeField] private int[] absent=new int[8],due=new int[8],last=new int[8],trust=new int[8],offers=new int[8];
        public int Date=>day;
        public int Lineup=>mask;
        public int Stamp=>delivered;
        public int Trust(int who)=>trust[who];
        public int Due(int who)=>due[who];
        public int Request(int who)=>due[who]>0?last[who]-1:offers[who];
        public bool Here(int who)=>who>=0 && who<8 && (mask&(1<<who))!=0;
        [SerializeField] private bool sharedFish, catRecognised;
        public bool SharedFish => sharedFish;
        public bool CatRecognised => catRecognised;
        public bool Masked=>day>0 && previous==day;
        public void MaskSchedule(FinalAccount account)
        {
            if(day<=account.SignedOn || account.Result!=Settlement.Sign || !account.Face) return;
            if((day-account.SignedOn)%10==0) previous=day;
            else if(previous==day) previous=0;
        }
        internal bool ShareFish()
        {
            if(!Masked || sharedFish) return false;
            return sharedFish=true;
        }
        internal bool RecogniseCat(DebtJournal book)
        {
            if(!Masked || !book.HasPage(3) || catRecognised) return false;
            return catRecognised=true;
        }
        public static int Capacity(int tier)=>tier<=0?0:Math.Min(tier,3)+2;
        public static bool Open(int hour,int tier,bool riot)=>!riot && tier>0 && hour>=0 && hour<24 && (hour>=19 || hour<5);

        public LanternFair Copy()
        {
            var copy=(LanternFair)MemberwiseClone();
            copy.absent=(int[])absent.Clone();
            copy.due=(int[])due.Clone();
            copy.last=(int[])last.Clone();
            copy.trust=(int[])trust.Clone();
            copy.offers=(int[])offers.Clone();
            copy.sold=(int[])Sales.Clone();
            copy.spend=(int[])Spend.Clone();
            return copy;
        }

        public void Morning(int date,int tier,bool riot,bool coin)
        {
            if(date<=day) return;
            day=date;
            Array.Clear(Sales,0,Sales.Length);
            for(int i=0;i<8;i++)
                if(due[i]>0 && date>due[i]) due[i]=-(due[i]+7);
            int count=riot?0:Capacity(tier);
            if(count==0){ mask=0; return; }
            var dice=new System.Random(unchecked(7919*date+52711));
            int yesterday=mask;
            mask=0;
            for(int n=0;n<count;n++)
            {
                int total=0,pick=-1;
                for(int i=0;i<8;i++)
                {
                    if(Here(i)) continue;
                    if(absent[i]>=5 && (pick<0 || absent[i]>absent[pick])) pick=i;
                    total+=Weights[i]*((yesterday&(1<<i))==0?2:1);
                }
                if(pick<0)
                {
                    int roll=dice.Next(total);
                    for(int i=0;i<8;i++)
                    {
                        if(Here(i)) continue;
                        roll-=Weights[i]*((yesterday&(1<<i))==0?2:1);
                        if(roll<0){ pick=i; break; }
                    }
                }
                mask|=1<<pick;
            }
            for(int i=0;i<8;i++)
            {
                absent[i]=Here(i)?0:absent[i]+1;
                int id=i*5+dice.Next(5);
                offers[i]=last[i]==id+1?i*5+(id+1)%5:id;
            }
            if(coin && day>=nextMask && (++missed>=8 || dice.Next(100)<15))
            {
                previous=date;
                nextMask=date+4;
                missed=0;
            }
        }

        public bool CanTake(int who,int tier,bool jun=false)
        {
            if(!Here(who) || tier<1 || due[who]>0 || day< -due[who]) return false;
            int active=0;
            foreach(int d in due) if(d>0) active++;
            return active<(tier==1?1:2)+(jun?1:0);
        }

        public bool Take(int who,int tier,int id,bool jun=false)
        {
            if(!CanTake(who,tier,jun) || offers[who]!=id) return false;
            due[who]=day+5;
            last[who]=id+1;
            return true;
        }

        public bool Complete(int who,int id)
        {
            if(who<0 || who>=8 || due[who]<=0 || day>due[who] || last[who]!=id+1) return false;
            due[who]=-(day+1);
            trust[who]+=5;
            return true;
        }

        [SerializeField] private int heard;
        public bool Heard(int i)=>i>=0 && i<6 && (heard&(1<<i))!=0;

        public bool Listen(int i,int hearts,DebtJournal journal,int date)
        {
            if(date<1 || i<0 || i>=6 || hearts<2 || Heard(i)) return false;
            heard|=1<<i;
            int n=0;
            for(int j=0;j<6;j++) if(Heard(j)) n++;
            if(n>=4) journal.Collect(DebtClue.Minute,date);
            return true;
        }

        public bool Offer(int part,DebtJournal journal)
        {
            if(!Masked || !journal.HasPage(1) || journal.HasPage(2) || part<0 || part>2 ||
                (delivered&(1<<part))!=0 || tradeDate==day) return false;
            tradeDate=day;
            delivered|=1<<part;
            journal.Collect(DebtClue.Note,day);
            if(delivered==7)
            {
                journal.RecordPage(2);
                journal.Collect(DebtClue.DueDate,day);
            }
            return true;
        }

        [SerializeField] private int tradeDate;
        public bool Exchanged=>day>0 && tradeDate==day;
    }
}
