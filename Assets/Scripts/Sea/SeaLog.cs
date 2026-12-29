using System;
using System.Runtime.CompilerServices;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>What a save remembers of The Long Blue.</summary>
    [Serializable]
    public sealed class SeaLog
    {
        // Unity may make an empty object for a field that an older save does not have; version 0 is such a one.
        public int version;
        public int seed;

        /// <summary>The fare is paid and the hero is on board. Loading at sea goes on from here and asks for nothing.</summary>
        public bool aboard;
        public float boatX, boatY;
        public bool facesLeft;

        public int trips;
        public bool metWake;
        public int sunsetDay;
        public int raidDay;

        /// <summary>The Sea Book and Noland's purse (round 7B).</summary>
        public SeaCatchLog fish = new();

        /// <summary>Pearlmere (round 7B): how far the story has come, and what was bought there.</summary>
        public Pearlmere.PearlLog pearl = new();

        public const int Current = 1;

        public Vector2 Boat
        {
            get => new(boatX, boatY);
            set => (boatX, boatY) = (value.x, value.y);
        }

        public static SeaLog Start(int seed) => new() { version = Current, seed = seed, Boat = SeaMap.Start };

        public SeaCatchLog Fish => fish ??= new SeaCatchLog();
        public Pearlmere.PearlLog Pearl => pearl ??= new Pearlmere.PearlLog();

        public SeaLog Copy()
        {
            var copy = (SeaLog)MemberwiseClone();
            copy.fish = Fish.Copy();
            copy.pearl = Pearl.Copy();
            return copy;
        }

        public bool Comes(int day) => SeaRules.Comes(seed, day);

        /// <summary>Whether the boat takes anybody now. On a day on which a boss comes to the town it stays where it is.</summary>
        public bool Sails(int day, int hour) => Comes(day) && raidDay != day && SeaRules.CanBoard(hour);

        /// <summary>One fare for one boarding, the way back included. False when it was not paid; somebody on board already pays nothing.</summary>
        public bool Board(int day, int hour, Func<int, bool> pay)
        {
            if (aboard) return true;
            if (!Sails(day, hour) || pay == null || !pay(SeaRules.Fare)) return false;
            aboard = true;
            trips++;
            Boat = SeaMap.Start;
            facesLeft = false;
            return true;
        }

        public void Land()
        {
            aboard = false;
            Boat = SeaMap.Start;
            facesLeft = false;
        }
    }

    /// <summary>Carries the log between the running game and the save file.</summary>
    public static class SeaSaveBridge
    {
        private static readonly ConditionalWeakTable<SaveSystem, SeaLog> Logs = new();
        private static SeaLog loose;
        private static SaveSystem running;

        public static SeaLog Of(SaveSystem owner)
        {
            if (!owner) throw new ArgumentNullException(nameof(owner));
            return Logs.GetValue(owner, _ => SeaLog.Start(Guid.NewGuid().GetHashCode()));
        }

        /// <summary>The log of the running game. A scene opened by itself, without a save system, gets one of its own.</summary>
        public static SeaLog Now => Owner ? Of(running) : loose ??= SeaLog.Start(1);

        /// <summary>The save system of the running game, or null in a scene that was opened by itself.</summary>
        internal static SaveSystem Owner => running ? running : running = UnityEngine.Object.FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);

        public static int Day => (DailyCycleSystem.Instance ? DailyCycleSystem.Instance.TotalDaysElapsed : 0) + 1;

        internal static SeaLog Capture(SaveSystem owner) => Of(owner).Copy();

        internal static void Restore(SaveSystem owner, GameSaveFile file)
        {
            var saved = file.longBlue;
            var log = saved != null && saved.version >= 1 ? saved.Copy() : SeaLog.Start(SeedOf(file));
            Logs.Remove(owner);
            Logs.Add(owner, log);
        }

        /// <summary>A save from before the sea has no number of its own yet. It is taken from the file, so the same file gives the same days every time.</summary>
        internal static int SeedOf(GameSaveFile file)
        {
            unchecked
            {
                long when = file.savedAtUnixSeconds;
                return (int)(when ^ (when >> 32)) * 397 ^ file.totalGameDaysElapsed;
            }
        }
    }
}
