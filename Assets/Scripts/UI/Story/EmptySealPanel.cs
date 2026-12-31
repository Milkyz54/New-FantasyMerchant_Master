using System.Collections;
using FantasyMerchant.Story;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private void SealPage()
        {
            Clear();
            pair.Clear();
            Line(0,"The Empty Seal");
            bool archive=book.Has(DebtClue.Signature);
            Line(1,book.HasPage(4)?"Your name is under the ink.":archive?"Invite Valerian at home after 20:00.":"Defeat Lich on floor 7 with the Hollow Coin.");
            ActionAt("File","First Signature",0,202,421,ReadFile,Skin.Wood).interactable=archive;
            ActionAt("Glass","Mirror",435,202,421,Glass,Skin.Plum).interactable=book.HasPage(4)&&world.Inside;
            ActionAt("Q6","Q6",870,202,416,()=>Deduction(6),Skin.Gold).interactable=book.HasPage(4);
            ActionAt("Lessons","Night Lesson",0,302,421,Lessons,Skin.Blue);
            if(Seal.CanTakeSofa) ActionAt("Sofa","Velvet Coffin Sofa",435,302,610,()=>
            {
                var t=new ThirdTrade();
                if(t.Commit(world,book,()=>Seal.TakeSofa()&&t.Furniture("SEAL_01"))) SealPage();
            });
            if(Seal.Points>=30) ActionAt("Window","One Morning",425,403,465,
                ()=>CountArt("lesson6","What did the morning look like today?",SealPage),Skin.Gold);
            SealBack(()=>ShowTab(1));
            if(book.Solved(6)) ActionAt("Name","...",921,403,360,SpeakName,Skin.Plum);
        }
        private void Lessons()
        {
            Clear();
            for(int i=1;i<=6;i++)
            {
                int n=i;
                ActionAt("Recall"+n,GameLanguage.Say("Night Lesson")+"   "+n,(i-1)%2*644,(i-1)/2*122,620,
                    ()=>CountArt("lesson"+n,NightLines[n-1],Lessons),Skin.Wood).interactable=n<=Seal.Lessons;
            }
            SealBack(SealPage);
        }
        private void ReadFile() => ReadFile(SealPage);

        private void ReadFile(System.Action back)
        {
            SceneArt("sealFile","Lich","This archive is closed. It has been closed for four hundred years.");
            SealBack(back);
            ActionAt("Read","...",654,400,601,()=>
            {
                SceneArt("sealFile","First Signature","First clerk • …RIN • Paid in name. Service ends at zero.");
                if(book.Solved(3)) At(Label(page,"Date","You have the date. Now read what fell due.",25,Ink),611,303,662,92);
                SealBack(back);
            });
        }
        private void Glass()
        {
            Clear();
            string[] prompts={"Who signed first?","What is the book?",Seal.Called?"Do you remember it now?":"What was your name?"};
            string[] answers={"A clerk. He thought he was signing for the paper.","A book that gives you exactly what you write.",
                Seal.Called?"Only while someone is saying it.":"I would rather not say. I would rather know."};
            var glass=Icon(page,"Mirror",MirrorPlates.Get(4,0));
            At(glass,0,0,555,356);
            StartCoroutine(MirrorPlates.Move(glass,4,-1));
            for(int n=0;n<3;n++)
            {
                int i=n;
                var copy=Seal.Copy();
                ActionAt("Mirror"+i,prompts[i],566,45+i*110,711,()=>
                {
                    if(!world.Inside || !Seal.Asked(i)&&!new ThirdTrade().Commit(world,book,()=>Seal.Ask(book,i)))return;
                    SceneArt("sealMirror",Seal.Called?"Corin":"???",answers[i]);
                    SealBack(Glass);
                },Seal.Asked(i)?Skin.Blue:Skin.Plum).interactable=Seal.Asked(i)||copy.Ask(book,i);
            }
            SealBack(SealPage);
        }
        private void SpeakName()
        {
            if(!book.Solved(6))return;
            if(Account.Closed&&!Account.Name){if(world.LakeHour)RevealEnd(false);else FinalPage();return;}
            SceneArt("sealMirror","...","Corin?");
            SealBack(SealPage);
            ActionAt("Call","Corin?",635,403,610,()=>
            {
                if(!Seal.Called && !new ThirdTrade().Commit(world,book,()=>Seal.Call(book)))return;
                SceneArt("sealMirror","...","Corin?");
                var marker=Box(page,"Pause",InkGold);
                At(marker,624,290,32,3);
                StartCoroutine(NameReply(marker.gameObject));
            });
        }
        private IEnumerator NameReply(GameObject marker)
        {
            yield return new WaitForSecondsRealtime(1.2f);
            if(!marker || !marker.activeInHierarchy)yield break;
            SoundHost.Noise("debt_bell",.42f);
            SceneArt("sealReply","Corin","Would you say it once more? I’d like to hear where it ends.");
            SealBack(SealPage);
        }
    }
}
