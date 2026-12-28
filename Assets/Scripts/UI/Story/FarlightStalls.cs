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

        private static Sprite Portrait(int i)
        {
            if(!locals[i]) locals[i]=new PlumPainter(32,40).Person(i);
            return locals[i];
        }

        private void Square()
        {
            ResetPage();
            moving=true;
            At(Frame(overlay,"Nameplate",Skin.Night),510,17,900,91);
            At(Label(overlay,"Town","Plumhollow  /  Farlight Market",38,Cream,TextAnchor.MiddleCenter),520,17,880,87);
            timeLabel=Label(overlay,"Time",clock.CurrentHour+":00",40,Cream,TextAnchor.MiddleCenter);
            At(timeLabel,10,18,285,78);
            for(int i=0;i<8;i++)
            {
                int id=i;
                int x=i<4 ? (62+i*118)*4 : i==7 ? 151 : (89+(i-4)*141)*4;
                int y=i<4 ? 501 : i==7 ? 733 : 810;
                At(Icon(overlay,"Portrait"+i,Portrait(i)),x-74,y-144,148,185);
                PressAt("Meet"+i,People[i],x-132,y+40,264,75,()=>Talk(id),id==7?Skin.Plum:Skin.Wood);
            }
            At(Icon(overlay,"HomeCoach",DebtPictures.Get(4)),1610,742,284,179);
            PressAt("Home","Return home",1570,928,310,94,()=>Launch(true),Skin.Green);
        }

        private void Dialog(int id)
        {
            ResetPage();
            Stretch(Box(overlay,"Shade",Dim).rectTransform);
            At(Frame(overlay,"Window",Skin.Window),187,106,1546,866);
            At(Icon(overlay,"Portrait",Portrait(id)),250,298,350,437);
            At(Label(overlay,"Name",People[id],43,Ink,TextAnchor.MiddleCenter),218,749,421,81);
            At(Label(overlay,"Line",Lines[id],34,Ink,TextAnchor.MiddleCenter),600,151,1040,137);
            At(Label(overlay,"Gold",cash.Gold+" G",32,Ink,TextAnchor.MiddleCenter),220,170,373,82);
            PressAt("Square","Back",270,841,314,80,Square,Skin.Blue);
        }

        private void Talk(int id)
        {
            Visit.Greet(id);
            Dialog(id);
            if(id==0)
            {
                At(Label(overlay,"Budget","Old Bao   "+Visit.Purse+" G",31,Ink,TextAnchor.MiddleCenter),620,282,1020,80);
                for(int i=0;i<5;i++)
                {
                    int row=i;
                    string item=Visit.Request(row);
                    int quote=Visit.Quote(row,1);
                    At(Label(overlay,"Item"+i,ItemDatabase.GetItemDisplayName(item),31,Ink),640,361+i*108,472,82);
                    At(Label(overlay,"Count"+i,WagonStock.Count(item)+" / "+Visit.Left(i),29,Ink),1112,361+i*108,175,82);
                    PressAt("Sell"+i,"+ "+quote+" G",1300,361+i*108,315,85,()=>ConfirmSale(row,quote),Skin.Green)
                        .interactable=quote>0 && WagonStock.Count(item)>0 && cash.Gold<=1000000000-quote;
                }
            }
            else if(id is 1 or 2 or 4 or 5) Products(id);
            else if(id==3)
            {
                At(Label(overlay,"Stock","Gold Bait",39,Ink,TextAnchor.MiddleCenter),650,360,945,110);
                PressAt("BuyBait","- 34 G   x 1",835,552,575,100,BuyBait,Skin.Green)
                    .interactable=cash.Gold>=34 && Visit.BaitLeft>0 && WagonStock.Count("NolandBaitGold")<int.MaxValue;
                At(Label(overlay,"Left",Visit.BaitLeft+" / 20",29,Ink,TextAnchor.MiddleCenter),650,459,945,88);
                Products(3);
            }
            else if(id==6)
            {
                var hero=HouseInteriorActivePlayerResolver.Resolve();
                At(Label(overlay,"Rice","Plum Rice Bowl",39,Ink,TextAnchor.MiddleCenter),650,360,945,110);
                PressAt("RiceBowl","- 40 G   /   +40 STA",835,525,575,104,()=>
                {
                    if(Visit.Ate || !hero || hero.CurrentStamina>=hero.MaxStamina || cash.Gold<40 ||
                        !cash.TryRecordExpense("Plum Rice Bowl",40)) return;
                    Visit.Eat();
                    hero.RestoreStamina(40);
                    world.Save();
                    SoundHost.Noise("coins_out",.65f);
                    Talk(6);
                },Skin.Green).interactable=!Visit.Ate && hero && hero.CurrentStamina<hero.MaxStamina && cash.Gold>=40;
                PressAt("Road","How far does the road go?",691,712,869,100,()=>
                {
                    Dialog(6);
                    At(Label(overlay,"Answer","Would you mind taking three steps and telling me?",38,Ink,TextAnchor.MiddleCenter),610,384,1030,212);
                    PressAt("ThreeSteps","...",920,660,330,86,()=>StartCoroutine(ThreeSteps()),Skin.Plum);
                },Skin.Blue);
            }
            else
            {
                At(Icon(overlay,"Light",Picture("lantern-0")),970,378,280,310);
            }
        }

        private System.Collections.IEnumerator ThreeSteps()
        {
            ResetPage();
            var steps=At(Icon(overlay,"Steps",rider),1490,746,140,175);
            for(int i=0;i<3;i++)
            {
                steps.anchoredPosition=new Vector2(1540+i*125,-746);
                SoundHost.Noise("step_stone",.65f);
                yield return new WaitForSecondsRealtime(.38f);
            }
            steps.anchoredPosition=new Vector2(24,-746);
            SoundHost.Noise("tick",.43f);
            yield return new WaitForSecondsRealtime(.95f);
            Square();
        }

        private void ConfirmSale(int row,int price)
        {
            Dialog(0);
            string item=Visit.Request(row);
            At(Label(overlay,"Goods",ItemDatabase.GetItemDisplayName(item)+"  x 1",42,Ink,TextAnchor.MiddleCenter),630,362,953,132);
            PressAt("ConfirmSale","+ "+price+" G",790,520,637,103,()=>
            {
                using var stock=new WagonStock();
                if(price<=0 || Visit.Quote(row,1)!=price || cash.Gold>1000000000-price || !stock.Remove(item,1)) return;
                if(!stock.Commit(Visit.Sell(row,1,price))) return;
                cash.RecordIncome("Jade Abacus",price);
                world.Save();
                SoundHost.Noise("coins_in",.66f);
                Talk(0);
            },Skin.Green);
            PressAt("Cancel","Back",790,655,637,100,()=>Talk(0),Skin.Blue);
        }

        private void BuyBait()
        {
            using var stock=new WagonStock();
            if(Visit.BaitLeft<=0 || cash.Gold<34 || WagonStock.Count("NolandBaitGold")==int.MaxValue ||
                !stock.Give("NolandBaitGold") || !stock.Commit(cash.TryRecordExpense("Teacup Tackle",34))) return;
            Visit.BuyBait();
            world.Save();
            SoundHost.Noise("coins_out",.65f);
            Talk(3);
        }
    }
}
