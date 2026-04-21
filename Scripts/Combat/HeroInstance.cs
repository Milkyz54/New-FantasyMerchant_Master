// HeroInstance.cs
// Runtime state ของฮีโร่ 1 ตัว
// ทุก system ที่ต้องการข้อมูลฮีโร่ ดึงจาก HeroInstance เสมอ

using UnityEngine;
using System.Globalization;

// ==================== Enums ====================

public enum HeroRole    { Warrior, Archer, Mage }
public enum HeroGrade   { C, B, A, S }
public enum HeroStatus  { Idle, InDungeon, InInvasion, Resting, PartTimeJob, Underpaid }
public enum MoraleLevel { High, Normal, Low, Strike }  // ตาม Concept หน้า 44
public enum HeroTrait { None, GamblingAddict, Perfectionist, Foodie }

// ==================== ActiveBuff ====================

[System.Serializable]
public class ActiveBuff
{
    public string buffID;
    public string nameTH;
    public float  atkMult;      // ตัวคูณ (1.0 = ไม่มีผล, 1.1 = +10%)
    public float  defMult;
    public float  speedMult;
    public float  dropRateBonus; // เช่น +0.15 = +15% drop chance
    public float  hpRestoreOnce; // ฟื้น HP ทันทีครั้งเดียว (สลัดพลังชีวิต)
    public float  durationSec;   // เวลาคงเหลือ (real seconds)
    public bool   isCombo;       // เป็น combo buff

    public bool IsExpired => durationSec <= 0f;
}

// ==================== HeroInstance ====================

[System.Serializable]
public class HeroInstance
{
    // ---- Identity (อ่านจาก CSVLoader.HeroTypes) ----
    public string   heroID;
    public string   nameTH;
    public HeroRole role;
    public HeroGrade grade;
    public HeroGrade templateGrade;
    public string   iconPath;

    // ---- Base Stats (จาก CSV, ไม่เปลี่ยนแปลง) ----
    public int   baseHP;
    public int   baseATK;
    public int   baseDEF;
    public float baseSpeed;    // 1.0 = ปกติ
    public float baseCritRate; // 0.0–1.0
    public float baseCritMult; // 1.5, 2.0, ...
    public int   costGold;     // เงินเดือนต่อวัน
    public int   baseSalaryGold;

    // ---- Level & Growth ----
    public int   level       = 1;
    public int   exp         = 0;
    public float scalingPct  = 0.10f; // +10% per level

    // ---- Runtime HP ----
    [SerializeField] private int _currentHP;
    public int CurrentHP
    {
        get => _currentHP;
        private set => _currentHP = Mathf.Clamp(value, 0, MaxHP);
    }
    public int MaxHP => Mathf.RoundToInt(baseHP * GetGradeStatMultiplier() * (1f + scalingPct * (level - 1)));
    public bool IsAlive => CurrentHP > 0;

    // ---- Runtime ATK/DEF (หลัง buff + weapon + morale) ----
    public int   EffectiveATK  => ComputeATK();
    public int   EffectiveDEF  => ComputeDEF();
    public float EffectiveSpeed => ComputeSpeed();

    // ---- Stamina (จาก Concept หน้า 37) ----
    public int   maxStamina   = 100;
    [SerializeField] private int _currentStamina;
    public int CurrentStamina
    {
        get => _currentStamina;
        private set => _currentStamina = Mathf.Clamp(value, 0, maxStamina);
    }
    public bool HasStamina(int required) => CurrentStamina >= required;

    // ---- Fatigue (0=fresh, 100=exhausted) ----
    [SerializeField] private float _fatigue = 0f;
    public float Fatigue
    {
        get => _fatigue;
        private set => _fatigue = Mathf.Clamp01(value);
    }
    public bool IsExhausted => _fatigue >= 1f;

    // ---- Morale (เชื่อมกับ BankruptcyManager) ----
    public MoraleLevel Morale { get; private set; } = MoraleLevel.Normal;

    // ---- Trait (นิสัย) ----
    public HeroTrait Trait { get; private set; } = HeroTrait.None;

    // ---- Status ----
    public HeroStatus Status { get; private set; } = HeroStatus.Idle;

    // ---- Active Buffs ----
    public System.Collections.Generic.List<ActiveBuff> ActiveBuffs { get; private set; } = new();

