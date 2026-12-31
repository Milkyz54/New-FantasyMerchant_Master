using System;
using UnityEngine;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Story
{
    [Serializable]
    public sealed class ThirdPage
    {
        [SerializeField] private int date,healthy,witchMiss,waterMiss,witchDay,waterDay,brewed,offered;
        [SerializeField] private int affinity,tales,song,unsealed,answerDay;
        [SerializeField] private bool tapped,pearl,reflection;
        public int Day=>date;
        public int Points=>affinity;
        public int Tales=>tales;
        public int LetterDay=>unsealed;
        public bool Pearl=>pearl;
        public bool Reflection=>reflection;
        public bool Tapped=>tapped;
        public ThirdPage Copy()=>(ThirdPage)MemberwiseClone();
        public bool Witch(int d)=>d>0 && witchDay==d;
        public bool Mermaid(int d)=>d>0 && waterDay==d;
        [SerializeField] private int extraBrew;
        public bool Brewed=>brewed>0;
        public bool CanBrew(int d)=>Witch(d) && (brewed!=d || extraBrew==d);
        internal void SecondPot(int d){if(brewed!=d)extraBrew=d;}
        public bool CanOffer(int d)=>Mermaid(d) && offered!=d;
        public float FishingBonus(int d,int lure)=>d<=0?0:song==d?.15f:lure==d?.1f:0;
        public bool Dawn(int day,bool farm,WeatherType weather,bool wagon,int witchRoll,int waterRoll)
        {
            if(day<=date) return false;
            healthy=farm?(day==date+1?Math.Min(3,healthy+1):1):0;
            date=day;
            bool fog=weather==WeatherType.Foggy;
            bool wet=fog || weather==WeatherType.Rainy || weather==WeatherType.HeavyRain ||
                weather==WeatherType.Drizzle || weather==WeatherType.SteadyRain;
            bool witch=day>=8 && healthy>=3 && (witchDay==0 || day-witchDay>12);
            bool lake=day>=15 && wet && (waterDay==0 || day-waterDay>4);
            if(witch)
            {
                if(witchMiss>=7 || witchRoll<20)
                {
                    if(wagon) witchMiss=7;
                    else {witchDay=day;witchMiss=0;}
                }
                else witchMiss++;
            }
            if(lake)
            {
                if(waterMiss>=7 || waterRoll<(fog?30:12))
                {
                    if(wagon || Witch(day)) waterMiss=7;
                    else {waterDay=day;waterMiss=0;}
                }
                else waterMiss++;
            }
            return true;
        }
        public bool Brew(int day)
        {
            if(!CanBrew(day)) return false;
            if(brewed==day)extraBrew=0;
            brewed=day;
            return true;
        }
        public bool Offer(int day,string item,int choice,DebtJournal book)
        {
            if(!CanOffer(day) || (item!="shell" && item!="starfish") || choice<0 || choice>2 ||
                (choice==2 && tales>=6)) return false;
            offered=day;
            affinity+=item=="shell"?1:3;
            if(choice==0) song=day+1;
            if(choice==2)
            {
                affinity++;
                if(++tales==3) book.Collect(DebtClue.Clerk,day);
            }
            return true;
        }
        [SerializeField] private int reflectionChoice,lureTrip;
        public int ReflectionChoice=>reflectionChoice;
        internal bool Ask(int answer)
        {
            if(answer<1 || answer>4 || reflectionChoice!=0) return false;
            reflectionChoice=answer;
            return true;
        }
        internal bool Lure(int trip)
        {
            if(trip<=lureTrip) return false;
            lureTrip=trip;
            return true;
        }
        internal void GrantPearl()=>pearl=true;
        internal void ViewReflection()=>reflection=true;
        public bool OpenLetter(DebtJournal book,int friends,int day)
        {
            if(day<=0 || affinity<6 || friends<4 || !book.RecordPage(3)) return false;
            unsealed=day;
            book.Collect(DebtClue.Postmark,day);
            return true;
        }
        public void SolvedMask(int d){if(answerDay==0) answerDay=d;}
        public bool Due(int d)=>!tapped && d>answerDay;
        internal void Finish()=>tapped=true;
    }

    public sealed partial class FarlightVisit
    {
        [SerializeField] private int[] given=new int[8];
        [SerializeField] private int parcel,memories;
        public static readonly int[] Friends={4,7,3,6};
        public static readonly string[] Likes={"","","","fish_carp","Honey","","Grass","shell"};
        private static readonly string[] Dislikes={"","","","GrilledFish","Coal","","Milk","Catnip"};
        public static bool Friend(int id)=>id==3 || id==4 || id==6 || id==7;
        public bool Rewarded(int id)=>Friend(id) && (memories&(1<<(id*3+2)))!=0;
        public int NextStory(int id)
        {
            if(!Friend(id)) return -1;
            for(int i=0;i<3;i++)
                if(Points(id)>=(i==0?20:i==1?50:80) && (memories&(1<<(id*3+i)))==0) return i;
            return -1;
        }
        public bool Remember(int id,int stage)
        {
            if(stage<0 || NextStory(id)!=stage) return false;
            memories|=1<<(id*3+stage);
            return true;
        }
        public bool Seen(int id,int stage)=>(memories&(1<<(id*3+stage)))!=0;
        public bool CanGive(int id,int day,bool post)=>Friend(id) && day>0 &&
            (post?!away && Points(id)>=10 && (parcel==0 || day-parcel>=4):AtMarket(day) && given[id]!=trips);
        public static int GiftValue(int id,string key,bool post)=>key=="Moonflower"?10:
            post?(key==Likes[id]?3:2):key==Likes[id]?8:key==Dislikes[id]?-2:5;
        public bool Gift(int id,string key,int day,bool post)
        {
            if(!CanGive(id,day,post) || string.IsNullOrEmpty(key)) return false;
            if(post) parcel=day; else given[id]=trips;
            affection[id]=Mathf.Clamp(affection[id]+GiftValue(id,key,post),0,100);
            return true;
        }
    }
}
