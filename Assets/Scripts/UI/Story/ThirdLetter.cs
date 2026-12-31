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
            Backdrop("table");
            var kitten=Icon(page,"Companion",NightpawWagon.Picture("n_cat"));
            At(kitten,980,-34,261,288);
            var hand=Icon(page,"Hand",MarketArt("hand"));
            At(hand,508,150,108,96);
            var scale=Icon(page,"Scales",MarketArt("small"));
            At(scale,560,36,180,210);
            ActionAt("Skip","Skip",1188,598,364,FinishTaps,Skin.Blue);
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
            var tap=ActionAt("Tap","Tap twice.",452,470,392,()=>pressed=true,Skin.Gold);
            while(!pressed)
            {
                if(ShortcutKeys.Down(KeyCode.E)) pressed=true;
                SoundHost.Hush(.5f,9);
                yield return null;
            }
            tap.gameObject.SetActive(false);
            hand.anchoredPosition=rest;
            At(Label(page,"Taps","Tap twice.",40,Cream,TextAnchor.MiddleCenter),378,470,540,85);
            SoundHost.Hush(.5f,8);
            for(int i=0;i<2;i++)
            {
                SoundHost.Noise("plum_block");
                At(Icon(page,"Knock"+i,MarketArt("knock")),590+66*i,392,54,54);
                scale.anchoredPosition+=Vector2.down*12;
                yield return new WaitForSecondsRealtime(.10f);
                scale.anchoredPosition+=Vector2.up*12;
                yield return new WaitForSecondsRealtime(.32f);
            }
            yield return new WaitForSecondsRealtime(4.16f);
            page.Find("Companion").gameObject.SetActive(false);
            var bell=Icon(page,"Bell",TaleArt.Get("thirdHalf"));
            At(bell,Stage.x,Stage.y,1920,1080);
            page.Find("Skip").SetAsLastSibling();
            if(book.Has(DebtClue.Bell))
            {
                yield return new WaitForSecondsRealtime(.4f);
                bell.sprite=TaleArt.Get("thirdBell");
                SoundHost.Noise("debt_bell");
                yield return new WaitForSecondsRealtime(2.6f);
            }
            else yield return new WaitForSecondsRealtime(3f);
            FinishTaps();
        }
    }
}
