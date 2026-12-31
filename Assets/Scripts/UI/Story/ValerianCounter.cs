using FantasyMerchant.Story;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private FourthPage Seal=>book.Fourth;
        private bool CountHere=>world.AtDoor && Seal.Coming(world.Day) && world.Hour>=20 && world.Hour<23;
        private static readonly string[] NightLines={
            "I was very rich. I slept until noon.",
            "It was a beautiful pen. I have it still. I hate it.",
            "I supposed it was late.",
            "He gave me soup through the gap. Tomato.",
            "Nobody wicked was in the room. I have looked for one.",
            "Tell me it is still orange."};
        private static readonly string[] Fee={"TomatoSauce","Grape","Grape","","Tomato","TomatoSauce","CrimsonJuice"};
        private static readonly int[] Units={1,10,20,0,1,1,1};
        private static readonly string[] Offers={"Crimson Pact","Moon Cellar","Moon Cellar","Night Lesson","Tomato","Tomato Sauce","Crimson Grape Concentrate"};
        private void SealBack(System.Action back)=>ActionAt("Back","Back",0,403,335,back,Skin.Blue);
        private void CountArt(string art,string line,System.Action back)
        {
            SceneArt(art,"Valerian",line);
            SoundHost.Noise("paper",.52f);
            SealBack(back);
        }

        internal void CountMenu()
        {
            bool here=CountHere;
            bool invited=here && Seal.Invited(world.Day);
            SceneArt("sealDoor","Valerian",invited?(Seal.Points>=4?NightLines[3]:"Tomato juice. Please."):Seal.LetterAtDoor(world.Day)?"I knocked last night. I will return at eight.":"20:00 - 23:00");
            At(Label(page,"Trust",Seal.Points+" / 30",34,InkGold),-186,322,420,56);
            SealBack(()=>ShowTab(0));
            if(Seal.CanClaim(world.Day))
                ActionAt("Delivery","Crimson Grape Concentrate",355,400,534,Delivery).interactable=world.AtDoor;
            if(!invited)
            {
                ActionAt("Invite","Invite",905,400,380,()=>
                {
                    bool waiting=!book.HasPage(4);
                    if(!CountHere || !new ThirdTrade().Commit(world,book,()=>Seal.Invite(book,world.Day,world.Hour))) return;
                    SoundHost.Noise("seal_stamp");
                    if(waiting && book.HasPage(4)) CountArt("sealFile","The Empty Seal",CountMenu);
                    else CountMenu();
                },Skin.Gold).interactable=here;
                return;
            }
            ActionAt("Business","Trade",906,400,379,()=>Deals(false),Skin.Gold).interactable=Seal.Available(world.Day);
            ActionAt("Present","Gift",618,82,612,()=>Deals(true),Skin.Plum).interactable=Seal.CanGift(world.Day);
        }

        private void Deals(bool present)
        {
            Clear();
            for(int i=present?4:0;i<(present?7:4);i++)
            {
                int id=i;
                int y=(present?i-4:i)*98;
                int gain=id==4?1:id==5?4:8;
                string effect=present?"+"+gain:id==0?"ATK +30%   /   ×1.5":id==3?Seal.Lessons+" / 6   +2":
                    "×"+(10*id)+"   →   ×"+(2*id)+"   /   12 d";
                At(Label(page,"Details"+id,effect,30,Ink),744,y,530,84);
                ActionAt("Deal"+id,Offers[id],0,y,725,()=>ReviewDeal(id),Skin.Wood).interactable=
                    (id==3?Seal.Lessons<6:WagonStock.Count(Fee[id])>=Units[id]) &&
                    (id!=1 && id!=2 || Seal.Due==0 && (id==1||Seal.Points>=10));
            }
            SealBack(CountMenu);
            if(!present && Seal.Due>0) At(Label(page,"Due","#"+Seal.Due+"   ×"+Seal.Bottles,30,Ink),437,400,730,81);
        }

        private void ReviewDeal(int id)
        {
            Clear();
            Line(0,Offers[id]);
            if(id!=3) Line(1,FantasyMerchant.Economy.ItemDatabase.GetItemDisplayName(Fee[id])+"   ×"+Units[id]);
            Line(2,id==0?"Tomorrow only. Enemy attack +30%, drop chance ×1.5.":id==3?"Night Lesson":
                id>=4?"+"+(id==4?1:id==5?4:8):GameLanguage.Say("Crimson Grape Concentrate")+" ×"+(2*id)+"   #"+(world.Day+12));
            SealBack(()=>Deals(id>=4));
            ActionAt("Agree","Confirm",630,401,630,()=>
            {
                var t=new ThirdTrade();
                if(!CountHere || !t.Commit(world,book,()=>
                    (id>=4?Seal.Present(world.Day,id-4):Seal.Choose(world.Day,id))
                    && (id==3||t.Bag.Remove(Fee[id],Units[id])))) return;
                if(id==3) CountArt("lesson"+Seal.Lessons,NightLines[Seal.Lessons-1],Seal.Lessons==2?TwoSheets:CountMenu);
                else CountMenu();
            });
        }

        private void Delivery()
        {
            int n=Seal.Bottles;
            CountArt("sealCellar",GameLanguage.Say("Crimson Grape Concentrate")+" ×"+n,CountMenu);
            ActionAt("Take","Confirm",641,400,609,()=>
            {
                var t=new ThirdTrade();
                if(world.AtDoor && t.Commit(world,book,()=>
                {
                    if(n!=Seal.Bottles || !Seal.Claim(world.Day))return false;
                    for(int i=0;i<n;i++) if(!t.Bag.Deliver("CrimsonJuice")) return false;
                    return true;
                })) CountMenu();
                else if(!ErrorModalController.IsVisible) At(Label(page,"Full","Bag full!",30,Ink),625,283,636,72);
            });
        }
    }
}
