using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public sealed partial class LanternFair
    {
        public static readonly (int who,string item,int price,int limit,bool fixedPrice)[] Stock={
            (1,"IronBar",100,5,true),(1,"SilverOre",90,5,true),(1,"Crystal",240,2,true),
            (2,"SunSpice",66,3,false),(3,"NolandBaitSilver",23,20,false),
            (3,"TideLure",130,2,false),(3,"fish_sword",450,1,true),(6,"AurethianTile",300,1,false)
        };
        public static readonly (string give,int cost,string take,int amount)[] Exchanges={
            ("Crystal",2,"StarMelonSeed",3),("GoldenMushroom",2,"AurethianTile",1),
            ("RareWood",2,"TideLure",2),("BossHeart",1,"Aurethian Coin",3)
        };

        [SerializeField] private int[] sold=new int[Stock.Length],spend=new int[8];
        [SerializeField] private int coins;
        private int[] Sales
        {
            get { if(sold==null || sold.Length!=Stock.Length) Array.Resize(ref sold,Stock.Length); return sold; }
        }
        private int[] Spend
        {
            get { if(spend==null || spend.Length!=8) Array.Resize(ref spend,8); return spend; }
        }
        public int Coins=>coins;
        public int Stars(int who)=>Trust(who)>=60?3:Trust(who)>=30?2:Trust(who)>=10?1:0;
        public int Left(int i)=>Math.Max(0,Stock[i].limit-Sales[i]);
        public int Price(int i)
        {
            var p=Stock[i];
            return p.fixedPrice || Stars(p.who)<2?p.price:(p.price*95+50)/100;
        }
        public bool Purchase(int i,int date,int quote)
        {
            if(date!=day || i<0 || i>=Stock.Length || !Here(Stock[i].who) || Left(i)==0 || Price(i)!=quote) return false;
            int who=Stock[i].who;
            Sales[i]++;
            Spend[who]+=quote;
            trust[who]+=Spend[who]/100;
            Spend[who]%=100;
            return true;
        }
        internal bool SellCoin(int date)
        {
            if(date!=day || !Here(6) || coins<1) return false;
            coins--;
            return true;
        }
        public bool Swap(int i,int date,DebtJournal journal)
        {
            if(date!=day || !Masked || Exchanged || i<0 || i>=Exchanges.Length || !journal.HasPage(1)) return false;
            if(i==3)
            {
                if(coins>int.MaxValue-3) return false;
                coins+=3;
            }
            tradeDate=day;
            journal.Collect(DebtClue.Note,day);
            return true;
        }
    }
}
