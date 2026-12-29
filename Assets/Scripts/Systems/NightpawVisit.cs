using System;
using System.Collections.Generic;
using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.Story
{
    public enum WagonLure { None, Common, Rare, Dragon }

    [Serializable]
    public sealed class NightpawVisit
    {
        [SerializeField] private int morning;
        [SerializeField] private int visit;
        [SerializeField] private int missed;
        [SerializeField] private bool deferred;
        [SerializeField] private int baitMorning;
        [SerializeField] private WagonLure bait;
        [SerializeField] private int seed;

        public WagonLure OfferedFor(int day) => day == baitMorning ? bait : WagonLure.None;
        public bool CanOffer(int day, DebtJournal book) => !book.Final.Closed && day >= book.FirstWagonDay && day >= morning &&
            day >= baitMorning && !deferred && day - visit >= 5;

        public bool Offer(int day, DebtJournal book, WagonLure fish)
        {
            if (!CanOffer(day, book) || fish < WagonLure.Common || fish > WagonLure.Dragon) return false;
            baitMorning = day + 1;
            bait = fish;
            return true;
        }

        public void ObserveMorning(int day, DebtJournal book)
        {
            if (day < book.FirstWagonDay || day <= morning) return;
            if (seed == 0) seed = new System.Random().Next(1, int.MaxValue);
            int first = Math.Max(day - 120, Math.Max(book.FirstWagonDay, morning + 1));
            for (int d = first; ; d++)
            {
                var rng = new System.Random(unchecked(seed ^ (d * 7919)));
                Dawn(d, book, OfferedFor(d), rng.Next(100), false);
                if (d == day) break;
            }
        }

        public NightpawVisit Copy() => (NightpawVisit)MemberwiseClone();

        public static int Chance(WagonLure lure, DebtJournal book)
        {
            switch (lure)
            {
                case WagonLure.Common: return 18 + book.FishBonus;
                case WagonLure.Rare: return 24 + book.FishBonus;
                case WagonLure.Dragon: return 45 + book.FishBonus;
                default: return 12;
            }
        }

        // The scheduled afternoon service ends before evening guests arrive.
        public bool ReservesEvening(int day,DebtJournal book)=>!book.Final.Closed && Arrives(day);
        public bool Arrives(int day) => day > 0 && day == visit && !deferred;

        public bool Dawn(int day, DebtJournal book, WagonLure lure, int roll, bool higherPriority)
        {
            if (day <= morning) return Arrives(day);
            if (roll < 0 || roll >= 100) throw new ArgumentOutOfRangeException(nameof(roll));
            morning = day;
            if(book.Final.Closed)
            {
                deferred=false;
                if(book.Final.Open(day))visit=day;
                return visit==day;
            }
            if (day < book.FirstWagonDay || !deferred && visit > 0 && day - visit <= 5) return false;
            if (!deferred && day != book.FirstWagonDay && missed < 11 && roll >= Chance(lure, book))
            {
                missed++;
                return false;
            }
            deferred = higherPriority;
            if (deferred) return false;
            visit = day;
            missed = 0;
            return true;
        }

        public void RaidAtClosing(int day)
        {
            if (Arrives(day)) deferred = true;
        }

        public bool AtDoor(int day, int hour, bool raid) =>
            Arrives(day) && hour >= 14 && hour < 17 && !raid;

        // Check the exact list shown at confirmation. Never substitute other items.
        public static bool Accepts(IReadOnlyDictionary<string, int> shipment, Func<string, int> stock)
        {
            if (shipment == null || stock == null || shipment.Count < 4 || shipment.Count > 60) return false;
            var harvests = new HashSet<string>(StringComparer.Ordinal);
            foreach (var crop in CropCatalog.All) if(crop.HarvestItemId!="Moonflower") harvests.Add(crop.HarvestItemId);
            int total = 0;
            foreach (var row in shipment)
            {
                if (!harvests.Remove(row.Key) || row.Value < 1 || row.Value > 20 || stock(row.Key) < row.Value)
                    return false;
                total += row.Value;
            }
            return total == 60;
        }
    }
}
