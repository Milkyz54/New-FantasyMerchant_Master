using System;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    // One set of cards and retry rules for the home journal and the market.
    internal sealed class PlumInvestigation
    {
        private readonly DebtOpening world;
        private readonly DebtJournal book;
        private readonly RectTransform page;
        private readonly Action close;
        private PlumRoad Road=>book.Road;
        private int question,left,right;
        internal static readonly string[] Cards={"","The Last Lantern","The Black Seal","The Missing Road","The Blank Contract","Road Pledge Receipt"};
        internal static readonly string[] Inspect={"","Warm glass. The wick has never burned.",
            "The same seal as the black ledger. Every door.","The map shows a road. Your feet do not agree.",
            "A seal is waiting. The line is empty.","ITEM: ONE ROAD. HELD AS PLEDGE. RETURNED WHEN THE ACCOUNT CLOSES."};
        private static readonly string[] Topics={"","The Square","The Road","Jun"};
        private static readonly string[] Questions={"","Why does the walk end at the square?","Where is the road now?","Why does Jun not come round again?"};
        private static readonly string[] Hints={"","Compare the mark with the light.","A pledge is not the same as a payment.","Every door has a seal. Does every person have a signature?"};
        private static readonly string[][] Options={null,
            new[]{"Fog","A guard","One contract holds the road","A broken lantern"},
            new[]{"Held as a pledge","Under the lake","Never built","Sold to Bao"},
            new[]{"He is faster","His line is empty","He owns a lantern","Bao paid for him"}};

        internal PlumInvestigation(DebtOpening source,DebtJournal journal,RectTransform root,Action exit)
        {
            world=source; book=journal; page=root; close=exit;
        }

        private void Clear()
        {
            foreach(Transform child in page)
            {
                child.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }

        private void TextAt(string id,string text,int y,int height=64,int width=1290)
        {
            At(Label(page,id,text,30,Ink,TextAnchor.MiddleCenter),0,y,width,height);
        }

        private Button Add(string id,string text,int x,int y,int width,Action run,Skin skin=Skin.Wood)
        {
            var button=Press(page,id,text,skin,26);
            At(button,x,y,width,73);
            button.onClick.AddListener(()=>
            {
                if(button && button.isActiveAndEnabled && world && world.Book==book &&
                   !world.Danger && !ErrorModalController.IsVisible) run();
            });
            return button;
        }

        private string Guide()
        {
            if(!Road.Exploring) return Road.Seen(PlumBeat.Tea)?"Walk east past the last red lantern.":"Accept tea at Madam Cha's blue teahouse.";
            if(!Road.AllShops)
                for(int i=0;i<7;i++)
                    if(!Road.Observed(i)) return "Look around each shop. Try "+FarlightScene.People[i]+" next.";
            if(!book.HasPage(2)) return "Close ledger page 2 to read the seals.";
            if(!Road.Evidence(1)) return "Inspect the last lantern east of the teahouse.";
            if(!Road.Evidence(2)) return "Inspect a black seal at a house or shop.";
            if(!Road.Solved(1)) return "Compare two clues about the square.";
            if(!book.HasPage(3)) return "Close ledger page 3, then visit Madam Cha.";
            if(!Road.Evidence(3)) return "Ask Madam Cha for a map.";
            if(!Road.Evidence(4)) return "Look beneath Bao's abacus, or speak with Jun at eight hearts.";
            if(!Road.Evidence(5)) return "Look beneath the tea tray.";
            if(!Road.Solved(2) || !Road.Solved(3)) return "Solve the two remaining Road Questions.";
            if(!Road.Complete) return "Meet Jun in Farlight Square.";
            return Road.Settled?"The road remembers.":"The account is still open.";
        }

        internal void Show()
        {
            Clear();
            question=left=right=0;
            TextAt("RoadTitle","Plumhollow   /   Road Questions",0);
            TextAt("Guide",Guide(),64,82);
            for(int i=1;i<=5;i++)
            {
                int id=i;
                Add("PH"+i,Road.Evidence(i)?Cards[i]:"---",(i-1)*260,155,248,()=>Card(id)).interactable=Road.Evidence(i);
            }
            for(int i=1;i<=3;i++)
            {
                int q=i;
                Add("PQ"+i,Road.Solved(i)?GameLanguage.Say(Topics[i])+"    "+GameLanguage.Say("Solved"):Topics[i],(i-1)*435,245,418,()=>Ask(q),Skin.Plum)
                    .interactable=Road.Ready(i) && !Road.Solved(i);
            }
            if(Road.Complete && Road.Settled)
                At(Icon(page,"LanternRoad",WorldArt.Get(Road.Ending==RoadEnding.Sign?"plumPath1":"plumPath0")),405,322,490,177);
            else if(Road.Complete) TextAt("Prize","Last Lantern",360);
            if(Road.Settled) TextAt("RoadDay",Road.Open(world.Day)?"Road open":"Opens on day "+Road.NextOpening(world.Day),357,88,396);
            Add("CloseRoad","Back",1014,402,272,close,Skin.Blue);
        }

        private void Card(int id)
        {
            Clear();
            TextAt("Title",Cards[id],20);
            TextAt("Inspect",Inspect[id],112,170);
            Add("Return","Back",460,390,380,Show,Skin.Blue);
        }

        private void Ask(int q)
        {
            Clear();
            question=q;
            TextAt("Prompt",Questions[q],0);
            for(int i=1;i<=5;i++)
            {
                int id=i;
                Add("Card"+i,Road.Evidence(i)?Cards[i]:"---",(i-1)*260,69,248,()=>Pick(id),
                    left==i || right==i ? Skin.Gold : Skin.Wood).interactable=Road.Evidence(i);
                if(Road.Errors(q)>=3 && PlumRoad.FirstCard(q)==i)
                    At(Box(page,"Underline",Ink),(i-1)*260+12,144,224,4);
            }
            bool wait=Road.Wait(q,world.Day);
            for(int i=0;i<4;i++)
            {
                int answer=i;
                Add("Answer"+i,Options[q][i],i%2*650,163+i/2*84,634,()=>Answer(answer),Skin.Blue)
                    .interactable=!wait && left!=0 && right!=0;
            }
            TextAt("ClueHint",Road.Errors(q)>0?Hints[q]:"Select two cards, then choose an answer.",329,82);
            if(wait) TextAt("TryLater","Try again tomorrow.",412,70,800);
            Add("RoadBack","Back",1000,416,282,Show);
        }

        private void Pick(int id)
        {
            if(left==id) left=0;
            else if(right==id) right=0;
            else if(left==0) left=id;
            else right=id;
            Ask(question);
        }

        private void Answer(int choice)
        {
            var result=DebtAnswer.Unavailable;
            if(!new ThirdTrade().Commit(world,book,()=>
            {
                result=Road.Answer(question,left,right,choice,world.Day);
                return result==DebtAnswer.Incorrect || result==DebtAnswer.Solved;
            })) return;
            if(result==DebtAnswer.Solved) Show(); else Ask(question);
        }
    }
}
