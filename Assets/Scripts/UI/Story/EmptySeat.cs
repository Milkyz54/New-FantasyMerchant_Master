using System;
using System.Collections;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The Empty Seat: small pages between the scenes that were there already, about whoever keeps a place free for somebody. They change no account, give
    /// nothing and ask for nothing; what is remembered of them is the page they belong to. Doc/Dev/Empty_Seat_Audit.md says where each of them stands.
    /// </summary>
    public sealed partial class DebtJournalPanel
    {
        /// <summary>Several pages of one scene, each a picture, whoever speaks, and the words; then the story goes on.</summary>
        private void Beats(Action then,Action back,params (string art,string who,string words)[] beats)
        {
            void Show(int n)
            {
                var (art,who,words)=beats[n];
                if(art.StartsWith("find")) SceneArt(JournalArt.Get(art),who,words); else SceneArt(art,who,words);
                // The picture of the page before is still there until the end of the frame; the new one comes after it.
                Transform stage=null;
                foreach(Transform child in page) if(child.name=="Illustration") stage=child;
                if(art=="seatShade0") StartCoroutine(LateShadow(stage.GetComponent<Image>()));
                if(art=="seatRain") StartCoroutine(Rain(stage));
                if(art=="lastSlip") StartCoroutine(Creep(stage,n));
                if(back!=null) SealBack(back);
                ContinueEnd(()=>{ if(n+1<beats.Length) Show(n+1); else then(); });
            }
            Show(0);
        }

        // Which of the pages below were read since the game was started. Nothing of it is saved: whoever comes back tomorrow may well think the same thought again.
        private static DebtJournal readIn;
        private static int read,readOn;
        private bool FirstTime(int thought)
        {
            if(readIn!=book || world.Day<readOn) read=0;
            readIn=book;
            readOn=world.Day;
            if((read & 1<<thought)!=0) return false;
            read|=1<<thought;
            return true;
        }

        /// <summary>News of the forest road, for somebody who has not been under the ground yet.</summary>
        private void Carter()
        {
            void Home()=>ShowTab(0);
            Beats(Home,Home,
                ("seatFlour","A carter","The first day there was a noise under the ground, I put off one trip. The next day the baker let his oven go out. He had been waiting for my flour."),
                ("seatFlour","You","If anybody asks why I sell flour in small bags too: a shop can open again with a single oven of bread."));
            SoundHost.Noise("seat_leaves",.55f);
        }

        /// <summary>The bell that does not ring: Grandfather would not have it beside the driver, and there was only the one driver.</summary>
        private void DriversEar()
        {
            void On()=>ShowTab(3);
            Beats(On,On,
                ("find0","You","Grandfather told me never to hang anything here. It would keep knocking at the driver’s ear, he said."),
                ("find0","You","And yet that wagon only ever had the one driver."));
        }

        /// <summary>Before the first crops are packed. There are as many places in the wagon as before.</summary>
        private void Cushion()
        {
            if(basket.Count>0 || !FirstTime(0)) { Pack(0); return; }
            Beats(()=>Pack(0),Wagon,
                ("seatCart","You","If a basket stood there, one more would fit."),
                ("seatCart","You","...Never mind. That seat is taken."));
            SoundHost.Noise("seat_wood",.6f);
        }

        private bool newNote;                                       // the barter note was only just won
        private void AfterNote()
        {
            if(newNote && book.Has(DebtClue.Note)) { newNote=false; WeighingHand(); } else ShowTab(1);
        }

        /// <summary>After the note of the masked merchant. Two taps, never a third.</summary>
        private void WeighingHand()
        {
            void On()=>ShowTab(1);
            Beats(On,On,
                ("weigh","Masked Merchant","The weight hasn’t changed. Why were you watching the scales so long today?"),
                ("weigh","You","I was watching the hand that weighs."),
                ("weigh","Masked Merchant","Then watch it well. A hand cheats most easily when it takes something off."));
            SoundHost.Noise("seat_taps",.6f);
        }

        /// <summary>Before the first brew: what is in the pot she knows, but not what the fire will do today.</summary>
        private void TodaysFire()
        {
            if(book.Third.Brewed || !FirstTime(1)) { SelectCrops(0); return; }
            Beats(()=>SelectCrops(0),()=>Guest(false),
                ("thirdPot","You","Why keep lifting the lid, when you know what you put in?"),
                ("seatPot","Isolde","I know when it boiled yesterday. Today the fire is hotter than yesterday."));
            SoundHost.Noise("debt_pot",.4f);
        }

        /// <summary>After the tale of the cuff. She is called what she was called before.</summary>
        private void OtherCuff(string name) => Beats(LakeMemory,null,
            ("thirdLake","You","If he comes back and asks again, will you give him the same answer?"),
            ("thirdLake",name,"I will. But next time I’ll write on the other cuff as well."));

        /// <summary>The end of the lesson about the pen: a draft and a bill are two sheets.</summary>
        private void TwoSheets()
        {
            Beats(CountMenu,CountMenu,
                ("seatPapers","Valerian","If you knew what a customer was going to order, would you write it down before he came?"),
                ("seatPapers","You","At the back of the shop, I could."),
                ("seatPapers","Valerian","Good. Then don’t forget which of the two sheets he has to pay."));
            SoundHost.Noise("seat_pen",.6f);
        }

        /// <summary>By the lake, when the accountant has said what he came for. Of Grandfather only the hands are seen.</summary>
        private void RainyDay(string clerk)
        {
            if(!FirstTime(2)) { Paths(); return; }
            Beats(()=>
                {
                    Beats(Paths,FinalPage,
                        ("seatRain","...","The next day it rained. I was afraid, so Grandfather drove the whole way himself."),
                        ("seatRain","...","He let me sit beside him all the same."));
                    SoundHost.Noise("seat_rain",.7f);
                },FinalPage,
                ("seatSun","...","When I was small, Grandfather kept the place beside the driver for me."),
                ("seatSun","...","The day my feet could reach the board, he still asked: ‘Do you want to try driving today?’"),
                ("lastLake3",clerk,"What did you answer?"),
                ("seatSun","...","That day, I wanted to try."),
                ("lastLake3",clerk,"Then I understand."),
                ("lastLake3","...","Wait. I haven’t finished."));
        }

        private bool wholeEnding=true;                              // a name or a face that is only added later has no morning of its own

        /// <summary>The first morning after the account was closed, one for each way of closing it. Nothing of it stands in the real shop.</summary>
        private void FirstMorning()
        {
            if(!wholeEnding) { Aftercare(); return; }
            switch(Account.Result)
            {
                case Settlement.Pay:
                    Beats(Aftercare,null,
                        ("seatSign","You","I opened earlier than usual and carried the chair out in front of the shop. Then it struck me that I never knew the wheelwright’s name."),
                        ("seatSign","You","I wrote ‘Sit and rest’ on the back of some wrapping paper. It was my first sign that needed no price."));
                    SoundHost.Noise("paper",.6f);
                    Sing("last_dawn");
                    break;
                case Settlement.Town:
                    Beats(Aftercare,null,
                        ("seatBench","You","Four people stood waiting. I carried out my only chair. All of them said never mind, they could stand."),
                        ("seatBench","You","A little later somebody came back with a long bench. We had to lift it in through the window."));
                    SoundHost.Noise("seat_scrape",.6f);
                    Sing("last_dawn");
                    break;
                case Settlement.Sign:                                // not a sound here
                    Sing(null);
                    Beats(Aftercare,null,
                        ("seatShade0","You","This morning I tried sitting down quickly. My shadow stayed on its feet for a while."),
                        ("seatShade2","You","So I moved over and left it half the seat. I know it can sit anywhere. I just wanted to make room."));
                    break;
                default:
                    Aftercare();
                    break;
            }
        }

        /// <summary>The corner of the receipt is in the water. This time nobody dabs it dry.</summary>
        private void Soak(Action then)
        {
            SoundHost.Noise("seat_soak",.8f);
            Beats(then,null,
                ("lastSlip","You","I got a receipt wet once when I was small. Grandfather told me to dab it dry, quickly."),
                ("lastSlip","You","Today I just sit and wait until the water has reached the other edge."));
        }

        private float soaked;                                       // when the water began to go over the paper
        private IEnumerator Creep(Transform stage,int page)
        {
            if(page==0) soaked=Time.unscaledTime;
            var wet=Icon(stage,"Wet",TaleArt.Get("seatSoak0"));
            wet.preserveAspect=false;
            wet.raycastTarget=false;
            var spot=wet.rectTransform;
            spot.anchorMin=spot.anchorMax=spot.pivot=new Vector2(0,1);
            spot.sizeDelta=new Vector2(190,236)*TaleArt.Dot;
            spot.anchoredPosition=new Vector2(146,-4)*TaleArt.Dot;
            // Half way while the first thought is thought, and to the crown with the second.
            for(int now=-1;stage;)
            {
                int step=Mathf.Min((int)((Time.unscaledTime-soaked)*4f),page==0?3:7);
                if(step!=now) wet.sprite=TaleArt.Get("seatSoak"+(now=step));
                yield return null;
            }
        }

        private static IEnumerator LateShadow(Image stage)
        {
            yield return new WaitForSecondsRealtime(2.2f);
            if(stage) stage.sprite=TaleArt.Get("seatShade1");
        }

        /// <summary>Drops in front of the picture, thinner and thinner until the rain is over.</summary>
        private static IEnumerator Rain(Transform stage)
        {
            var drops=new Image[44];
            for(int i=0;i<drops.Length;i++)
            {
                drops[i]=Icon(stage,"Drop",TaleArt.Get("air_dust0"));   // one dot; an image with no picture of its own would be dressed as a gauge
                drops[i].preserveAspect=false;
                drops[i].color=new Color(.78f,.9f,1f);
                drops[i].rectTransform.anchorMin=drops[i].rectTransform.anchorMax=new Vector2(0,1);
                drops[i].rectTransform.sizeDelta=new Vector2(TaleArt.Dot,TaleArt.Dot*(5+i%4));
                drops[i].rectTransform.localEulerAngles=Vector3.forward*-9;
            }
            for(float t=0;stage;t+=Time.unscaledDeltaTime)
            {
                for(int i=0;i<drops.Length;i++)
                {
                    float fall=Mathf.Repeat(i*.7549f*290f+t*(250+i%5*24),290f),side=Mathf.Repeat(i*.5698f*480f-fall*.16f,480f);
                    drops[i].rectTransform.anchoredPosition=new Vector2(Mathf.Round(side),-Mathf.Round(fall-10))*TaleArt.Dot;
                    drops[i].enabled=t<3.2f || i%3==0;
                }
                yield return null;
            }
        }
    }

    /// <summary>The last light of the first flight.</summary>
    public sealed partial class FarlightScene
    {
        private const float Window=5.9f;                            // the clouds are open and have not begun to close
        private float gaze=-1f;                                      // for how long the one window has been looked at; less than nothing before and after
        private float apart;                                         // how far the clouds have moved out of the way for it

        /// <summary>On the way to Plumhollow, before anybody there is known, the wagon waits above the roofs until two thoughts are thought. Skip leaves them out.</summary>
        private bool LastWindow(float before,float dt)
        {
            if(gaze<0)
            {
                if(town || returning || Visit.Trips!=1 || before>=Window || elapsed<Window) return false;
                for(int i=0;i<People.Length;i++) if(Visit.Met(i)) return false;   // two flights within ten days count as one trip
                gaze=0;
                var lamp=Icon(stage,"LastWindow",TaleArt.Get("seatLamp"));
                lamp.raycastTarget=false;
                At(lamp,0,0,1920,1080);
                lamp.color=Color.clear;
                SoundHost.Noise("seat_wind",.75f);
                Thought(0);
            }
            elapsed=Window;
            gaze+=dt;
            float near=apart=Ease(0,1.4f,gaze);
            stage.localScale=Vector3.one*(1+near);
            stage.anchoredPosition=new Vector2(960,478)*near;         // the house stands low on the left; below it the town ends
            stage.Find("LastWindow").GetComponent<Image>().color=new Color(1,1,1,near);
            return true;
        }

        private void Thought(int n)
        {
            ResetPage();
            overlay.SetParent(transform,false);                       // the words do not come nearer with the town
            overlay.anchorMin=overlay.anchorMax=overlay.pivot=new Vector2(.5f,.5f);
            overlay.sizeDelta=new Vector2(1920,1080);
            At(Frame(overlay,"StoryPaper",Skin.Window),144,30,1632,330);
            At(Icon(overlay,"Face",rider),208,72,184,248);
            At(Label(overlay,"Speaker","You",34,InkGold),428,70,880,65);
            At(Label(overlay,"Thought",n==0?"When I was small I liked to count the lit windows. Grandfather would ask how many shops were still open."
                :"I was wrong every time. One house kept a lamp lit so that travellers could find the road. It had nothing to sell.",34,Ink),428,130,1270,116);
            PressAt("Skip","Skip",980,250,339,80,FinishFlight,Skin.Blue);
            PressAt("StoryNext",n==0?"Next":"Continue",1342,250,339,80,()=>{ if(n==0) Thought(1); else { ResetPage(); gaze=-1; elapsed=Window+.001f; } },Skin.Plum);
        }

        // ---- Plumhollow: four places in its own story where somebody keeps a seat, a cup or a step free.
        private static readonly (int,string)[] FarSide={
            (7,"Care to sit?"),(-1,"I thought you had put it there for me."),
            (7,"It’s for anybody who comes back tired from walking. That could be you.")
        };
        private static bool OfTheSeat(string key)=>key is "JUN.FIRST" or "C3.CUP" or "PH4.STEP";   // these bring their own sound

        /// <summary>The whole picture behind the words, where a page has one.</summary>
        private Image Backdrop(string key,int n,int pages)
        {
            string art=key switch
            {
                "C3.CUP"=>"seatCup",
                "PH4.STEP"=>"seatStep0",
                "E.OPEN" when pages>8 && n is >=1 and <=3=>"seatFar",
                _=>null
            };
            if(town) transform.Find("Night").gameObject.SetActive(art!=null);   // on a screen of another shape the town does not look out from behind it
            if(art==null) return null;
            var whole=Icon(overlay,"KeptPlace",TaleArt.Get(art));
            At(whole,0,0,1920,1080);
            if(art=="seatCup") StartCoroutine(Breath(At(Icon(overlay,"Steam",TaleArt.Get("seatSteam0")),672,160,256,320).GetComponent<Image>()));
            if(art=="seatFar" && n==1) SoundHost.Noise("seat_stone",.6f);
            return whole;
        }

        /// <summary>The first word with Jun: over the water stands the blue gate, and the white bridge goes that way.</summary>
        private void OtherShore(Action then)
        {
            if(town) town.Eye.Enter(new Rect(-18.67f,-36f,37.34f,21f));
            SoundHost.Noise("debt_water",.5f);
            ReadScene("JUN.FIRST",()=>
                {
                    if(town) town.Eye.Enter(null);
                    if(Road.Evidence(4)) StandStill(then); else then();
                },
                (-1,"If I set up shop over there, would customers walk the long way round?"),
                (7,"Not if they only came to buy something."),
                (7,"If they came to see you, they’d say they had got lost."));
        }

        /// <summary>After the map: Madam Cha only asks.</summary>
        private void KeptCup(Action then)
        {
            SoundHost.Noise("seat_cup",.6f);
            ReadScene("C3.CUP",()=>Before(then),
                (6,"Have you ever kept a cup for somebody who never came?"),
                (-1,"If they never come, how long should I keep it?"),
                (6,"If they never asked you to keep it, who is there to ask?"));
        }

        /// <summary>After the blank contract, once: Jun does not sign and does not cross. Whoever has not met him, or finds the road open, does not see it.</summary>
        private void StandStill(Action then)
        {
            if(Visit.Met(7) && !Road.Open(world.Day)) StartCoroutine(Halt(then)); else then();
        }

        private IEnumerator Halt(Action then)
        {
            ResetPage();
            var feet=Backdrop("PH4.STEP",0,1);
            SoundHost.Noise("step_stone",.65f);
            yield return new WaitForSecondsRealtime(.42f);
            SoundHost.Noise("step_stone",.65f);
            yield return new WaitForSecondsRealtime(.2f);
            foreach(int hem in new[]{1,2,1,0,1,2,1,0})                 // not a sound any more, and the wind lifts his robe twice
            {
                if(feet) feet.sprite=TaleArt.Get("seatStep"+hem);
                yield return new WaitForSecondsRealtime(.14f);
            }
            ReadScene("PH4.STEP",()=>Before(then),
                (7,"I have always measured the bridge in steps. On days when I walk slowly, it seems to grow longer."),
                (-1,"And today?"),
                (7,"Today I’ll just stand here for a while. I’d like to know which way I would walk if nobody called me."));
        }

        private void Before(Action then)
        {
            if(town) transform.Find("Night").gameObject.SetActive(false);
            then();
        }

        private static IEnumerator Breath(Image steam)
        {
            for(int i=0;steam;i++)
            {
                steam.sprite=TaleArt.Get("seatSteam"+i%4);
                yield return new WaitForSecondsRealtime(.22f);
            }
        }
    }
}