    // ---- Equipped Weapon ----
    public WeaponInstance EquippedWeapon { get; private set; }

    // ---- Events ----
    public event System.Action<HeroInstance>            OnDied;
    public event System.Action<HeroInstance, MoraleLevel> OnMoraleChanged;
    public event System.Action<HeroInstance, int>       OnExpGained;   // delta exp
    public event System.Action<HeroInstance>            OnLevelUp;

    // ==================== Factory ====================

    /// <summary>สร้าง HeroInstance จากข้อมูล CSV</summary>
    public static HeroInstance FromCSV(HeroTypeData data)
    {
        var h = new HeroInstance
        {
            heroID   = data.heroID,
            nameTH   = data.heroType,
            iconPath = data.iconPath,
            role     = data.role switch
            {
                "Tank"  => HeroRole.Warrior,
                "Tank/Support" => HeroRole.Warrior,
                "DPS"   => HeroRole.Archer,
                "Burst" => HeroRole.Mage,
                "Hybrid" => HeroRole.Warrior,
                _       => HeroRole.Warrior
            },
            grade = data.grade switch
            {
                "Common"    => HeroGrade.C,
                "Uncommon"  => HeroGrade.B,
                "Rare"      => HeroGrade.A,
                "Epic"      => HeroGrade.A,
                "Legendary" => HeroGrade.S,
                _           => HeroGrade.C
            },
            baseHP   = data.baseHP,
            baseATK  = data.baseATK,
            baseDEF  = Mathf.Max(1, data.baseATK / 3),
            baseSpeed = 1.0f,
            baseCritRate = 0.05f + (data.grade == "Rare" ? 0.05f : 0f) + (data.grade == "Legendary" ? 0.15f : 0f),
            baseCritMult = data.grade == "Legendary" ? 3.0f : 1.5f,
            costGold = data.costGold > 0 ? data.costGold : 30,
            baseSalaryGold = data.costGold > 0 ? data.costGold : 30,
            scalingPct = float.TryParse(data.scaling?.Replace("%/lvl","").Replace("+","").Trim(),
                            NumberStyles.Float, CultureInfo.InvariantCulture, out float sc) ? sc / 100f : 0.10f
        };
        h.templateGrade = h.grade;
        h._currentHP      = h.MaxHP;
        h._currentStamina = h.maxStamina;
        return h;
    }

    // ==================== HP ====================

    public void TakeHit(int damage)
    {
        if (!IsAlive) return;
        if (damage <= 0) return;
        CurrentHP -= Mathf.Max(1, damage);
        if (!IsAlive)
        {
            Debug.Log($"[Hero] {nameTH} ถูกสังหาร!");
            OnDied?.Invoke(this);
        }
    }

    public void HealHP(int amount)
    {
        if (!IsAlive || amount <= 0) return;
        CurrentHP += amount;
    }

    public void FullRestore()
    {
        CurrentHP      = MaxHP;
        CurrentStamina = maxStamina;
        _fatigue       = 0f;
    }

    // ==================== Stamina ====================

    /// <summary>ใช้ Stamina (EnvironmentAffector ปรับ cost ได้)</summary>
    public bool SpendStamina(int amount)
    {
        float envMult = EnvironmentAffector.Instance?.GetStaminaCostMultiplier() ?? 1f;
        int   actual  = Mathf.RoundToInt(amount * envMult);
        if (!HasStamina(actual)) return false;
        CurrentStamina -= actual;
        AddFatigue(actual * 0.005f); // fatigue สะสม
        return true;
    }

    public void RestoreStamina(int amount)
    {
        if (amount <= 0) return;
        CurrentStamina += amount;
    }

    // ==================== Fatigue ====================

    public void AddFatigue(float amount)
    {
        float envMult = EnvironmentAffector.Instance?.FatigueMultiplier ?? 1f;
        Fatigue += amount * envMult;
    }

    public void ReduceFatigue(float amount)
    {
        if (amount <= 0f) return;
        Fatigue -= amount;
    }

    /// <summary>Fatigue penalty: ค่อยๆ ลด ATK เมื่อ fatigue สูง</summary>
    public float GetFatiguePenalty() => Fatigue switch
    {
        >= 1.0f => 0.50f,  // exhausted: eff -50%
        >= 0.7f => 0.25f,  // tired: -25%
        >= 0.4f => 0.10f,  // worn: -10%
        _       => 0.00f
    };

