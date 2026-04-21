// EconomicLedger.cs
// บันทึกทุก Transaction (gold in/out, item in/out) ไว้ใน List
// UI ดึง dailySummary ไปพล็อตกราฟกำไร/ขาดทุนได้โดยตรง

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum TransactionType
{
    GoldIn, GoldOut,        // เงินเข้า / ออก
    ItemAdded, ItemRemoved, // ไอเทมเข้า / ออก
    PassiveIncome,          // รายได้ passive ต่อวัน
    Upkeep,                 // ค่าบำรุงรักษา
    Repair,                 // ค่าซ่อม
    DungeonReward,          // รางวัลดันเจี้ยน
    BossReward,             // รางวัลบอส
    MarketSell,             // ขายของในตลาด
    MarketBuy,              // ซื้อของในตลาด
    EmergencyLoan,          // กู้เงินฉุกเฉิน
    LoanRepayment,          // คืนเงินกู้
    EventBonus,             // โบนัสจาก seasonal event
    FatigueCost,            // ค่ารักษาความล้า
    Crafting,               // ค่าคราฟ / ต้นทุนการผลิต
}

[System.Serializable]
public class Transaction
{
    public int             id;
    public TransactionType type;
    public int             goldDelta;    // บวก = เข้า, ลบ = ออก
    public string          itemID;       // null ถ้าเป็นแค่ gold tx
    public int             itemDelta;    // บวก = เข้า, ลบ = ออก
    public string          description;
    public string          timestamp;    // CalendarDate.ToString()
    public float           realTime;     // Time.realtimeSinceStartup
}

[System.Serializable]
public class DailyEconomySummary
{
    public int   day;
    public int   month;
    public int   year;
    public int   totalGoldIn;
    public int   totalGoldOut;
    public int   netProfit;       // totalGoldIn - totalGoldOut
    public int   passiveIncome;
    public int   totalUpkeep;
    public int   repairCosts;
    public int   marketRevenue;
    public int   dungeonRewards;
    public int   txCount;
}

public class EconomicLedger : MonoBehaviour
{
    public static EconomicLedger Instance { get; private set; }

    [Header("Settings")]
    [Tooltip("เก็บ transaction กี่รายการสูงสุด (FIFO)")]
    public int maxTransactions = 5000;
    [Tooltip("เก็บสรุปรายวันกี่วัน")]
    public int maxDailySummaries = 365;

    // Raw transactions
    private List<Transaction>         _txLog     = new();
    private List<DailyEconomySummary> _dailyLog  = new();
    private int                        _nextID    = 1;

    // สรุปวันปัจจุบัน (ยังไม่ปิด)
    private DailyEconomySummary _today = new();

    // Events สำหรับ UI
    public event Action<Transaction>         OnTransaction;
    public event Action<DailyEconomySummary> OnDayClosed;

    public IReadOnlyList<Transaction>         AllTransactions => _txLog;
    public IReadOnlyList<DailyEconomySummary> DailyLog        => _dailyLog;
    public DailyEconomySummary                Today           => _today;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // ฟัง day-end event จาก GameTimeManager
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    // ==================== Logging API ====================

    /// <summary>บันทึก gold transaction — เรียกจาก Inventory.SpendGold / AddGold</summary>
    public void LogGold(int delta, TransactionType type, string desc = "")
    {
        var tx = CreateTx(type, delta, null, 0, desc);
        Commit(tx);

        // อัปเดต today summary
        if (delta > 0)
        {
            _today.totalGoldIn += delta;
            if (type == TransactionType.PassiveIncome) _today.passiveIncome  += delta;
            if (type == TransactionType.DungeonReward) _today.dungeonRewards += delta;
            if (type == TransactionType.MarketSell)    _today.marketRevenue  += delta;
        }
        else
        {
            _today.totalGoldOut += -delta;
            if (type == TransactionType.Upkeep)   _today.totalUpkeep += -delta;
            if (type == TransactionType.Repair)   _today.repairCosts += -delta;
        }
        _today.netProfit = _today.totalGoldIn - _today.totalGoldOut;
        _today.txCount++;
    }

    /// <summary>บันทึก item transaction — เรียกจาก Inventory.AddItem / RemoveItem</summary>
    public void LogItem(string itemID, int delta, TransactionType type, string desc = "")
    {
        var tx = CreateTx(type, 0, itemID, delta, desc);
        Commit(tx);
        _today.txCount++;
    }

