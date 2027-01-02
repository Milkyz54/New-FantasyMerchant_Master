using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel : MonoBehaviour
    {
        private static readonly string[] Tabs = { "Today", "Ledger", "Orders", "Clues", "Known Faces" };
        private static readonly string[] Names = { "Small Bell", "Collar Mark", "Grandfather's Letter", "Future Receipt" };
        private static readonly string[][] Lines =
        {
            new[] { "[A dull click.]", "There’s a little tongue inside. Why won’t it ring?",
                "One lip is worn smooth. Something used to rub against it." },
            new[] { "You’ve outgrown it.", "[The buckle clicks shut.]" },
            new[] { "Leave the lamp on. I’ll be back before it costs you anything.",
                "If the roof leaks, use the blue pan. The yellow one leaks too.", "yellow", "He never did throw that pan away." },
            new[] { "ITEM: FUTURE HARVEST. SELLER: YOU. STATUS: PENDING.", "20:59  >  21:01", "I wasn’t selling anything last night." }
        };

        private DebtJournal book;
        private RectTransform page;
        private readonly Button[] tabs = new Button[5];
        private bool held;

        public static DebtJournalPanel Open(DebtJournal journal, DebtClue? focus = null, DebtOpening source = null)
        {
            if (journal == null || MenuPause.GameStandsStill) return null;
            var canvas = Overlay(null, "DebtJournal", 22000);
            canvas.GetComponent<CanvasScaler>().matchWidthOrHeight = Screen.width < Screen.height * 1.78f ? 0 : 1;
            var panel = canvas.gameObject.AddComponent<DebtJournalPanel>();
            panel.book = journal;
            panel.world = source;
            var shade = Box(canvas.transform, "Shade", new Color(.05f, .02f, .06f, .93f));
            Stretch(shade.rectTransform);
            var paper = Frame(shade.transform, "Paper", Skin.Window);
            var rt = paper.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(1450, 840);
            panel.Bind(rt);
            At(Label(rt, "Title", "Merchant's Journal", 46, Cream, TextAnchor.MiddleCenter), 398, 41, 654, 70);
            panel.Watch(rt);
            var close = Press(rt, "Close", "Close", Skin.Red, 32);
            At(close, 1151, 24, 204, 81);
            JournalArt.Dress(close, Skin.Red, 204);
            close.onClick.AddListener(panel.Close);
            if (Pawprint.PawPage.Opens(Sea.SeaSaveBridge.Now.Paw))
            {
                var harbor = Press(rt, "Harbor", "Harbor", Skin.Blue, 32);
                At(harbor, 95, 24, 204, 81);
                JournalArt.Dress(harbor, Skin.Blue, 204);
                harbor.onClick.AddListener(() =>
                {
                    panel.Close();
                    Pawprint.PawPage.Show();
                });
            }
            for (int i = 0; i < Tabs.Length; i++)
            {
                int index = i;
                var tab = panel.tabs[i] = Press(rt, Tabs[i], Tabs[i], Skin.Wood, 29);
                At(tab, 62 + i * 267, 108, 258, 102);
                Stretch((RectTransform)tab.transform.Find("Label"), 78, 6, 12, 18);
                var colors=tab.colors;
                colors.disabledColor=Color.white;
                tab.colors=colors;
                tab.onClick.AddListener(() => panel.LeaveCounter(panel.activeSeller,()=>panel.ShowTab(index)));
            }
            panel.page = Node(rt, "Page");
            At(panel.page, 75, 232, 1300, 500);
            close.transform.SetAsLastSibling();              // it is there on the street as well
            if(!focus.HasValue && panel.Live && journal.Final.EndingFrame>0) { panel.MarkPage(1); panel.ReadClosingScene(); }
            else panel.ShowTab(focus.HasValue ? 3 : 0);
            if (focus.HasValue && journal.Has(focus.Value) && (uint)focus.Value < Names.Length)
                panel.Inspect((int)focus.Value);
            MenuPause.Hold();
            panel.held = true;
            return panel;
        }

        private void ClueCard(int id, bool known, float x, float y, UnityEngine.Events.UnityAction open)
        {
            var card = JournalArt.Card(page, "Evidence" + id, known ? "card-1" : "card-0", known ? EvidenceName(id) : "?", x, y, 144, known);
            card.onClick.AddListener(open);
            if (!known) return;
            var sign = JournalArt.Put(card.transform, "Sign", "clue" + id, 0, 0).rectTransform;
            sign.anchoredPosition = new Vector2(75 - sign.sizeDelta.x * .5f, -45 + sign.sizeDelta.y * .5f);
        }

        /// <summary>The paper a page of the ledger is written on, with its seal.</summary>
        private void Strip(int row, bool known)
        {
            JournalArt.Put(page, "Strip" + row, known ? "strip" : "strip-0", 8, row * 100 + 2);
        }

        /// <summary>Somebody's face in a round window.</summary>
        private void Medallion(int who, float x, float y)
        {
            JournalArt.Put(page, "Frame" + who, "face", x, y);
            var window = Node(page, "Window" + who);
            At(window, x + 15, y + 5, 78, 80);
            window.gameObject.AddComponent<RectMask2D>();
            var face = Icon(window, "Face" + who, FarlightScene.Portrait(who));
            if (!face.sprite) return;
            // The head is what is looked at: it lies this far above the feet.
            Vector2 size = face.sprite.rect.size * 3f, foot = face.sprite.pivot * 3f;
            At(face, 39 - foot.x, 40 - (size.y - foot.y) + 72, size.x, size.y);
        }

        private void Clear()
        {
            ReleaseSilence();
            Sink(false);
            WayOut(false);
            foreach (Transform child in page)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        private void Line(int index, string words)
        {
            At(Label(page, "Line" + index, words, 34, Ink, TextAnchor.MiddleCenter),
                20, index * 100, 1260, 98);
        }

        private void ShowTab(int index)
        {
            Clear();
            MarkPage(index);
            EndMarketSong();
            EndStorySong();
            pair.Clear();
            switch (index)
            {
                case 0: Today(); break;
                case 1:
                    for (int p = 1; p <= 5; p++) if(p<4 || !Live) Strip(p - 1, book.HasPage(p));
                    for (int p = 1; p <= 5; p++) if(p<4 || !Live) Line(p - 1, book.HasPage(p) ? (p == 1 ? "The Hollow Coin" : p == 2 ? "The Black Ledger" : p == 3 ? "The Unsent Letter" : p == 4 ? "The Empty Seal" : "The Final Account") : p + "   ---");
                    if(Live)
                    {
                        MirrorLinks();
                        ActionAt("PageFour","The Empty Seal",0,305,625,SealPage,Skin.Plum);
                        ActionAt("PageFive","The Final Account",644,305,642,FinalPage,Skin.Gold);
                    }
                    if(Live) ActionAt("PageThree","The Unsent Letter",410,397,465,LetterPage,Skin.Gold);
                    if(Live) ActionAt("Witnesses","Witnesses",0,397,390,Witnesses,Skin.Blue);
                    if(Live && (book.Has(DebtClue.Note) || book.HasPage(2))) ActionAt("ReadNote","Barter Note",896,397,390,Note,Skin.Gold);
                    break;
                case 2: if(Live) Orders(); break;
                case 3:
                    bool both=Live && book.Has(DebtClue.Signature) && (book.Road.AllShops || book.Road.Settled);
                    for (int i = 0; i < 12; i++)
                    {
                        if(i==11 && Live)
                        {
                            bool signed=book.Has(DebtClue.Signature);
                            bool town=book.Road.AllShops || book.Road.Settled;
                            if(signed)
                                ClueCard(11,true,868,300,()=>ReadFile(()=>ShowTab(3)));
                            if(town)
                                ActionAt("PlumQuestions","Plumhollow",signed?1038:868,signed?412:300,signed?250:418,()=>
                                    new PlumInvestigation(world,book,page,()=>ShowTab(3)).Show(),Skin.Gold);
                            if(signed || town) continue;
                        }
                        int id = i;
                        bool known = i < 11 && book.Has((DebtClue)i);
                        ClueCard(i, known, i % 3 * 434, i / 3 * 100, () => StoryCard(id));
                    }
                    if (Live && book.Has(DebtClue.Collar))
                        ActionAt("Question", "Who is Nightpaw?", 0, 412, 303, Puzzle, Skin.Plum);
                    if(Live && book.Has(DebtClue.Minute)) ActionAt("Q2","The Lamps",both?311:311,412,both?174:238,()=>Deduction(2),Skin.Plum);
                    if(Live && book.Has(DebtClue.DueDate)) ActionAt("Q3","The Dungeon",both?493:557,412,both?174:238,()=>Deduction(3),Skin.Plum);
                    if(Live && (book.Has(DebtClue.Postmark)||book.Has(DebtClue.Lantern))) ActionAt("Q4","The Trader",both?675:803,412,both?174:238,()=>Deduction(4),Skin.Plum);
                    if(Live && book.Solved(4)) ActionAt("Q5","The Mask",both?857:1049,412,both?174:238,()=>Deduction(5),Skin.Plum);
                    break;
                case 4:
                    Line(0, book.HasPage(1) ? "Nightpaw" : "---");
                    if(Live) MemoryButton();
                    if(Live && Fair.HasNews(world.Day)) ActionAt("News","Rook",0,0,408,NewsArchive,Skin.Blue);
                    for (int n=0;n<8;n++)
                    {
                        if (!book.Visit.Met(n)) continue;
                        Medallion(n,n%2*653,96+n/2*99);
                        string points=book.Visit.Points(n)>0 ? "   "+book.Visit.Points(n)+" / 100" : "";
                        At(Label(page, "Known"+n, FarlightScene.People[n]+points, 34, Ink, TextAnchor.MiddleCenter),
                            n%2*653+118,96+n/2*99,500,84);
                    }
                    break;
                default: Line(1, "---"); break;
            }
        }

        private void Inspect(int id, bool found = false)
        {
            Clear();
            Art(id);
            if(id==2) At(Icon(page,"Script",FantasyMerchant.World.WorldArt.Get("thirdYellow")),63,346,306,103);
            for (int i = 0; i < Lines[id].Length; i++)
                At(Label(page, "Line" + i, Lines[id][i], 31, Ink, TextAnchor.MiddleCenter), 430, i*101, 855, 98);
            if (id == 0) DebtSounds.Play(this, false);
            else FantasyMerchant.Sounds.SoundHost.Noise(id == 1 ? "tick" : "paper", .6f);
            var back = Press(page, "Back", "Back", Skin.Blue, 30);
            At(back, 500, 415, 300, 81);
            JournalArt.Dress(back, Skin.Blue, 300);
            back.onClick.AddListener(() => { if (found && id == 0) DriversEar(); else ShowTab(3); });
        }

        public void Close()
        {
            if(activeSeller>=0 && MarketOpen && !Fair.Received(activeSeller) && Fair.Stars(activeSeller)>=3)
            { LeaveCounter(activeSeller,Close); return; }
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        private static void EndMarketSong()
        {
            if (FantasyMerchant.Sounds.SoundHost.PieceNow == "lantern_fair")
                FantasyMerchant.Sounds.SoundHost.EndPiece();
        }

        private void OnDisable()
        {
            EndMarketSong();
            EndStorySong();
            ReleaseSilence();
            if (!held) return;
            held = false;
            MenuPause.Release();
        }
    }
}
