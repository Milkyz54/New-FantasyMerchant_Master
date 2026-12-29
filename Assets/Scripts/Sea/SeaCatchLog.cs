using System;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>What a save remembers of the fish: the Sea Book, and what Noland has paid today.</summary>
    [Serializable]
    public sealed class SeaCatchLog
    {
        public int[] caught = new int[SeaFish.Kinds];
        /// <summary>The longest of each kind, in centimetres.</summary>
        public int[] best = new int[SeaFish.Kinds];

        /// <summary>Gold paid for fish on this day, and the day.</summary>
        public int soldDay, sold;

        /// <summary>One receipt fish swims by on a seventh day, not a shoal of them.</summary>
        public int receiptDay;

        /// <summary>How many of the receipt's lines and of the isopod's letters have been read, and how many special catches were celebrated.</summary>
        public int lines, letters, joys;

        /// <summary>Whether the last letter in the isopod's bag may be read: it is addressed to the player.</summary>
        public bool lastLetter;

        /// <summary>Unity gives back shorter or empty lists for what an older save did not have.</summary>
        public SeaCatchLog Whole()
        {
            caught = Long(caught);
            best = Long(best);
            return this;
        }

        private static int[] Long(int[] kept)
        {
            if (kept != null && kept.Length == SeaFish.Kinds) return kept;
            var whole = new int[SeaFish.Kinds];
            if (kept != null) Array.Copy(kept, whole, Mathf.Min(kept.Length, whole.Length));
            return whole;
        }

        public SeaCatchLog Copy()
        {
            var copy = ((SeaCatchLog)MemberwiseClone()).Whole();
            copy.caught = (int[])copy.caught.Clone();
            copy.best = (int[])copy.best.Clone();
            return copy;
        }

        /// <summary>How many of the twenty-four are in the book.</summary>
        public int Known
        {
            get
            {
                int n = 0;
                foreach (int times in Whole().caught) if (times > 0) n++;
                return n;
            }
        }

        public int Times(SeaFish fish) => SeaFish.Page(fish.Id) is >= 0 and var page ? Whole().caught[page] : 0;

        public bool Has(SeaFish fish) => SeaFish.Page(fish.Id) is >= 0 and var page && Whole().caught[page] > 0;

        /// <summary>Writes a catch into the book. True the first time.</summary>
        public bool Write(SeaFish fish, int size, int day, out bool record)
        {
            record = false;
            int page = SeaFish.Page(fish.Id);
            if (page < 0) return false;
            Whole();
            bool first = caught[page]++ == 0;
            record = size > best[page];
            if (record) best[page] = size;
            if (fish.Art == "receipt")
            {
                receiptDay = day;
                lines = Mathf.Min(SeaWords.ReceiptLines.Length, lines + 1);
            }
            // The eighth letter is for whoever has been to Pearlmere and back for good.
            if (fish.Art == "isopod") letters = Mathf.Min(SeaWords.Letters.Length - (lastLetter ? 0 : 1), letters + 1);
            return first;
        }
    }
}
