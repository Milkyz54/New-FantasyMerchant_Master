using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Farm;
using FantasyMerchant.Economy;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtJournalPanel
    {
        private DebtOpening world;
        private readonly Dictionary<string,int> basket = new();
        private readonly List<DebtClue> pair = new();
        private static readonly string[] Answers = { "A courier", "Our wagon kitten", "A shopkeeper", "A stray from the lake" };
        private bool Live => world && world.Book == book;
        private void Update()
        {
            if (kitten) kitten.sprite = JournalArt.Get(Mathf.Repeat(Time.unscaledTime, 3f) < 1.5f ? "nap-0" : "nap-1");
            if (world && !Live || !ErrorModalController.IsVisible && Input.GetKeyDown(KeyCode.Escape)) Close();
        }

        private Button ActionAt(string name, string text, float x, float y, float w, Action run, Skin skin = Skin.Green)
        {
            var b = Press(page, name, text, skin, 30);
            At(b, x, y, w, 81);
            JournalArt.Dress(b, skin, w);
            b.onClick.AddListener(() => { if (b && b.isActiveAndEnabled && Live) run(); });
            return b;
        }

        private void Art(int index)
        {
            if(index==4) DrawWagon("Memento",0,50,426,285);
            else JournalArt.Put(page, "Memento", "find" + index, 0, 50);
        }

        private void Today()
        {
            if (!Live) { Line(1, "Someone swept your step before dawn."); return; }
            FairNotice();
            if(book.Final.Closed && world.Day>book.Final.SignedOn && (world.InTown || !book.Final.Open(world.Day)))
                ActionAt("Plaza","Relationships",436,415,427,PlazaPage,Skin.Plum);
            if(!world.InTown && (book.Fourth.Coming(world.Day) || book.Fourth.CanClaim(world.Day)))
                ActionAt("Count","Valerian",876,141,401,CountMenu,Skin.Plum);
            if(FinalAccount.Pages(book) && !world.InTown && ((world.LakeHour || world.InkHour) && !book.Final.Closed || book.Final.Closed && book.Final.Open(world.Day)))
                ActionAt("FinalNotice",book.Final.Festival(world.Day)?"Festival":book.Final.Due(world.Day)?"Sign again":"The Final Account",
                    436,415,427,FinalPage,Skin.Gold);
            bool lake=world.NearGuest(true);
            if(lake || world.NearGuest(false))
                ActionAt("Guest",lake?(book.Third.Points>=3?"Nerissa":"???"):"Isolde",15,137,391,()=>Guest(lake),Skin.Blue);
            else if(!world.InTown && book.Third.Witch(world.Day) && world.Hour<20)
                At(Label(page,"VisitTime","Isolde   17:00 - 20:00",29,Ink),0,136,430,113);
            else if(!world.InTown && book.Third.Mermaid(world.Day) && world.Hour<23)
                At(Label(page,"VisitTime",GameLanguage.Say("Fishing bridge")+"   19:00 - 23:00",29,Ink),0,136,440,113);
            int day = world.Day;
            if(!world.InTown && book.Road.Open(day) && book.Visit.CanBoard(day))
                ActionAt("WalkRoad","Plumhollow",880,415,410,()=>FarlightScene.Board(world,this),Skin.Gold)
                    .interactable=world.AtSign && world.Hour<22 && !world.Danger;
            bool visiting = !world.InTown && book.Wagon.Arrives(day) && world.Hour < 17;
            bool chest = day >= 3 && !book.Has(DebtClue.Bell) || day >= 5 && !book.Has(DebtClue.Letter);
            bool mail = day >= book.ReceiptDay && !book.Has(DebtClue.Receipt);
            JournalArt.Put(page,"HintPaper","strip321",0,0);
            At(Label(page,"DailyHint",visiting ? "Paw prints by the house. 14:00 - 17:00" : chest ? "Check the chest inside your house." :
                mail ? "A receipt arrived in the morning mail." : RumorLine(out _),28,Ink,TextAnchor.MiddleCenter),22,4,920,80);
            ActionAt("DailyRumor","Rumor",978,0,304,Whisper,Skin.Plum);
            if (visiting) DrawWagon("Nightpaw",435,88,430,215);
            if (chest)
            {
                var clue = !book.Has(DebtClue.Bell) ? DebtClue.Bell : DebtClue.Letter;
                ActionAt("Chest", "Open chest", 0, 320, 408, () => Take(clue)).interactable = world.Inside;
            }
            if (mail) ActionAt("Mail", "Read mail", 440, 320, 410, () => Take(DebtClue.Receipt), Skin.Blue);
            if (visiting)
                ActionAt("Wagon", "Nightpaw", 880, 320, 410, Wagon, Skin.Gold).interactable = world.AtWagon;
            if (world.AtSign && !world.Danger && book.Wagon.CanOffer(day,book))
                ActionAt("Bait","Leave a fish", 0,415,350,FishChoice,Skin.Blue);
            if (book.Wagon.OfferedFor(day+1) != WagonLure.None)
                At(Label(page,"BaitHeld",ItemDatabase.GetItemDisplayName(DebtOpening.Fish(book.Wagon.OfferedFor(day+1))),26,Ink),0,415,340,80);
            if (book.Has(DebtClue.Collar) && !book.Solved(1))
                ActionAt("Question", "Who is Nightpaw?", 350, 415, 515, Puzzle, Skin.Plum);
        }

        private void FishChoice()
        {
            Clear();
            Line(0,"Leave one fish for tomorrow morning.");
            for (int i=1;i<=3;i++)
            {
                var lure = (WagonLure)i;
                string id = DebtOpening.Fish(lure);
                string label = ItemDatabase.GetItemDisplayName(id);
                ActionAt("Fish"+i,label, 130,i*97,795,() =>
                {
                    Clear();
                    Line(0,"Leave one fish for tomorrow morning.");
                    Line(1,label);
                    ActionAt("ConfirmFish","Leave a fish",655,365,570,()=> { world.Offer(lure); ShowTab(0); });
                    ActionAt("Back","Back",70,365,560,FishChoice,Skin.Blue);
                }).interactable = WagonStock.Count(id)>0;
                At(Label(page,"Chance",NightpawVisit.Chance(lure,book)+"%",34,Ink),970,i*97,180,80);
            }
            ActionAt("Back","Back",430,405,440,()=>ShowTab(0),Skin.Blue);
        }

        private void Take(DebtClue clue)
        {
            if (world.Take(clue)) Inspect((int)clue, true);
        }

        internal void Wagon()
        {
            if (world && world.AtWagon) TrophyBook.Did(41);
            Clear();
            Art(4);
            At(Label(page, "Goal", book.HasPage(1) ? "The Hollow Coin" : "60 crops, 4 or more kinds, up to 20 each.",
                37, Ink, TextAnchor.MiddleCenter), 448, 20, 810, 130);
            SeaGift(3,542,157,610,()=>world.AtWagon,Wagon);
            if (!book.HasPage(1))
                ActionAt("Pack", "Choose crops", 542, 242, 610, Cushion);
            else if (!book.Has(DebtClue.Collar))
                ActionAt("Collar", "Inspect collar", 542, 242, 610, () => Take(DebtClue.Collar));
            else ActionAt("Question", "Who is Nightpaw?", 542, 242, 610, Puzzle, Skin.Plum);
            if(Account.Result==Settlement.Town&&Account.Face)
                ActionAt("Stories","Grandfather",520,326,704,()=>WagonTale(0),Skin.Plum);
            if(book.HasPage(1)) ActionAt("Post","Send a parcel",80,329,365,Post,Skin.Plum);
            ActionAt("Return", "Back", 120, 410, 320, () => ShowTab(0), Skin.Blue);
            if (book.HasPage(1) && book.Visit.CanBoard(world.Day))
            {
                int price = book.Road.Open(world.Day)?0:book.Visit.Fare;
                var ledger = FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
                ActionAt("Board","Plumhollow   /   "+price+" G",520,410,704,
                    () => FarlightScene.Board(world,this),Skin.Gold).interactable = ledger && (price == 0 || ledger.Gold >= price);
            }
        }

        private void Pack(int start)
        {
            Clear();
            var ids = CropCatalog.All.Select(x => x.HarvestItemId).Distinct().Where(id => id!="Moonflower" && (WagonStock.Count(id)>0 || basket.ContainsKey(id))).ToList();
            int sum = basket.Values.Sum();
            At(Label(page,"Count",sum + " / 60     •     " + basket.Count + " / 4+",34, Ink, TextAnchor.MiddleCenter),0,0,1300,67);
            for (int i = start; i < Mathf.Min(ids.Count, start + 4); i++)
            {
                string id = ids[i];
                int have = WagonStock.Count(id);
                basket.TryGetValue(id, out int amount);
                float y = 70 + (i-start)*81;
                At(Label(page, "Crop", ItemDatabase.GetItemDisplayName(id), 30, Ink), 30, y, 405, 70);
                At(Label(page, "Amount", amount + " / " + have, 30, Ink), 462, y, 230, 70);
                void Set(int quantity)
                {
                    if (quantity <= 0) basket.Remove(id);
                    else basket[id] = quantity;
                    Pack(start);
                }
                int cap = Mathf.Min(20, have, 60 - sum + amount);
                ActionAt("Less"+id, "-", 713, y, 115, () => Set(amount-1), Skin.Red).interactable = amount>0;
                ActionAt("More"+id, "+", 835, y, 115, () => Set(amount+1)).interactable = amount<cap;
                ActionAt("Max"+id, "+ " + (cap-amount), 966, y, 280, () => Set(cap), Skin.Gold).interactable = amount<cap;
            }
            if (ids.Count == 0) Line(2,"60 crops, 4 or more kinds, up to 20 each.");
            ActionAt("Cancel","Back",0,413,275,Wagon,Skin.Blue);
            ActionAt("Prev","<",290,413,148,()=>Pack(start-4),Skin.Blue).interactable = start>0;
            ActionAt("Next",">",452,413,148,()=>Pack(start+4),Skin.Blue).interactable = start+4<ids.Count;
            ActionAt("Check","Review delivery",640,413,625,Review).interactable = NightpawVisit.Accepts(basket,WagonStock.Count);
        }

        private void Review()
        {
            Clear();
            Line(0,"The Hollow Coin");
            At(Label(page,"Shipment",string.Join("     ",basket.Select(row => ItemDatabase.GetItemDisplayName(row.Key)+" x"+row.Value)),31,Ink,
                TextAnchor.MiddleCenter),30,98,1240,256);
            ActionAt("Revise","Back",100,405,402,()=>Pack(0),Skin.Blue);
            ActionAt("Deliver","Give 60 crops",550,405,635,() =>
            {
                if (!world.Deliver(basket)) { Pack(0); return; }
                basket.Clear();
                SoundHost.Noise("coins_in",.45f);
                Wagon();
            });
        }

        private void Puzzle()
        {
            Clear();
            if (book.Solved(1)) { Art(4); At(Label(page,"Solved","Our wagon kitten",40,Ink),500,130,750,124); return; }
            Line(0, "Who is Nightpaw?");
            for (int i=0;i<4;i++)
            {
                var clue = (DebtClue)i;
                bool known = book.Has(clue);
                var b = ActionAt("Pick"+i, known ? Names[i] : "?", i*324, 107, 318, () =>
                {
                    if (!pair.Remove(clue) && pair.Count < 2) pair.Add(clue);
                    Puzzle();
                }, pair.Contains(clue) ? Skin.Green : Skin.Wood);
                b.interactable = known;
                if (book.Underline(1)==clue) At(Box(page,"Underline", Ink),i*324+22,187,275,4);
            }
            if (book.Mistakes(1)>0) Line(2, "Look at the repair, not the size.");
            for (int i=0;i<4;i++)
            {
                int answer = i+1;
                ActionAt("Answer"+answer, Answers[i], i%2*650, 302+i/2*94, 640, () => Guess(answer), Skin.Plum)
                    .interactable = pair.Count == 2;
            }
        }

        private void Guess(int answer)
        {
            if (pair.Count != 2) return;
            string prior = JsonUtility.ToJson(book);
            var result = book.Answer(1, pair[0], pair[1], answer, world.Day);
            if (result == DebtAnswer.Incorrect || result == DebtAnswer.Solved)
            {
                if (!world.Save()) { JsonUtility.FromJsonOverwrite(prior,book); return; }
            }
            if (result == DebtAnswer.Solved)
            {
                Puzzle();
                DebtSounds.Play(this, true);
                At(Label(page,"Purr","[A soft purr.]",32,Ink),500,264,750,90);
                return;
            }
            Clear();
            Line(1,"Look at the repair, not the size.");
            Line(2,"Try again tomorrow.");
            ActionAt("Back","Back",450,404,400,Puzzle,Skin.Blue);
        }
    }
}
