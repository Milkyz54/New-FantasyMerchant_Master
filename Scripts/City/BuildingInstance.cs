// BuildingInstance.cs
// เก็บ Runtime State ของอาคารแต่ละหลังในเมือง
// - CurrentDurability สึกหรอทุกวัน + โดน Boss Invasion
// - GetActualPassiveIncome() ลดตาม state
// - TakeDamage() รองรับทั้ง day-decay และ boss hit

using UnityEngine;

// ==================== InvasionDifficulty ====================
// กำหนดไว้ที่นี่ เพื่อให้ BuildingInstance, BossInvasionManager,
// DurabilitySystem ใช้ร่วมกันได้โดยไม่ต้องพึ่งไฟล์อื่น
public enum InvasionDifficulty { Weak, Mid, Hard }

// ==================== DurabilityState ====================
// (ประกาศไว้ที่นี่แทน DurabilitySystem เพื่อ decouple)
public enum DurabilityState { Perfect, Worn, Critical, Broken }

// ==================== BuildingInstance ====================
[System.Serializable]
public class BuildingInstance
{
    // ---- Data (set จาก Inspector หรือ BuildingManager) ----
    public BuildingDurabilityData data;

    // ---- Runtime State ----
    [SerializeField] private int _currentDurability;
    // Overclock (temporary production boost at risk)
    [SerializeField] private bool _isOverclocked = false;
    [SerializeField] private int  _overclockDaysRemaining = 0;
    [SerializeField] private float _overclockMultiplier = 1f;

    /// <summary>Durability ปัจจุบัน (0 → Broken)</summary>
    public int CurrentDurability
    {
        get => _currentDurability;
        private set => _currentDurability = Mathf.Clamp(value, 0, data != null ? data.maxDurability : 0);
    }

    // ---- Events (UI ฟัง) ----
    public event System.Action<BuildingInstance, DurabilityState> OnStateChanged;
    public event System.Action<BuildingInstance>                  OnCollapsed;
    public event System.Action<BuildingInstance>                  OnRepaired;

    private DurabilityState _lastState = DurabilityState.Perfect;

    // ==================== Constructor ====================

    public BuildingInstance(BuildingDurabilityData d)
    {
        data = d;
        _currentDurability = d != null ? d.maxDurability : 0;
        _lastState = GetState();
    }

    // ==================== State Query ====================

    /// <summary>State ปัจจุบันตาม threshold ที่ตั้งไว้ใน ScriptableObject</summary>
    public DurabilityState GetState()
    {
        if (data == null || _currentDurability <= 0)
            return DurabilityState.Broken;

        float pct = DurabilityPercent;
        if (pct <= data.collapsedThreshold / 100f) return DurabilityState.Broken;
        if (pct <= data.criticalThreshold  / 100f) return DurabilityState.Critical;
        if (pct <= 0.50f)                          return DurabilityState.Worn;
        return DurabilityState.Perfect;
    }

    /// <summary>% durability เหลืออยู่ (0.0 – 1.0)</summary>
    public float DurabilityPercent =>
        data != null && data.maxDurability > 0
            ? (float)_currentDurability / data.maxDurability
            : 0f;

    public bool IsOperational => GetState() != DurabilityState.Broken;
    public bool NeedsRepair   => GetState() == DurabilityState.Critical
                               || GetState() == DurabilityState.Broken;

    // ==================== TakeDamage ====================

    /// <summary>
    /// ฟังก์ชันหลัก: รับดาเมจจากทุกแหล่ง
    /// เรียกจาก DailyCycleManager (day-end decay) หรือ BossInvasionManager
    /// </summary>
    /// <param name="amount">จำนวน durability ที่หายไป</param>
    /// <param name="source">ชื่อแหล่งที่มา (สำหรับ Debug log)</param>
    public void TakeDamage(int amount, string source = "")
    {
        if (data == null || amount <= 0) return;

        int before = _currentDurability;
        CurrentDurability -= amount;

        Debug.Log($"[Building] {data.buildingNameTH} -{amount} dur from [{source}] " +
                  $"({before}→{_currentDurability}/{data.maxDurability})");

        CheckStateChange();
    }

