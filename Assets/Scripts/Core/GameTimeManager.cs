// GameTimeManager.cs
// ตัวกลางเวลา: วัน / ฤดูกาล / เหตุการณ์ตาม Fixed_Events_Season
// ทุกระบบที่ต้องรู้ว่า "ตอนนี้กี่โมง วันที่เท่าไหร่" ให้ดึงจากที่นี่

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Season { Spring, Summer, Autumn, Winter }

[System.Serializable]
public class CalendarDate
{
    public int  day;    // 1-based
    public int  month;  // 1-12
    public int  year;
    public float timeOfDay; // 0.0–24.0

    public override string ToString() =>
        $"Y{year} M{month:00} D{day:00} {(int)timeOfDay:00}:{(int)((timeOfDay % 1) * 60):00}";
}

[System.Serializable]
public class ActiveSeasonalEvent
{
    public string eventID;
    public string nameTH;
    public string type;
    public int    carbonImpact;
    public int    durationDaysLeft;
    public int    sentimentScore;
    public string priceEffect;
    public string marketStrategy;
}

public class GameTimeManager : MonoBehaviour
{
    public static GameTimeManager Instance { get; private set; }

    [Header("Time Settings")]
    [Tooltip("กี่วินาทีจริง = 1 ชั่วโมงในเกม")]
    public float realSecondsPerGameHour = 60f;
    [Tooltip("เริ่มต้น game ณ กี่โมง")]
    public float startTimeOfDay = 8f;

    [Header("Current State (read-only in Inspector)")]
    [SerializeField] private CalendarDate _current = new() { day=1, month=1, year=1, timeOfDay=8f };
    [SerializeField] private Season _currentSeason;

    // Events
    public event Action<CalendarDate>        OnHourChanged;
    public event Action<CalendarDate>        OnDayEnd;    // DailyCycleManager ฟัง event นี้
    public event Action<ActiveSeasonalEvent> OnEventStarted;
    public event Action<string>              OnEventEnded; // eventID

    public CalendarDate  Now          => _current;
    public Season        CurrentSeason => _currentSeason;

    private List<ActiveSeasonalEvent> _activeEvents = new();
    public  IReadOnlyList<ActiveSeasonalEvent> ActiveEvents => _activeEvents;