    // ==================== Morale ====================

    /// <summary>เรียกจาก HeroManager ทุกวัน ตาม BankruptcyManager.CrisisLevel</summary>
    public void UpdateMorale(bool paidOnTime, int missedPayments)
    {
        MoraleLevel prev = Morale;
        Morale = missedPayments switch
        {
            0 when paidOnTime => MoraleLevel.High,
            0                 => MoraleLevel.Normal,
            1                 => MoraleLevel.Low,
            _                 => MoraleLevel.Strike
        };
        if (Morale != prev)
        {
            Debug.Log($"[Hero] {nameTH} morale: {prev}→{Morale}");
            OnMoraleChanged?.Invoke(this, Morale);
        }
    }

    public float GetMoraleMult() => Morale switch
    {
        MoraleLevel.High   =>  1.05f,  // Concept: +5% bonus
        MoraleLevel.Normal =>  1.00f,
        MoraleLevel.Low    =>  0.85f,  // -15%
        MoraleLevel.Strike =>  0.75f,  // -25% (Concept หน้า 44)
        _                  =>  1.00f
    };

    // ==================== Status ====================

    public void SetStatus(HeroStatus s)
    {
        Status = s;
        Debug.Log($"[Hero] {nameTH} → {s}");
    }

    // ==================== Level / EXP ====================

    public void GainExp(int amount)
    {
        exp += amount;
        OnExpGained?.Invoke(this, amount);
        int needed = ExpToNextLevel();
        while (exp >= needed)
        {
            exp    -= needed;
            level++;
            CurrentHP = MaxHP; // full heal on level up
            Debug.Log($"[Hero] {nameTH} Level Up! → Lv{level}");
            OnLevelUp?.Invoke(this);
            needed = ExpToNextLevel();
        }
    }

    public int ExpToNextLevel() => 50 + level * 30; // simple curve

    // ==================== Buffs ====================

    /// <summary>ใส่ buff ใหม่ — ถ้า ID ซ้ำ reset duration</summary>
    public void ApplyBuff(ActiveBuff buff)
    {
        // hpRestoreOnce: ทำทันที
        if (buff.hpRestoreOnce > 0f)
        {
            HealHP(Mathf.RoundToInt(MaxHP * buff.hpRestoreOnce));
            if (buff.durationSec <= 0f) return; // consumable เสร็จแล้ว
        }

        var existing = ActiveBuffs.Find(b => b.buffID == buff.buffID);
        if (existing != null)
            existing.durationSec = buff.durationSec; // refresh
        else
            ActiveBuffs.Add(buff);

        // Check combo (ATK+Speed → +5%)
        CheckComboBuff();
        Debug.Log($"[Hero] {nameTH} ได้รับ buff: {buff.nameTH}");
    }

    /// <summary>เรียกทุก frame จาก HeroManager.Update()</summary>
    public void TickBuffs(float deltaTime)
    {
        bool changed = false;
        for (int i = ActiveBuffs.Count - 1; i >= 0; i--)
        {
            ActiveBuffs[i].durationSec -= deltaTime;
            if (ActiveBuffs[i].IsExpired)
            {
                ActiveBuffs.RemoveAt(i);
                changed = true;
            }
        }
        if (changed) CheckComboBuff();
    }

    void CheckComboBuff()
    {
        // Concept หน้า 42: ATK+Speed → combo +5%
        bool hasATK   = ActiveBuffs.Exists(b => b.atkMult > 1f && !b.isCombo);
        bool hasSpeed = ActiveBuffs.Exists(b => b.speedMult > 1f && !b.isCombo);
        bool hasDEF   = ActiveBuffs.Exists(b => b.defMult > 1f && !b.isCombo);
        bool hasHP    = ActiveBuffs.Exists(b => b.hpRestoreOnce > 0 && !b.isCombo);

        ActiveBuffs.RemoveAll(b => b.isCombo); // ลบ combo เก่า

        if (hasATK && hasSpeed)
            ActiveBuffs.Add(new ActiveBuff { buffID="COMBO_ATK_SPD", nameTH="Combo: ATK+Speed",
                atkMult=1.05f, durationSec=float.MaxValue, isCombo=true });
        if (hasDEF && hasHP)
            ActiveBuffs.Add(new ActiveBuff { buffID="COMBO_DEF_HP", nameTH="Combo: DEF+HP",
                defMult=1.05f, durationSec=float.MaxValue, isCombo=true });
    }

