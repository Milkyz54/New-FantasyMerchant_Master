using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private static string Words(string key) => GameLanguage.Say(key);
        /// <summary>What the shops here ask of the hero who stands at the counter: the Merchant and the rings pay less, as in the city.</summary>
        private static int Asks(int price) => FantasyMerchant.Hero.HeroStatsAndRingsRules.ApplyShopDiscount(Story.FinalRewards.Price(price));
        private static int Bait => FantasyMerchant.Hero.HeroStatsAndRingsRules.ApplyShopDiscount(34);
        private static string Cost(string verb,int price) => Words(verb)+"   "+price+" G";
        private void Row(int row,int y)
        {
            At(Frame(overlay,"Row"+row,row%2==0?Skin.Card:Skin.Well),610,y,1069,91);
        }

        private void Header(int id,bool friendship)
        {
            At(Frame(overlay,"Wallet",Skin.Night),245,149,335,86);
            At(Label(overlay,"Gold",Words("Gold")+"   "+cash.Gold+" G",31,Cream,TextAnchor.MiddleCenter),248,150,330,82);
            MerchantFrame(id);
            At(Icon(overlay,"Portrait",Portrait(id)),302,313,222,237);
            At(Label(overlay,"Name",People[id],34,Cream,TextAnchor.MiddleCenter),222,554,388,74);
            At(Label(overlay,"Line",Lines[id],27,InkSoft,TextAnchor.MiddleCenter),242,627,344,196);
            if(id==7 && !friendship) return;
            At(Frame(overlay,"TitleBar",Skin.Night),610,148,1068,82);
            At(Label(overlay,"Mode",friendship?"Friendship":id==0?"Sell to Old Bao":id==6?"Tea house":"Buy from shop",40,Cream,TextAnchor.MiddleCenter),626,147,1036,83);
        }

        private void Columns(bool selling=false)
        {
            void Heading(string key,int x,int w) =>
                At(Label(overlay,key,key,28,InkSoft,TextAnchor.MiddleCenter),x,234,w,70);
            Heading("Goods",630,selling?356:457);
            if(selling) Heading("Owned",983,127);
            Heading(selling?"Wanted":"In stock",1110,179);
            Heading("Unit price",1300,350);
        }

        private void ChangeBalance(int amount)
        {
            At(Label(overlay,"After",Words("Gold")+"    "+cash.Gold+" G   >   "+(cash.Gold+amount)+" G",
                34,amount>0?InkGreen:InkRed,TextAnchor.MiddleCenter),625,674,1020,90);
        }

        private void ReviewBait()
        {
            Dialog(3);
            At(Label(overlay,"Name","Gold Bait",38,Ink,TextAnchor.MiddleCenter),615,295,1020,101);
            At(Label(overlay,"Detail","x 1",32,Ink,TextAnchor.MiddleCenter),615,409,1020,95);
            ChangeBalance(-Bait);
            PressAt("ConfirmBait",Cost("Buy",Bait),770,550,708,106,BuyBait,Skin.Green);
            PressAt("Cancel","Cancel",770,801,708,88,()=>Talk(3),Skin.Blue);
        }
    }
}
