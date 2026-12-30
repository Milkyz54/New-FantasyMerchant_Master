using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    [Serializable]
    public sealed class OldMint
    {
        [SerializeField] private int checkedOn, opened, misses, cleared, vein;
        [SerializeField] private bool heardPress;
        [SerializeField] private int[] strokes=new int[40], ready=new int[40];

        public OldMint Copy()
        {
            var c=(OldMint)MemberwiseClone();
            c.strokes=new int[40]; c.ready=new int[40];
            if(strokes!=null) Array.Copy(strokes,c.strokes,Math.Min(40,strokes.Length));
            if(ready!=null) Array.Copy(ready,c.ready,Math.Min(40,ready.Length));
            return c;
        }
        public int Cleared=>cleared;
        public bool HeardPress=>heardPress;
        internal void Listen()=>heardPress=true;
        public bool Open(int day,int hour)=>day>0 && opened==day && hour>=6 && hour<24;
        public bool Dawn(int day,bool heavyRainYesterday,int roll)
        {
            if(day<=checkedOn || day<2 || roll<0 || roll>=100) return false;
            checkedOn=day;
            if(!heavyRainYesterday || (++misses<12 && roll>=15)) return false;
            opened=day;
            misses=cleared=vein=0;
            strokes=new int[40]; ready=new int[40];
            return true;
        }
        public int Left(int node,int hour)
        {
            if(node==40) return 20-vein;
            if(node<0 || node>=40 || cleared>=200 || ready[node]>hour) return 0;
            return 3-strokes[node];
        }
        public bool Hit(int node,int day,int hour)
        {
            if(!Open(day,hour) || Left(node,hour)<=0) return false;
            if(node==40) vein++;
            else if(++strokes[node]==3)
            {
                ++cleared;
                strokes[node]=0;
                ready[node]=hour+3;
            }
            return true;
        }
        public static (string id,int count) Ore(int roll) => roll switch
        {
            < 34 => ("GatherStone",2), < 60 => ("IronOre",2), < 78 => ("Coal",2),
            < 92 => ("SilverOre",1), < 97 => ("Crystal",1), _ => ("Aurethian Coin",1)
        };
    }

    public sealed partial class DebtJournal
    {
        [SerializeField] private OldMint mint=new OldMint();
        public OldMint Mint=>mint??=new OldMint();
    }

    public sealed partial class LanternFair
    {
        internal bool MintCoin()
        {
            if(coins==int.MaxValue) return false;
            ++coins;
            return true;
        }
    }
}
