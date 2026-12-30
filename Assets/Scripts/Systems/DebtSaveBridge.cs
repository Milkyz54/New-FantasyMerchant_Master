using System;
using System.Runtime.CompilerServices;
using FantasyMerchant.Core;

namespace FantasyMerchant.Story
{
    [Serializable]
    public sealed class DebtSaveSnapshot
    {
        // Unity may materialize an empty inline object when loading a missing field.
        public int version;
        public DebtJournal journal;
    }

    public static class DebtSaveBridge
    {
        private static readonly ConditionalWeakTable<SaveSystem, DebtJournal> Worlds = new();

        public static DebtJournal Current(SaveSystem owner)
        {
            if (!owner) throw new ArgumentNullException(nameof(owner));
            return Worlds.GetValue(owner, _ => DebtJournal.Start(1));
        }

        internal static DebtSaveSnapshot Capture(SaveSystem owner) =>
            new DebtSaveSnapshot { version = 1, journal = Current(owner).Copy() };

        internal static void Restore(SaveSystem owner, GameSaveFile file)
        {
            int day = file.totalGameDaysElapsed > 0
                ? Math.Min(file.totalGameDaysElapsed, int.MaxValue - 1) + 1
                : Math.Max(1, file.currentDay);
            var saved = file.forgottenDebt;
            var journal = saved != null && saved.version == 1 && saved.journal != null
                ? saved.journal.Copy() : DebtJournal.Start(day);
            // Earlier page-five saves already received the town gift. Restore access only.
            if (journal.HasPage(5) && journal.Final.Closed && !journal.Road.Settled)
                journal.Road.Settle((RoadEnding)journal.Final.Result, journal.Final.SignedOn);
            Worlds.Remove(owner);
            Worlds.Add(owner, journal);
        }
    }
}
