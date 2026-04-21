// DailyCycleManager.cs
// หัวใจ Day-End Tick — คุม Durability decay, Passive Income, Seasonal Event, Market Update
// ฟัง OnDayEnd จาก GameTimeManager แล้วประสาน System ทั้งหมด

using System.Collections.Generic;
using UnityEngine;

public class DailyCycleManager : MonoBehaviour
{
    public static DailyCycleManager Instance { get; private set; }

    [Header("Building Instances (populate at runtime or via Inspector)")]
    public List<BuildingInstance> cityBuildings = new();

    [Header("Event Roll")]
    [Tooltip("% โอกาสที่จะเกิด seasonal event ต่อวัน")]
    [Range(0f, 1f)] public float eventRollChance = 0.15f;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // ฟัง OnDayEnd
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnDayEnd += ProcessDayEnd;
            // BUG I FIX: reset market modifiers เมื่อ event จบ ป้องกันราคาค้างหลัง event หมดอายุ
            GameTimeManager.Instance.OnEventEnded += HandleEventEnded;
        }
        else
            Debug.LogError("[DailyCycleManager] ไม่พบ GameTimeManager!");
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnDayEnd    -= ProcessDayEnd;
            GameTimeManager.Instance.OnEventEnded -= HandleEventEnded;
        }
    }

    void HandleEventEnded(string eventID)
    {
        // BUG I FIX: clear modifier ของ event ที่จบ เพื่อให้ราคากลับสู่ปกติ
        DynamicMarket.Instance?.ClearEventModifiers();
        Debug.Log($"[DailyCycle] Event {eventID} จบ — reset market modifiers");
    }

    // ==================== MAIN TICK ====================

    void ProcessDayEnd(CalendarDate date)
    {
        Debug.Log($"[DailyCycle] === Day End: {date} ===");

        Step1_DecayBuildingDurability();
        Step2_CollectPassiveIncome(date);
        Step3_RollSeasonalEvent();
        Step4_UpdateMarketPrices();
        Step5_UpdateWarningSystem();
    }

    // ==================== STEP 1: Durability Decay ====================

    void Step1_DecayBuildingDurability()
    {
        foreach (var b in cityBuildings)
        {
            if (b?.data == null) continue;
            b.OnDayPassed();
            // BUG A FIX: use public property CurrentDurability (PascalCase), not field
            Debug.Log($"[DailyCycle] {b.data.buildingNameTH} durability → {b.CurrentDurability}/{b.data.maxDurability}");
        }
    }

    // ==================== STEP 2: Passive Income ====================

    void Step2_CollectPassiveIncome(CalendarDate date)
    {
        if (Inventory.Instance == null) return;

        int totalIncome = 0;
        int totalUpkeep = 0;

        // BUG D FIX: ไม่ต้องคูณ BankruptcyMult ซ้ำ
        // BuildingInstance.GetActualPassiveIncome() includes bankruptcyMult ภายในตัวเองแล้ว
        // การคูณซ้ำจะทำให้ penalty ถูก apply 2 รอบ (เช่น 50% penalty → เหลือ 25%)
        foreach (var b in cityBuildings)
        {
            if (b?.data == null) continue;
            int income = b.GetActualPassiveIncome(); // bankruptcyMult included inside
            int upkeep = b.data.upkeepCost_perDay;

            totalIncome += income;
            totalUpkeep += upkeep;
        }

        // รายได้ passive (net = income - upkeep)
        if (totalIncome > 0)
            Inventory.Instance.AddGold(totalIncome, TransactionType.PassiveIncome,
                $"passive income day {date.day}");

        if (totalUpkeep > 0)
            Inventory.Instance.SpendGold(totalUpkeep, TransactionType.Upkeep,
                $"building upkeep day {date.day}");

        Debug.Log($"[DailyCycle] Income={totalIncome} Upkeep={totalUpkeep} Net={totalIncome - totalUpkeep}");
    }

    // ==================== STEP 3: Seasonal Event Roll ====================

    void Step3_RollSeasonalEvent()
    {
        if (CSVLoader.Instance?.Events == null || CSVLoader.Instance.Events.Count == 0) return;
        if (GameTimeManager.Instance == null) return;

        // ไม่ roll ถ้ามี event อยู่แล้วมากกว่า 1
        if (GameTimeManager.Instance.ActiveEvents.Count >= 2) return;

        if (Random.value > eventRollChance) return;

        // เลือก event แบบ weighted (sentiment score สูง = โอกาสน้อยถ้าเป็น crisis)
        var events  = CSVLoader.Instance.Events;
        var picked  = events[Random.Range(0, events.Count)];
        GameTimeManager.Instance.TriggerEvent(picked);

        // ปรับราคาตลาดตาม event
        ApplyEventMarketEffect(picked);
    }

    void ApplyEventMarketEffect(EventSeasonData ev)
    {
        if (DynamicMarket.Instance == null) return;

        // ใช้ ev.id (EventSeasonData.id) — ไม่ใช่ ev.eventID (field นั้นไม่มีใน EventSeasonData)
        // BUG FIX: EventSeasonData ใช้ field ชื่อ 'id' ตาม CSVLoader และ Fixed_Events_Season.csv
        if (ev.id == "EV001")
            DynamicMarket.Instance.SetEventModifier("RS003", 0.7f);  // ผักลดราคา 30%
        else if (ev.id == "EV002")
        {
            DynamicMarket.Instance.SetEventModifier("RS003", 3.0f);  // ของป่า +200%
            DynamicMarket.Instance.SetEventModifier("RS002", 2.0f);
        }
        else if (ev.id == "EV003")
        {
            DynamicMarket.Instance.SetEventModifier("RS004", 6.0f);  // Iron (อาวุธ/ยา) +500%
            DynamicMarket.Instance.SetEventModifier("RS005", 4.0f);  // Crystal
        }
        else if (ev.id == "EV004")
        {
            DynamicMarket.Instance.SetEventModifier("RS002", 1.3f);  // Eco goods ดีขึ้น
        }
        else if (ev.id == "EV005")
        {
            DynamicMarket.Instance.SetEventModifier("RS003", 2.0f);  // ยา +100%
        }
    }

    // ==================== STEP 4: Market Update ====================

    void Step4_UpdateMarketPrices()
    {
        DynamicMarket.Instance?.ProcessDayEnd();
    }

    // ==================== STEP 5: Warning System ====================

    void Step5_UpdateWarningSystem()
    {
        WarningSystem.Instance?.EvaluateAll(cityBuildings);
    }

    // ==================== PUBLIC UTILITY ====================

    /// <summary>เพิ่ม building instance ใหม่ตอน build (เรียกจาก BuildingManager)</summary>
    public void RegisterBuilding(BuildingInstance b)
    {
        if (!cityBuildings.Contains(b))
            cityBuildings.Add(b);
    }

    public void UnregisterBuilding(BuildingInstance b)
        => cityBuildings.Remove(b);

    /// <summary>ดึง net income ที่คาดการณ์ไว้ต่อวัน (ก่อนหักขาดทุน)</summary>
    public int EstimateDailyNetIncome()
    {
        // BUG D FIX: GetActualPassiveIncome() already contains bankruptcyMult — don't multiply again
        int net = 0;
        foreach (var b in cityBuildings)
        {
            if (b?.data == null) continue;
            net += b.GetActualPassiveIncome() - b.data.upkeepCost_perDay;
        }
        return net;
    }
}
