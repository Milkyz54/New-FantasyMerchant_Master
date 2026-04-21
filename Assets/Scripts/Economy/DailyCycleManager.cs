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

    [Header("Unpaid Upkeep Penalty")]
    [Tooltip("หนี้ค่าบำรุงเมืองที่ยังค้างอยู่")]
    [SerializeField] private int outstandingUpkeepDebt;
    [Tooltip("จำนวนวันที่จ่ายค่าบำรุงเมืองไม่ครบ")]
    [SerializeField] private int missedUpkeepDays;
    [Range(0f, 0.8f)] public float maxUpkeepIncomePenalty = 0.45f;
    [Range(1f, 3f)] public float maxDecayMultiplierFromDebt = 1.8f;
    [Range(0f, 0.5f)] public float maxDefensePenaltyFromDebt = 0.20f;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        EnsureDefaultBuildings();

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
        RefreshEventMarketModifiers();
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
        float upkeepDecayMultiplier = GetUpkeepDecayMultiplier();
        foreach (var b in cityBuildings)
        {
            if (b?.data == null) continue;
            b.OnDayPassed();
            if (upkeepDecayMultiplier > 1.001f)
            {
                int extraDecay = Mathf.RoundToInt(Mathf.Max(0, b.data.decayPerDay) * (upkeepDecayMultiplier - 1f));
                if (extraDecay > 0)
                    b.TakeDamage(extraDecay, "maintenance-default");
            }
            // BUG A FIX: use public property CurrentDurability (PascalCase), not field
            Debug.Log($"[DailyCycle] {b.data.buildingNameTH} durability → {b.CurrentDurability}/{b.data.maxDurability}");
        }
    }

    // ==================== STEP 2: Passive Income ====================

    void Step2_CollectPassiveIncome(CalendarDate date)
    {
        if (Inventory.Instance == null) return;

        int totalIncome = 0;
        int currentUpkeep = 0;

        // BUG D FIX: ไม่ต้องคูณ BankruptcyMult ซ้ำ
        // BuildingInstance.GetActualPassiveIncome() includes bankruptcyMult ภายในตัวเองแล้ว
        // การคูณซ้ำจะทำให้ penalty ถูก apply 2 รอบ (เช่น 50% penalty → เหลือ 25%)
        foreach (var b in cityBuildings)
        {
            if (b?.data == null) continue;
            int income = b.GetActualPassiveIncome(); // bankruptcyMult included inside
            int upkeep = b.data.upkeepCost_perDay;

            totalIncome += income;
            currentUpkeep += upkeep;
        }

        // รายได้ passive (net = income - upkeep)
        if (totalIncome > 0)
            Inventory.Instance.AddGold(totalIncome, TransactionType.PassiveIncome,
                $"passive income day {date.day}");

        int totalDue = Mathf.Max(0, currentUpkeep + OutstandingUpkeepDebt);
        int paidToday = 0;

        if (totalDue > 0)
        {
            paidToday = Mathf.Min(totalDue, Mathf.Max(0, Inventory.Instance.gold));
            if (paidToday > 0)
            {
                string desc = OutstandingUpkeepDebt > 0
                    ? $"building upkeep + arrears day {date.day}"
                    : $"building upkeep day {date.day}";
                Inventory.Instance.SpendGold(paidToday, TransactionType.Upkeep, desc);
            }
        }

        int remainingDebt = Mathf.Max(0, totalDue - paidToday);
        if (remainingDebt > 0)
        {
            outstandingUpkeepDebt = remainingDebt;
            missedUpkeepDays = Mathf.Clamp(missedUpkeepDays + 1, 0, 999);
            Debug.LogWarning(
                $"[DailyCycle] ค้างค่าบำรุงเมือง {remainingDebt} ทอง ({missedUpkeepDays} วัน) — เมืองเสื่อมเร็ว รายได้ลด ป้องกันเมืองอ่อนลง");
            DebtorNPC.Instance?.OnCityUpkeepArrears(outstandingUpkeepDebt, missedUpkeepDays);
        }
        else if (totalDue > 0)
        {
            if (OutstandingUpkeepDebt > 0 || missedUpkeepDays > 0)
                Debug.Log("[DailyCycle] ✅ ชำระค่าบำรุงเมืองและหนี้ค้างครบแล้ว");
            outstandingUpkeepDebt = 0;
            missedUpkeepDays = 0;
        }

        Debug.Log($"[DailyCycle] Income={totalIncome} UpkeepDue={totalDue} Paid={paidToday} Debt={OutstandingUpkeepDebt} Net={totalIncome - paidToday}");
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

    public void RefreshEventMarketModifiers()
    {
        if (DynamicMarket.Instance == null) return;

        DynamicMarket.Instance.ClearEventModifiers();
        var activeEvents = GameTimeManager.Instance?.ActiveEvents;
        if (activeEvents == null) return;

        foreach (var activeEvent in activeEvents)
        {
            if (activeEvent == null || string.IsNullOrWhiteSpace(activeEvent.eventID)) continue;
            var eventData = CSVLoader.Instance?.Events?.Find(ev => ev.id == activeEvent.eventID);
            if (eventData != null)
                ApplyEventMarketEffect(eventData);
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
        return net - OutstandingUpkeepDebt;
    }

    public int OutstandingUpkeepDebt => Mathf.Max(0, outstandingUpkeepDebt);
    public int MissedUpkeepDays => Mathf.Max(0, missedUpkeepDays);
    public bool HasOutstandingUpkeep => OutstandingUpkeepDebt > 0;

    public float GetUpkeepPenaltySeverity()
    {
        if (!HasOutstandingUpkeep) return 0f;
        float debtSeverity = OutstandingUpkeepDebt / 600f;
        float daySeverity = MissedUpkeepDays / 4f;
        return Mathf.Clamp01(Mathf.Max(debtSeverity, daySeverity));
    }

    public float GetUpkeepIncomeMultiplier()
        => 1f - (maxUpkeepIncomePenalty * GetUpkeepPenaltySeverity());

    public float GetUpkeepDecayMultiplier()
        => Mathf.Lerp(1f, maxDecayMultiplierFromDebt, GetUpkeepPenaltySeverity());

    public float GetCityDefensePenalty()
        => maxDefensePenaltyFromDebt * GetUpkeepPenaltySeverity();

    public void LoadUpkeepPenaltyState(int debt, int missedDays)
    {
        outstandingUpkeepDebt = Mathf.Max(0, debt);
        missedUpkeepDays = outstandingUpkeepDebt > 0 ? Mathf.Clamp(missedDays, 1, 999) : 0;
    }

    /// <summary>
    /// เพิ่มหนี้ค่าบำรุงเมืองจากแหล่งภายนอก (เช่น penalty จากการผิดนัดชำระ)
    /// ใช้ method นี้แทนการแก้ตัวแปรภายในโดยตรง เพื่อให้ state ถูก normalize และ broadcast ถูกเรียก
    /// </summary>
    public void AddOutstandingDebt(int amount, int daysIncrement = 1)
    {
        if (amount <= 0 && daysIncrement <= 0) return;
        outstandingUpkeepDebt = Mathf.Max(0, outstandingUpkeepDebt + Mathf.Max(0, amount));
        if (outstandingUpkeepDebt > 0)
            missedUpkeepDays = Mathf.Clamp(missedUpkeepDays + Mathf.Max(0, daysIncrement), 1, 999);

        Debug.LogWarning($"[DailyCycle] เพิ่มหนี้ค่าบำรุงเมือง {amount} ทอง (รวม={outstandingUpkeepDebt}) นับวันขาดชำระ={missedUpkeepDays}");
        WarningSystem.Instance?.EvaluateAll(cityBuildings);
    }

    public void EnsureDefaultBuildings()
    {
        var csv = CSVLoader.Instance;
        if (csv?.Assets == null) return;

        foreach (var asset in csv.Assets)
        {
            if (asset == null || string.IsNullOrWhiteSpace(asset.buildingID)) continue;
            if (cityBuildings.Exists(x => x?.data?.buildingID == asset.buildingID)) continue;
            var runtimeData = CreateRuntimeBuildingData(asset);
            if (runtimeData == null) continue;
            cityBuildings.Add(new BuildingInstance(runtimeData));
        }
    }

    public BuildingInstance GetOrCreateBuilding(string buildingID)
    {
        if (string.IsNullOrWhiteSpace(buildingID)) return null;

        var existing = cityBuildings.Find(x => x?.data?.buildingID == buildingID);
        if (existing != null) return existing;

        var asset = CSVLoader.Instance?.Assets?.Find(x => x.buildingID == buildingID);
        if (asset == null) return null;

        var runtimeData = CreateRuntimeBuildingData(asset);
        if (runtimeData == null) return null;

        var building = new BuildingInstance(runtimeData);
        cityBuildings.Add(building);
        return building;
    }

    BuildingDurabilityData CreateRuntimeBuildingData(AssetMaintenanceData asset)
    {
        if (asset == null || string.IsNullOrWhiteSpace(asset.buildingID)) return null;

        var incomeMeta = GlobalDataLibrary.Instance?.GetBuilding(asset.buildingID);
        var data = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        data.buildingID = asset.buildingID;
        data.buildingNameTH = asset.buildingName;
        data.maxDurability = asset.durabilityMax;
        data.decayPerDay = Mathf.Max(1, Mathf.RoundToInt(asset.decayRatePerCycle));
        data.dmg_WeakInvasion = Mathf.Max(2, Mathf.RoundToInt(asset.durabilityMax * 0.05f));
        data.dmg_MidInvasion = Mathf.Max(4, Mathf.RoundToInt(asset.durabilityMax * 0.10f));
        data.dmg_HardInvasion = Mathf.Max(6, Mathf.RoundToInt(asset.durabilityMax * 0.15f));
        data.dmg_InfernoBurn = Mathf.Max(2, Mathf.RoundToInt(asset.durabilityMax * 0.05f));
        data.criticalThreshold = Mathf.Clamp(asset.repairThresholdPct, 5, 90);
        data.collapsedThreshold = Mathf.Clamp(asset.repairThresholdPct / 2, 1, data.criticalThreshold - 1);
        data.passiveIncome_perDay = incomeMeta?.passiveIncomePerSec ?? 0;
        data.upkeepCost_perDay = incomeMeta?.upkeepPerSec ?? 0;
        data.repairItem1ID = asset.repairItemID;
        data.repairItem1Qty = 1;
        data.repairItem2ID = string.Empty;
        data.repairItem2Qty = 0;
        data.repairGoldCost = asset.repairCostGold;
        return data;
    }
}
