using System;
using UnityEngine;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;

namespace FantasyMerchant.Story
{
    [Serializable]
    public sealed class FarlightGoods
    {
        public static readonly (int who,string id,int price,int limit)[] Catalog =
        {
            (1,"SunSpice",60,5),(1,"SmokedPepper",30,8),(1,"MoonSugar",50,5),
            (1,"SunspiceFish",400,1),(1,"HollowStew",350,1),(1,"MoonmilkTea",350,1),
            (2,"StarMelonSeed",90,10),(2,"FrostberrySeed",30,15),(2,"SaffronLilySeed",60,10),
            (3,"TideLure",120,3),(4,"FEST_09",320,1),(4,"RUG_21",480,1),(4,"FEST_10",540,1),
            (4,"FIG_01",650,1),(5,"AurethianTile",250,1)
        };
        public static readonly string[][] Ingredients={
            new[]{"CatchFishRare","SunSpice"},new[]{"DeerMeat","Chili","SmokedPepper"},new[]{"Milk","Catnip","MoonSugar"}
        };
        [SerializeField] private int[] counts = new int[15];
        [SerializeField] private int learned, tiles, tideDay;
        [SerializeField] private bool assembled;
        public bool Assembled => assembled;
        public int Tiles => tiles;
        internal bool Assemble()
        {
            if (assembled || tiles!=6) return false;
            return assembled=true;
        }
        internal int OfferLeft(int index) => index==14 && tiles>=6 && !assembled &&
            WagonStock.Count("AurethianTile")<6 ? Math.Max(0,Catalog[index].limit-counts[index]) : Left(index);
        public bool Learned(int i) => i>=0 && i<3 && (learned & 1<<i)!=0;
        public int Left(int index) => index < 0 || index >= Catalog.Length ? 0 :
            Learned(index-3) || (index==14 && tiles>=6) ? 0 : Catalog[index].limit-counts[index];
        internal void CollectTile() => tiles=Math.Min(6,tiles+1);
        internal void Refill() => Array.Clear(counts,0,counts.Length);
        internal void Bought(int index)
        {
            counts[index]++;
            if(index>=3 && index<=5) learned |= 1<<(index-3);
            if(index==14) tiles=Math.Min(6,tiles+1);
        }

        public bool TideActive(int day)=>day>0 && tideDay==day;
        internal int Activate(int day){int old=tideDay;tideDay=day;return old;}
        public static float TideBonus()
        {
            if(!Application.isPlaying || !DailyCycleSystem.Instance) return 0;
            var save=UnityEngine.Object.FindFirstObjectByType<SaveSystem>();
            if(!save) return 0;
            var book=DebtSaveBridge.Current(save);
            return FantasyMerchant.NPC.PlumCourt.Tide(book.Third.FishingBonus(DailyCycleSystem.Instance.TotalDaysElapsed+1,book.Visit.Stock.tideDay));
        }
        public FarlightGoods Copy()
        {
            var v=(FarlightGoods)MemberwiseClone();
            v.counts=new int[Catalog.Length];
            if(counts!=null) Array.Copy(counts,v.counts,Math.Min(counts.Length,Catalog.Length));
            return v;
        }
    }
}
