using System;
using FantasyMerchant.Economy;
using FantasyMerchant.House;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        internal static readonly string[] People={"Old Bao","Auntie Hua","Grandpa Dou","Yu Shan","Lian","Master Gu","Madam Cha","Jun"};
        private static readonly string[] Lines={
            "Nothing comes in here. So I pay.",
            "That road? Here, taste this. Now what were we talking about?",
            "I planted a tree past the last lamp. It grew beside my door.",
            "I know the lake by heart. I have never seen it.",
            "Each evening we hang one more lantern.",
            "This tile shows a gate. The next tile shows the same gate.",
            "Would you like a cup for the road?",
            "If you see the lake, will you draw it for me?"
        };
        private Text timeLabel;

        private void ResetPage()
        {
            if(town && !held) { MenuPause.Hold(); held=true; }
            moving=false;
            if(overlay) { overlay.gameObject.SetActive(false); Destroy(overlay.gameObject); }
            overlay=Node(stage,"Page");
            Stretch(overlay);
        }

        private Button PressAt(string id,string words,int x,int y,int w,int h,Action action,Skin skin=Skin.Wood)
        {
            var b=Press(overlay,id,words,skin,30);
            b.navigation=new Navigation{mode=Navigation.Mode.None};
            At(b,x,y,w,h);
            b.onClick.AddListener(() =>
            {
                if(b && b.isActiveAndEnabled && b.IsInteractable() && world && world.Book==book && !world.Danger &&
                    !ErrorModalController.IsVisible) action();
            });
            return b;
        }

        internal static Sprite WitnessPortrait(string id)
        {
            // The ledger persists the old plumN identifier, even when the art changes.
            if(id.Length==5 && id.StartsWith("plum",System.StringComparison.Ordinal) && id[4]>='0' && id[4]<='7')
                return Portrait(id[4]-'0');
            return FantasyMerchant.World.WorldArt.Get("npc_"+id+"-0");
        }

        internal static Sprite Portrait(int i)
        {
            if(!locals[i]) locals[i]=FantasyMerchant.Plumhollow.PlumArt.Get("hf_"+FantasyMerchant.Plumhollow.PlumFolk.All[i].Id);
            return locals[i];
        }

        private void Square() => Explore();

        private void Dialog(int id,bool friendship=false)
        {
            ResetPage();
            Stretch(Box(overlay,"Shade",Dim).rectTransform);
            Lacquer(overlay,194,110,1532,860);
            var sheet=Frame(overlay,"Window",Skin.Window);
            At(sheet,194,110,1532,860);
            PixelUiDrag.Hang(sheet,overlay,true);
            Header(id,friendship);
            PressAt("Square",friendship?"Close":"Back",270,841,314,80,Square,Skin.Blue);
        }

        private void Talk(int id)
        {
            bool stranger=id==7 && !Visit.Met(7);
            if(!Visit.Greeted(id))
            {
                var receipt=new ThirdTrade();
                if(!receipt.Commit(world,book,()=>{Visit.Greet(id);return true;})) return;
            }
            if(stranger) { OtherShore(()=>Talk(7)); return; }
            Dialog(id);
            if(FarlightVisit.Friend(id))
                PressAt("Bond","Friendship",610,844,450,82,()=>Bond(id),Skin.Plum);
            if(id==0)
            {
                Columns(true);
                string news=City.CityRepute.News("    ");
                At(Label(overlay,"Budget","Old Bao   "+Visit.Purse+" G"+(news.Length>0?"        "+news:""),28,Ink,TextAnchor.MiddleCenter),630,857,1015,75);
                for(int i=0;i<5;i++)
                {
                    int row=i;
                    string item=Visit.Request(row);
                    int quote=Visit.Quote(row,1);
                    int y=310+i*107;
                    Row(i,y);
                    At(Icon(overlay,"Product"+i,FantasyMerchant.World.WorldArt.Get("i_"+item)),623,y+9,65,70);
                    At(Label(overlay,"Item"+i,ItemDatabase.GetItemDisplayName(item),28,Ink),706,y,280,90);
                    At(Label(overlay,"Owned"+i,WagonStock.Count(item).ToString(),30,Ink,TextAnchor.MiddleCenter),983,y,127,90);
                    At(Label(overlay,"Count"+i,Visit.Left(i).ToString(),30,Ink,TextAnchor.MiddleCenter),1110,y,179,90);
                    PressAt("Sell"+i,quote>0?Cost("Sell",quote):"---",1300,y+5,357,79,()=>ConfirmSale(row,quote),Skin.Green)
                        .interactable=quote>0 && WagonStock.Count(item)>0 && cash.Gold<=1000000000-quote;
                }
            }
            else if(id is 1 or 2 or 4 or 5) Products(id);
            else if(id==3)
            {
                Products(3);
                Row(0,310);
                At(Icon(overlay,"Bait",FantasyMerchant.World.WorldArt.Get("i_NolandBaitGold")),625,319,70,70);
                At(Label(overlay,"Stock","Gold Bait",30,Ink),710,310,377,90);
                At(Label(overlay,"Left",Visit.BaitLeft.ToString(),30,Ink,TextAnchor.MiddleCenter),1110,310,179,90);
                PressAt("BuyBait",Visit.BaitLeft>0?Cost("Buy",Bait):"Sold out",1300,315,357,79,ReviewBait,Skin.Green)
                    .interactable=cash.Gold>=Bait && Visit.BaitLeft>0 && WagonStock.Count("NolandBaitGold")<int.MaxValue;
            }
            else if(id==6)
            {
                var hero=HouseInteriorActivePlayerResolver.Resolve();
                At(Label(overlay,"Rice","Plum Rice Bowl",39,Ink,TextAnchor.MiddleCenter),650,360,945,110);
                string meal=Visit.Ate?"Already eaten":!hero || hero.CurrentStamina>=hero.MaxStamina?"Stamina full":
                    cash.Gold<40?"Not enough gold":Cost("Eat",40);
                At(Label(overlay,"Benefit","40 G   /   +40 STA",33,InkGreen,TextAnchor.MiddleCenter),650,442,945,70);
                PressAt("RiceBowl",meal,835,525,575,104,()=>
                {
                    if(Visit.Ate || !hero || hero.CurrentStamina>=hero.MaxStamina || cash.Gold<40 ||
                        !cash.TryRecordExpense("Plum Rice Bowl",40)) return;
                    Visit.Eat();
                    hero.RestoreStamina(40);
                    world.Save();
                    SoundHost.Noise("coins_out",.65f);
                    Talk(6);
                },Skin.Green).interactable=!Visit.Ate && hero && hero.CurrentStamina<hero.MaxStamina && cash.Gold>=40;
                SnailTea();
                PressAt("Road",Road.Exploring?"Road Questions":"How far does the road go?",691,712,869,100,Tea,Skin.Blue);
            }
            else
            {
                At(Icon(overlay,"Light",Picture("lantern-0")),970,378,280,310);
                if(Road.Solved(2) && Road.Solved(3) && !Road.Complete)
                    PressAt("FinalReply","The road",642,699,447,104,Reply,Skin.Gold);
                if(Road.Available(book,PlumBeat.Jun))
                    PressAt("SeeContract","Blank contract",1120,699,505,104,()=>InspectRoad(PlumBeat.Jun),Skin.Plum);
            }
        }

        private void ConfirmSale(int row,int price)
        {
            Dialog(0);
            string item=Visit.Request(row);
            At(Label(overlay,"Goods",ItemDatabase.GetItemDisplayName(item)+"  x 1",42,Ink,TextAnchor.MiddleCenter),630,362,953,132);
            ChangeBalance(price);
            PressAt("ConfirmSale",Cost("Sell",price),790,520,637,103,()=>
            {
                using var stock=new WagonStock();
                if(price<=0 || Visit.Quote(row,1)!=price || cash.Gold>1000000000-price || !stock.Remove(item,1)) return;
                if(!stock.Commit(Visit.Sell(row,1,price))) return;
                cash.RecordIncome("Jade Abacus",price);
                MerchantExpSaleBridge.OnSaleGoldEarned(price);
                world.Save();
                SoundHost.Noise("coins_in",.66f);
                Talk(0);
            },Skin.Green);
            PressAt("Cancel","Cancel",790,795,637,100,()=>Talk(0),Skin.Blue);
        }

        private void BuyBait()
        {
            using var stock=new WagonStock();
            int price=Bait;
            if(Visit.BaitLeft<=0 || cash.Gold<price || WagonStock.Count("NolandBaitGold")==int.MaxValue ||
                !stock.Give("NolandBaitGold") || !stock.Commit(cash.TryRecordExpense("Teacup Tackle",price))) return;
            Visit.BuyBait();
            world.Save();
            SoundHost.Noise("coins_out",.65f);
            Talk(3);
        }
    }
}
