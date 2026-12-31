using System;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public enum DebtClue { Bell, Collar, Letter, Receipt, Minute, Note, DueDate, Trader, Lantern, Postmark, Clerk, Signature }
    public enum DebtAnswer { Unavailable, WaitUntilTomorrow, Incorrect, Solved }

    // One instance per loaded world. Store stable IDs only, never translated strings.
    [Serializable]
    public sealed partial class DebtJournal
    {
        [SerializeField] private NightpawVisit wagon = new NightpawVisit();
        public NightpawVisit Wagon => wagon ??= new NightpawVisit();

        [SerializeField] private FarlightVisit visit = new FarlightVisit();
        public FarlightVisit Visit => visit ??= new FarlightVisit();

        [SerializeField] private LanternFair fair = new LanternFair();
        [SerializeField] private ThirdPage third=new ThirdPage();
        [SerializeField] private FourthPage fourth=new FourthPage();
        [SerializeField] private FinalAccount finalAccount=new FinalAccount();
        public FinalAccount Final=>finalAccount??=new FinalAccount();
        public FourthPage Fourth=>fourth??=new FourthPage();
        public ThirdPage Third=>third??=new ThirdPage();
        public LanternFair Fair => fair ??= new LanternFair();

        [SerializeField] private int firstReceiptDay;
        [SerializeField] private int clues;
        [SerializeField] private int pages;
        [SerializeField] private int solved;
        [SerializeField] private int[] mistakes = new int[6];
        [SerializeField] private int[] lastMistake = new int[6];

        public int ReceiptDay => Math.Max(9, firstReceiptDay);
        public int FirstWagonDay => ReceiptDay + 1;
        public int FishBonus => Solved(1) ? 3 : 0;

        public static DebtJournal Start(int day)
        {
            // An existing world which already passed the opening gets two separate mornings.
            return new DebtJournal { firstReceiptDay = day >= 10 ? Math.Min(day, int.MaxValue - 2) + 1 : 9 };
        }

        public DebtJournal Copy()
        {
            var result = (DebtJournal)MemberwiseClone();
            result.lastHeard = lastHeard == null ? new int[Rumors] : (int[])lastHeard.Clone();
            result.wagon = Wagon.Copy();
            result.visit = Visit.Copy();
            result.road = Road.Copy();
            result.fair = Fair.Copy();
            result.mint = Mint.Copy();
            result.third = Third.Copy();
            result.fourth = Fourth.Copy();
            result.finalAccount = Final.Copy();
            result.mistakes = Six(mistakes);
            result.lastMistake = Six(lastMistake);
            return result;
        }

        private static int[] Six(int[] source)
        {
            var result = new int[6];
            if (source != null) Array.Copy(source, result, Math.Min(6, source.Length));
            return result;
        }

        [SerializeField] private PlumRoad road=new PlumRoad();
        public PlumRoad Road=>road??=new PlumRoad();

        // Accept a resolved page five in the same save transaction as the main story.
        public bool ApplyRoadEnding(RoadEnding result,int day)
        {
            if(!HasPage(5) || !Road.Settle(result,day)) return false;
            if(result==RoadEnding.Town) Visit.TownGift();
            return true;
        }

        private static int Bit(int index, int count) => index >= 0 && index < count ? 1 << index : 0;
        public bool Has(DebtClue clue) => (clues & Bit((int)clue, 12)) != 0;
        public bool HasPage(int page) => (pages & Bit(page - 1, 5)) != 0;
        public bool Solved(int question) => (solved & Bit(question - 1, 6)) != 0;

        internal bool CommitCoin(Func<bool> persist)
        {
            if (!RecordPage(1)) return false;
            bool saved = false;
            try { saved = persist(); return saved; }
            finally { if (!saved) pages &= ~1; }
        }

        public bool RecordPage(int page)
        {
            if (page < 1 || page > 5 || HasPage(page)) return false;
            if (page > 1 && page != 3 && !HasPage(1)) return false;
            if (page == 5 && (pages & 15) != 15) return false;
            pages |= Bit(page - 1, 5);
            return true;
        }

        public bool Collect(DebtClue clue, int day)
        {
            if (day < 1 || Bit((int)clue, 12) == 0 || Has(clue)) return false;
            if (clue == DebtClue.Bell && day < 3 || clue == DebtClue.Letter && day < 5 ||
                clue == DebtClue.Receipt && day < ReceiptDay ||
                clue == DebtClue.Collar && (!HasPage(1) || day < FirstWagonDay)) return false;
            clues |= Bit((int)clue, 12);
            return true;
        }

        private const string Pairs = "ABDEGHIJCFKL";
        private const string Answers = "231423";
        private static DebtClue Evidence(int q, int offset) => (DebtClue)(Pairs[(q - 1) * 2 + offset] - 'A');
        public int Mistakes(int q) => q >= 1 && q <= 6 ? mistakes[q - 1] : 0;
        public DebtClue? Underline(int q) => Mistakes(q) >= 3 && !Solved(q) && Has(Evidence(q, 0))
            ? Evidence(q, 0) : (DebtClue?)null;

        public DebtAnswer Answer(int q, DebtClue left, DebtClue right, int choice, int day)
        {
            if (q < 1 || q > 6 || day < 1 || choice < 1 || choice > 4 || Solved(q) ||
                q == 5 && !Solved(4) || left == right || !Has(left) || !Has(right)) return DebtAnswer.Unavailable;
            if (lastMistake[q - 1] >= day) return DebtAnswer.WaitUntilTomorrow;
            var a = Evidence(q, 0);
            var b = Evidence(q, 1);
            if (choice == Answers[q - 1] - '0' && (left == a && right == b || left == b && right == a))
            {
                solved |= Bit(q - 1, 6);
                return DebtAnswer.Solved;
            }
            lastMistake[q - 1] = day;
            mistakes[q - 1] = Math.Min(mistakes[q - 1], int.MaxValue - 1) + 1;
            return DebtAnswer.Incorrect;
        }
    }
}