    // ==================== Equip ====================

    public void EquipWeapon(WeaponInstance w) => EquippedWeapon = w;
    public void UnequipWeapon()               => EquippedWeapon = null;

    // ==================== Stat Computation ====================

    int ComputeATK()
    {
        float base_   = baseATK * GetGradeStatMultiplier() * (1f + scalingPct * (level - 1));
        float weapMul = EquippedWeapon?.GetATKMultiplier() ?? 1f;
        float buffMul = 1f;
        foreach (var b in ActiveBuffs) buffMul *= b.atkMult;
        float moraleMul  = GetMoraleMult();
        float fatigueMul = 1f - GetFatiguePenalty();
        return Mathf.Max(1, Mathf.RoundToInt(base_ * weapMul * buffMul * moraleMul * fatigueMul));
    }

    int ComputeDEF()
    {
        float base_  = baseDEF * GetGradeStatMultiplier() * (1f + scalingPct * (level - 1));
        float weapMul = EquippedWeapon?.GetDEFMultiplier() ?? 1f;
        float buffMul = 1f;
        foreach (var b in ActiveBuffs) buffMul *= b.defMult;
        return Mathf.Max(0, Mathf.RoundToInt(base_ * weapMul * buffMul * GetMoraleMult()));
    }

    float ComputeSpeed()
    {
        float s = baseSpeed;
        foreach (var b in ActiveBuffs) s *= b.speedMult;
        return s;
    }

    // ==================== Save / Load ====================

    [System.Serializable]
    public class SaveData
    {
        public string heroID;
        public int    level, exp, currentHP, currentStamina;
        public float  fatigue;
        public string status;
        public string grade;
        public string trait;
        public WeaponSaveData equippedWeapon;
    }

    public SaveData ToSave() => new SaveData
    {
        heroID = heroID, level = level, exp = exp,
        currentHP = CurrentHP, currentStamina = CurrentStamina,
        fatigue = Fatigue, status = Status.ToString(),
        grade = grade.ToString(),
        trait = Trait.ToString(),
        equippedWeapon = EquippedWeapon?.ToSave()
    };

    public void LoadSave(SaveData d)
    {
        if (d == null) return;

        HeroGrade parsedGrade = grade;
        if (!string.IsNullOrWhiteSpace(d.grade))
            System.Enum.TryParse(d.grade, out parsedGrade);
        ApplyGrade(parsedGrade, preserveHealthRatio: false);
        level           = Mathf.Max(1, d.level);
        exp             = Mathf.Max(0, d.exp);
        _currentHP      = Mathf.Clamp(d.currentHP, 0, MaxHP);
        _currentStamina = Mathf.Clamp(d.currentStamina, 0, maxStamina);
        _fatigue        = Mathf.Clamp01(d.fatigue);
        System.Enum.TryParse(d.status, out HeroStatus s);
        Status = s;
        EquippedWeapon = EquipmentManager.Instance?.RestoreWeapon(d.equippedWeapon);
        if (!string.IsNullOrWhiteSpace(d.trait))
        {
            if (System.Enum.TryParse(d.trait, out HeroTrait t)) Trait = t;
            else Trait = HeroTrait.None;
        }
    }

    public void ApplyGrade(HeroGrade newGrade, bool preserveHealthRatio = true)
    {
        float hpRatio = MaxHP > 0 ? (float)CurrentHP / MaxHP : 1f;
        grade = newGrade;
        costGold = Mathf.Max(1, Mathf.RoundToInt(baseSalaryGold * GetGradeSalaryMultiplier()));
        if (preserveHealthRatio)
            CurrentHP = Mathf.RoundToInt(MaxHP * hpRatio);
        else
            CurrentHP = Mathf.Clamp(CurrentHP, 0, MaxHP);
    }

    float GetGradeStatMultiplier() => grade switch
    {
        HeroGrade.B => 1.10f,
        HeroGrade.A => 1.25f,
        HeroGrade.S => 1.45f,
        _ => 1f
    };

    float GetGradeSalaryMultiplier() => grade switch
    {
        HeroGrade.B => 1.08f,
        HeroGrade.A => 1.18f,
        HeroGrade.S => 1.35f,
        _ => 1f
    };
}
