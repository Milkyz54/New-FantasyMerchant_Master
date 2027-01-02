using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    [Serializable]
    public sealed class TrophyProgress
    {
        public long[] counts = new long[81];
        public List<string> evidence = new();
        public bool polluted;
        public bool dungeon, defeated;
        public int planted, harvested;
        public TrophyProgress Copy()
        {
            var copy = (TrophyProgress)MemberwiseClone();
            copy.counts = new long[81];
            if (counts != null) Array.Copy(counts, copy.counts, Math.Min(81, counts.Length));
            copy.evidence = evidence == null ? new List<string>() : new List<string>(evidence);
            return copy;
        }
    }

    // Only earned numbers live outside the slot. Progress and evidence belong to the loaded save.
    public sealed partial class TrophyBook : ITrophyRecord
    {
        internal const string Key = "FantasyMerchant.Trophies.v1";
        public static TrophyBook Current { get; private set; } = new();
        private TrophyProgress slot = new();
        private readonly HashSet<int> earned = new();
        private TrophyToast toast;
        private bool loaded;
        public event Action Changed;
        public bool Has(int n) => earned.Contains(n);
        public long Count(int n) => Has(n) ? TrophyList.Get(n).Goal : n == 80 ? Total() : n >= 1 && n <= 79 ? slot.counts[n] : 0;
        internal static bool Playing => Application.isPlaying && Current.loaded && OnboardingSaveBridge.IsEntryFlowComplete()
            && !OnboardingSaveBridge.IsTitleSelectionPending && !OnboardingTitleScreenModal.IsVisible;
        internal static TrophyProgress Capture() => Current.slot.Copy();
        internal static void Load(TrophyProgress saved)
        {
            Current.slot = saved?.Copy() ?? new TrophyProgress();
            Current.restored = true;
            Current.Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Current = new TrophyBook();

        internal void Attach(Transform host)
        {
            if (!loaded)
            {
                foreach (var value in PlayerPrefs.GetString(Key, "").Split(','))
                    if (int.TryParse(value, out int n) && n is >= 1 and <= 80) earned.Add(n);
                loaded = true;
            }
            TrophyInputs.LessMotion = () => ReduceMotion.On;
            if (!toast) toast = TrophyToast.Make(host);
        }

        private int Total()
        {
            int sum = 0;
            for (int i = 1; i < 80; i++)
                if (i == 55) { if (Has(55) || Has(56)) sum++; }
                else if (i == 69) { if (Has(69) || Has(70) || Has(71)) sum++; }
                else if (i != 56 && i != 70 && i != 71 && Has(i)) sum++;
            return sum;
        }

        private void Award(int n)
        {
            if (!earned.Add(n)) return;
            PlayerPrefs.SetString(Key, string.Join(",", earned));
            PlayerPrefs.Save();
            if (toast) toast.Tell(n);
            if (n != 80 && Total() == 76) Award(80);
        }

        private void Reach(int n, long value = 1)
        {
            if (Has(n) || value <= slot.counts[n]) return;
            long goal = TrophyList.Get(n).Goal;
            slot.counts[n] = Math.Min(value, goal);
            if (value >= goal) Award(n);
            Changed?.Invoke();
        }

        private void Add(int n, int amount = 1) => Reach(n, Math.Min(slot.counts[n], int.MaxValue) + amount);
        private void Unique(int n, string id)
        {
            if (Has(n) || string.IsNullOrEmpty(id)) return;
            string key = n + ":" + id;
            if (slot.evidence.Contains(key)) return;
            slot.evidence.Add(key);
            Add(n);
        }

        internal static void Did(int n) { if (Playing) Current.Reach(n); }
        internal static void Sale(int gold)
        {
            if (!Playing || gold <= 0) return;
            Current.Reach(1);
            for (int n = 3; n <= 6; n++) Current.Add(n, gold);
            if (gold >= 2000) Current.Reach(8);
        }

        internal static void Purchase(string source, int amount, int left)
        {
            if (!Playing || amount <= 0 || left >= 10 || string.IsNullOrEmpty(source)) return;
            if (source is "NpcBuildingBuy" or "Farlight Market" or "Teacup Tackle" or "Plum Rice Bowl"
                or "Pearlmere" or "Kelp Noodles" or "Pawprint Shop" || source.StartsWith("NpcShop_", StringComparison.Ordinal)
                || source.StartsWith("WeddingShop_Buy_", StringComparison.Ordinal) || source.StartsWith("UtilityBlueprint_", StringComparison.Ordinal)
                || source.StartsWith("RobinConstruction_Buy_", StringComparison.Ordinal) || source.StartsWith("RobinFarmDeco_Buy_", StringComparison.Ordinal))
                Current.Reach(76);
        }
    }
}
