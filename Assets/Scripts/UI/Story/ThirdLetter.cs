using System.Collections;
using System.Linq;
using FantasyMerchant.Story;
using FantasyMerchant.NPC;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private bool silent;
        private static readonly string[] Neighbours={"niko","puri","marisa","marin","namisa","ayumi","astra","rawin","set","mawinie"};
        private int FriendCount()
        {
            var system=NPCRelationshipSystem.Instance;
            return (system?Neighbours.Count(id=>system.GetRedHearts(id)>=5):0)
                + FarlightVisit.Friends.Count(i=>book.Visit.Points(i)>=50);
        }

        private void LetterPage()
        {
            Clear();
            int count=FriendCount();
            var t=book.Third;
            Line(0,"The Unsent Letter");
            Line(1,"Friends with five hearts");
            Line(2,count+" / 4      •      "+(t.Points>=3?"Nerissa":"???")+"   "+t.Points+" / 6");
            for(int i=1;i<=t.Tales;i++)
            {
                int n=i;
                ActionAt("Story"+n,"~ "+n,(n-1)*216,261,204,()=>Tale(n),Skin.Blue);
            }
            ActionAt("Back","Back",0,397,309,()=>ShowTab(1),Skin.Blue);
            if(t.Reflection) ActionAt("City","Aurethia",333,397,340,()=>CityMemory(),Skin.Plum);
            ActionAt("Unseal","The Unsent Letter",700,397,580,()=>
            {
                if(!book.HasPage(3) && !new ThirdTrade().Commit(world,book,()=>t.OpenLetter(book,FriendCount(),world.Day))) return;
                SceneArt("thirdLetter","Postmark","I came home on Tuesday. I washed your cup. I nearly put it back on the high shelf.");
                SoundHost.Noise("paper");
                ActionAt("Next","...",406,398,490,()=>
                {
                    SceneArt("thirdLetter","The Unsent Letter","I am sorry for the way I...");
                    ActionAt("Next","...",406,398,490,()=>StoryCard(9));
                });
            },Skin.Gold).interactable=book.HasPage(3)||count>=4&&t.Points>=6;
        }

        private void CityMemory()
        {
            SceneArt("thirdCity","Aurethia","A name is a very small house. I live in it.");
            ActionAt("Back","Back",430,398,430,LetterPage,Skin.Blue);
        }

        private void ReleaseSilence()
        {
            if(!silent) return;
            silent=false;
            SoundHost.Hush(1f,0);
            StopAllCoroutines();
        }

        private void FinishTaps()
        {
            if(!book.Third.Tapped && !new ThirdTrade().Commit(world,book,()=>{book.Third.Finish();return true;})) return;
            if(Account.Closed&&!Account.Face&&book.Solved(5)&&world.FairOpen){RevealEnd(true);return;}
            ShowTab(3);
        }

        private void TwoTaps()
        {
            Clear();
            silent=true;
            SoundHost.Hush(.5f,11);
            At(Icon(page,"Seller",WorldArt.Get("fairStand8")),56,0,334,374);
            At(Icon(page,"Companion",DebtPictures.Get(4)),465,65,253,164);
            var hand=Icon(page,"Hand",WorldArt.Get("thirdHand"));
            At(hand,244,199,74,74);
            var scale=Icon(page,"Scales",WorldArt.Get("barterScale"));
            At(scale,655,64,320,238);
            ActionAt("Skip","Skip",932,402,350,FinishTaps,Skin.Blue);
            StartCoroutine(Knocks(scale.rectTransform,hand.rectTransform));
        }

        private IEnumerator Knocks(RectTransform scale,RectTransform hand)
        {
            Vector2 start=scale.anchoredPosition,rest=hand.anchoredPosition;
            for(float time=0;time<2;time+=Time.unscaledDeltaTime)
            {
                hand.anchoredPosition=rest+Vector2.up*25*Mathf.SmoothStep(0,1,time);
                scale.anchoredPosition=start+Vector2.right*140*Mathf.SmoothStep(0,1,time*.5f);
                yield return null;
            }
            bool pressed=false;
            var tap=ActionAt("Tap","Tap twice.",377,303,392,()=>pressed=true,Skin.Gold);
            while(!pressed)
            {
                if(ShortcutKeys.Down(KeyCode.E)) pressed=true;
                SoundHost.Hush(.5f,9);
                yield return null;
            }
            tap.gameObject.SetActive(false);
            hand.anchoredPosition=rest;
            At(Label(page,"Taps","Tap twice.",37,Ink),415,300,540,85);
            SoundHost.Hush(.5f,8);
            for(int i=0;i<2;i++)
            {
                SoundHost.Noise("plum_block");
                At(Box(page,"Knock"+i,InkGold),700+51*i,329,30,24);
                scale.anchoredPosition+=Vector2.down*12;
                yield return new WaitForSecondsRealtime(.10f);
                scale.anchoredPosition+=Vector2.up*12;
                yield return new WaitForSecondsRealtime(.32f);
            }
            yield return new WaitForSecondsRealtime(4.16f);
            page.Find("Companion").gameObject.SetActive(false);
            var bell=Icon(page,"Bell",WorldArt.Get("thirdHalf"));
            At(bell,400,32,335,244);
            if(book.Has(DebtClue.Bell))
            {
                yield return new WaitForSecondsRealtime(.4f);
                bell.sprite=WorldArt.Get("thirdBell");
                SoundHost.Noise("debt_bell");
                yield return new WaitForSecondsRealtime(2.6f);
            }
            else yield return new WaitForSecondsRealtime(3f);
            FinishTaps();
        }
    }
}
