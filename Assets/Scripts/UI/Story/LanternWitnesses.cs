using FantasyMerchant.Story;
using FantasyMerchant.NPC;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private static readonly string[] TownNames={"Niko","Namisa","Astra","Rawin","Set","Marisa"};
        private static readonly string[] Statements={
            "Grandma called him a doctor. He carried a case full of little brass weights.",
            "The cake was raw at the first bell. At the second, I could smell it burning.",
            "Two men on the bank. One shadow. I thought the other man was standing in it.",
            "The sunrise was white. I wrote it down. Here, take a look.",
            "Every fish turned toward the old road. Even the ones in the buckets.",
            "The lamps were not lit. They were lent."
        };
        private static readonly string[] Cards={"The Missing Minute","Barter Note","Due Date","The Last Trader","Warm Lantern","Postmark","The Weeping Clerk","First Signature"};
        private static readonly string[] Captions={
            "All clocks tested. No fault found. One minute charged to the next household.",
            "Received yesterday. Weighed again today.",
            "Payment overdue. The payer’s name is hidden under a drop of ink.",
            "The last trader left on the very day the debt fell due.",
            "A lantern cools when its keeper dies. This one is warm.",
            "Tuesday. After the day he disappeared.",
            "CO • A broken wing on his cuff."
        };
        private static readonly string[] Questions={"Who paid for the lamps?","What woke the dungeon?","Was he alive after the reported date?","Who is behind the mask?","Who is the Accountant?"};
        private static readonly string[] Hints={"Who could be billed without being there?","Put the two dates side by side.","A warm light is a belief. A dated letter is a second witness.","Read the last stroke of yellow and yesterday.","Match the broken wings."};
        private static readonly string[][] Choices={
            new[]{"The mayor","The lamp maker","People not yet born","The night watch"},
            new[]{"The debt fell due","The rain stopped","A trader dug too deep","A broken lamp"},
            new[]{"He drowned","He left before signing","He died here","He was alive after the reported date"},
            new[]{"Bao","Grandfather","Ape","The clerk"},
            new[]{"Valerian","Lich","The first clerk","The mayor"}
        };
        private string EvidenceName(int i)=>i<4?Names[i]:Cards[i-4];
        private static int Hearts(int i)=>NPCRelationshipSystem.Instance?
            NPCRelationshipSystem.Instance.GetRedHearts(TownNames[i].ToLowerInvariant()):0;

        private void Witnesses()
        {
            Clear();
            for(int i=0;i<6;i++)
            {
                int who=i,x=i%3*432,y=i/3*193;
                At(Icon(page,"Face"+i,WorldArt.Get("npc_"+TownNames[i].ToLowerInvariant()+"-0")),x+151,y,79,106);
                bool known=Fair.Heard(i);
                ActionAt("Witness"+i,TownNames[i]+(known?"   +":"   "+Hearts(i)+" / 2"),x+20,y+109,389,
                    ()=>Listen(who),known?Skin.Green:Skin.Wood).interactable=known || world.InTown && Hearts(i)>=2;
            }
            ActionAt("Back","Back",0,412,364,()=>ShowTab(1),Skin.Blue);
            if(book.Has(DebtClue.Minute)) ActionAt("Slip",Cards[0],758,412,530,()=>StoryCard(4),Skin.Gold);
        }

        private void Listen(int i)
        {
            bool known=Fair.Heard(i);
            if(!known)
            {
                var old=JsonUtility.ToJson(book);
                if(!world.InTown || !Fair.Listen(i,Hearts(i),book,world.Day)) return;
                if(!world.Save()){ JsonUtility.FromJsonOverwrite(old,book); return; }
            }
            Clear();
            At(Icon(page,"Witness",WorldArt.Get("npc_"+TownNames[i].ToLowerInvariant()+"-0")),36,67,205,276);
            At(Icon(page,"Memory",WorldArt.Get("fairMemory"+i)),318,0,372,186);
            At(Label(page,"Name",TownNames[i],37,InkGold),725,39,527,93);
            At(Label(page,"Said",known && i==3?"I got the morning right. Just not the day.":Statements[i],33,Ink),315,190,940,188);
            SoundHost.Noise("shop_bell",.45f,.72f);
            ActionAt("Back","Back",0,413,376,Witnesses,Skin.Blue);
            if(i==2 && !book.Has(DebtClue.Trader) && world.InTown)
                ActionAt("AskAstra",Cards[3],661,413,614,()=>
                {
                    string old=JsonUtility.ToJson(book);
                    if(!book.Collect(DebtClue.Trader,world.Day)) return;
                    if(world.Save()) StoryCard(7); else JsonUtility.FromJsonOverwrite(old,book);
                });
            else if(book.Has(DebtClue.Minute)) ActionAt("Slip",Cards[0],706,413,567,()=>StoryCard(4),Skin.Gold);
        }

        private void StoryCard(int id)
        {
            if(id<4){ Inspect(id); return; }
            Clear();
            string proof=id switch {4=>"postMinute",5=>"barterScale",6=>"postInk",7=>"postTrader",
                8=>"heartScene1",9=>"postStamp",10=>"postCuff",_=>"postDue"};
            At(Icon(page,"Proof",WorldArt.Get(proof)),0,23,487,337);
            if(id==5) At(Icon(page,"Script",WorldArt.Get("thirdYesterday")),90,360,306,103);
            At(Label(page,"Name",Cards[id-4],37,InkGold),538,14,731,101);
            At(Label(page,"Text",Captions[id-4],33,Ink),538,115,730,236);
            SoundHost.Noise("paper",.55f);
            ActionAt("Back","Back",423,410,442,()=>ShowTab(3),Skin.Blue);
        }

        private void Deduction(int q)
        {
            Clear();
            if(q==5 && !book.Has(DebtClue.Letter))
            {
                Line(1,"Check the chest inside your house.");
                ActionAt("Back","Back",400,410,490,()=>ShowTab(3),Skin.Blue);
                return;
            }
            if(q==6 && !book.Has(DebtClue.Clerk))
            {
                Line(1,"Nerissa"); Line(2,"Old Tale");
                SealBack(SealPage);return;
            }
            Line(0,Questions[q-2]);
            if(book.Solved(q))
            {
                Line(2,Choices[q-2][q==2?2:q==3?0:q==4?3:q==6?2:1]);
                if(q==6) ActionAt("Name","...",410,307,471,SpeakName,Skin.Gold);
                if(q==5 && book.Third.Tapped) ActionAt("Replay","Tap twice.",403,300,485,TwoTaps,Skin.Gold);
                ActionAt("Back","Back",400,410,490,()=>ShowTab(3),Skin.Blue);
                return;
            }
            for(int i=0;i<(q==6?12:q>=4?11:8);i++)
            {
                int n=i;
                var clue=(DebtClue)i;
                var button=ActionAt("Pick"+n,book.Has(clue)?EvidenceName(n):"?",i%4*325,83+i/4*86,319,()=>
                {
                    if(!pair.Remove(clue) && pair.Count<2) pair.Add(clue);
                    Deduction(q);
                },pair.Contains(clue)?Skin.Green:Skin.Wood);
                if(q>=4) At(button,i%4*325,79+i/4*59,319,55);
                button.interactable=book.Has(clue);
                if(book.Underline(q)==clue) At(Box(page,"Line",Ink),i%4*325+20,q>=4?132+i/4*59:161+i/4*86,271,4);
            }
            if(q==6 && pair.Contains(DebtClue.Signature) && pair.Contains(DebtClue.Clerk))
                At(Icon(page,"Fold",WorldArt.Get("sealFold")),500,257,280,53);
            else if(book.Mistakes(q)>0) At(Label(page,"Hint",Hints[q-2],28,Ink,TextAnchor.MiddleCenter),0,254,1290,58);
            for(int j=0;j<4;j++)
            {
                int answer=j+1;
                ActionAt("Answer"+answer,Choices[q-2][j],j%2*650,313+j/2*88,641,()=>
                {
                    if(pair.Count!=2) return;
                    string old=JsonUtility.ToJson(book);
                    var outcome=book.Answer(q,pair[0],pair[1],answer,world.Day);
                    if(q==5 && outcome==DebtAnswer.Solved) book.Third.SolvedMask(world.Day);
                    if((outcome==DebtAnswer.Solved || outcome==DebtAnswer.Incorrect) && !world.Save())
                    { JsonUtility.FromJsonOverwrite(old,book); return; }
                    pair.Clear();
                    if(outcome==DebtAnswer.Solved){ SoundHost.Noise("plum_gong",.48f); Deduction(q); return; }
                    Clear();
                    Line(1,Hints[q-2]); Line(2,"Try again tomorrow.");
                    ActionAt("Back","Back",430,405,450,()=>ShowTab(3),Skin.Blue);
                },Skin.Plum).interactable=pair.Count==2;
            }
        }
    }
}