    // ==================== Convenience TakeDamage Overloads ====================

    /// <summary>เรียกทุกต้นวันจาก DailyCycleManager (passive decay)</summary>
    public void OnDayPassed()
    {
        // base decay
        TakeDamage(data?.decayPerDay ?? 0, "day-decay");

        // overclock duration and risk
        if (IsOverclocked)
        {
            _overclockDaysRemaining = Mathf.Max(0, _overclockDaysRemaining - 1);
            // risk: 10% chance to explode per day (configurable externally later)
            float risk = 0.10f;
            if (Random.value <= risk)
            {
                int before = _currentDurability;
                _currentDurability = 0;
                Debug.LogWarning($"[Building] {data.buildingNameTH} ระเบิดจาก overclock! ({before}→0)");
                OnCollapsed?.Invoke(this);
                // environmental effect
                EnvironmentAffector.Instance?.AddCarbon(Mathf.RoundToInt((data?.maxDurability ?? 0) * 0.1f), "overclock-explosion");
                // visual effects
                CarbonVisualManager.Instance?.OnBuildingExplosion(this);
                ComboPopup.Instance?.ShowBuildingExplosion();
                ScreenShake.Instance?.ShakeExplosion();
            }
            if (_overclockDaysRemaining == 0)
            {
                _isOverclocked = false;
                _overclockMultiplier = 1f;
                Debug.Log($"[Building] {data.buildingNameTH} overclock ended");
                CarbonVisualManager.Instance?.OnOverclockEnded(this);
            }
        }
    }

    /// <summary>เรียกจาก BossInvasionManager ตาม invasion tier</summary>
    public void OnBossInvasion(InvasionDifficulty diff, bool burnEffect = false)
    {
        if (data == null) return;

        int dmg = diff switch
        {
            InvasionDifficulty.Weak => data.dmg_WeakInvasion,
            InvasionDifficulty.Mid  => data.dmg_MidInvasion,
            _                       => data.dmg_HardInvasion
        };
        if (burnEffect) dmg += data.dmg_InfernoBurn;

        TakeDamage(dmg, $"boss-{diff}{(burnEffect ? "+burn" : "")}");
    }

    // ==================== GetActualPassiveIncome ====================

    /// <summary>
    /// รายได้ passive จริงหลังปรับตาม durability state
    /// Perfect → 100% | Worn → 75% | Critical → 50% | Broken → 0%
    /// ใช้ตัวคูณจาก BankruptcyManager ถ้ามี (ผิดนัดชำระหนี้)
    /// </summary>
    public int GetActualPassiveIncome()
    {
        if (data == null) return 0;

        float stateMult = GetState() switch
        {
            DurabilityState.Broken   => 0.00f,
            DurabilityState.Critical => 0.50f,
            DurabilityState.Worn     => 0.75f,
            _                        => 1.00f
        };

        float bankruptcyMult = BankruptcyManager.Instance?.GetPassiveIncomeMultiplier() ?? 1f;
        float upkeepMult = DailyCycleManager.Instance?.GetUpkeepIncomeMultiplier() ?? 1f;

        float ocMult = IsOverclocked ? _overclockMultiplier : 1f;
        return Mathf.RoundToInt(data.passiveIncome_perDay * stateMult * bankruptcyMult * upkeepMult * ocMult);
    }

    /// <summary>Upkeep ต่อวัน (ไม่ลดตาม state — ต้องจ่ายเสมอ)</summary>
    public int GetDailyUpkeep() => data?.upkeepCost_perDay ?? 0;

    /// <summary>Net income ต่อวัน (income - upkeep)</summary>
    public int GetNetDailyIncome() => GetActualPassiveIncome() - GetDailyUpkeep();

