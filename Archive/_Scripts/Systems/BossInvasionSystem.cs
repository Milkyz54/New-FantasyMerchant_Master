using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scripted boss invasion windows (default 10:00 / 15:00 / 20:00) aligned with the Boss Event design.
/// Fires once per schedule hour per in-game day. Gold rewards are intentionally small vs item drops (economy rule from data).
/// </summary>
public class BossInvasionSystem : MonoBehaviour
{
    [Serializable]
    public struct InvasionSlot
    {
        [Range(0, 23)] public int hourOfDay;
        public string bossDisplayName;
        public string difficultyLabel;
        public int rewardGold;
        public string primaryDropHint;
    }

    [SerializeField] private SimulationClock clock;
    [SerializeField] private List<InvasionSlot> schedule = new()
    {
        new InvasionSlot { hourOfDay = 10, bossDisplayName = "Goblin King", difficultyLabel = "Easy", rewardGold = 50, primaryDropHint = "Food Bundle" },
        new InvasionSlot { hourOfDay = 15, bossDisplayName = "Ogre Lord", difficultyLabel = "Medium", rewardGold = 80, primaryDropHint = "Iron Gear" },
        new InvasionSlot { hourOfDay = 20, bossDisplayName = "Fire Dragon", difficultyLabel = "Hard", rewardGold = 120, primaryDropHint = "Crystal" }
    };

    [Header("Anti farm")]
    [Tooltip("If true, each slot fires at most once per AbsoluteDay.")]
    [SerializeField] private bool oncePerDayPerSlot = true;

    private int lastClockDay = int.MinValue;
    private int lastHourBucket = -1;
    private readonly HashSet<int> firedHoursToday = new();

    public event Action<InvasionSlot, int> InvasionAnnounced;

    private void Awake()
    {
        if (clock == null)
        {
            clock = GetComponent<SimulationClock>();
            if (clock == null)
            {
                clock = FindFirstObjectByType<SimulationClock>();
            }
        }
    }

    private void Update()
    {
        if (clock == null || clock.IsPaused)
        {
            return;
        }

        if (schedule == null || schedule.Count == 0)
        {
            return;
        }

        if (clock.AbsoluteDay != lastClockDay)
        {
            lastClockDay = clock.AbsoluteDay;
            firedHoursToday.Clear();
        }

        var hourBucket = Mathf.FloorToInt(clock.TimeOfDayHours);
        if (hourBucket == lastHourBucket)
        {
            return;
        }

        lastHourBucket = hourBucket;

        foreach (var slot in schedule)
        {
            if (slot.hourOfDay != hourBucket)
            {
                continue;
            }

            if (oncePerDayPerSlot && firedHoursToday.Contains(hourBucket))
            {
                continue;
            }

            firedHoursToday.Add(hourBucket);
            InvasionAnnounced?.Invoke(slot, clock.AbsoluteDay);
            Debug.Log(
                $"[Boss Invasion] Day {clock.AbsoluteDay} {hourBucket:00}:00 — {slot.bossDisplayName} ({slot.difficultyLabel}) ~{slot.rewardGold} gold, drop: {slot.primaryDropHint}",
                this);
        }
    }
}
