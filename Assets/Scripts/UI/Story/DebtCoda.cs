using FantasyMerchant.Story;
using FantasyMerchant.World;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private static readonly string[][] LastWords={
            null,
            new[]{"Give me a receipt. Put my name on it this time.","Where shall I put the balance?","Leave the line empty."},
            new[]{"Read it out. Leave his name in. Leave mine in too.","The lamps were lent. We were all there to see by them."},
            new[]{"Show me the line where I put the next person’s name.","There is no such line on this copy.","Good. I’ll sign."}
        };
        private static readonly string[] FaceLines={"His left eyebrow.","The burn by his ear.","He smiled on one side.","There. That’s him."};
        private static readonly string[] Replies={"","Corin, your shift is over.","Corin.","I’m sorry. I know my name now. I still have to be here."};
        private static readonly string[] WagonTales={
            "The first thing I sold was a wheel. We stayed there a week.",
            "The kitten chose the bell. I chose the quieter one.",
            "I learnt your grandmother’s route by the smell of her bread.",
            "I once weighed fog. The customer brought his own jar.",
            "Bao always poured two cups. I never asked who was late.",
            "I taught a boy to count change. He taught me to count days.",
            "The first night the lamps went out, I slept quite well.",
            "The second night I walked down to the lake.",
            "I wrote ‘my heir’ because it took less room than ‘someone I love’.",
            "I have no right to ask. May I sit here tomorrow?"};
        private void ContinueEnd(System.Action next)=>ActionAt("Next","...",655,401,626,next);
        private void Ending(int step)
        {
            int i=(int)Account.Result;
            wholeEnding=true;
            Sing("last_song"+i);
            if(step==LastWords[i].Length)
            {
                if(Account.Face)Portrait(0,ClerkEnd);else ClerkEnd();
                return;
            }
            SceneArt("lastEnd"+i,step!=1?"...":i!=2?"The Accountant":System.Array.Exists(new[]{0,1,2,3},n=>Account.Witness(n)=="marisa")?"Marisa":"Ledger",LastWords[i][step]);
            if(i==2)for(int n=0;n<4;n++)ShowWitness(n);
            int next=step+1<LastWords[i].Length ? step+2 : Account.Face?FinalAccount.PortraitFrame:BeforeClerk;
            ContinueEnd(()=>AdvanceScene(next,()=>Ending(step+1)));
        }
        private void ShowWitness(int n)
        {
            string id=Account.Witness(n);
            Someone("Friend"+n,id,n<2?-150+n*200:1250+(n-2)*200,n>=2);
        }
        private void Portrait(int step,System.Action done)
        {
            int i=(int)Account.Result;
            SceneArt(i==3?"lastMask":i==2?"lastFace"+step:"lastFace3",i==3?"...":i==1?"Grandfather":"...",
                i==3?"...":i==2?FaceLines[step]:"I can wait on the step.");
            if(i==1)
            {
                if(Account.ChoseTea){Tea(done);return;}
                ActionAt("In","Come in.",0,401,480,()=>ChooseTea(true,done));
                ActionAt("Out","Leave the tea outside.",500,401,780,()=>ChooseTea(false,done));
                return;
            }
            if(i==2)ShowWitness(step);
            if(i==2&&step<3)ContinueEnd(()=>AdvanceScene(FinalAccount.PortraitFrame+step+1,()=>Portrait(step+1,done)));
            else ContinueEnd(()=>AdvanceScene(BeforeClerk,done));
        }
        private void ChooseTea(bool inside,System.Action done)
        {
            if(new ThirdTrade().Commit(world,book,()=>Account.Cup(inside)))Tea(done);
        }
        private void Tea(System.Action done)
        {
            SceneArt(Account.Tea?"lastIn":"lastOut","Grandfather",Account.Tea?"Come in.":"Leave the tea outside.");
            ContinueEnd(()=>AdvanceScene(BeforeClerk,done));
        }
        private void ClerkEnd()
        {
            if(!Account.Name){FirstMorning();return;}
            SceneArt("lastClerk"+(int)Account.Result,Account.Result==Settlement.Sign?"Corin":"...",Replies[(int)Account.Result]);
            ContinueEnd(()=>AdvanceScene(0,FirstMorning));
        }
        private void RevealEnd(bool face)
        {
            if(!(face?world.FairOpen:world.LakeHour)||!new ThirdTrade().Commit(world,book,()=>Account.CatchUp(book,face)))return;
            wholeEnding=false;
            if(face)Portrait(0,Aftercare);else ClerkEnd();
        }
        private void Aftercare()
        {
            Clear();
            int i=(int)Account.Result;
            At(Label(page,"Result",GameLanguage.Say(EndTitles[i])+"    •    "+GameLanguage.Say("Day")+" "+Account.SignedOn,34,Ink),20,0,755,94);
            ActionAt("Plaza","Relationships",790,2,485,PlazaPage,Skin.Plum);
            Line(1,i==3?Account.Paid+" / 12    •    "+(Account.Next>0?"−2,000 G   /   "+GameLanguage.Say("Day")+" "+Account.Next:"0 G"):
                i==2?"−10%    •    "+GameLanguage.Say("Day")+" "+(Account.SignedOn+120*System.Math.Max(1,(world.Day-Account.SignedOn+119)/120)):"Honest Scales");
            Line(2,"Nightpaw    •    "+GameLanguage.Say("Day")+" "+Account.RoadDay(System.Math.Max(world.Day,Account.SignedOn+1)));
            if(!Account.Face&&book.Solved(5))
                ActionAt("Face","Two Taps",0,305,626,()=>RevealEnd(true)).interactable=world.FairOpen&&book.Third.Tapped;
            if(!Account.Name&&book.Solved(6))
                ActionAt("CallEnd","Lake • 22:00",648,305,630,()=>RevealEnd(false)).interactable=world.LakeHour;
            if(i==2&&Account.Face)
                ActionAt("WagonTales","Grandfather",0,305,626,()=>WagonTale(0),Skin.Plum);
            SealBack(()=>ShowTab(1));
            ActionAt("Replay","The Last Bazaar",354,402,464,()=>Ending(0),Skin.Gold);
            if(world.Day>Account.SignedOn)ActionAt("Dawn","Isolde",832,402,447,MorningScene);
        }
        internal void SeasonWindow()
        {
            SceneArt("lastDawn","Valerian","It’s orange. I thought I’d made that part up.");
            ContinueEnd(Close);
        }
        internal void MorningScene()
        {
            bool sign=Account.Result==Settlement.Sign;
            if(!sign) Sing("last_dawn");
            SceneArt(sign?"lastCurtain":"lastDawn","Valerian",sign?"Describe it badly. I’d like to correct you.":"It’s orange. I thought I’d made that part up.");
            ContinueEnd(()=>
            {
                SceneArt("lastInk","Isolde","Yesterday, this wrinkle wasn’t here.");
                ContinueEnd(SeaReceipt);
            });
        }
        private void WagonTale(int n)
        {
            bool hear=world.AtWagon&&Account.CanHear(world.Day);
            SceneArt(Account.Stories==0?"lastFace3":Recollections[n],"Grandfather",Account.Stories==0?"Nightpaw":WagonTales[n]);
            FantasyMerchant.Sounds.SoundHost.Noise(n==1?"debt_bell":n==4?"debt_spoon":n==7?"debt_water":"paper",.38f);
            SealBack(Aftercare);
            if(n+1<Account.Stories)ActionAt("Read","...",354,402,442,()=>WagonTale(n+1),Skin.Blue);
            if(hear)ActionAt("Listen",Account.Stories+" / 10",812,402,463,()=>
            {
                if(world.AtWagon&&new ThirdTrade().Commit(world,book,()=>Account.Story(world.Day)))WagonTale(Account.Stories-1);
            });
        }
    }
}
