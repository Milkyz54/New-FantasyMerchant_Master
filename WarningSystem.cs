// WarningSystem.cs
// Visual Feedback & Warning System
// - อาคาร < 25% → ส่ง event ให้ UI แสดงควัน / ไฟกระพริบ
// - Economy ขาดทุนต่อเนื่อง → แสดง Net Loss warning
// - Crisis event → full-screen alert

using System.Collections.Generic;
using UnityEngine;

public enum WarningType
{
    BuildingCritical,    // อาคาร < threshold
    BuildingCollapsed,   // อาคารพัง (durability = 0)
    EconomyLoss,         // ขาดทุนต่อเนื่อง 3+ วัน
    EconomyBankruptcy,   // ใกล้ล้มละลาย
    CrisisEvent,         // seasonal crisis event
    EnvironmentPolluted, // carbon สูง
    LoanDueSoon,         // หนี้ใกล้ครบกำหนด
}

[System.Serializable]
public class WarningAlert
{
    public WarningType type;
    public string      targetID;    // buildingID หรือ "" ถ้าเป็น global
    public string      messageTH;
    public float       severity;    // 0–1
    public bool        isActive;
}

public class WarningSystem : MonoBehaviour
{
    public static WarningSystem Instance { get; private set; }

    private List<WarningAlert> _activeAlerts = new();

    public IReadOnlyList<WarningAlert> ActiveAlerts => _activeAlerts;