    // ==================== Day End ====================

    void HandleDayEnd(CalendarDate date)
    {
        _today.day   = date.day;
        _today.month = date.month;
        _today.year  = date.year;
        _today.netProfit = _today.totalGoldIn - _today.totalGoldOut;

        _dailyLog.Add(_today);
        if (_dailyLog.Count > maxDailySummaries)
            _dailyLog.RemoveAt(0);

        Debug.Log($"[Ledger] Day {date.day}/{date.month}/{date.year} closed | " +
                  $"Net={_today.netProfit:+#;-#;0} | In={_today.totalGoldIn} Out={_today.totalGoldOut}");

        OnDayClosed?.Invoke(_today);

        // เริ่ม today ใหม่
        _today = new DailyEconomySummary();
    }

    // ==================== Query ====================

    /// <summary>ดึงกำไร/ขาดทุน N วันล่าสุด (สำหรับพล็อตกราฟ)</summary>
    public List<(string label, int net)> GetRecentNetProfit(int days)
    {
        var result = new List<(string, int)>();
        int start  = Mathf.Max(0, _dailyLog.Count - days);
        for (int i = start; i < _dailyLog.Count; i++)
        {
            var d = _dailyLog[i];
            result.Add(($"D{d.day}/{d.month}", d.netProfit));
        }
        return result;
    }

    /// <summary>ดึง transaction ล่าสุด N รายการ</summary>
    public List<Transaction> GetRecentTransactions(int count)
    {
        int start = Mathf.Max(0, _txLog.Count - count);
        return _txLog.GetRange(start, _txLog.Count - start);
    }

    /// <summary>รายได้เฉลี่ยต่อวัน (7 วัน)</summary>
    public float AverageDailyIncome(int days = 7)
    {
        if (_dailyLog.Count == 0) return 0f;
        int  take = Mathf.Min(days, _dailyLog.Count);
        int  sum  = 0;
        for (int i = _dailyLog.Count - take; i < _dailyLog.Count; i++)
            sum += _dailyLog[i].totalGoldIn;
        return (float)sum / take;
    }

    /// <summary>เช็คว่ากำลังขาดทุนต่อเนื่องกี่วัน (ใช้ trigger crisis)</summary>
    public int ConsecutiveLossDays()
    {
        int count = 0;
        for (int i = _dailyLog.Count - 1; i >= 0; i--)
        {
            if (_dailyLog[i].netProfit < 0) count++;
            else break;
        }
        return count;
    }

    public int GetBestNetProfitRecentDays(int days, bool includeCurrentDay = true)
    {
        if (_dailyLog.Count == 0) return 0;

        int end = includeCurrentDay ? _dailyLog.Count : _dailyLog.Count - 1;
        if (end <= 0) return 0;

        int start = Mathf.Max(0, end - days);
        int best = 0;
        for (int i = start; i < end; i++)
            best = Mathf.Max(best, _dailyLog[i].netProfit);
        return best;
    }

    public DailyEconomySummary GetTodaySnapshot() => new()
    {
        day = _today.day,
        month = _today.month,
        year = _today.year,
        totalGoldIn = _today.totalGoldIn,
        totalGoldOut = _today.totalGoldOut,
        netProfit = _today.netProfit,
        passiveIncome = _today.passiveIncome,
        totalUpkeep = _today.totalUpkeep,
        repairCosts = _today.repairCosts,
        marketRevenue = _today.marketRevenue,
        dungeonRewards = _today.dungeonRewards,
        txCount = _today.txCount
    };

    // ==================== Internal ====================

    Transaction CreateTx(TransactionType type, int goldDelta, string itemID, int itemDelta, string desc)
    {
        var ts = GameTimeManager.Instance != null
            ? GameTimeManager.Instance.Now.ToString()
            : $"t={Time.realtimeSinceStartup:F0}";
        return new Transaction
        {
            id          = _nextID++,
            type        = type,
            goldDelta   = goldDelta,
            itemID      = itemID,
            itemDelta   = itemDelta,
            description = desc,
            timestamp   = ts,
            realTime    = Time.realtimeSinceStartup
        };
    }

    void Commit(Transaction tx)
    {
        _txLog.Add(tx);
        if (_txLog.Count > maxTransactions)
            _txLog.RemoveAt(0);
        OnTransaction?.Invoke(tx);
    }
}
