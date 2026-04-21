using UnityEngine;
using System.Collections.Generic;

public class EquipmentManager : MonoBehaviour
{
    [System.Serializable]
    public class StoredWeaponEntry
    {
        public WeaponSaveData saveData;
    }

    public static EquipmentManager Instance { get; private set; }
    private readonly List<StoredWeaponEntry> _storedWeapons = new();

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool IsEquipmentItem(string itemID)
        => CSVLoader.Instance?.GetEquipmentItem(itemID) != null;

    public List<WeaponSaveData> GetStoredWeaponSaves()
    {
        var saves = new List<WeaponSaveData>();
        foreach (var entry in _storedWeapons)
        {
            if (entry?.saveData == null) continue;
            saves.Add(entry.saveData);
        }
        return saves;
    }

    public void LoadStoredWeapons(List<WeaponSaveData> saves)
    {
        _storedWeapons.Clear();
        if (saves == null) return;
        foreach (var save in saves)
        {
            if (save == null || string.IsNullOrWhiteSpace(save.equipmentItemID)) continue;
            _storedWeapons.Add(new StoredWeaponEntry { saveData = save });
        }
    }

    public WeaponInstance CreateWeaponInstance(string equipmentItemID)
    {
        var definition = CSVLoader.Instance?.GetEquipmentItem(equipmentItemID);
        if (definition == null) return null;

        var data = ScriptableObject.CreateInstance<WeaponDurabilityData>();
        data.weaponID = definition.equipmentItemID;
        data.weaponNameTH = definition.nameTH;
        data.baseAtkBonusPct = definition.baseAtkBonusPct / 100f;
        data.baseDefBonusPct = definition.baseDefBonusPct / 100f;
        data.maxUpgradeLevel = definition.maxUpgradeLevel;
        data.maxDurability = definition.maxDurability;
        data.lossPerUse_Normal = definition.lossNormal;
        data.lossPerUse_Dungeon = definition.lossDungeon;
        data.lossPerBossHit = definition.lossBoss;
        data.repairItem1ID = definition.repairItem1ID;
        data.repairItem1Qty = definition.repairItem1Qty;
        data.repairItem2ID = definition.repairItem2ID;
        data.repairItem2Qty = definition.repairItem2Qty;
        data.repairGoldCost = definition.repairGoldCost;
        return new WeaponInstance(data);
    }

    public WeaponInstance RestoreWeapon(WeaponSaveData save)
    {
        if (save == null || string.IsNullOrWhiteSpace(save.equipmentItemID)) return null;
        var weapon = CreateWeaponInstance(save.equipmentItemID);
        weapon?.LoadSave(save);
        return weapon;
    }

    public bool EquipHero(string heroID, string equipmentItemID, bool fromWarehouse = true)
    {
        var hero = HeroManager.Instance?.GetHero(heroID);
        var inventory = Inventory.Instance;
        if (hero == null || inventory == null || string.IsNullOrWhiteSpace(equipmentItemID)) return false;
        if (!IsEquipmentItem(equipmentItemID)) return false;

        if (hero.EquippedWeapon != null && !UnequipHero(heroID))
            return false;

        bool removed = fromWarehouse
            ? inventory.RemoveItem(equipmentItemID, 1, true, $"equip:{heroID}")
            : inventory.RemoveItem(equipmentItemID, 1, false, $"equip:{heroID}");
        if (!removed) return false;

        var weapon = TakeStoredWeapon(equipmentItemID) ?? CreateWeaponInstance(equipmentItemID);
        if (weapon == null)
        {
            inventory.AddItem(equipmentItemID, 1, toWarehouse: fromWarehouse, desc: "equip-rollback");
            return false;
        }

        hero.EquipWeapon(weapon);
        return true;
    }

    public bool UnequipHero(string heroID, bool toWarehouse = true)
    {
        var hero = HeroManager.Instance?.GetHero(heroID);
        var inventory = Inventory.Instance;
        if (hero == null || inventory == null || hero.EquippedWeapon?.data == null) return false;

        string equipmentItemID = hero.EquippedWeapon.data.weaponID;
        bool added = inventory.AddItem(equipmentItemID, 1, toWarehouse: toWarehouse, desc: $"unequip:{heroID}");
        if (!added) return false;

        StoreWeaponIfNeeded(hero.EquippedWeapon);
        hero.UnequipWeapon();
        return true;
    }

    WeaponInstance TakeStoredWeapon(string equipmentItemID)
    {
        for (int i = 0; i < _storedWeapons.Count; i++)
        {
            var entry = _storedWeapons[i];
            if (entry?.saveData == null) continue;
            if (!string.Equals(entry.saveData.equipmentItemID, equipmentItemID, System.StringComparison.Ordinal))
                continue;

            _storedWeapons.RemoveAt(i);
            return RestoreWeapon(entry.saveData);
        }
        return null;
    }

    void StoreWeaponIfNeeded(WeaponInstance weapon)
    {
        if (weapon?.data == null) return;

        bool isModified = weapon.upgradeLevel > 0 ||
            weapon.currentDurability < weapon.MaxDurability ||
            weapon.bonusAtkPct > 0f ||
            weapon.bonusDefPct > 0f ||
            weapon.bonusMaxDurability > 0;

        if (!isModified) return;

        _storedWeapons.Add(new StoredWeaponEntry
        {
            saveData = weapon.ToSave()
        });
    }
}
