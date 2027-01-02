using FantasyMerchant.Story;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Sea;

namespace FantasyMerchant.UI
{
    public sealed partial class TrophyBook
    {
        private void Check(int n, bool condition)
        {
            if (condition) Reach(n);
        }

        internal void Stories(DebtJournal journal, SeaLog sea)
        {
            if (journal != null)
            {
                var visit = journal.Visit;
                var road = journal.Road;
                Check(41, journal.Has(DebtClue.Collar));
                Check(42, visit.Trips > 0);
                Check(43, visit.Trips > 1 || visit.Trips == 1 && !visit.AtMarket(SeaSaveBridge.Day));
                int seen = 0, solved = 0;
                for (int i = 0; i < 7; i++) if (road.Observed(i)) seen++;
                for (int i = 1; i <= 3; i++) if (road.Solved(i)) solved++;
                Reach(44, seen);
                Check(45, road.Seen(PlumBeat.Tea));
                Reach(46, solved);
                Check(47, road.Seen(PlumBeat.Jun));
                if (visit.Points(3) >= 100) Unique(48, "3");
                if (visit.Points(4) >= 100) Unique(48, "4");
                if (visit.Points(7) >= 100) Unique(48, "7");
                Check(65, journal.Has(DebtClue.Bell));
                Check(66, journal.HasPage(1));
                Check(67, journal.Final.Face);
                Check(68, journal.Final.Name);
                if (journal.Final.Result is Settlement.Pay or Settlement.Town or Settlement.Sign)
                    Reach(68 + (int)journal.Final.Result);
            }
            if (sea == null) return;
            Check(49, sea.trips > 0);
            if (sea.pearl is { } pearl)
            {
                Check(50, pearl.Has(PearlClue.Receipt));
                Check(51, pearl.trips > 0);
                Check(52, pearl.Has(PearlClue.Page));
                Check(53, (pearl.back & (1 << (int)PearlDebt.Blue)) != 0);
                Check(54, pearl.trips > 0 && PearlStory.Past(pearl, "r3_pool"));
                Check(55, pearl.ending == 1);
                Check(56, pearl.ending == 2);
            }
            if (sea.paw is not { } paw) return;
            Check(57, paw.Is(PawSeen.Printed));
            Check(58, paw.crossingsDone > 0);
            Check(59, paw.Is(PawSeen.SatDown));
            Check(60, paw.Is(PawSeen.Same));
            Reach(61, (paw.Is(PawSeen.WalkA) ? 1 : 0) + (paw.Is(PawSeen.WalkB) ? 1 : 0));
            Check(62, paw.dreamDone);
            Check(63, paw.NamesBack);
            Check(64, paw.afterCloth);
        }
    }
}
