using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private LanternFair Fair=>book.Fair;
        private bool MarketOpen=>Live && world.InTown && world.FairOpen && !world.Danger &&
            Fair.Date==world.Day;

        private void FairNotice()
        {
            int first=0;
            while(first<8 && !Fair.Here(first)) first++;
            if(first<8)
                At(Label(page,"Tonight",LanternFair.Names[first]+(FantasyMerchant.NPC.PlumCourt.Spouse(4)&&Fair.SecondTrader()!=null?" + "+Fair.SecondTrader():"")+"   /   19:00",30,Ink,TextAnchor.MiddleCenter),880,125,410,75);
            if(world.Power>0 && !world.Riot && Fair.Date==world.Day)
            {
                var forecast=Fair.Copy();
                forecast.Morning(world.Day+1,world.Power,false,book.HasPage(1));
                var names=new System.Collections.Generic.List<string>();
                for(int i=0;i<8;i++) if(Fair.Stars(i)>0 && forecast.Here(i)) names.Add(LanternFair.Names[i]);
                if(names.Count>0)
                    At(Label(page,"Tomorrow",GameLanguage.Say("Tomorrow night")+"\n"+string.Join(", ",names),24,Ink,TextAnchor.MiddleCenter),880,203,410,110);
            }
            ActionAt("Fair","Night Market",885,415,405,FairPage,Skin.Gold);
        }

        internal void FairPage()
        {
            Clear();
            activeSeller=-1;
            SoundHost.Noise("plum_eaves",.43f);
            At(Icon(page,"Skyline",WorldArt.Get("lanternRow")),0,0,1296,486);
            if(MarketOpen && Fair.Lineup!=0) ReflectFish();
            if(!MarketOpen || Fair.Lineup==0)
            {
                At(Frame(page,"Hours",Skin.Night),200,131,900,158);
                At(Label(page,"Closed","Amberlake   /   19:00 - 05:00",39,Cream,TextAnchor.MiddleCenter),220,143,860,70);
                At(Label(page,"Power",world.Power<1?"Electricity required":world.Riot?"Riot":!world.InTown?"City":"Closed",30,Cream,TextAnchor.MiddleCenter),220,208,860,63);
            }
            else
            {
                int n=0;
                for(int i=0;i<8;i++) if(Fair.Here(i)) n++;
                if (SoundHost.PieceNow == null) SoundHost.Piece("lantern_fair");
                bool scales=book.Final.ScaleDay(world.Day);
                int width=scales?212:250;
                int x=(1296-(n+(scales?1:0))*width)/2;
                for(int i=0;i<8;i++)
                {
                    if(!Fair.Here(i)) continue;
                    int who=i;
                    At(Icon(page,"Stall"+i,WorldArt.Get("fairStand"+i)),x+20,58,width-40,236);
                    ActionAt("Shopkeeper"+i,LanternFair.Names[i],x+4,285,width-8,()=>Trader(who),Skin.Wood);
                    x+=width;
                }
                if(scales)
                {
                    At(Icon(page,"Scales",WorldArt.Get("barterScale")),x+9,58,width-18,236);
                    ActionAt("Honest","Honest Scales",x+4,285,width-8,HonestScales,Skin.Gold);
                }
                if(Fair.Masked)
                    ActionAt("Mask","Masked Merchant",451,397,394,()=>{if(book.Solved(5)&&book.Third.Due(world.Day)) TwoTaps(); else Barter();},Skin.Plum);
            }
            ActionAt("Notes","Orders",905,397,364,Commissions,Skin.Blue);
            ActionAt("FairBack","Back",24,397,364,()=>ShowTab(0),Skin.Blue);
        }

        private void Trader(int who)
        {
            Clear();
            if(!MarketOpen || !Fair.Here(who)){ FairPage(); return; }
            activeSeller=who;
            At(Icon(page,"Trader",WorldArt.Get("fairStand"+who)),18,0,310,349);
            At(Label(page,"Name",LanternFair.Names[who]+"   /   "+Fair.Trust(who),32,Ink,TextAnchor.MiddleCenter),0,333,365,64);
            if(who==7) ActionAt("Shop","Shop",483,402,722,Rook,Skin.Gold);
            else if(Array.Exists(LanternFair.Stock,p=>p.who==who))
                ActionAt("Shop","Shop",483,402,722,()=>Retail(who),Skin.Gold);
            int id=Fair.Request(who);
            var entry=LanternFair.Requests[id];
            At(Icon(page,"Item",WorldArt.Get("i_"+entry.item)),426,63,132,132);
            At(Label(page,"Request",ItemDatabase.GetItemDisplayName(entry.item)+"  x"+entry.amount,36,Ink),593,52,680,90);
            At(Label(page,"Terms","6 d    /    +"+entry.gold+" G",35,InkGold),593,140,680,58);
            if(who==2 || who==5) SeaGift(who==2?1:2,483,201,722,()=>MarketOpen && Fair.Here(who),()=>Trader(who));
            ActionAt("TakeOrder","Accept order",483,284,722,()=>
            {
                if(MarketOpen && Fair.Here(who)) ChangeNight(()=>Fair.Take(who,world.Power,id,FantasyMerchant.NPC.PlumCourt.Spouse(7)));
                Commissions();
            }).interactable=Fair.CanTake(who,world.Power,FantasyMerchant.NPC.PlumCourt.Spouse(7));
            ActionAt("FairBack","Back",0,415,362,()=>LeaveCounter(who,FairPage),Skin.Blue);
        }

        private bool ChangeNight(Func<bool> change,int gold=0)
        {
            string old=JsonUtility.ToJson(book);
            bool saved=false;
            try
            {
                if(!MarketOpen || ErrorModalController.IsVisible || !change()) return false;
                var wallet=gold==0?null:FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                saved=gold==0?world.Save():wallet && wallet.TrySaveTrade(gold,world.Save);
                return saved;
            }
            finally { if(!saved) JsonUtility.FromJsonOverwrite(old,book); }
        }

        private void Commissions()
        {
            activeSeller=-1;
            Clear();
            int n=0;
            for(int i=0;i<8;i++)
            {
                if(Fair.Due(i)<=0) continue;
                int who=i,id=Fair.Request(i),y=n++*133;
                var req=LanternFair.Requests[id];
                At(Icon(page,"Item"+i,WorldArt.Get("i_"+req.item)),18,y+9,110,110);
                At(Label(page,"Client",LanternFair.Names[i]+"   /   "+ItemDatabase.GetItemDisplayName(req.item),33,Ink),166,y,702,64);
                At(Label(page,"Quantity",WagonStock.Count(req.item)+" / "+req.amount+"     +"+req.gold+" G     "+(Fair.Due(i)-world.Day+1)+" d",30,InkGold),166,y+62,720,65);
                ActionAt("Send"+i,"Deliver",910,y+26,365,()=>Review(who,id)).interactable=MarketOpen && WagonStock.Count(req.item)>=req.amount;
            }
            if(n==0) Line(1,"No active orders");
            ActionAt("FairBack","Back",0,408,371,FairPage,Skin.Blue);
        }

        private void Review(int who,int id)
        {
            Clear();
            var req=LanternFair.Requests[id];
            Line(0,LanternFair.Names[who]);
            Line(1,ItemDatabase.GetItemDisplayName(req.item)+"  x"+req.amount);
            Line(2,"+"+req.gold+" G");
            ActionAt("Cancel","Cancel",40,388,545,Commissions,Skin.Blue);
            ActionAt("Fulfil","Confirm",680,388,580,()=>
            {
                using(var bag=new WagonStock())
                {
                    if(bag.Commit(ChangeNight(()=>Fair.Complete(who,id) && bag.Remove(req.item,req.amount),req.gold)))
                        SoundHost.Noise("coins_in",.6f);
                }
                LeaveCounter(who,Commissions);
            });
        }

        private static readonly string[] Goods={"RareWood","GoldenMushroom","Crystal","SilverOre"};
        private static readonly int[] Need={3,2,4,6};
        private void Barter()
        {
            Clear();
            MaskedVisitor();
            var season=FindFirstObjectByType<SeasonSystem>();
            for(int i=0;i<4;i++)
            {
                if(i==3 && (!season || season.CurrentSeason==SeasonType.Rainy)) continue;
                int slot=i,part=i==3?1:i;
                string key=Goods[i];
                int y=i*98;
                At(Icon(page,"Item"+i,WorldArt.Get("i_"+key)),425,y,82,82);
                bool done=(Fair.Stamp&(1<<part))!=0;
                ActionAt("OfferPart"+i,ItemDatabase.GetItemDisplayName(key)+"  x"+Need[i]+(done?"   +":""),519,y,750,()=>
                {
                    Clear();
                    WeighingPlate();
                    At(Icon(page,"OnScale",WorldArt.Get("i_"+key)),110,125,83,83);
                    At(Label(page,"Offer",ItemDatabase.GetItemDisplayName(key)+"  x"+Need[slot],37,Ink,TextAnchor.MiddleCenter),540,85,736,155);
                    ActionAt("Cancel","Cancel",35,398,557,Barter,Skin.Blue);
                    ActionAt("Trade","Confirm",675,398,570,()=>
                    {
                        bool saved;
                        using(var bag=new WagonStock())
                            saved=bag.Commit(ChangeNight(()=>Fair.Masked && (slot!=3 || season && season.CurrentSeason!=SeasonType.Rainy)
                                && Fair.Offer(part,book) && bag.Remove(key,Need[slot])));
                        if(saved && book.HasPage(2)) Mirror(); else if(saved) Note(); else Barter();
                    });
                }).interactable=MarketOpen && !Fair.Exchanged && !done && WagonStock.Count(key)>=Need[i];
            }
            ActionAt("FairBack","Back",0,411,355,FairPage,Skin.Blue);
            ActionAt("Exchange","Exchange",396,411,440,Swaps,Skin.Green);
            if(book.Has(DebtClue.Note)) ActionAt("ReadNote","Barter Note",860,411,422,Note,Skin.Gold);
        }

        private void Mirror()
        {
            Clear();
            At(Frame(page,"Glass",Skin.Night),44,0,457,380);
            var copy=Icon(page,"Collector",WorldArt.Get("npc_ape-0"));
            At(copy,107,28,224,298);
            copy.color=new Color(.54f,.74f,.91f);
            At(Icon(page,"Ape",WorldArt.Get("npc_ape-0")),270,96,233,314);
            At(Label(page,"Copy","COLLECTOR",27,Cream),84,305,218,56);
            At(Label(page,"Broken","I collect for—",39,Ink),553,37,711,82);
            At(Label(page,"Lips","[His mouth keeps moving in the glass.]",29,InkSoft),553,123,711,105);
            At(Label(page,"Outside","That’s odd. I can say it perfectly well outside.",33,Ink),553,231,711,145);
            SoundHost.Noise("plum_gong",.48f,.72f);
            ActionAt("ReadNote","Barter Note",420,413,468,Note,Skin.Gold);
        }

        private void Note()
        {
            Clear();
            if(!book.Has(DebtClue.Note) && (Fair.Stamp!=0 || book.HasPage(2)))
            {
                string prior=JsonUtility.ToJson(book);
                if(book.Collect(DebtClue.Note,world.Day) && !world.Save()) JsonUtility.FromJsonOverwrite(prior,book);
            }
            SoundHost.Noise("plum_block",.62f);
            At(Icon(page,"Scale",WorldArt.Get("barterScale")),0,0,531,354);
            At(Label(page,"Receipt","Received yesterday. Weighed again today.",37,Ink,TextAnchor.MiddleCenter),562,53,696,187);
            if(book.HasPage(2)) At(Label(page,"Ledger","The Black Ledger",35,InkGold,TextAnchor.MiddleCenter),562,267,696,87);
            ActionAt("Back","Back",440,409,426,()=>ShowTab(1),Skin.Blue);
        }
    }
}
