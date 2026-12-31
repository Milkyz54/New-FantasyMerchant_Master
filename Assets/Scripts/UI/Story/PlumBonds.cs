using System;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Story;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    internal static class PlumBonds
    {
        internal static string[] Items(int id)=>ItemDatabase.GetAllItemEntriesSnapshot()
            .Where(e=>e!=null && !string.IsNullOrEmpty(e.id) &&
                (e.sellPrice>0 || e.id=="Moonflower") && e.category!="equipment" && e.category!="tool" &&
                WagonStock.Count(e.id)>0)
            .OrderByDescending(e=>FarlightVisit.GiftValue(id,e.id,false)).Select(e=>e.id).ToArray();

        internal static bool Send(DebtOpening world,DebtJournal book,int id,string key,bool post)
        {
            var trade=new ThirdTrade();
            return trade.Commit(world,book,()=>(!post || world.AtWagon) &&
                book.Visit.Gift(id,key,world.Day,post) && trade.Bag.Remove(key,1));
        }
    }

    public sealed partial class DebtJournalPanel
    {
        private void Post()
        {
            Clear();
            for(int i=0;i<4;i++)
            {
                int id=FarlightVisit.Friends[i];
                ActionAt("Post"+id,FarlightScene.People[id]+"    "+book.Visit.Points(id)+" / 100",
                    240,i*96,830,()=>Parcel(id,0)).interactable=book.Visit.CanGive(id,world.Day,true);
            }
            ActionAt("Back","Back",400,409,480,Wagon,Skin.Blue);
        }

        private void Parcel(int id,int start)
        {
            Clear();
            var keys=PlumBonds.Items(id);
            for(int i=start;i<Math.Min(keys.Length,start+8);i++)
            {
                var key=keys[i];
                ActionAt("SendGift"+i,ItemDatabase.GetItemDisplayName(key),(i-start)%2*650,(i-start)/2*97,632,()=>
                {
                    Clear();
                    Line(0,FarlightScene.People[id]);
                    Line(1,ItemDatabase.GetItemDisplayName(key)+" x1");
                    Line(2,"+"+FarlightVisit.GiftValue(id,key,true));
                    ActionAt("Cancel","Cancel",0,397,600,Post,Skin.Blue);
                    ActionAt("ConfirmPost","Confirm",685,397,590,()=>
                    {
                        if(PlumBonds.Send(world,book,id,key,true)) Post();
                    });
                });
            }
            ActionAt("Back","Back",0,404,512,Post,Skin.Blue);
            if(keys.Length>8) ActionAt("More","...",689,404,578,()=>Parcel(id,start+8>=keys.Length?0:start+8));
        }
    }

    public sealed partial class FarlightScene
    {
        private static readonly string[] HeartLines={
            "Do not look for mine. It is rude to stare at a gap.",
            "This one belongs to a man with a kitten. Touch it.",
            "I cannot cast one. So I painted it.",
            "It is so loud. How do you sleep out there?",
            "I always turn around first. I never tried the next step.",
            "He told me I had signed. He wanted me to stay.",
            "Patience. He can hear you wanting.",
            "I sell hooks for something I have never met.",
            "Grandmother cut it off. She said the river might come back scared.",
            "Do you always tap the cup twice?",
            "Would you have sold it, with winter at the door?",
            "He misses you."
        };
        private void Bond(int id)
        {
            Dialog(id,true);
            At(Label(overlay,"Hearts",Visit.Points(id)+" / 100",38,InkGold),645,260,270,81);
            for(int i=0;i<10;i++)
            {
                At(Frame(overlay,"Enamel"+i,i*10+10<=Visit.Points(id)?Skin.Gold:Skin.Well),935+i*68,271,59,50);
                if(Visit.Points(id)>=i*10+10) At(Label(overlay,"Lit",(i+1).ToString(),28,Ink,TextAnchor.MiddleCenter),935+i*68,271,59,50);
            }
            PressAt("Gift","Gift",627,350,1005,92,()=>PickGift(id,0),Skin.Green)
                .interactable=Visit.CanGive(id,world.Day,false);
            for(int i=0;i<3;i++)
            {
                int stage=i;
                PressAt("Heart"+i,new[]{"2","5","8"}[i]+"   /   10",627+i*340,468,326,93,()=>Heart(id,stage),Skin.Plum)
                    .interactable=Visit.Seen(id,i) || Visit.NextStory(id)==i;
            }
            if(id==4 && book.HasPage(3))
                PressAt("InspectLamp","Warm Lantern",627,600,1005,95,()=>Heart(4,-1),Skin.Gold);
            if(id==6 && book.HasPage(3))
                PressAt("Reflection","...",627,600,1005,95,()=>{ SoundHost.Noise("debt_spoon"); TeaReflection(); },Skin.Gold);
            if(id==3 && Visit.Rewarded(id))
                PressAt("FreeLure",ItemDatabase.GetItemDisplayName("TideLure"),627,600,1005,95,()=>
                {
                    var trade=new ThirdTrade();
                    if(trade.Commit(world,book,()=>book.Third.Lure(Visit.Trips) && trade.Bag.Give("TideLure"))) Talk(id);
                });
            if(id==6 && Visit.Rewarded(id))
            {
                var preview=book.Wagon.Copy();
                string news="";
                for(int d=world.Day+1,n=0;d<=world.Day+45 && n<2;d++)
                {
                    preview.ObserveMorning(d,book);
                    if(preview.Arrives(d)){ news+="  #"+d; n++; }
                }
                At(Label(overlay,"Rumours","Nightpaw   "+news,30,Ink),650,712,950,86);
            }
            PressAt("Shop","Shop",620,842,485,80,()=>Talk(id),Skin.Blue);
        }

        private void PickGift(int id,int start)
        {
            Dialog(id,true);
            var items=PlumBonds.Items(id);
            for(int i=start;i<Math.Min(start+10,items.Length);i++)
            {
                string key=items[i];
                int value=FarlightVisit.GiftValue(id,key,false);
                string label=ItemDatabase.GetItemDisplayName(key)+"   "+(value>0?"+":"")+value;
                PressAt("GiftItem"+i,label,622+(i-start)%2*522,249+(i-start)/2*111,510,92,()=>
                {
                    Dialog(id,true);
                    At(Label(overlay,"Gift",label+"   x1",38,Ink),665,353,975,185);
                    PressAt("Cancel","Cancel",634,654,431,94,()=>Bond(id),Skin.Blue);
                    PressAt("GiveGift","Confirm",1093,654,552,94,()=>
                    {
                        if(PlumBonds.Send(world,book,id,key,false)) Bond(id);
                    },Skin.Green);
                });
            }
            PressAt("Back","Back",631,837,460,80,()=>Bond(id),Skin.Blue);
            if(items.Length>10) PressAt("More","...",1131,837,490,80,()=>PickGift(id,start+10>=items.Length?0:start+10));
        }

        private void Heart(int id,int stage)
        {
            bool lamp=id==4 && (stage==1 || stage<0);
            if(stage<0 && (!lamp || !book.HasPage(3))) return;
            if(stage>=0 && !Visit.Seen(id,stage) || lamp && !book.Has(DebtClue.Lantern))
            {
                var trade=new ThirdTrade();
                if(!trade.Commit(world,book,()=>
                {
                    if(stage>=0 && !Visit.Seen(id,stage) && !Visit.Remember(id,stage)) return false;
                    if(lamp) book.Collect(DebtClue.Lantern,world.Day);
                    return !(id==4 && stage==2) || trade.Furniture("TWIN_01");
                })) return;
            }
            if(id==7 && stage==2 && Road.Available(book,PlumBeat.Jun))
            {
                InspectRoad(PlumBeat.Jun);
                return;
            }
            int index=Array.IndexOf(FarlightVisit.Friends,id)*3+Math.Max(0,stage);
            Dialog(id,true);
            At(Icon(overlay,"Memory",WorldArt.Get("heartScene"+(stage<0?1:index))),634,245,1004,409);
            At(Label(overlay,"Story",stage<0?"A lantern cools when its keeper dies.":HeartLines[index],32,Ink,TextAnchor.MiddleCenter),640,659,997,157);
            SoundHost.Noise(new[]{"plum_eaves","debt_water","keepsake_3","paper"}[index/3],.62f);
            PressAt("Back","Back",641,844,520,79,()=>Bond(id),Skin.Blue);
        }

        private void DrawTea()
        {
            var tea=Icon(overlay,"Tea",MirrorPlates.Get(3,0));
            At(tea,708,247,858,315);
            StartCoroutine(MirrorPlates.Move(tea,3,-1));
        }

        private void TeaReflection()
        {
            Dialog(6,true);
            int reply=book.Third.ReflectionChoice;
            string[] answers={"A letter. Ask when it was written.","No.","I cannot. I can leave a great deal out.","I used to like the sound of a page turning."};
            DrawTea();
            if(reply==0 || book.ExtraQuestion)
            {
                string[] questions={book.Solved(4)?"Is he dead?":"What did he leave?","Are you lying?","Do you enjoy this?"};
                for(int i=0;i<3;i++)
                {
                    int choice=i==0?(book.Solved(4)?2:1):i+2;
                    PressAt("Ask"+i,questions[i],636,566+96*i,1004,87,()=>
                    {
                        var trade=new ThirdTrade();
                        if (!trade.Commit(world,book,()=>book.AskMirror(3,choice<=2?0:choice-2))) return;
                        Dialog(6,true);
                        DrawTea();
                        At(Label(overlay,"Answer",answers[choice-1],37,Ink,TextAnchor.MiddleCenter),630,581,1014,217);
                        PressAt("Back","Back",641,859,510,76,()=>Bond(6),Skin.Blue);
                    }).interactable=book.MayAsk(3,i);
                }
            }
            else At(Label(overlay,"Answer",answers[reply-1],37,Ink,TextAnchor.MiddleCenter),630,581,1014,217);
            PressAt("Back","Back",641,859,510,76,()=>Bond(6),Skin.Blue);
        }
    }
}