    private float _tickAccumulator;
    private bool _calendarLoadedFromSave;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        // [B3 FIX] ไม่ apply startTimeOfDay ใน Awake() เพราะ Bootstrapper set ค่าหลัง Awake()
        // → ย้ายไป Start() เพื่อให้ Bootstrapper มีโอกาส assign startTimeOfDay ก่อน
        _currentSeason = GetSeason(_current.month);
    }

    void Start()
    {
        // Applyค่าเริ่มต้นเฉพาะกรณีไม่ได้ถูก LoadGame เขียนมาก่อน
        if (!_calendarLoadedFromSave)
            _current.timeOfDay = startTimeOfDay;
    }

    void Update()
    {
        _tickAccumulator += Time.deltaTime;
        while (_tickAccumulator >= realSecondsPerGameHour)
        {
            _tickAccumulator -= realSecondsPerGameHour;
            AdvanceOneHour();
        }
    }

    // ==================== Advance Logic ====================

    void AdvanceOneHour()
    {
        _current.timeOfDay += 1f;
        if (_current.timeOfDay >= 24f)
        {
            _current.timeOfDay -= 24f;
            AdvanceOneDay();
        }
        OnHourChanged?.Invoke(_current);
    }

    void AdvanceOneDay()
    {
        _current.day++;
        int daysInMonth = DateTime.DaysInMonth(2000 + _current.year, _current.month);
        if (_current.day > daysInMonth)
        {
            _current.day = 1;
            _current.month++;
            if (_current.month > 12) { _current.month = 1; _current.year++; }
            _currentSeason = GetSeason(_current.month);
        }

        // ลด duration ของ event ที่กำลังดำเนินอยู่
        TickActiveEvents();

        Debug.Log($"[GameTime] Day End → {_current}");
        OnDayEnd?.Invoke(_current);
    }

    /// <summary>
    /// Runtime-friendly day advancement entry point for menu/UI actions.
    /// Keeps all day-end hooks consistent by reusing the same internal flow.
    /// </summary>
    public void AdvanceOneDayForDebug()
    {
        AdvanceOneDay();
    }

    void TickActiveEvents()
    {
        for (int i = _activeEvents.Count - 1; i >= 0; i--)
        {
            _activeEvents[i].durationDaysLeft--;
            if (_activeEvents[i].durationDaysLeft <= 0)
            {
                var id = _activeEvents[i].eventID;
                Debug.Log($"[GameTime] Event สิ้นสุด: {_activeEvents[i].nameTH}");
                OnEventEnded?.Invoke(id);
                _activeEvents.RemoveAt(i);
            }
        }
    }

    // ==================== Season ====================

    public static Season GetSeason(int month) => month switch
    {
        3 or 4 or 5  => Season.Spring,
        6 or 7 or 8  => Season.Summer,
        9 or 10 or 11 => Season.Autumn,
        _            => Season.Winter
    };

    // ==================== Event Trigger ====================

    /// <summary>เรียกจาก DailyCycleManager เพื่อ push event ที่สุ่มได้ให้กับระบบ</summary>
    public void TriggerEvent(EventSeasonData data)
    {
        if (data == null || string.IsNullOrWhiteSpace(data.id)) return;
        // ถ้ามี event เดิมอยู่แล้ว ไม่ซ้อน
        if (_activeEvents.Exists(e => e.eventID == data.id)) return;

        var ev = new ActiveSeasonalEvent
        {
            eventID          = data.id,
            nameTH           = data.nameTH,
            type             = data.type,
            carbonImpact     = data.carbonImpact,
            durationDaysLeft = data.durationDays,
            sentimentScore   = data.sentimentScore,
            priceEffect      = data.priceEffect,
            marketStrategy   = data.marketStrategy
        };
        _activeEvents.Add(ev);
        Debug.Log($"[GameTime] Event เริ่ม: {ev.nameTH} ({ev.durationDaysLeft} วัน)");
        OnEventStarted?.Invoke(ev);
    }

    public void LoadActiveEvents(List<ActiveSeasonalEvent> events)
    {
        _activeEvents = events != null ? new List<ActiveSeasonalEvent>(events) : new List<ActiveSeasonalEvent>();
        Debug.Log($"[GameTime] Active events loaded: {_activeEvents.Count}");
    }

    // ==================== Helpers ====================

    /// <summary>ดึง sentiment รวมจากทุก event ที่กำลัง active</summary>
    public float GetCombinedSentiment()
    {
        if (_activeEvents.Count == 0) return 50f; // neutral
        float sum = 0;
        foreach (var e in _activeEvents) sum += e.sentimentScore;
        return sum / _activeEvents.Count;
    }

    /// <summary>รวม carbon impact จาก event ทั้งหมดที่ active</summary>
    public int GetTotalActiveCarbonImpact()
    {
        int total = 0;
        foreach (var e in _activeEvents) total += e.carbonImpact;
        return total;
    }

    /// <summary>เช็คว่าตอนนี้มี event ประเภทวิกฤตไหม</summary>
    public bool IsInCrisisEvent()
        => _activeEvents.Exists(e => e.type == "วิกฤตการณ์");

    // BUG F FIX: เพิ่ม LoadCalendar() ที่ SaveManager ต้องการ
    /// <summary>โหลดวันเวลากลับมาหลัง Load Game</summary>
    public void LoadCalendar(int day, int month, int year, float timeOfDay)
    {
        _current.day       = Mathf.Max(1, day);
        _current.month     = Mathf.Clamp(month, 1, 12);
        _current.year      = Mathf.Max(1, year);
        _current.timeOfDay = Mathf.Clamp(timeOfDay, 0f, 23.99f);
        _currentSeason     = GetSeason(_current.month);
        _tickAccumulator   = 0f; // reset tick ป้องกัน time skip
        _calendarLoadedFromSave = true;
        Debug.Log($"[GameTime] Calendar loaded: {_current}");
    }
}
