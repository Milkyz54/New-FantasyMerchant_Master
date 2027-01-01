using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    [Serializable]
    public sealed partial class FarlightVisit
    {
        [SerializeField] private int rightsDay, trips, lastDay, purse, met, boughtBait;
        [SerializeField] private bool away, ate;
        [SerializeField] private int[] sold = new int[5];
        [SerializeField] private int[] talked = new int[8];
        [SerializeField] private int[] affection = new int[8];
        private static readonly int[] Budgets = {1500,2500,4000,6000};
        private static readonly string[][] Requests = {
            new[]{"Tomato","Grape","BellPepper","Lettuce","Apple"},
            new[]{"HoneyBread","MeatStew","DragonGrillSteak","HunterMenu","ChefSpecialPlate"},
            new[]{"SilverOre","IronBar","SteelBar","BrassGear","Crystal"}
        };

        [SerializeField] private FarlightGoods stock = new FarlightGoods();
        public FarlightGoods Stock => stock ??= new FarlightGoods();
        [SerializeField] private bool freePass;
        internal void FreePass()=>freePass=true;
        public int Fare => freePass || trips == 0 || Rewarded(7) ? 0 : 100;
        public int Purse => purse;
        public int Trips => trips;
        public int BaitLeft => 20-boughtBait;
        public bool Ate => ate;
        public int Category => (away ? Math.Max(0,trips-1) : trips) % 3;
        public bool AtMarket(int day) => away && lastDay==day;
        public bool CanBoard(int day) => day > lastDay;
        public bool Met(int index) => (met & (1<<index))!=0;
        internal void FestivalHearts()
        {
            foreach(int i in Friends)affection[i]=Math.Min(100,affection[i]+10);
        }
        public int Points(int index) => affection[index];
        public string Request(int index) => Requests[Category][index];
        public int Left(int index) => (Stock.Assembled?12:10)-sold[index];
        public FarlightVisit Copy()
        {
            var v = (FarlightVisit)MemberwiseClone();
            v.stock = Stock.Copy();
            v.sold = CopySlots(sold,5);
            v.talked = CopySlots(talked,8);
            v.affection = CopySlots(affection,8);
            v.given = CopySlots(given,8);
            return v;
        }

        private static int[] CopySlots(int[] data,int n)
        {
            var copy = new int[n];
            if(data!=null) Array.Copy(data,copy,Math.Min(n,data.Length));
            return copy;
        }

        internal bool Board(int day,int tier)
        {
            if(!CanBoard(day)) return false;
            if(rightsDay==0 && trips>0) rightsDay=lastDay;
            lastDay=day;
            away=true;
            if(trips>0 && day-rightsDay<10) return true;
            trips++;
            rightsDay=day;
            purse=City.CityRepute.Pays(Budgets[Mathf.Clamp(tier,0,3)]);
            Stock.Refill();
            boughtBait=0;
            ate=false;
            Array.Clear(sold,0,sold.Length);
            return true;
        }

        internal void TownGift()
        {
            foreach(int id in Friends) affection[id]=Math.Min(100,affection[id]+10);
        }
        internal void Back() => away=false;
        internal bool Greeted(int id)=>talked[id]==trips;
        internal void Greet(int person)
        {
            if(!away || person<0 || person>=8 || talked[person]==trips) return;
            met |= 1<<person;
            talked[person]=trips;
            if(person==3 || person==4 || person==6 || person==7)
                affection[person]=Math.Min(100,affection[person]+2);
        }

        public int Quote(int index,int count)
        {
            if(!away || index<0 || index>=5 || count<=0 || count>Left(index)) return 0;
            int price=Economy.ItemDatabase.GetSuggestedSellPrice(Request(index))*3/2;
            var cycle=FantasyMerchant.Environment.DailyCycleSystem.Instance;
            if(Application.isPlaying && cycle)
            {
                price=Mathf.RoundToInt(price*cycle.GetMarketMultiplier()*City.CityRepute.Factor);
                int source=Economy.ItemDatabase.GetNpcBuyPrice(Request(index));
                if(source>0) price=Math.Min(source,price);
                // Nothing bought at the night market may be sold here with a gain (plan §4.3).
                int night=LanternFair.Asks(Request(index));
                if(night>0) price=Math.Min(night*95/100,price);
            }
            return price>0 && price<=purse/count ? price*count : 0;
        }

        internal bool Sell(int index,int count,int price)
        {
            if(price<=0 || Quote(index,count)!=price) return false;
            purse-=price;
            sold[index]+=count;
            return true;
        }
        internal void Eat() => ate=true;
        internal void BuyBait() => boughtBait++;
    }
}
