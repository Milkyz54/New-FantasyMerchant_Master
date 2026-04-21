// DurabilitySystem.cs  (v3)
// ScriptableObject data containers + WeaponInstance runtime
//
// NOTE: DurabilityState, InvasionDifficulty, BuildingInstance
//       ย้ายไปอยู่ใน BuildingInstance.cs แล้ว
//       เพื่อให้ทุก system ใช้ร่วมกันได้โดยไม่มี duplicate definition

using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponDurability", menuName = "ItemDatabase/Weapon Durability")]
public class WeaponDurabilityData : ScriptableObject
{
    [Header("Identity")]
    public string weaponID;
    public string weaponNameTH;
    [Range(0f, 2f)] public float baseAtkBonusPct;
    [Range(0f, 1f)] public float baseDefBonusPct;
    [Range(0, 10)] public int maxUpgradeLevel = 3;
    public int    maxDurability;
    [Header("Loss Per Use")]
    public int lossPerUse_Normal;
    public int lossPerUse_Dungeon;
    public int lossPerBossHit;
    [Header("Thresholds (%)")]
    [Range(0, 100)] public int criticalThreshold = 25;
    [Range(0, 100)] public int brokenThreshold   = 5;
    [Header("Penalties")]
    [Range(0f,1f)] public float atkPenaltyAtCritical = 0.15f;
    [Header("Repair")]
    public string repairItem1ID;
    public int    repairItem1Qty;
    public string repairItem2ID;
    public int    repairItem2Qty;
    public int    repairGoldCost;
    public string repairNPCRequired;
}

[CreateAssetMenu(fileName = "NewBuildingDurability", menuName = "ItemDatabase/Building Durability")]
public class BuildingDurabilityData : ScriptableObject
{
    [Header("Identity")]
    public string buildingID;
    public string buildingNameTH;
    public int    maxDurability;
    [Header("Decay")]
    public int decayPerDay;
    [Header("Boss Invasion Damage")]
    public int dmg_WeakInvasion;
    public int dmg_MidInvasion;
    public int dmg_HardInvasion;
    public int dmg_InfernoBurn;
    [Header("Thresholds (%)")]
    [Range(0,100)] public int criticalThreshold  = 30;
    [Range(0,100)] public int collapsedThreshold = 10;
    [Header("Income")]
    public int passiveIncome_perDay;
    public int upkeepCost_perDay;
    [Header("Repair")]
    public string repairItem1ID;
    public int    repairItem1Qty;
    public string repairItem2ID;
    public int    repairItem2Qty;
    public int    repairGoldCost;
}

[System.Serializable]
public class WeaponSaveData
{
    public string equipmentItemID;
    public int currentDurability;
    public int upgradeLevel;
    public float bonusAtkPct;
    public float bonusDefPct;
    public int bonusMaxDurability;
}

[System.Serializable]
public class WeaponInstance
{
    public WeaponDurabilityData data;
    public int currentDurability;
    public int upgradeLevel;
    public float bonusAtkPct;
    public float bonusDefPct;
    public int bonusMaxDurability;

    public WeaponInstance(WeaponDurabilityData d)
    {
        data = d;
        currentDurability = MaxDurability;
        upgradeLevel = 0;
    }

    public int MaxDurability => Mathf.Max(1, (data?.maxDurability ?? 1) + bonusMaxDurability);

    public DurabilityState GetState()
    {
        if (data == null) return DurabilityState.Broken;
        float pct = (float)currentDurability / MaxDurability * 100f;
        if (pct <= data.brokenThreshold)   return DurabilityState.Broken;
        if (pct <= data.criticalThreshold) return DurabilityState.Critical;
        if (pct <= 50f)                    return DurabilityState.Worn;
        return DurabilityState.Perfect;
    }

    public void OnAttack(bool inDungeon)
    {
        if (GetState() == DurabilityState.Broken) return;
        int loss = inDungeon ? data.lossPerUse_Dungeon : data.lossPerUse_Normal;
        currentDurability = Mathf.Max(0, currentDurability - loss);
    }

    public void OnBossHit() =>
        currentDurability = Mathf.Max(0, currentDurability - data.lossPerBossHit);

    public float GetATKMultiplier() => GetState() switch
    {
        DurabilityState.Broken   => 0f,
        DurabilityState.Critical => 1f + data.baseAtkBonusPct + bonusAtkPct - data.atkPenaltyAtCritical,
        _                        => 1f + data.baseAtkBonusPct + bonusAtkPct
    };

    public float GetDEFMultiplier() => GetState() switch
    {
        DurabilityState.Broken => 1f,
        _ => 1f + data.baseDefBonusPct + bonusDefPct
    };

    public bool CanRepair() => Inventory.Instance != null &&
        Inventory.Instance.CanAffordRepair(data.repairItem1ID, data.repairItem1Qty,
                                            data.repairItem2ID, data.repairItem2Qty, data.repairGoldCost);

    public bool Repair()
    {
        if (Inventory.Instance == null) return false;
        if (!CanRepair()) return false;
        if (!Inventory.Instance.PayRepairCost(data.repairItem1ID, data.repairItem1Qty,
                                               data.repairItem2ID, data.repairItem2Qty, data.repairGoldCost))
            return false;
        currentDurability = MaxDurability;
        Debug.Log($"[Repair] {data.weaponNameTH} ซ่อมสำเร็จ");
        return true;
    }

    public void ApplyUpgrade(UpgradeRecipeData recipe)
    {
        if (recipe == null) return;
        upgradeLevel = Mathf.Max(upgradeLevel, recipe.level);
        bonusAtkPct += recipe.atkBonusPct / 100f;
        bonusDefPct += recipe.defBonusPct / 100f;
        bonusMaxDurability += recipe.durabilityBonus;
        currentDurability = Mathf.Min(MaxDurability, currentDurability + recipe.durabilityBonus);
    }

    public WeaponSaveData ToSave() => data == null ? null : new WeaponSaveData
    {
        equipmentItemID = data.weaponID,
        currentDurability = currentDurability,
        upgradeLevel = upgradeLevel,
        bonusAtkPct = bonusAtkPct,
        bonusDefPct = bonusDefPct,
        bonusMaxDurability = bonusMaxDurability
    };

    public void LoadSave(WeaponSaveData save)
    {
        if (save == null) return;
        upgradeLevel = Mathf.Max(0, save.upgradeLevel);
        bonusAtkPct = Mathf.Max(0f, save.bonusAtkPct);
        bonusDefPct = Mathf.Max(0f, save.bonusDefPct);
        bonusMaxDurability = Mathf.Max(0, save.bonusMaxDurability);
        currentDurability = Mathf.Clamp(save.currentDurability, 0, MaxDurability);
    }
}
