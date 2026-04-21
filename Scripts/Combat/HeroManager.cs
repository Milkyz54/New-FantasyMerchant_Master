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
    public event System.Action<HeroInstance> OnHeroLevelUp;
    public event System.Action<HeroInstance, HeroGrade, string> OnHeroGradeRolled;

    // ---- Salary tracking ----
    private int _missedSalaryCount = 0; // วันที่ค้างค่าจ้างสะสม
    // death handlers to allow unsubscribe when firing/removing heroes
    private readonly System.Collections.Generic.Dictionary<HeroInstance, System.Action<HeroInstance>> _deathHandlers
        = new();
    private readonly Dictionary<HeroInstance, System.Action<HeroInstance>> _levelUpHandlers
        = new();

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
        UnregisterAllHeroHandlers();
    }

    // ==================== Day End ====================

    void Update()
    {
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
        if (Inventory.Instance == null) return false;

        int recruitCost = data.costGold;
        if (!Inventory.Instance.SpendGold(recruitCost, TransactionType.GoldOut, $"recruit:{data.heroType}"))
            return false;

        var hero = HeroInstance.FromCSV(data);
        RegisterHeroHandlers(hero);
        Heroes.Add(hero);
        Debug.Log($"[HeroManager] จ้าง {hero.nameTH} ({hero.grade}) — จ่าย {recruitCost} ทอง");
        OnHeroRecruited?.Invoke(hero);
        return true;
    }

    public HeroInstance RecruitWithGradeRoll(string heroTypeID, string catalystItemID, bool fromWarehouse = true)
    {
        var data = CSVLoader.Instance?.GetHeroType(heroTypeID);
        var inventory = Inventory.Instance;
        if (data == null || inventory == null || string.IsNullOrWhiteSpace(catalystItemID)) return null;
        if (!HasCatalyst(catalystItemID, fromWarehouse) || !HasGradeRollConfig(catalystItemID)) return null;

        int recruitCost = data.costGold;
        if (!inventory.HasGold(recruitCost)) return null;
        if (!inventory.SpendGold(recruitCost, TransactionType.GoldOut, $"recruit-roll:{data.heroType}"))
            return null;

        if (!ConsumeCatalyst(catalystItemID, fromWarehouse, heroTypeID))
        {
            inventory.AddGold(recruitCost, TransactionType.GoldIn, $"recruit-roll-rollback:{data.heroType}");
            return null;
        }

        var hero = HeroInstance.FromCSV(data);
        if (hero == null)
        {
            inventory.AddGold(recruitCost, TransactionType.GoldIn, $"recruit-roll-rollback:{data.heroType}");
            inventory.AddItem(catalystItemID, 1, toWarehouse: fromWarehouse, desc: $"recruit-roll-rollback:{data.heroType}");
            return null;
        }

        HeroGrade rolledGrade = RollGrade(catalystItemID);
        hero.ApplyGrade(rolledGrade, preserveHealthRatio: false);
        RegisterHeroHandlers(hero);
        Heroes.Add(hero);
        Debug.Log($"[HeroManager] จ้าง {hero.nameTH} ด้วย {catalystItemID} → grade {hero.grade}");
        OnHeroRecruited?.Invoke(hero);
        OnHeroGradeRolled?.Invoke(hero, rolledGrade, catalystItemID);
        return hero;
    }

    public bool RerollHeroGrade(string heroID, string catalystItemID, bool fromWarehouse = true)
    {
        var hero = GetHero(heroID);
        if (hero == null || string.IsNullOrWhiteSpace(catalystItemID)) return false;
        if (hero.Status != HeroStatus.Idle && hero.Status != HeroStatus.Resting) return false;
        if (!HasCatalyst(catalystItemID, fromWarehouse) || !HasGradeRollConfig(catalystItemID)) return false;
        if (!ConsumeCatalyst(catalystItemID, fromWarehouse, heroID)) return false;

        HeroGrade previousGrade = hero.grade;
        HeroGrade rolledGrade = RollGrade(catalystItemID);
        hero.ApplyGrade(rolledGrade, preserveHealthRatio: true);
        Debug.Log($"[HeroManager] รีโรล {hero.nameTH}: {previousGrade} → {rolledGrade} ด้วย {catalystItemID}");
        OnHeroGradeRolled?.Invoke(hero, rolledGrade, catalystItemID);
        return true;
    }

    public void Fire(HeroInstance hero)
    {
        if (!Heroes.Contains(hero)) return;
        UnregisterHeroHandlers(hero);
        hero.SetStatus(HeroStatus.Idle);
        Heroes.Remove(hero);
        Debug.Log($"[HeroManager] ปลด {hero.nameTH}");
        OnHeroFired?.Invoke(hero);
    }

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
        if (Inventory.Instance == null) return;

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

        // apply Foodie penalty if no luxury restaurant
        bool hasLuxury = DailyCycleManager.Instance?.cityBuildings?.Exists(b => b?.data?.buildingID == "REST_LUX") ?? false;
        ApplyFoodiePenalty(hasLuxury);
    }

    public void ApplyFoodiePenalty(bool hasLuxuryRestaurant)
    {
        foreach (var h in Heroes)
        {
            if (h == null) continue;
            if (h.Trait != HeroTrait.Foodie) continue;
            if (!hasLuxuryRestaurant)
            {
                // penalize morale for Foodie
                h.UpdateMorale(false, Mathf.Max(1, _missedSalaryCount));
            }
        }
    }

    /// <summary>Called by systems that award gold directly to a hero (e.g., part-time job)</summary>
    public void NotifyHeroGoldReward(HeroInstance hero, int amount)
    {
        if (hero == null) return;
        if (hero.Trait == HeroTrait.GamblingAddict && amount >= 50)
        {
            // 40% chance to run off for 2 days
            if (Random.value < 0.40f)
            {
                hero.SetStatus(HeroStatus.Resting);
                hero.AddFatigue(0.8f);
                Debug.LogWarning($"[Hero] {hero.nameTH} หายตัวไปเล่นคาสิโน (GamblingAddict)");
            }
        }
    }

    /// <summary>Return whether hero allows joining fight given trait constraints</summary>
    public bool CanHeroJoinDueToTrait(HeroInstance hero)
    {
        if (hero == null) return false;
        if (hero.Trait == HeroTrait.Perfectionist)
        {
            var w = hero.EquippedWeapon;
            int maxDur = w?.MaxDurability ?? 100;
            int cur = w?.currentDurability ?? maxDur;
            if (cur < Mathf.RoundToInt(maxDur * 0.9f))
            {
                Debug.Log($"[Hero] {hero.nameTH} ปฏิเสธลงสนาม (Perfectionist) - weapon {cur}/{maxDur}");
                return false;
            }
        }
        return true;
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

    public HeroInstance RestoreHero(HeroInstance.SaveData data)
    {
        if (data == null || string.IsNullOrWhiteSpace(data.heroID)) return null;

        var hero = GetHero(data.heroID);
        if (hero == null)
        {
            var heroType = CSVLoader.Instance?.GetHeroType(data.heroID);
            if (heroType == null) return null;

            hero = HeroInstance.FromCSV(heroType);
            RegisterHeroHandlers(hero);
            Heroes.Add(hero);
        }

        hero.LoadSave(data);
        return hero;
    }

    public void ResetRoster()
    {
        foreach (var hero in Heroes)
            UnregisterHeroHandlers(hero);
        Heroes.Clear();
    }

    public bool EquipWeapon(string heroID, string equipmentItemID, bool fromWarehouse = true)
        => EquipmentManager.Instance != null && EquipmentManager.Instance.EquipHero(heroID, equipmentItemID, fromWarehouse);

    public bool UnequipWeapon(string heroID, bool toWarehouse = true)
        => EquipmentManager.Instance != null && EquipmentManager.Instance.UnequipHero(heroID, toWarehouse);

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

    void RegisterHeroHandlers(HeroInstance hero)
    {
        if (hero == null) return;

        UnregisterHeroHandlers(hero);

        System.Action<HeroInstance> deathHandler = h => OnHeroDied?.Invoke(h);
        System.Action<HeroInstance> levelHandler = h => OnHeroLevelUp?.Invoke(h);

        hero.OnDied += deathHandler;
        hero.OnLevelUp += levelHandler;

        _deathHandlers[hero] = deathHandler;
        _levelUpHandlers[hero] = levelHandler;
    }

    void UnregisterHeroHandlers(HeroInstance hero)
    {
        if (hero == null) return;

        if (_deathHandlers.TryGetValue(hero, out var deathHandler))
        {
            hero.OnDied -= deathHandler;
            _deathHandlers.Remove(hero);
        }

        if (_levelUpHandlers.TryGetValue(hero, out var levelHandler))
        {
            hero.OnLevelUp -= levelHandler;
            _levelUpHandlers.Remove(hero);
        }
    }

    void UnregisterAllHeroHandlers()
    {
        foreach (var kv in _deathHandlers)
            if (kv.Key != null) kv.Key.OnDied -= kv.Value;
        foreach (var kv in _levelUpHandlers)
            if (kv.Key != null) kv.Key.OnLevelUp -= kv.Value;

        _deathHandlers.Clear();
        _levelUpHandlers.Clear();
    }

    bool HasCatalyst(string catalystItemID, bool fromWarehouse)
    {
        var inventory = Inventory.Instance;
        if (inventory == null) return false;
        return fromWarehouse
            ? inventory.HasWarehouseItem(catalystItemID, 1)
            : inventory.HasItem(catalystItemID, 1);
    }

    bool ConsumeCatalyst(string catalystItemID, bool fromWarehouse, string contextID)
    {
        var inventory = Inventory.Instance;
        return inventory != null &&
            inventory.RemoveItem(catalystItemID, 1, fromWarehouse, $"grade-roll:{contextID}");
    }

    bool HasGradeRollConfig(string catalystItemID)
        => CSVLoader.Instance != null && CSVLoader.Instance.GetHeroGradeRolls(catalystItemID).Count > 0;

    HeroGrade RollGrade(string catalystItemID)
    {
        var rolls = CSVLoader.Instance?.GetHeroGradeRolls(catalystItemID);
        if (rolls == null || rolls.Count == 0) return HeroGrade.C;

        int totalWeight = 0;
        foreach (var roll in rolls)
            totalWeight += Mathf.Max(0, roll.weight);
        if (totalWeight <= 0) return HeroGrade.C;

        int pick = Random.Range(1, totalWeight + 1);
        int cumulative = 0;
        foreach (var roll in rolls)
        {
            cumulative += Mathf.Max(0, roll.weight);
            if (pick > cumulative) continue;
            return ParseGrade(roll.grade);
        }
        return HeroGrade.C;
    }

    static HeroGrade ParseGrade(string raw) => raw switch
    {
        "S" => HeroGrade.S,
        "A" => HeroGrade.A,
        "B" => HeroGrade.B,
        _ => HeroGrade.C
    };
}
