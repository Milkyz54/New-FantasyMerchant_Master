// BankruptcyManager.cs
// ระบบตรวจสอบเงื่อนไขความล้มเหลว + Safety Net
// เปิด "กู้เงินฉุกเฉิน" หรือ "ส่งฮีโร่รับงานจ้าง" เมื่อใกล้ Game Over

using System.Collections.Generic;
using UnityEngine;

public enum CrisisLevel { Safe, Warning, Danger, Critical }

[System.Serializable]
public class LoanRecord
{
    public int  amount;
    public int  repayAmount;    // amount + interest
    public int  daysToRepay;
    public int  daysElapsed;
    public bool isDefaulted;
}

[System.Serializable]
public class PartTimeJob
{
    public string jobID;
    public string nameTH;
    public int    goldReward;
    public int    staminaCost;
    public int    durationMinutes; // เวลาที่ฮีโร่ "ไม่ว่าง"
}

public class BankruptcyManager : MonoBehaviour
{
    public static BankruptcyManager Instance { get; private set; }

    [Header("Crisis Thresholds")]
    public int  warningGoldThreshold  = 100;  // เริ่มเตือน
    public int  dangerGoldThreshold   = 50;   // เริ่มวิกฤต
    public int  criticalGoldThreshold = 0;    // ถังแตก

    [Header("Loan Settings")]
    public int   maxActiveLoan    = 1;        // กู้ได้ทีละ 1 ก้อน
    public int   maxLoanAmount    = 500;
    public float loanInterestRate = 0.20f;    // ดอกเบี้ย 20%
    public int   loanRepayDays    = 7;

    [Header("Penalty for Default")]
    [Range(0f,1f)] public float defaultPassiveIncomePenalty = 0.5f; // income ลด 50%

    private List<LoanRecord> _activeLoans = new();
    private bool _passiveIncomePenaltyActive = false;

    public CrisisLevel CurrentCrisisLevel { get; private set; } = CrisisLevel.Safe;
    public bool        HasActiveLoan      => _activeLoans.Count > 0;
    public bool        PassivePenaltyActive => _passiveIncomePenaltyActive;

    // Events
    public event System.Action<CrisisLevel>  OnCrisisLevelChanged;
    public event System.Action<LoanRecord>   OnLoanGranted;
    public event System.Action<LoanRecord>   OnLoanRepaid;
    public event System.Action<LoanRecord>   OnLoanDefaulted;

