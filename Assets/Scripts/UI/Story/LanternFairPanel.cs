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
            {
                JournalArt.Put(page,"FairBoard","board",866,84);
                At(Label(page,"Tonight",LanternFair.Names[first]+(FantasyMerchant.NPC.PlumCourt.Spouse(4)&&Fair.SecondTrader()!=null?" + "+Fair.SecondTrader():"")+"   /   19:00",30,Cream,TextAnchor.MiddleCenter),884,126,402,50);
            }
            if(world.Power>0 && !world.Riot && Fair.Date==world.Day)
            {
                var forecast=Fair.Copy();
                forecast.Morning(world.Day+1,world.Power,false,book.HasPage(1));
                var names=new System.Collections.Generic.List<string>();
                for(int i=0;i<8;i++) if(Fair.Stars(i)>0 && forecast.Here(i)) names.Add(LanternFair.Names[i]);
                if(names.Count>0)
                    At(Label(page,"Tomorrow",GameLanguage.Say("Tomorrow night")+"\n"+string.Join(", ",names),24,CreamSoft,TextAnchor.MiddleCenter),884,174,402,76);
            }
            ActionAt("Fair","Night Market",885,415,405,FairPage,Skin.Gold);
        }

        internal void FairPage()
        {
            Clear();
            activeSeller=-1;
            SoundHost.Noise("plum_eaves",.43f);
            bool lit=MarketOpen && Fair.Lineup!=0;
            Street(lit);
            if(lit)
            {
                if (SoundHost.PieceNow == null) SoundHost.Piece("lantern_fair");
                ReflectFish();
            }
            else
            {
                JournalArt.Put(page,"Hours","board",431,42);
                At(Label(page,"Closed","Amberlake   /   19:00 - 05:00",30,Cream,TextAnchor.MiddleCenter),452,84,396,56);
                At(Label(page,"Power",world.Power<1?"Electricity required":world.Riot?"Riot":!world.InTown?"City":"Closed",28,CreamSoft,TextAnchor.MiddleCenter),452,138,396,56);
            }
            ActionAt("Notes","Orders",1188,598,364,Commissions,Skin.Blue);
            ActionAt("FairBack","Back",-252,598,364,()=>ShowTab(0),Skin.Blue);
        }

        private void Trader(int who)
        {
            Clear();
            if(!MarketOpen || !Fair.Here(who)){ FairPage(); return; }
            activeSeller=who;
            Counter("Trader","stall"+who);
            Plaque("Name",LanternFair.Names[who]+"   /   "+Fair.Trust(who),346);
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
            ActionAt("FairBack","Back",-14,415,332,()=>LeaveCounter(who,FairPage),Skin.Blue);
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
            if(MarketOpen) Backdrop("desk");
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
            Counter("Client","stall"+who);
            Plaque("Name",LanternFair.Names[who]+"   /   "+Fair.Trust(who),346);
            At(Icon(page,"Item",WorldArt.Get("i_"+req.item)),426,83,132,132);
            At(Label(page,"Request",ItemDatabase.GetItemDisplayName(req.item)+"  x"+req.amount,38,Ink),593,72,680,90);
            At(Label(page,"Terms","+"+req.gold+" G",38,InkGold),593,160,680,64);
            ActionAt("Cancel","Cancel",-14,415,332,Commissions,Skin.Blue);
            ActionAt("Fulfil","Confirm",483,402,722,()=>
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
                    At(Icon(page,"OnScale",WorldArt.Get("i_"+key)),17,141,84,84);
                    At(Label(page,"Offer",ItemDatabase.GetItemDisplayName(key)+"  x"+Need[slot],38,Ink,TextAnchor.MiddleCenter),426,105,850,155);
                    ActionAt("Cancel","Cancel",-14,415,332,Barter,Skin.Blue);
                    ActionAt("Trade","Confirm",483,402,722,()=>
                    {
                        bool saved;
                        newNote=!book.Has(DebtClue.Note);
                        using(var bag=new WagonStock())
                            saved=bag.Commit(ChangeNight(()=>Fair.Masked && (slot!=3 || season && season.CurrentSeason!=SeasonType.Rainy)
                                && Fair.Offer(part,book) && bag.Remove(key,Need[slot])));
                        if(saved && book.HasPage(2)) Mirror(); else if(saved) Note(); else Barter();
                    });
                }).interactable=MarketOpen && !Fair.Exchanged && !done && WagonStock.Count(key)>=Need[i];
            }
            ActionAt("FairBack","Back",-14,415,332,FairPage,Skin.Blue);
            ActionAt("Exchange","Exchange",396,411,440,Swaps,Skin.Green);
            if(book.Has(DebtClue.Note)) ActionAt("ReadNote","Barter Note",860,411,422,Note,Skin.Gold);
        }

        private void Mirror()
        {
            Theatre("collector",true);
            Speech("COLLECTOR","I collect for—");
            At(Label(page,"Lips","[His mouth keeps moving in the glass.]",31,InkSoft),-186,276,1672,56);
            At(Label(page,"Outside","That’s odd. I can say it perfectly well outside.",38,Ink),-186,332,1672,64);
            SoundHost.Noise("plum_gong",.48f,.72f);
            ActionAt("ReadNote","Barter Note",420,413,468,Note,Skin.Gold);
        }

        private void Note()
        {
            Clear();
            newNote|=!book.Has(DebtClue.Note);
            if(!book.Has(DebtClue.Note) && (Fair.Stamp!=0 || book.HasPage(2)))
            {
                string prior=JsonUtility.ToJson(book);
                if(book.Collect(DebtClue.Note,world.Day) && !world.Save()) JsonUtility.FromJsonOverwrite(prior,book);
            }
            SoundHost.Noise("plum_block",.62f);
            Counter("Scale","balance");
            JournalArt.Put(page,"Slip","find5",638,2);
            At(Label(page,"Receipt","Received yesterday. Weighed again today.",35,Ink,TextAnchor.MiddleCenter),410,292,884,72);
            if(book.HasPage(2)) At(Label(page,"Ledger","The Black Ledger",33,InkGold,TextAnchor.MiddleCenter),410,360,884,54);
            ActionAt("Back","Back",638,420,426,AfterNote,Skin.Blue);
        }
    }
}
