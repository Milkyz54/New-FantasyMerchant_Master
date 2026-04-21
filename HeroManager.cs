// HeroManager.cs
// จัดการ HeroInstance ทุกตัว: spawn, salary, morale, buff tick, salary payment
// เชื่อมกับ BankruptcyManager, Inventory, EconomicLedger

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HeroManager : MonoBehaviour
{
    public static HeroManager Instance { get; private set; }

    [Header("Roster")]
    public List<HeroInstance> Heroes { get; private set; } = new();

    // Events
    public event System.Action<HeroInstance> OnHeroRecruited;
    public event System.Action<HeroInstance> OnHeroFired;
    public event System.Action<HeroInstance> OnHeroDied;

    // ---- Salary tracking ----
    private int _missedSalaryCount = 0; // วันที่ค้างค่าจ้างสะสม

    /// <summary>เปิดให้ SaveManager อ่าน/เขียนค่านี้</summary>
    public int MissedSalaryCount => _missedSalaryCount;
    public void SetMissedSalaryCount(int val) => _missedSalaryCount = Mathf.Max(0, val);

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
        else
            Debug.LogError("[HeroManager] ไม่พบ GameTimeManager!");
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    void Update()
    {
        // Tick buffs ทุก frame
        float dt = Time.deltaTime;
        foreach (var h in Heroes)
            h.TickBuffs(dt);
    }

    // ==================== Recruit / Fire ====================

    /// <summary>จ้างฮีโร่ใหม่ — return false ถ้าเงินไม่พอ</summary>
    public bool Recruit(string heroTypeID)
    {
        var data = CSVLoader.Instance?.GetHeroType(heroTypeID);
        if (data == null)
        {
            Debug.LogWarning($"[HeroManager] ไม่พบ heroTypeID: {heroTypeID}");
            return false;
        }
        int recruitCost = data.costGold;
        if (!Inventory.Instance.SpendGold(recruitCost, TransactionType.GoldOut, $"recruit:{data.heroType}"))
            return false;

        var hero = HeroInstance.FromCSV(data);
        hero.OnDied += h => OnHeroDied?.Invoke(h);
        Heroes.Add(hero);
        Debug.Log($"[HeroManager] จ้าง {hero.nameTH} ({hero.grade}) — จ่าย {recruitCost} ทอง");
        OnHeroRecruited?.Invoke(hero);
        return true;
    }

    public void Fire(HeroInstance hero)
    {
        if (!Heroes.Contains(hero)) return;
        hero.SetStatus(HeroStatus.Idle);
        Heroes.Remove(hero);
        Debug.Log($"[HeroManager] ปลด {hero.nameTH}");
        OnHeroFired?.Invoke(hero);
    }

    // ==================== Day End ====================

    void HandleDayEnd(CalendarDate date)
    {
        PaySalaries();
        UpdateAllMorale();
        ResetDailyStamina();
    }

    void PaySalaries()
    {
        int totalSalary = Heroes.Sum(h => h.costGold);
        if (totalSalary == 0) return;

        if (Inventory.Instance.HasGold(totalSalary))
        {
            Inventory.Instance.SpendGold(totalSalary, TransactionType.GoldOut, "hero salaries");
            _missedSalaryCount = 0;
            Debug.Log($"[HeroManager] จ่ายเงินเดือน {totalSalary} ทอง — ครบ");
        }
        else
        {
            _missedSalaryCount++;
            Debug.LogWarning($"[HeroManager] ค้างเงินเดือน! ({_missedSalaryCount} วัน)");
            WarningSystem.Instance?.AddAlert(
                WarningType.EconomyLoss, "",
                $"💸 ค้างเงินเดือนฮีโร่ {_missedSalaryCount} วัน! Morale ลด", 0.7f);
        }
    }

    void UpdateAllMorale()
    {
        bool paid = _missedSalaryCount == 0;
        foreach (var h in Heroes)
            h.UpdateMorale(paid, _missedSalaryCount);
    }

    void ResetDailyStamina()
    {
        // ฮีโร่ที่ไม่ได้ทำงาน (Idle/Resting) ฟื้น Stamina เต็ม
        foreach (var h in Heroes)
        {
            if (h.Status == HeroStatus.Idle || h.Status == HeroStatus.Resting)
            {
                h.RestoreStamina(h.maxStamina);
                h.ReduceFatigue(0.3f); // พักผ่อนลด fatigue
            }
        }
    }

    // ==================== Queries ====================

    /// <summary>ฮีโร่ที่ว่างพร้อมส่งลง dungeon / invasion</summary>
    public List<HeroInstance> GetAvailableHeroes()
        => Heroes.Where(h => h.Status == HeroStatus.Idle && h.IsAlive && !h.IsExhausted).ToList();

    public HeroInstance GetHero(string heroID)
        => Heroes.FirstOrDefault(h => h.heroID == heroID);

    /// <summary>ATK รวมของฮีโร่ทั้งหมดที่ว่าง (ใช้คำนวณ City Defense)</summary>
    public int GetTotalAvailableATK()
        => GetAvailableHeroes().Sum(h => h.EffectiveATK);

    /// <summary>ใส่ buff ให้ฮีโร่ทุกคนที่ Idle (จาก City building passive)</summary>
    public void ApplyPassiveCityBuff(ActiveBuff buff)
    {
        foreach (var h in GetAvailableHeroes())
            h.ApplyBuff(new ActiveBuff
            {
                buffID      = buff.buffID + "_city",
                nameTH      = buff.nameTH,
                atkMult     = buff.atkMult,
                defMult     = buff.defMult,
                durationSec = buff.durationSec
            });
    }
}