    public bool IsOverclocked => _isOverclocked && _overclockDaysRemaining > 0;

    public void StartOverclock(int days, float multiplier)
    {
        if (data == null || days <= 0 || multiplier <= 1f) return;
        _isOverclocked = true;
        _overclockDaysRemaining = Mathf.Clamp(days, 1, 30);
        _overclockMultiplier = Mathf.Max(1f, multiplier);
        Debug.Log($"[Building] {data.buildingNameTH} starting overclock x{_overclockMultiplier} for {_overclockDaysRemaining} days");
        CarbonVisualManager.Instance?.OnOverclockStarted(this);
    }

    // ==================== Repair ====================

    /// <summary>ตรวจว่ามี resource พอซ่อมไหม (ดึงจาก Inventory ทั้ง hero + warehouse)</summary>
    public bool CanRepair()
    {
        var inventory = Inventory.Instance;
        if (data == null || inventory == null) return false;
        return inventory.CanAffordRepair(
            data.repairItem1ID, data.repairItem1Qty,
            data.repairItem2ID, data.repairItem2Qty,
            data.repairGoldCost);
    }

    /// <summary>
    /// ซ่อมอาคาร — หัก resource จาก Inventory แล้ว reset durability
    /// return true ถ้าสำเร็จ
    /// </summary>
    public bool Repair()
    {
        if (!CanRepair()) return false;
        if (Inventory.Instance == null) return false;

        bool paid = Inventory.Instance.PayRepairCost(
            data.repairItem1ID, data.repairItem1Qty,
            data.repairItem2ID, data.repairItem2Qty,
            data.repairGoldCost);

        if (!paid) return false;

        _currentDurability = data.maxDurability;
        Debug.Log($"[Building] ✅ {data.buildingNameTH} ซ่อมสำเร็จ (full: {data.maxDurability})");

        CheckStateChange();
        OnRepaired?.Invoke(this);
        return true;
    }

    // ==================== Save / Load ====================

    /// <summary>บันทึกแค่ currentDurability (data อยู่ใน ScriptableObject)</summary>
    public int SaveDurability() => _currentDurability;

    /// <summary>โหลด durability กลับมา (เรียกตอน Load Game)</summary>
    public void LoadDurability(int saved)
    {
        _currentDurability = Mathf.Clamp(saved, 0, data?.maxDurability ?? 0);
        _lastState = GetState();
    }

    // Overclock save/load helpers
    public int SaveOverclockDays() => _overclockDaysRemaining;
    public float SaveOverclockMultiplier() => _overclockMultiplier;
    public void LoadOverclock(int days, float multiplier)
    {
        _overclockDaysRemaining = Mathf.Max(0, days);
        _overclockMultiplier = Mathf.Max(1f, multiplier);
        _isOverclocked = _overclockDaysRemaining > 0 && _overclockMultiplier > 1f;
    }

    public (bool isOverclocked, int daysRemaining, float multiplier) GetOverclockData() =>
        (_isOverclocked, _overclockDaysRemaining, _overclockMultiplier);

    public void SetOverclockData(bool isOc, int days, float mult)
    {
        _isOverclocked = isOc;
        _overclockDaysRemaining = Mathf.Max(0, days);
        _overclockMultiplier = Mathf.Max(1f, mult);
    }

    // ==================== Internal ====================

    /// <summary>เช็คว่า state เปลี่ยนไหม ถ้าเปลี่ยน → fire event</summary>
    void CheckStateChange()
    {
        var current = GetState();
        if (current == _lastState) return;

        _lastState = current;
        OnStateChanged?.Invoke(this, current);

        if (current == DurabilityState.Broken)
        {
            Debug.LogWarning($"[Building] 💥 {data?.buildingNameTH} พังแล้ว! รายได้ = 0");
            OnCollapsed?.Invoke(this);
        }
    }
}