    // Part-time jobs (hardcoded จาก design; extend via CSV ได้ในอนาคต)
    public List<PartTimeJob> AvailableJobs { get; private set; } = new()
    {
        new() { jobID="PT001", nameTH="ส่งจดหมาย",       goldReward=30,  staminaCost=20, durationMinutes=5  },
        new() { jobID="PT002", nameTH="เฝ้าคลังสินค้า",  goldReward=50,  staminaCost=10, durationMinutes=10 },
        new() { jobID="PT003", nameTH="ล่ามอนสเตอร์ขั้นต้น", goldReward=80, staminaCost=40, durationMinutes=8 },
        new() { jobID="PT004", nameTH="เก็บสมุนไพร",     goldReward=40,  staminaCost=15, durationMinutes=6  },
    };

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
        if (Inventory.Instance != null)
            Inventory.Instance.OnGoldChanged += CheckCrisis;
    }

    /// <summary>
    /// [B2 FIX] เรียกจาก GameBootstrapper หลัง wire-up ทุก system เสร็จ
    /// ป้องกันกรณี Awake() subscribe event ก่อน Inventory/GameTimeManager พร้อม
    /// </summary>
    public void RewireEvents()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
        }
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnGoldChanged -= CheckCrisis;
            Inventory.Instance.OnGoldChanged += CheckCrisis;
            // trigger ทันทีเพื่อ sync CrisisLevel กับ gold ปัจจุบัน
            CheckCrisis(Inventory.Instance.gold);
        }
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
        // BUG C FIX: unsubscribe OnGoldChanged ป้องกัน memory leak
        // ถ้าไม่ unsubscribe และ Inventory ยังมีชีวิตอยู่ BankruptcyManager ที่ถูก Destroy แล้ว
        // จะยังถูกเรียกผ่าน delegate → NullReferenceException
        if (Inventory.Instance != null)
            Inventory.Instance.OnGoldChanged -= CheckCrisis;
    }

    // ==================== Crisis Check ====================

    void CheckCrisis(int currentGold)
    {
        CrisisLevel newLevel = currentGold switch
        {
            _ when currentGold <= criticalGoldThreshold => CrisisLevel.Critical,
            _ when currentGold <= dangerGoldThreshold   => CrisisLevel.Danger,
            _ when currentGold <= warningGoldThreshold  => CrisisLevel.Warning,
            _                                           => CrisisLevel.Safe
        };

        // เช็คอาคารด้วย (ถ้า BankruptcyManager รับข้อมูลอาคาร)
        // สำหรับตอนนี้ใช้แค่ gold เป็นตัวชี้วัดหลัก

        if (newLevel != CurrentCrisisLevel)
        {
            Debug.Log($"[Bankruptcy] Crisis: {CurrentCrisisLevel} → {newLevel} (Gold={currentGold})");
            CurrentCrisisLevel = newLevel;
            OnCrisisLevelChanged?.Invoke(newLevel);
        }
    }

    // ==================== Emergency Loan ====================

    /// <summary>ผู้เล่นกด "กู้เงินฉุกเฉิน" — return true ถ้าได้รับเงิน</summary>
    public bool RequestEmergencyLoan(int amount)
    {
        if (_activeLoans.Count >= maxActiveLoan)
        {
            Debug.LogWarning("[Bankruptcy] มีเงินกู้อยู่แล้ว ต้องคืนก่อน");
            return false;
        }
        amount = Mathf.Clamp(amount, 1, maxLoanAmount);
        var loan = new LoanRecord
        {
            amount       = amount,
            repayAmount  = Mathf.RoundToInt(amount * (1f + loanInterestRate)),
            daysToRepay  = loanRepayDays,
            daysElapsed  = 0,
            isDefaulted  = false
        };
        _activeLoans.Add(loan);
        Inventory.Instance?.AddGold(amount, TransactionType.EmergencyLoan, "emergency loan");
        Debug.Log($"[Bankruptcy] กู้ {amount} ทอง (ต้องคืน {loan.repayAmount} ภายใน {loanRepayDays} วัน)");
        OnLoanGranted?.Invoke(loan);
        return true;
    }

    /// <summary>ผู้เล่นคืนเงินกู้ด้วยตัวเอง</summary>
    public bool RepayLoan()
    {
        if (_activeLoans.Count == 0) return false;
        var loan = _activeLoans[0];
        if (!Inventory.Instance.HasGold(loan.repayAmount))
        {
            Debug.LogWarning($"[Bankruptcy] เงินไม่พอคืนหนี้ (ต้องการ {loan.repayAmount})");
            return false;
        }
        Inventory.Instance.SpendGold(loan.repayAmount, TransactionType.LoanRepayment, "loan repayment");
        // [B8 FIX] เก็บ reference ก่อน remove — เดิม remove แล้วค่อย invoke
        // → subscriber รับ reference ที่อาจ stale/modified แล้ว
        var repaidLoan = loan;
        _activeLoans.RemoveAt(0);
        // [B9 FIX] reset penalty เฉพาะเมื่อไม่มี defaulted loan เหลืออยู่
        // เดิม reset ทันทีแม้ยังมี loan อื่น default อยู่
        _passiveIncomePenaltyActive = _activeLoans.Exists(l => l.isDefaulted);
        Debug.Log($"[Bankruptcy] คืนหนี้สำเร็จ");
        OnLoanRepaid?.Invoke(repaidLoan);
        return true;
    }

    // ==================== Part-Time Jobs ====================

    /// <summary>ส่งฮีโร่ไปทำงานพาร์ทไทม์ — return goldReward ถ้าสำเร็จ</summary>
    public int DoPartTimeJob(string jobID)
    {
        var job = AvailableJobs.Find(j => j.jobID == jobID);
        if (job == null) return 0;

        // TODO: ตรวจ stamina จาก HeroManager ก่อน
        Inventory.Instance?.AddGold(job.goldReward, TransactionType.GoldIn, $"part-time:{job.nameTH}");
        Debug.Log($"[Bankruptcy] งานพาร์ทไทม์ '{job.nameTH}' → +{job.goldReward} ทอง");
        return job.goldReward;
    }

    // ==================== Day End ====================

    void HandleDayEnd(CalendarDate date)
    {
        // อัปเดต loan countdown
        for (int i = _activeLoans.Count - 1; i >= 0; i--)
        {
            _activeLoans[i].daysElapsed++;
            if (_activeLoans[i].daysElapsed >= _activeLoans[i].daysToRepay && !_activeLoans[i].isDefaulted)
            {
                Debug.LogWarning($"[Bankruptcy] เงินกู้ผิดนัด! income ลด {defaultPassiveIncomePenalty*100}%");
                _activeLoans[i].isDefaulted = true;
                _passiveIncomePenaltyActive = true;
                OnLoanDefaulted?.Invoke(_activeLoans[i]);
            }
        }

        // Re-evaluate crisis
        if (Inventory.Instance != null)
            CheckCrisis(Inventory.Instance.gold);
    }

    /// <summary>ตัวคูณ passive income (ลงโทษกรณีผิดนัดชำระ)</summary>
    public float GetPassiveIncomeMultiplier()
        => _passiveIncomePenaltyActive ? (1f - defaultPassiveIncomePenalty) : 1f;

    /// <summary>จำนวนวันที่เหลือก่อนหนี้ครบกำหนด</summary>
    public int DaysUntilLoanDue()
    {
        if (_activeLoans.Count == 0) return -1;
        var l = _activeLoans[0];
        return Mathf.Max(0, l.daysToRepay - l.daysElapsed);
    }

    // BUG H FIX: เพิ่ม Save/Load methods ที่ SaveManager ต้องการ
    /// <summary>ดึงข้อมูล loan ทั้งหมดสำหรับ SaveManager</summary>
    public List<LoanRecord> GetActiveLoans() => new List<LoanRecord>(_activeLoans);

    /// <summary>โหลดข้อมูล loan กลับมาหลัง Load Game</summary>
    public void LoadLoans(List<LoanRecord> loans, bool penaltyActive)
    {
        _activeLoans.Clear();
        if (loans != null) _activeLoans.AddRange(loans);
        _passiveIncomePenaltyActive = penaltyActive;
        // Re-evaluate crisis ตาม gold ปัจจุบัน
        if (Inventory.Instance != null)
            CheckCrisis(Inventory.Instance.gold);
        Debug.Log($"[Bankruptcy] Loans loaded: {_activeLoans.Count} active, penalty={penaltyActive}");
    }
}
