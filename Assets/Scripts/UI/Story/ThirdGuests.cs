using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private readonly HashSet<string> crops=new();
        private readonly List<WorldFarmTile> chosen=new();
        private static readonly string[] Brews={"Quicken Brew","Twin Harvest","Moonseed","Dew Tonic"};
        private static readonly string[] Benefits={"+1 d   /   24","+1   /   8","Moonflower   /   6 d","Dew Tonic   x2"};
        private static readonly string[] Gifts={"Song of the Deep","Drowned Gift","Old Tale"};
        private static readonly string[] Tales={
            "I brush the silt off the shop signs. Someone may want to buy bread.",
            "Seven years without winter. We thought we had been good.",
            "He asked me his name. I told him. By the next bell he had lost it again.",
            "The water came without a wave. It did not break the doors. It knocked.",
            "A boy and a kitten asked how to settle the account. I said: with honest trade. He laughed, and then he did not.",
            "A name is a very small house. I live in it."};

        private void SceneArt(string key,string name,string line)
        {
            if(!TaleArt.Whole(key)){ SceneArt(TaleArt.Any(key),name,line); return; }
            var art=Theatre(key,true);
            Speech(name,line);
            if(key=="sealMirror")
                StartCoroutine(MirrorPlates.Move(art,4,-1));
        }

        private UnityEngine.UI.Image SceneArt(Sprite picture,string name,string line)
        {
            Clear();
            var art=Icon(page,"Illustration",picture);
            At(art,4,0,584,371);
            At(Label(page,"Speaker",name,39,InkGold),618,10,650,78);
            At(Label(page,"Words",line,31,Ink),619,89,653,292);
            return art;
        }

        internal void Guest(bool water, bool afterTalk=false)
        {
            Clear();
            if(!world.NearGuest(water)){ ShowTab(0); return; }
            var t=book.Third;
            if(!water)
            {
                if (book.Final.Closed && !afterTalk) { IsoldeAfter(0); return; }
                crops.Clear();
                SceneArt("thirdPot","Isolde",book.Final.Ink?"One bottle is quite enough for one promise.":"Three crops. Two of each. I want the ink that grows in honest soil.");
                SeaGift(4,600,310,661,()=>world.NearGuest(false),()=>Guest(false,true));
                ActionAt("Brew","Choose crops",600,404,661,TodaysFire).interactable=t.CanBrew(world.Day);
            }
            else
            {
                SceneArt("thirdLake",t.Points>=3?"Nerissa":"???","What can you hear inside a shell?");
                At(Label(page,"Points",t.Points+"   /   20",30,InkGold),620,313,585,70);
                for(int i=0;i<2;i++)
                {
                    string key=i==0?"shell":"starfish";
                    ActionAt("Shell"+i,ItemDatabase.GetItemDisplayName(key)+(i==0?"   +1":"   +3"),420+i*432,405,417,()=>ChooseGift(key))
                        .interactable=t.CanOffer(world.Day) && WagonStock.Count(key)>0;
                }
            }
            ActionAt("Back","Back",0,405,390,()=>ShowTab(0),Skin.Blue);
        }

        private void SelectCrops(int start)
        {
            Clear();
            var ids=CropCatalog.All.Select(c=>c.HarvestItemId).Distinct().Where(k=>WagonStock.Count(k)>=2 && k!="Moonflower").ToList();
            At(Label(page,"Recipe","3   ×   2     /     "+crops.Count+"   /   3",30,Ink),20,0,1200,60);
            for(int i=start;i<Mathf.Min(start+9,ids.Count);i++)
            {
                string id=ids[i];
                ActionAt("Crop"+i,ItemDatabase.GetItemDisplayName(id)+"   x2",(i-start)%3*433,70+(i-start)/3*99,420,()=>
                {
                    if(!crops.Remove(id) && crops.Count<3) crops.Add(id);
                    SelectCrops(start);
                },crops.Contains(id)?Skin.Green:Skin.Wood);
            }
            if(ids.Count<3) Line(3,"Three crops. Two of each. I want the ink that grows in honest soil.");
            ActionAt("Back","Back",0,407,340,()=>Guest(false),Skin.Blue);
            if(ids.Count>9) ActionAt("More","...",356,407,343,()=>SelectCrops(start+9>=ids.Count?0:start+9));
            ActionAt("ChooseBrew","Isolde",720,407,560,BrewMenu).interactable=crops.Count==3;
        }
        private void BrewMenu()
        {
            Clear();
            for(int i=0;i<4;i++)
            {
                int kind=i;
                At(Label(page,"Effect"+i,Benefits[i],32,Ink),12,98*i,605,84);
                ActionAt("Potion"+i,Brews[i],626,98*i,651,()=>
                {
                    chosen.Clear();
                    if(kind==1) Plots(0);
                    else
                    {
                        if(kind==0) chosen.AddRange(DebtOpening.Plants().Where(t=>t.Brewable(false)).Take(24));
                        ReviewBrew(kind);
                    }
                });
            }
            ActionAt("Back","Back",409,405,458,()=>SelectCrops(0),Skin.Blue);
        }
        private void Plots(int start)
        {
            Clear();
            var lots=DebtOpening.Plants().Where(t=>t.Brewable(true)).ToArray();
            for(int i=start;i<Mathf.Min(lots.Length,start+12);i++)
            {
                var plot=lots[i];
                var xy=WorldFarmTileRules.CellOf(plot.transform.position);
                ActionAt("Plot"+i,ItemDatabase.GetItemDisplayName(plot.HarvestItemId)+" "+xy,
                    (i-start)%3*431,95*((i-start)/3),422,()=>
                    {
                        if(!chosen.Remove(plot) && chosen.Count<8) chosen.Add(plot);
                        Plots(start);
                    },chosen.Contains(plot)?Skin.Green:Skin.Wood);
            }
            ActionAt("Back","Back",0,405,340,BrewMenu,Skin.Blue);
            if(lots.Length>12) ActionAt("More","...",365,405,300,()=>Plots(start+12>=lots.Length?0:start+12));
            ActionAt("Apply",chosen.Count+" / 8",690,405,590,()=>ReviewBrew(1)).interactable=chosen.Count>0;
        }
        private void ReviewBrew(int kind)
        {
            Clear();
            Line(0,Brews[kind]);
            Line(1,string.Join(", ",crops.Select(k=>ItemDatabase.GetItemDisplayName(k)+" x2")));
            Line(2,kind<2?chosen.Count+"   ×   +1":Benefits[kind]);
            ActionAt("Cancel","Cancel",0,398,533,BrewMenu,Skin.Blue);
            ActionAt("Mix","Confirm",600,398,666,()=>
            {
                var trade=new ThirdTrade();
                bool ok=trade.Commit(world,book,()=>
                {
                    if(!world.NearGuest(false) || !book.Third.Brew(world.Day) || crops.Count!=3) return false;
                    foreach(var key in crops) if(!trade.Bag.Remove(key,2)) return false;
                    if(kind==2) return trade.Bag.Give("Moonseed");
                    if(kind==3) return trade.Bag.Give("DewTonic") && trade.Bag.Give("DewTonic");
                    return chosen.Count>0 && chosen.All(plot=>trade.Grow(plot,kind==1));
                });
                if(ok){ SoundHost.Noise("debt_pot"); Guest(false); }
                else if(kind>=2 && !ErrorModalController.IsVisible) Line(3,"Bag full!");
            }).interactable=kind>=2 || chosen.Count>0;
        }
        private void ChooseGift(string key)
        {
            Clear();
            Line(0,ItemDatabase.GetItemDisplayName(key)+"   x1");
            for(int i=0;i<3;i++)
            {
                int kind=i;
                string effect=i==0?" +15%":i==1?"   "+ItemDatabase.GetItemDisplayName("SilverOre")+" x2":"   +1";
                ActionAt("Reward"+i,GameLanguage.Say(Gifts[i])+effect,148,95+i*94,1000,()=>Receive(key,kind))
                    .interactable=i!=2 || book.Third.Tales<6;
            }
            ActionAt("Back","Back",400,400,495,()=>Guest(true),Skin.Blue);
        }
        private void Receive(string key,int kind)
        {
            Clear();
            Line(0,ItemDatabase.GetItemDisplayName(key)+"   x1");
            Line(1,Gifts[kind]);
            if(kind==0) Line(2,"#"+(world.Day+1)+"   +15%");
            if(kind==1) Line(2,ItemDatabase.GetItemDisplayName("SilverOre")+" x2");
            ActionAt("Cancel","Cancel",0,400,550,()=>ChooseGift(key),Skin.Blue);
            ActionAt("Give","Confirm",640,400,630,()=>
            {
                var trade=new ThirdTrade();
                var t=book.Third;
                bool ok=trade.Commit(world,book,()=>
                {
                    if(!world.NearGuest(true) || !trade.Bag.Remove(key,1) || !t.Offer(world.Day,key,kind,book)) return false;
                    if(kind==1 && (!trade.Bag.Give("SilverOre") || !trade.Bag.Give("SilverOre"))) return false;
                    if(t.Points>=12 && !t.Pearl)
                    {
                        if(!trade.Furniture("PEARL_01")) return false;
                        t.GrantPearl();
                    }
                    return true;
                });
                if(!ok){ if(!ErrorModalController.IsVisible) Line(3,"Bag full!"); return; }
                SoundHost.Noise("debt_water");
                if(kind==2) Tale(t.Tales); else LakeMemory();
            });
        }
        private void Tale(int index)
        {
            SceneArt(index==3?"thirdCuff":"thirdLake",book.Third.Points>=3?"Nerissa":"???",Tales[index-1]);
            ActionAt("Next","...",420,402,460,()=>
            {
                if(index!=3){ LakeMemory();return; }
                SceneArt("thirdCuff","Nerissa","Did you write it down?\nOn his cuff. He used that hand to wipe his eyes.");
                SoundHost.Noise("keepsake_3");
                ActionAt("Next","...",420,402,460,()=>OtherCuff("Nerissa"));
            });
        }
        private void LakeMemory()
        {
            var t=book.Third;
            if(t.Points>=20 && !t.Reflection)
            {
                var trade=new ThirdTrade();
                if(!trade.Commit(world,book,()=>{t.ViewReflection();return true;})) return;
                SceneArt("thirdCity","Aurethia","A name is a very small house. I live in it.");
            }
            else SceneArt("thirdLake",t.Points>=3?"Nerissa":"???",t.Points>=6?"Aurethia":t.Points>=3?"Nerissa":"...");
            ActionAt("Back","Back",416,400,470,()=>ShowTab(1),Skin.Blue);
        }
    }
}
