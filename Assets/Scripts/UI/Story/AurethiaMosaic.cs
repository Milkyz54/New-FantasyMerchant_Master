using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private static Sprite mapArt;

        private void TileMap()
        {
            var stock=book.Visit.Stock;
            if(!stock.Assembled && (!world.Inside || stock.Tiles!=6)) return;
            Clear();
            if(!stock.Assembled)
            {
                int have=WagonStock.Count("AurethianTile");
                At(Icon(page,"Tile",WorldArt.Get("i_AurethianTile")),80,53,280,280);
                At(Label(page,"Set",GameLanguage.Say("Tile collection")+"   "+have+" / 6",38,Ink),455,104,812,95);
                ActionAt("Assemble",GameLanguage.Say("Place")+"  ×6",560,402,700,()=>
                {
                    var trade=new ThirdTrade();
                    if(!world.Inside || !trade.Commit(world,book,()=>book.Visit.Stock.Assemble() &&
                        trade.Bag.Remove("AurethianTile",6))) return;
                    SoundHost.Noise("debt_bell",.6f);
                    TileMap();
                },Skin.Gold).interactable=have>=6;
            }
            else
            {
                if(!mapArt)
                {
                    var art=Resources.Load<Texture2D>("PixelArt/AurethiaMap");
                    mapArt=Sprite.Create(art,new Rect(0,0,art.width,art.height),new Vector2(.5f,.5f));
                }
                At(Icon(page,"Aurethia",mapArt),0,0,690,384);
                At(Label(page,"OldCity","Aurethia",43,InkGold),725,30,536,78);
                At(Label(page,"Memory","A name is a very small house. I live in it.",31,Ink),725,115,543,170);
                At(Label(page,"Limit","Old Bao   10 → 12",32,InkGold),725,288,543,74);
            }
            SealBack(Orders);
        }
    }
}
