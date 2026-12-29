using FantasyMerchant.Story;
using FantasyMerchant.World;
using FantasyMerchant.Sounds;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private void ParcelRow(int gold)
        {
            int count=Fair.ParcelsLeft,date=Fair.Date,price=Fair.ParcelPrice;
            var p=Fair.Parcel;
            string name=ProductName(p.item)+"   x"+p.amount;
            int shards=WagonStock.Count("InscriptionShard");
            At(Label(page,"Shard",ProductName("InscriptionShard")+"   x"+shards,28,Ink),392,197,525,91);
            ActionAt("SellShard",GameLanguage.Say("Sell")+"   360 G",929,203,345,()=>NightReceipt(-2,6,360),Skin.Gold).interactable=shards>0;
            if(count>0)
            {
                At(Icon(page,"Contents",WorldArt.Get("i_"+p.item)),381,297,90,90);
                At(Label(page,"Box",GameLanguage.Say("Market parcel")+"   x"+count,25,InkGold),483,295,435,45);
                At(Label(page,"ContentsName",name,28,Ink),483,340,435,51);
            }
            ActionAt("Parcel",count==0?"Sold out":GameLanguage.Say("Buy")+"   "+price+" G",929,302,345,()=>
            {
                Clear();
                Line(0,"Market parcel");
                Line(1,name);
                Line(2,"-"+price+" G");
                ActionAt("Cancel","Cancel",0,402,575,()=>Retail(6),Skin.Blue);
                ActionAt("TakeParcel","Confirm",660,402,610,()=>
                {
                    bool ok,full=false;
                    using(var bag=new WagonStock())
                        ok=bag.Commit(ChangeNight(()=>
                        {
                            if(Fair.Parcel!=p || !Fair.BuyParcel(date,count,price)) return false;
                            if(p.item=="AurethianTile" && book.Visit.Stock.Tiles>=6) return false;
                            for(int i=0;i<p.amount;i++) if(!bag.Give(p.item)){full=true;return false;}
                            if(p.item=="AurethianTile") book.Visit.Stock.CollectTile();
                            return true;
                        },-price));
                    if(ok) SoundHost.Noise("coins_out",.6f);
                    if(full) Line(3,"Bag full!"); else Retail(6);
                });
            }).interactable=count>0 && gold>=price && (p.item!="AurethianTile" || book.Visit.Stock.Tiles<6);
        }
    }
}
