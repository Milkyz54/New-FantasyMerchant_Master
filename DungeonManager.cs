// DungeonManager.cs
// ระบบดันเจี้ยนครบ: floor progression, stamina drain, midnight escape,
// drop roll, death penalty, Anti-Farm reward limit
// อิงจาก Concept หน้า 34-37, 43, 46

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ==================== Run Result ====================

public enum DungeonRunResult { Escaped, Completed, ForcedOut, Dead }

[System.Serializable]
public class DungeonRunReport
{
    public DungeonRunResult result;
    public int   floorsCleared;
    public int   goldEarned;
    public int   expEarned;
    public List<string> itemsDropped = new();
    public bool  hadMidnightPenalty;  // เสีย reward 20%
    public float goldPenaltyPct;      // เสีย gold เมื่อตาย
}

// ==================== DungeonManager ====================

public class DungeonManager : MonoBehaviour
{
    public static DungeonManager Instance { get; private set; }

    [Header("Run Config")]
    public int   staminaPerFloor      = 10;   // Concept หน้า 37
    public int   baseExpPerFloor      = 15;
    [Range(0f,1f)] public float deathGoldLossPct = 0.15f; // เสีย 10-20% (ใช้ 15%)

    [Header("Anti-Farm: Daily Run Limit")]
    public int   maxFullRewardRunsPerDay = 3;   // หลังจากนี้ reward ลด 50%
    [Range(0f,1f)] public float repeatedRunRewardMult = 0.5f;

    [Header("Midnight Warning (game-hour)")]
    public float warnHour1  = 22f;
    public float warnHour2  = 23f;
    public float forceOutHour = 23.833f; // 23:50

    // ---- Runtime ----
    private HeroInstance     _activeHero;
    private int              _currentFloor;
    private int              _goldThisRun;
    private int              _expThisRun;
    private List<string>     _dropsThisRun     = new();
    private bool             _midnightPenalty  = false;
    private bool             _runActive        = false;
    private int              _dailyRunCount    = 0;

