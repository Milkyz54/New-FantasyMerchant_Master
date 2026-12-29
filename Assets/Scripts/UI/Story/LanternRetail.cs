using FantasyMerchant.Economy;
using FantasyMerchant.Story;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private static string ProductName(string id)
        {
            if(id.StartsWith("FAIR_")) return GameLanguage.Say(GiftNames[int.Parse(id.Substring(5))-1]);
            return id=="Aurethian Coin"?GameLanguage.Say(id):ItemDatabase.GetItemDisplayName(id);
        }
        private void Retail(int who)
        {
            Clear();
            activeSeller=who;
            var wallet=FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            if(!MarketOpen || !wallet || !Fair.Here(who)){ FairPage(); return; }
            At(Icon(page,"Vendor",WorldArt.Get("fairStand"+who)),27,6,275,310);
            At(Label(page,"Purse",wallet.Gold+" G",36,InkGold,TextAnchor.MiddleCenter),0,314,345,82);
            int row=0;
            for(int i=0;i<LanternFair.Stock.Length;i++)
            {
                var p=LanternFair.Stock[i];
                if(p.who!=who) continue;
                int idx=i,y=(who==1?99:126)*row++,price=Fair.Price(i),left=Fair.Left(i);
                if(p.item=="AurethianTile" && book.Visit.Stock.Tiles>=6) left=0;
                At(Icon(page,"Goods"+i,WorldArt.Get((p.who==5?"furn_":"i_")+p.item)),381,y,95,95);
                At(Label(page,"Description"+i,ProductName(p.item)+"   x"+left,30,Ink),492,y,427,95);
                ActionAt("Buy"+i,left>0?GameLanguage.Say("Buy")+"   "+price+" G":"Sold out",929,y+8,345,
                    ()=>NightReceipt(idx,who,price),Skin.Green).interactable=left>0 && wallet.Gold>=price;
            }
            if(who==6)
            {
                ParcelRow(wallet.Gold);
                At(Label(page,"Coin",ProductName("Aurethian Coin")+"  x"+Fair.Coins,30,Ink),392,102,522,87);
                ActionAt("SellCoin",GameLanguage.Say("Sell")+"   180 G",929,106,345,()=>NightReceipt(-1,who,180),Skin.Gold).interactable=Fair.Coins>0;
            }
            ActionAt("Back","Back",0,404,345,()=>LeaveCounter(who,()=>Trader(who)),Skin.Blue);
            At(Label(page,"Stars",LanternFair.Names[who]+"    "+Fair.Trust(who)+"    /    "+Fair.Stars(who)+" ★",31,Ink),397,404,834,80);
        }

        private void NightReceipt(int idx,int who,int price)
        {
            Clear();
            int date=Fair.Date;
            bool sale=idx<0;
            string key=idx==-2?"InscriptionShard":sale?"Aurethian Coin":LanternFair.Stock[idx].item;
            At(Icon(page,"Vendor",WorldArt.Get("fairStand"+who)),20,0,320,360);
            At(Label(page,"Product",ProductName(key)+"   x1",39,Ink),443,45,815,105);
            At(Label(page,"Amount",(sale?"+":"-")+price+" G",38,InkGold),443,166,815,88);
            var info=NightSupplies.Hint(key);
            if(info!=null) At(Label(page,"Info",info,28,Ink),443,255,815,120);
            ActionAt("Cancel","Cancel",0,402,575,()=>Retail(who),Skin.Blue);
            ActionAt("BuyNow","Confirm",660,402,610,()=>
            {
                bool full=false,ok;
                if(who==5)
                    ok=SaveFurniture(key,()=>Fair.Purchase(idx,date,price),-price);
                else using(var bag=new WagonStock())
                    ok=bag.Commit(ChangeNight(()=>
                    {
                        if(idx==-2) return Fair.Here(6) && Fair.Date==date && bag.Remove(key,1);
                        if(sale) return Fair.SellCoin(date);
                        if(!Fair.Purchase(idx,date,price)) return false;
                        if(key=="AurethianTile" && book.Visit.Stock.Tiles>=6) return false;
                        if(!bag.Give(key)){ full=true; return false; }
                        if(key=="AurethianTile") book.Visit.Stock.CollectTile();
                        return true;
                    },sale?price:-price));
                if(ok) SoundHost.Noise(sale?"coins_in":"coins_out",.6f);
                if(full) { if(page.Find("Info")) page.Find("Info").gameObject.SetActive(false); At(Label(page,"Full","Bag full!",30,InkRed),443,265,785,80); }
                else Retail(who);
            });
        }

        private void Swaps()
        {
            Clear();
            for(int i=0;i<LanternFair.Exchanges.Length;i++)
            {
                int idx=i,y=i*99;
                var e=LanternFair.Exchanges[i];
                At(Icon(page,"Give"+i,WorldArt.Get("i_"+e.give)),6,y,80,80);
                At(Label(page,"Cost"+i,ProductName(e.give)+"  x"+e.cost,29,Ink),96,y,445,80);
                At(Label(page,"Gain"+i,"+  "+ProductName(e.take)+"  x"+e.amount,29,InkGold),550,y,447,80);
                ActionAt("Swap"+i,"Exchange",1000,y,280,()=>SwapReceipt(idx)).interactable=
                    MarketOpen && Fair.Masked && !Fair.Exchanged && WagonStock.Count(e.give)>=e.cost &&
                    (idx!=1 || book.Visit.Stock.Tiles<6);
            }
            ActionAt("Back","Back",0,411,350,Barter,Skin.Blue);
        }

        private void SwapReceipt(int idx)
        {
            Clear();
            int date=Fair.Date;
            var e=LanternFair.Exchanges[idx];
            At(Icon(page,"Scale",WorldArt.Get("barterScale")),0,0,531,354);
            At(Icon(page,"Offer",WorldArt.Get("i_"+e.give)),110,125,83,83);
            At(Label(page,"Cost","- "+ProductName(e.give)+"  x"+e.cost,35,Ink),553,44,730,96);
            At(Label(page,"Gift","+ "+ProductName(e.take)+"  x"+e.amount,35,InkGold),553,149,730,96);
            ActionAt("Cancel","Cancel",0,402,575,Swaps,Skin.Blue);
            ActionAt("SwapNow","Confirm",660,402,610,()=>
            {
                bool full=false,ok;
                using(var bag=new WagonStock())
                    ok=bag.Commit(ChangeNight(()=>
                    {
                        if(!Fair.Swap(idx,date,book) || !bag.Remove(e.give,e.cost)) return false;
                        if(idx==3) return true;
                        if(idx==1 && book.Visit.Stock.Tiles>=6) return false;
                        for(int n=0;n<e.amount;n++) if(!bag.Give(e.take)){ full=true; return false; }
                        if(idx==1) book.Visit.Stock.CollectTile();
                        return true;
                    }));
                if(full) At(Label(page,"Full","Bag full!",30,InkRed),553,268,700,80);
                else if(ok) Note(); else Swaps();
            });
        }
    }
}
