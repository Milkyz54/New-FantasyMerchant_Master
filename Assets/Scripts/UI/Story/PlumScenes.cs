using System;
using System.Collections;
using FantasyMerchant.Sounds;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class FarlightScene
    {
        private PlumRoad Road=>book.Road;
        private const int Study=22;
        private static readonly string[] Objects={"Scales","Mortar","Empty pot","Teacup","Silk screen","Name cabinet","Teapot"};
        private static readonly string[] Quirks={
            "That compliment weighs four grams. Here is your change.",
            "This one crackles. That means it is good. I am told.",
            "Hush. I am singing them somewhere else.",
            "Shh. He is in there. Biggest fish in the whole cup.",
            "A hundred lanterns, and not one of them can find me.",
            "Sold. Oh, no. You first. No, wait. Not yet.",
            "Would it surprise you if the tea cost forty? Would you pay it anyway?"
        };
        private static readonly string[] Secrets={
            "A word has been cut out of every price list. Bao even weighs a compliment.",
            "Hua lost taste. Beside the mortar she keeps a notebook of sounds. Her mother's soup ends with three little pops.",
            "No spring here. Dou has never seen his seeds flower. He keeps letters describing each bloom from far away.",
            "Yu Shan has never seen a living fish. Even the sound of running water has slipped away.",
            "The loom casts a shadow. Lian does not. She writes the names of people she never met. One lantern has no name.",
            "Gu has lost the word for parting. Each drawer holds the name of a customer he could not say goodbye to.",
            "The answers are gone. A question handed down with the teapot has outlived every person who heard it first."
        };
        private static readonly string[] Restored={
            "Bao puts a sweet in your hand. He still weighs it first.",
            "Hua tastes the soup. She reaches for a pinch of salt and smiles.",
            "A bud opens in Dou's pot. He writes his first letter back.",
            "Yu Shan listens. Somewhere beyond the cup, a river answers.",
            "A second shape moves across the screen. Lian waves to it.",
            "Gu says goodbye before you reach the door. This time he laughs.",
            "Cha knows the answer. She pours another cup and lets you ask."
        };
        private void Notebook()
        {
            ResetPage();
            Stretch(Box(overlay,"Shade",Dim).rectTransform);
            SoundHost.Noise("paper",.48f);
            Lacquer(overlay,235,185,1450,710);
            At(Frame(overlay,"Journal",Skin.Window),235,185,1450,710);
            var pane=Node(overlay,"Plumhollow");
            At(pane,310,280,1300,500);
            new PlumInvestigation(world,book,pane,Explore).Show();
        }

        private void ReadScene(string key,Action finish,params (int speaker,string words)[] lines)
        {
            void Page(int n)
            {
                ResetPage();
                Backdrop(key,n,lines.Length);
                var line=lines[n];
                At(Frame(overlay,"StoryPaper",Skin.Window),144,655,1632,395);
                if(town && key=="P02" && n==3)
                {
                    // Keep Jun's actual position and route untouched while the camera cuts east.
                    var start=PlumMap.Last+new Vector2(-.7f,-1.75f);
                    town.Eye.Enter(new Rect(start.x-8f,start.y-5.75f,16f,9f));
                    var clerk=PlumArt.Stand(town.transform,"hf_jun",start);
                    clerk.name="JunAtLantern";
                    StartCoroutine(OneStep(clerk.transform));
                    var done=finish;
                    finish=()=>
                    {
                        Destroy(clerk.gameObject);
                        town.Eye.Enter(null);
                        done();
                    };
                }
                int house=n-lines.Length+7;                       // the seven doors come last
                if(key.StartsWith("E.") && house>=0)
                {
                    At(Icon(overlay,"Home",QuayWoodwork.Get(house)),436,47,1048,590);
                    At(Icon(overlay,"Keeper",Portrait(house)),927,225,71,96);
                    if(house==2) At(Icon(overlay,"Spring",WorldArt.Get("flowers1")),640,328,135,118);
                    if(house==4) At(Icon(overlay,"Shadow",Portrait(4)),994,248,63,86).GetComponent<UnityEngine.UI.Image>().color=new Color(.23f,.14f,.26f,.55f);
                }
                StoryDetail(key,n);
                if(line.speaker!=-2)
                    At(Icon(overlay,"Face",line.speaker==-3?DebtJournalPanel.MarketArt("caspian"):line.speaker<0?rider:Portrait(line.speaker)),208,700,184,248);
                string name=line.speaker==-2?"Plumhollow":line.speaker==-3?"Caspian":line.speaker<0?"You":People[line.speaker];
                At(Label(overlay,key+".Speaker",name,34,InkGold),428,703,880,65);
                At(Label(overlay,key+"."+n,line.words,34,Ink),428,765,1210,136);
                PressAt("StoryNext",n+1<lines.Length?"Next":"Continue",1342,911,339,80,()=>
                {
                    if(n+1<lines.Length) Page(n+1); else finish();
                },Skin.Plum);
            }
            if(!OfTheSeat(key)) SoundHost.Noise(key.StartsWith("E.")?"plum_gong":key=="C2"?"plum_eaves":"paper",.42f);
            Page(0);
        }

        private IEnumerator OneStep(Transform clerk)
        {
            var start=clerk.localPosition;
            SoundHost.Noise("step_stone",.65f);
            for(float t=0;t<1;t+=Time.unscaledDeltaTime*2)
            {
                if(!clerk) yield break;
                clerk.localPosition=start+new Vector3(t*1.5f,.18f*Mathf.Sin(t*Mathf.PI),0f);
                yield return null;
            }
            if(clerk) clerk.localPosition=start+Vector3.right*1.5f;
        }

        private void Mark(PlumBeat beat)
        {
            if(!new ThirdTrade().Commit(world,book,()=>Road.Finish(book,beat)))
            {
                ReadScene("SaveError",Explore,(-2,"This page was not saved. Please try again."));
                return;
            }
            if(beat==PlumBeat.Tea)
            {
                room=-1;
                street=new Vector2(720,219);
            }
            Explore();
        }

        private void Tea()
        {
            if(!Road.Available(book,PlumBeat.Tea)) { Notebook(); return; }
            if(room<0)
            {
                room=6;
                inside=new Vector2(240,193);
                Explore();
            }
            ReadScene("P01",()=>Mark(PlumBeat.Tea),
                (6,"Would you like a cup for the road?"),(-1,"How far does the road go?"),
                (6,"Would you mind taking three steps and telling me?"),
                (-2,"Walk east beyond the last red lantern, past the teahouse."));
        }

        private IEnumerator ThreeSteps()
        {
            ResetPage();
            for(int i=0;i<3;i++)
            {
                SoundHost.Noise("step_stone",.65f);
                if(!town) walker.rectTransform.anchoredPosition+=Vector2.right*14;
                yield return new WaitForSecondsRealtime(.32f);
            }
            SoundHost.Noise("tick",.5f);
            street=new Vector2(103,220);
            Explore();
            if(Road.Seen(PlumBeat.Loop) || Road.Settled) yield break;
            ReadScene("P01.Return",()=>Mark(PlumBeat.Loop),
                (-2,"(Three footsteps. A cup touches its saucer.) A tea leaf clings to your shoe."),
                (7,"You came back rather quickly."),(-1,"I walked straight ahead."),(7,"Did you?"),
                (0,"Nothing comes in here. So I pay."));
        }

        private void LookAround()
        {
            int id=room;
            if(id==Study)
            {
                ReadScene("Records",Explore,(-2,"Jun, clerk, age 29. A lake is sketched in the margin of his accounts."),
                    (-2,book.HasPage(3)?"At eighteen each generation signs again. Jun's folder contains no copy.":"There is an empty folder under the ledger."));
                return;
            }
            if(Road.Observed(id))
            {
                ReadScene("Keepsake",Explore,(-2,Road.Settled?Restored[id]:Secrets[id]));
                return;
            }
            ReadScene("C1."+id,()=>
            {
                if(!new ThirdTrade().Commit(world,book,()=>Road.Observe(id))) return;
                if(Road.AllShops) ReadScene("C1.End",Explore,(-2,"Seven shops. Seven absences. A new page opens in Clues: Plumhollow."));
                else Explore();
            },Road.Settled?(-2,"Before the road returned, the shop ledger recorded these words."): (-2,Objects[id]),
                (id,Quirks[id]),(-2,Secrets[id]));
        }

        private void InspectRoad(PlumBeat beat)
        {
            if(!Road.Available(book,beat)) { Notebook(); return; }
            void Save()=>Mark(beat);
            switch(beat)
            {
                case PlumBeat.Lantern:
                    ReadScene("C2",Save,(-2,PlumInvestigation.Inspect[1]),(4,"Do you know why I make a new lantern every night?"),
                        (-1,"For the people of this town?"),(4,"No. For the people who still remember the way home.")); break;
                case PlumBeat.Seal:
                    ReadScene("PH2",Save,(-2,PlumInvestigation.Inspect[2]),(-2,"One account. A different loss behind every door.")); break;
                case PlumBeat.Map:
                    ReadScene("C3",()=>KeptCup(Save),(6,"If your shelves were empty, would a road look like something to eat?"),
                        (6,"If a polite man asked for what you were not using, would you say no?"),
                        (6,"Who do you suppose poured the tea while they signed?"),
                        (-2,"Cha traces a road on a map nearly four centuries old. Her ancestor poured the tea that day."),
                        (-2,PlumInvestigation.Inspect[3])); break;
                case PlumBeat.Drawer:
                    ReadScene("PH4",()=>StandStill(Save),(-2,"Beneath the abacus is an unsigned contract in Jun's name."),(-2,PlumInvestigation.Inspect[4])); break;
                case PlumBeat.Jun:
                    ReadScene("P02",()=>{ if(Road.Seen(PlumBeat.Drawer)) Save(); else StandStill(Save); },(7,"Look. No signature. I've spent my life obeying a blank line."),
                        (0,"I kept a chair for you. Then I kept you for the chair."),
                        (7,"Tomorrow you can open the shop yourself."),
                        (-2,Road.Open(world.Day)?"Jun steps into the light beyond the lantern.":"Jun takes one step past the lantern. He does not return to the square. The road runs out.")); break;
                case PlumBeat.Receipt:
                    ReadScene("C4",Save,(-2,"A narrow box slides from under the tea tray."),(-2,PlumInvestigation.Inspect[5]),
                        (-1,"Held. Not sold."),(6,"Would that be better, or only slower?"),
                        (-2,"After Aurethia sank, the Collector came for the balance. The town pledged its road. Each household added something of its own.")); break;
                case PlumBeat.Epilogue:
                    bool ten=Road.Ending==RoadEnding.Sign;
                    bool jun=Road.Evidence(4);
                    int chair=jun && !ten?3:0;
                    var lines=new (int,string)[8+chair];
                    lines[0]=jun?(7,ten?"One day in ten. I can plan a great deal in nine.":"I'm putting the chair on the other side. Sit when you like."):
                        ten?(6,"Shall I keep the kettle warm for the tenth?"):(0,"Outside prices. I will need a bigger scale.");
                    if(chair>0) Array.Copy(FarSide,0,lines,1,chair);
                    for(int i=0;i<7;i++) lines[i+1+chair]=(-2,Restored[i]);
                    ReadScene(ten?"E.TEN":"E.OPEN",Save,lines); break;
            }
        }

        private void Reply()
        {
            ResetPage();
            At(Frame(overlay,"Question",Skin.Window),200,265,1520,535);
            At(Icon(overlay,"Jun",Portrait(7)),285,333,162,223);
            At(Label(overlay,"C4.JUN.01",Road.Settled?"Now that it has opened, do I have to leave?":"If it opens, do I have to leave?",38,Ink),485,360,1160,150);
            void Choose(bool a)
            {
                ReadScene(a?"C4.A":"C4.B",()=>
                {
                    var trade=new ThirdTrade();
                    if(trade.Commit(world,book,()=>Road.Finish(book,a?PlumBeat.AnswerA:PlumBeat.AnswerB) && trade.Furniture("LAST_01")))
                        ReadScene("C4.Prize",Explore,(-2,"Last Lantern has been added to your home decorations."));
                    else ReadScene("C4.Retry",Explore,(-2,"The lantern could not be delivered. Speak to Jun again."));
                },(7,a?"Then today, I choose to stay.":"Then I'll find my own answer."));
            }
            PressAt("ReplyA","No. You get to choose.",279,594,620,106,()=>Choose(true),Skin.Green);
            PressAt("ReplyB","I don't know. I can't answer that for you.",925,594,716,106,()=>Choose(false),Skin.Blue);
        }

        private void RoadActions()
        {
            if(!book.HasPage(1)) return;
            PressAt("RoadJournal","Road Questions",22,955,423,87,Notebook,Skin.Blue);
            void Offer(string text,PlumBeat beat)
            {
                if(Road.Available(book,beat))
                    PressAt("Inspect"+beat,text,22,852,423,86,()=>InspectRoad(beat),Skin.Gold);
            }
            if(room<0)
            {
                if(Road.Available(book,PlumBeat.Epilogue)) Offer("After the account",PlumBeat.Epilogue);
                else if(!Road.Settled && !Road.Seen(PlumBeat.Tea)) PressAt("Cup","Tea with Cha",22,852,423,86,Tea,Skin.Gold);
                else if(!Road.Exploring) At(Label(overlay,"Guide","East past the lantern  >",30,Cream),35,860,584,75);
                if(Road.Ending==RoadEnding.Sign)
                    At(Label(overlay,"NextRoad",Road.Open(world.Day)?"Road open today":"Road opens day "+Road.NextOpening(world.Day),30,Cream),28,106,510,74);
            }
            else if(room==Study || room<7 && Road.Exploring)
                PressAt("Observe",room==Study?"Clerk's desk":Objects[room],22,751,423,85,LookAround);
            if(room>=0) Offer("Black seal",PlumBeat.Seal);
            if(room==0) Offer("Abacus drawer",PlumBeat.Drawer);
            if(room==6)
            {
                Offer("Ask for a map",PlumBeat.Map);
                Offer("Under the tray",PlumBeat.Receipt);
            }
        }
    }
}