    // Events สำหรับ UI listener
    public event System.Action<WarningAlert>  OnAlertAdded;
    public event System.Action<WarningType, string> OnAlertCleared; // type, targetID

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        // subscriptions ย้ายไป Start() เพื่อให้ระบบอื่น Awake ก่อน (GameBootstrapper order)
    }

    void Start()
    {
        // BUG FIX: subscribe ใน Start ไม่ใช่ Awake
        // ป้องกัน race condition ที่ Instance ยังเป็น null ตอน Awake
        if (EnvironmentAffector.Instance != null)
            EnvironmentAffector.Instance.OnLevelChanged += HandleEnvironmentChanged;
        else
            Debug.LogWarning("[WarningSystem] EnvironmentAffector ไม่พร้อม");

        if (BankruptcyManager.Instance != null)
            BankruptcyManager.Instance.OnCrisisLevelChanged += HandleCrisisChanged;
        else
            Debug.LogWarning("[WarningSystem] BankruptcyManager ไม่พร้อม");

        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnEventStarted += HandleEventStarted;
        else
            Debug.LogWarning("[WarningSystem] GameTimeManager ไม่พร้อม");
    }

    void OnDestroy()
    {
        if (EnvironmentAffector.Instance != null)
            EnvironmentAffector.Instance.OnLevelChanged -= HandleEnvironmentChanged;
        if (BankruptcyManager.Instance != null)
            BankruptcyManager.Instance.OnCrisisLevelChanged -= HandleCrisisChanged;
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnEventStarted -= HandleEventStarted;
    }

    // ==================== Main Evaluate (called from DailyCycleManager) ====================

    public void EvaluateAll(List<BuildingInstance> buildings)
    {
        EvaluateBuildings(buildings);
        EvaluateEconomy();
        EvaluateLoan();
    }

    void EvaluateBuildings(List<BuildingInstance> buildings)
    {
        foreach (var b in buildings)
        {
            if (b?.data == null) continue;
            string id = b.data.buildingID;
            // BUG B FIX: use DurabilityPercent property and IsOperational
            // b.currentDurability (lowercase) does not exist — _currentDurability is private
            float pct = b.DurabilityPercent;

            if (!b.IsOperational) // durability <= collapsedThreshold
            {
                AddAlert(WarningType.BuildingCollapsed, id,
                    $"⚠ {b.data.buildingNameTH} พังแล้ว! รายได้ = 0", 1.0f);
            }
            else if (pct <= 0.25f)
            {
                AddAlert(WarningType.BuildingCritical, id,
                    $"🔥 {b.data.buildingNameTH} สภาพวิกฤต ({pct*100:F0}%)", 0.75f);
            }
            else
            {
                ClearAlert(WarningType.BuildingCritical, id);
                ClearAlert(WarningType.BuildingCollapsed, id);
            }
        }
    }

    void EvaluateEconomy()
    {
        if (EconomicLedger.Instance == null) return;

        int lossDays = EconomicLedger.Instance.ConsecutiveLossDays();
        if (lossDays >= 3)
        {
            var net = EconomicLedger.Instance.Today.netProfit;
            AddAlert(WarningType.EconomyLoss, "",
                $"📉 ขาดทุนต่อเนื่อง {lossDays} วัน | Net เมื่อวาน: {net:+#;-#;0}", 0.6f);
        }
        else
            ClearAlert(WarningType.EconomyLoss, "");

        if (BankruptcyManager.Instance?.CurrentCrisisLevel == CrisisLevel.Critical)
        {
            AddAlert(WarningType.EconomyBankruptcy, "",
                $"💸 ใกล้ล้มละลาย! เงินเหลือ {Inventory.Instance?.gold} ทอง", 1.0f);
        }
        else
            ClearAlert(WarningType.EconomyBankruptcy, "");
    }

    void EvaluateLoan()
    {
        if (BankruptcyManager.Instance == null) return;
        int daysLeft = BankruptcyManager.Instance.DaysUntilLoanDue();
        if (daysLeft >= 0 && daysLeft <= 2)
        {
            AddAlert(WarningType.LoanDueSoon, "",
                $"⏰ หนี้ครบกำหนดใน {daysLeft} วัน!", 0.8f);
        }
        else
            ClearAlert(WarningType.LoanDueSoon, "");
    }

    // ==================== Event Handlers ====================

    void HandleEnvironmentChanged(EnvironmentLevel level)
    {
        if (level >= EnvironmentLevel.Polluted)
            AddAlert(WarningType.EnvironmentPolluted, "",
                $"🌫 มลพิษสูง! ฮีโร่ล้าเร็วขึ้น x{EnvironmentAffector.Instance.FatigueMultiplier:F1}", 0.5f);
        else
            ClearAlert(WarningType.EnvironmentPolluted, "");
    }

    void HandleCrisisChanged(CrisisLevel level)
    {
        // EvaluateEconomy จะจัดการใน next tick
    }

    void HandleEventStarted(ActiveSeasonalEvent ev)
    {
        if (ev.type == "วิกฤตการณ์")
            AddAlert(WarningType.CrisisEvent, ev.eventID,
                $"🚨 เหตุการณ์วิกฤต: {ev.nameTH}!", 1.0f);
    }

    // ==================== Alert Management ====================

    public void AddAlert(WarningType type, string targetID, string msg, float severity)
    {
        // ไม่ซ้ำ
        var existing = _activeAlerts.Find(a => a.type == type && a.targetID == targetID);
        if (existing != null)
        {
            existing.messageTH = msg;
            existing.severity  = severity;
            return;
        }
        var alert = new WarningAlert
        {
            type = type, targetID = targetID,
            messageTH = msg, severity = severity, isActive = true
        };
        _activeAlerts.Add(alert);
        Debug.Log($"[Warning] {msg}");
        OnAlertAdded?.Invoke(alert);
    }

    public void ClearAlert(WarningType type, string targetID)
    {
        int removed = _activeAlerts.RemoveAll(a => a.type == type && a.targetID == targetID);
        if (removed > 0) OnAlertCleared?.Invoke(type, targetID);
    }

    public bool HasAlertOfType(WarningType type) => _activeAlerts.Exists(a => a.type == type);

    /// <summary>Severity รวมทั้งหมด (0–1) สำหรับคำนวณ UI pulse intensity</summary>
    public float GetOverallSeverity()
    {
        if (_activeAlerts.Count == 0) return 0f;
        float max = 0f;
        foreach (var a in _activeAlerts) if (a.severity > max) max = a.severity;
        return max;
    }
}