    // Events
    public event System.Action<int>                     OnFloorChanged;   // currentFloor
    public event System.Action<string, int>             OnItemDropped;    // itemID, qty
    public event System.Action<DungeonRunReport>        OnRunEnded;
    public event System.Action<float>                   OnMidnightWarning; // hoursLeft

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnHourChanged += CheckMidnight;
            GameTimeManager.Instance.OnDayEnd      += HandleDayEnd;
        }
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnHourChanged -= CheckMidnight;
            GameTimeManager.Instance.OnDayEnd      -= HandleDayEnd;
        }
    }

    // ==================== Start Run ====================

    /// <summary>เริ่ม dungeon run — return false ถ้าเงื่อนไขไม่ครบ</summary>
    public bool StartRun(HeroInstance hero)
    {
        if (_runActive)
        {
            Debug.LogWarning("[Dungeon] มี run อยู่แล้ว");
            return false;
        }
        if (!hero.IsAlive || hero.IsExhausted || hero.Status != HeroStatus.Idle)
        {
            Debug.LogWarning($"[Dungeon] {hero.nameTH} ไม่พร้อม (HP:{hero.CurrentHP} Fatigue:{hero.Fatigue:P0})");
            return false;
        }
        if (!hero.HasStamina(staminaPerFloor))
        {
            Debug.LogWarning($"[Dungeon] {hero.nameTH} Stamina ไม่พอ ({hero.CurrentStamina}/{staminaPerFloor})");
            return false;
        }

        _activeHero       = hero;
        _currentFloor     = 0;
        _goldThisRun      = 0;
        _expThisRun       = 0;
        _dropsThisRun     = new List<string>();
        _midnightPenalty  = false;
        _runActive        = true;

        hero.SetStatus(HeroStatus.InDungeon);
        Debug.Log($"[Dungeon] {hero.nameTH} เข้า Dungeon!");
        return true;
    }

    // ==================== Advance Floor ====================

    /// <summary>
    /// ผู้เล่นกด "ไปต่อ" — ไปชั้นถัดไป
    /// return false ถ้าไปต่อไม่ได้ (stamina หมด / ตาย)
    /// </summary>
    public bool AdvanceFloor()
    {
        if (!_runActive || _activeHero == null) return false;

        // 1. ใช้ Stamina
        if (!_activeHero.SpendStamina(staminaPerFloor))
        {
            Debug.Log("[Dungeon] Stamina หมด — บังคับออก");
            EndRun(DungeonRunResult.ForcedOut);
            return false;
        }

        _currentFloor++;
        OnFloorChanged?.Invoke(_currentFloor);

        // 2. Combat ชั้นนี้
        bool survived = ResolveCombat();
        if (!survived)
        {
            EndRun(DungeonRunResult.Dead);
            return false;
        }

        // 3. Collect reward
        CollectFloorReward();

        // 4. ช่วงเวลา Boss (ชั้น 5, 10, 15, 20)
        if (_currentFloor % 5 == 0)
            ResolveBossFloor();

        Debug.Log($"[Dungeon] Floor {_currentFloor} cleared | Gold:{_goldThisRun} Exp:{_expThisRun}");
        return true;
    }

    // ==================== Escape (player choice) ====================

    /// <summary>ผู้เล่นกด "กลับ" — เซฟของทั้งหมด</summary>
    public void Escape()
    {
        if (!_runActive) return;
        EndRun(DungeonRunResult.Escaped);
    }

    // ==================== Internal Combat ====================

    bool ResolveCombat()
    {
        var floorData = GetFloorData(_currentFloor);
        if (floorData == null) return true; // ไม่มีข้อมูล = ผ่านได้

        // ดาเมจที่รับ = enemy ATK × (1 - hero DEF reduction)
        float defReduction = Mathf.Min(_activeHero.EffectiveDEF / (float)(_activeHero.EffectiveDEF + 80), 0.6f);
        int   dmg          = Mathf.Max(1, Mathf.RoundToInt(floorData.enemyHP * 0.03f * (1f - defReduction)));
        _activeHero.TakeHit(dmg);

        // Weapon durability ลดจากการสู้
        _activeHero.EquippedWeapon?.OnAttack(inDungeon: true);

        return _activeHero.IsAlive;
    }

    void CollectFloorReward()
    {
        var floorData = GetFloorData(_currentFloor);
        int rewardMult = _dailyRunCount < maxFullRewardRunsPerDay ? 1 : 0;
        float mult     = rewardMult == 0 ? repeatedRunRewardMult : 1f;

        // Gold reward
        int goldMin, goldMax;
        GetGoldRange(_currentFloor, out goldMin, out goldMax);
        int gold = Mathf.RoundToInt(Random.Range(goldMin, goldMax + 1) * mult);
        _goldThisRun += gold;

        // EXP
        _expThisRun += Mathf.RoundToInt(baseExpPerFloor * (1f + _currentFloor * 0.1f));

        // Item drop
        RollItemDrop(mult);
    }

    void ResolveBossFloor()
    {
        var bossData = GetBossForFloor(_currentFloor);
        if (bossData == null) return;

        Debug.Log($"[Dungeon] BOSS! {bossData.bossName} (Floor {_currentFloor})");

        // Boss hit
        _activeHero.EquippedWeapon?.OnBossHit();
        int bossDmg = Mathf.RoundToInt(bossData.atk * 0.5f *
            (1f - _activeHero.EffectiveDEF / (float)(_activeHero.EffectiveDEF + 100)));
        _activeHero.TakeHit(bossDmg);

        if (!_activeHero.IsAlive)
        {
            EndRun(DungeonRunResult.Dead);
            return;
        }

        // Boss drop (guaranteed rare on boss floor)
        if (Random.value < bossData.dropRate)
        {
            _dropsThisRun.Add(bossData.dropItem);
            Inventory.Instance?.AddItem(bossData.dropItem, 1, desc: $"boss drop floor {_currentFloor}");
            OnItemDropped?.Invoke(bossData.dropItem, 1);
            Debug.Log($"[Dungeon] Boss Drop: {bossData.dropItem}");
        }

        // Environment carbon from dungeon
        EnvironmentAffector.Instance?.AddCarbon(5 * (_currentFloor / 5), "dungeon boss");
    }

    void RollItemDrop(float mult)
    {
        // Drop table จาก Concept หน้า 35
        float common, uncommon, rare, epic;
        GetDropRates(_currentFloor, out common, out uncommon, out rare, out epic);

        float roll = Random.value;
        string rarity;
        if      (roll < epic)                    rarity = "Epic";
        else if (roll < epic + rare)             rarity = "Rare";
        else if (roll < epic + rare + uncommon)  rarity = "Uncommon";
        else if (roll < 1f)                      rarity = "Common";
        else return;

        // หา item จาก CSVLoader ตาม rarity (simplified: ใช้ monster drop)
        var monsters = CSVLoader.Instance?.Monsters;
        if (monsters == null || monsters.Count == 0) return;

        // กรอง monster ที่เหมาะกับชั้น
        var candidate = monsters.Find(m =>
        {
            // parse level range "1-3"
            var parts = m.levelRange?.Split('–');
            if (parts?.Length == 2 &&
                int.TryParse(parts[0], out int lo) &&
                int.TryParse(parts[1], out int hi))
                return _currentFloor >= lo && _currentFloor <= hi;
            return false;
        });

        if (candidate == null) candidate = monsters[Random.Range(0, monsters.Count)];

        if (Random.value < candidate.dropRate * mult)
        {
            string itemID = candidate.dropItem.Split('/')[0].Trim();
            _dropsThisRun.Add(itemID);
            Inventory.Instance?.AddItem(itemID, 1, desc: $"dungeon drop floor {_currentFloor}");
            OnItemDropped?.Invoke(itemID, 1);
            EconomicLedger.Instance?.LogItem(itemID, 1, TransactionType.DungeonReward,
                $"floor {_currentFloor} drop");
        }
    }

    // ==================== End Run ====================

    void EndRun(DungeonRunResult result)
    {
        if (!_runActive) return;
        _runActive = false;

        var report = new DungeonRunReport
        {
            result        = result,
            floorsCleared = _currentFloor,
            itemsDropped  = _dropsThisRun,
            hadMidnightPenalty = _midnightPenalty,
            goldPenaltyPct = result == DungeonRunResult.Dead ? deathGoldLossPct : 0f
        };

        // Apply midnight penalty (เสีย 20% reward)
        if (_midnightPenalty)
            _goldThisRun = Mathf.RoundToInt(_goldThisRun * 0.80f);

        // Apply death penalty (เสีย gold 15%)
        if (result == DungeonRunResult.Dead)
        {
            int penalty = Mathf.RoundToInt(Inventory.Instance.gold * deathGoldLossPct);
            Inventory.Instance?.SpendGold(penalty, TransactionType.GoldOut, "death penalty");
            _goldThisRun = 0; // เสีย reward ชั้นนี้ด้วย
            Debug.LogWarning($"[Dungeon] ตาย! เสีย {penalty} ทอง");
        }

        report.goldEarned = _goldThisRun;
        report.expEarned  = _expThisRun;

        // Give gold + exp
        if (_goldThisRun > 0)
            Inventory.Instance?.AddGold(_goldThisRun, TransactionType.DungeonReward,
                $"dungeon {_currentFloor} floors");
        if (_expThisRun > 0 && _activeHero != null)
            _activeHero.GainExp(_expThisRun);

        _activeHero?.SetStatus(HeroStatus.Idle);
        _dailyRunCount++;

        Debug.Log($"[Dungeon] Run ended: {result} | Floors:{_currentFloor} Gold:{_goldThisRun} Exp:{_expThisRun}");
        OnRunEnded?.Invoke(report);
        _activeHero = null;
    }

    // ==================== Midnight Check ====================

    void CheckMidnight(CalendarDate date)
    {
        if (!_runActive) return;
        float h = date.timeOfDay;

        if (Mathf.Approximately(h, warnHour1))
        {
            OnMidnightWarning?.Invoke(2f);
            Debug.Log("[Dungeon] ⏰ เหลือ 2 ชั่วโมง! รีบกลับ");
        }
        else if (Mathf.Approximately(h, warnHour2))
        {
            OnMidnightWarning?.Invoke(1f);
            Debug.Log("[Dungeon] ⏰ เหลือ 1 ชั่วโมง!");
        }
        else if (h >= forceOutHour)
        {
            _midnightPenalty = true;
            Debug.LogWarning("[Dungeon] 23:50 บังคับออก! เสีย reward 20%");
            EndRun(DungeonRunResult.ForcedOut);
        }
    }

    void HandleDayEnd(CalendarDate date)
    {
        _dailyRunCount = 0; // reset Anti-Farm counter
    }

    // ==================== Data Helpers ====================

    DungeonFloorData GetFloorData(int floor)
    {
        // หา DungeonFloorData ที่ใกล้เคียงที่สุด
        var floors = CSVLoader.Instance?.DungeonFloors;
        if (floors == null || floors.Count == 0) return null;
        // ค่า floor ใน CSV คือ 1,5,10,20 → หา nearest
        return floors.OrderBy(f => Mathf.Abs(f.enemyHP - floor * 25)).FirstOrDefault();
    }

    BossData GetBossForFloor(int floor)
    {
        var bosses = CSVLoader.Instance?.Bosses;
        if (bosses == null || bosses.Count == 0) return null;
        return bosses.FirstOrDefault(b => b.level == floor / 5) ?? bosses.LastOrDefault();
    }

    void GetGoldRange(int floor, out int min, out int max)
    {
        // Concept หน้า 36
        if      (floor <= 3)  { min = 20;  max = 40;  }
        else if (floor <= 6)  { min = 50;  max = 80;  }
        else if (floor <= 10) { min = 100; max = 150; }
        else if (floor <= 15) { min = 150; max = 220; }
        else                  { min = 250; max = 350; }
    }

    void GetDropRates(int floor, out float common, out float uncommon, out float rare, out float epic)
    {
        // Concept หน้า 35
        if      (floor <= 3)  { common=0.80f; uncommon=0.18f; rare=0.02f; epic=0.00f; }
        else if (floor <= 6)  { common=0.65f; uncommon=0.25f; rare=0.09f; epic=0.01f; }
        else if (floor <= 10) { common=0.50f; uncommon=0.30f; rare=0.17f; epic=0.03f; }
        else if (floor <= 15) { common=0.40f; uncommon=0.30f; rare=0.25f; epic=0.05f; }
        else                  { common=0.30f; uncommon=0.30f; rare=0.30f; epic=0.10f; }
    }

    // ==================== Public Queries ====================

    public bool   IsRunActive    => _runActive;
    public int    CurrentFloor   => _currentFloor;
    public int    GoldThisRun    => _goldThisRun;
    public HeroInstance ActiveHero => _activeHero;
}
