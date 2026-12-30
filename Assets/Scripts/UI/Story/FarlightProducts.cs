using FantasyMerchant.Economy;
using FantasyMerchant.House;
using FantasyMerchant.Story;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private void Products(int seller)
        {
            Columns();
            int row=0;
            for(int n=0;n<FarlightGoods.Catalog.Length;n++)
            {
                var product=FarlightGoods.Catalog[n];
                if(product.who!=seller) continue;
                int index=n;
                int y=seller==3?413:310+row++*103;
                Row(n,y);
                string name=ItemDatabase.GetItemDisplayName(product.id);
                if(seller==4 && HouseDecorationSystem.Instance.TryGetDefinition(product.id,out var furniture))
                    name=furniture.nameEn;
                var sprite=WorldArt.Get((seller==4?"furn_":"i_")+product.id);
                At(Icon(overlay,"OfferArt"+n,sprite),623,y+9,70,70);
                At(Label(overlay,"Product"+n,name,29,Ink),710,y,386,89);
                int left=Visit.Stock.OfferLeft(n);
                At(Label(overlay,"Stock"+n,n>=3 && n<=5 ? "Recipe" : left.ToString(),27,Ink,TextAnchor.MiddleCenter),1110,y,179,90);
                PressAt("Offer"+n,left>0?Cost("Buy",FinalRewards.Price(product.price)):Visit.Stock.Learned(n-3)?"Owned":"Sold out",1300,y+5,357,79,()=>Review(index),Skin.Green)
                    .interactable=left>0 && cash.Gold>=FinalRewards.Price(product.price);
            }
            if(seller==5) At(Label(overlay,"Tiles",Words("Tile collection")+"    "+Visit.Stock.Tiles+" / 6",40,Ink,TextAnchor.MiddleCenter),665,524,925,110);
        }

        private void Review(int i)
        {
            var p=FarlightGoods.Catalog[i];
            Dialog(p.who);
            bool recipe=i>=3 && i<=5;
            var home=HouseDecorationSystem.Instance;
            string name=ItemDatabase.GetItemDisplayName(p.id);
            if(p.who==4 && home.TryGetDefinition(p.id,out var def)) name=def.nameEn;
            At(Label(overlay,"Name",name,38,Ink,TextAnchor.MiddleCenter),615,295,1020,101);
            string note=recipe ? "Learn recipe" : i==9 ? "Orders" : "x 1";
            At(Label(overlay,"Detail",note,32,Ink,TextAnchor.MiddleCenter),615,409,1020,95);
            ChangeBalance(-FinalRewards.Price(p.price));
            PressAt("Buy",Cost(recipe?"Learn recipe":"Buy",FinalRewards.Price(p.price)),770,550,708,106,()=>
            {
                if(!Visit.AtMarket(world.Day) || Visit.Stock.OfferLeft(i)<=0 || cash.Gold<FinalRewards.Price(p.price)) return;
                using var stock=new WagonStock();
                if(p.who==4)
                {
                    if(!home || !home.TryGetDefinition(p.id,out _) || home.GetVirtualCount(p.id)==int.MaxValue) return;
                }
                else if(!recipe && !stock.Give(p.id))
                {
                    At(Label(overlay,"Full","Bag full!",31,InkRed,TextAnchor.MiddleCenter),700,725,860,80);
                    return;
                }
                if(i==14)
                {
                    var previous=JsonUtility.ToJson(Visit.Stock);
                    bool saved=false;
                    try
                    {
                        Visit.Stock.Bought(i);
                        saved=stock.Commit(cash.TrySaveTrade(-FinalRewards.Price(p.price),world.Save));
                    }
                    finally { if(!saved) JsonUtility.FromJsonOverwrite(previous,Visit.Stock); }
                    if (saved) { SoundHost.Noise("coins_out",.6f); Talk(p.who); }
                    return;
                }
                if(!stock.Commit(cash.TryRecordExpense("Farlight Market",FinalRewards.Price(p.price)))) return;
                if(p.who==4) home.AddToVirtualInventory(p.id,1);
                Visit.Stock.Bought(i);
                world.Save();
                SoundHost.Noise("coins_out",.6f);
                Talk(p.who);
            },Skin.Green);
            PressAt("Cancel","Cancel",770,801,708,88,()=>Talk(p.who),Skin.Blue);
        }
    }

    public sealed partial class DebtJournalPanel
    {
        private void Orders()
        {
            Clear();
            var stock=book.Visit.Stock;
            string category=new[]{"Harvest","Feast","Forge"}[book.Visit.Category];
            At(Label(page,"Buyer","Old Bao",31,Ink),0,0,260,78);
            At(Label(page,"Group",category,31,InkGold),275,0,260,78);
            if(stock.Tiles==6)
                ActionAt("TileMap",stock.Assembled?"Aurethia":GameLanguage.Say("Home")+" 6/6",536,0,251,TileMap,Skin.Gold)
                    .interactable=stock.Assembled || world.Inside;
            else At(Label(page,"Tiles",stock.Tiles+" / 6",31,Ink),560,0,210,78);
            if(WagonStock.Count("TideLure")>0)
                ActionAt("Tide","Rare fish +10% today",803,0,482,()=>
                {
                    if(stock.TideActive(world.Day)) return;
                    using var stockBag=new WagonStock();
                    if(!stockBag.Remove("TideLure",1)) return;
                    int old=stock.Activate(world.Day);
                    if(!stockBag.Commit(world.Save())) stock.Activate(old);
                    Orders();
                }).interactable=!stock.TideActive(world.Day);
            for(int i=0;i<3;i++)
            {
                int slot=i;
                int y=116+121*i;
                string name=ItemDatabase.GetItemDisplayName(FarlightGoods.Catalog[3+i].id);
                if(!stock.Learned(i))
                {
                    At(Label(page,"Locked"+i,"---",34,InkSoft,TextAnchor.MiddleCenter),0,y,1290,96);
                    continue;
                }
                var ids=FarlightGoods.Ingredients[i];
                bool enough=true;
                for(int j=0;j<ids.Length;j++)
                {
                    bool have=WagonStock.Count(ids[j])>0;
                    if(!have) enough=false;
                    At(Label(page,"Ingredient"+j,ItemDatabase.GetItemDisplayName(ids[j]),25,have?Ink:InkRed),j*265,y,250,90);
                }
                ActionAt("Cook"+i,name,803,y,482,()=>Cook(slot)).interactable=enough;
            }
        }

        private void Cook(int slot)
        {
            if(!book.Visit.Stock.Learned(slot)) return;
            using var stock=new WagonStock();
            foreach(var id in FarlightGoods.Ingredients[slot]) if(!stock.Remove(id,1)) return;
            if(!stock.Give(FarlightGoods.Catalog[slot+3].id)) return;
            if(!stock.Commit(world.Save())) return;
            SoundHost.Noise("tick",.6f);
            Orders();
        }
    }
}
