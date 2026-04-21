// Inventory.cs  (v3 — slot limit + weight + ledger integration)
// เพิ่ม: จำกัด Slot / น้ำหนัก, Warehouse management, auto-log ทุก tx ไปยัง EconomicLedger

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemStack
{
    public string itemID;
    public int    quantity;
    public ItemStack(string id, int qty) { itemID = id; quantity = qty; }
}

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    [Header("Economy")]
    public int gold;

    [Header("Hero Carry Limits")]
    [Tooltip("จำนวน Slot สูงสุดที่ฮีโร่แบกได้ (สำหรับ Field inventory)")]
    public int maxHeroSlots   = 20;
    [Tooltip("น้ำหนักสูงสุด (kg) ที่ฮีโร่แบกได้")]
    public float maxHeroWeight = 50f;

    [Header("Warehouse Limits")]
    [Tooltip("จำนวน Slot คลังสินค้าเมือง")]
    public int maxWarehouseSlots = 200;

    // ==================== Internal state ====================
    private Dictionary<string, int> _heroItems      = new(); // ฮีโร่แบก
    private Dictionary<string, int> _warehouseItems = new(); // คลังเมือง
    private Dictionary<string, float> _itemWeights  = new() // น้ำหนักไอเทม (kg ต่อ 1 ชิ้น)
    {
        ["RS002"] = 1.0f, ["RS003"] = 0.5f, ["RS004"] = 2.0f,
        ["RS005"] = 0.3f, ["RS006"] = 0.2f,
        ["RP009"] = 3.0f, ["RP010"] = 2.5f,
        ["IS_001"] = 1.5f, ["IS_002"] = 0.1f, ["IS_003"] = 0.1f,
        ["UT001"] = 1.0f, ["UT002"] = 0.5f, ["UT003"] = 2.0f,
        ["EQ001"] = 4.0f, ["EQ002"] = 3.0f, ["EQ003"] = 2.5f,
        ["BH001"] = 0.5f, ["BH002"] = 0.7f, ["BH003"] = 1.0f,
    };

    // Events
    public event System.Action<string, int> OnHeroItemChanged;      // itemID, newQty
    public event System.Action<string, int> OnWarehouseItemChanged;
    public event System.Action<int>         OnGoldChanged;
    public event System.Action<float>       OnWeightChanged;        // currentWeight

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ============================
    // GOLD
    // ============================
    public bool HasGold(int amount) => gold >= amount;

    /// <summary>
    /// [B1 FIX] ตั้งค่า gold เริ่มต้น — ใช้เฉพาะตอน Bootstrap เท่านั้น
    /// ต่างจากการ assign gold ตรงๆ ตรงที่จะ fire OnGoldChanged ให้ทุก subscriber รับรู้
    /// </summary>
    public void SetStartGold(int amount)
    {
        gold = Mathf.Max(0, amount);
        OnGoldChanged?.Invoke(gold);
    }

    public bool SpendGold(int amount, TransactionType txType = TransactionType.GoldOut, string desc = "")
    {
        if (amount <= 0)
        {
            Debug.LogWarning($"[Inventory] จำนวนเงินที่ต้องการหักไม่ถูกต้อง: {amount}");
            return false;
        }
        if (!HasGold(amount))
        {
            Debug.LogWarning($"[Inventory] Gold ไม่พอ! ต้องการ {amount} มีแค่ {gold}");
            return false;
        }
        gold -= amount;
        OnGoldChanged?.Invoke(gold);
        EconomicLedger.Instance?.LogGold(-amount, txType, desc);
        return true;
    }

    public void AddGold(int amount, TransactionType txType = TransactionType.GoldIn, string desc = "")
    {
        if (amount <= 0)
        {
            if (amount < 0) Debug.LogWarning($"[Inventory] จำนวนเงินที่ต้องการเพิ่มไม่ถูกต้อง: {amount}");
            return;
        }
        gold += amount;
        OnGoldChanged?.Invoke(gold);
        EconomicLedger.Instance?.LogGold(amount, txType, desc);
    }

    // ============================
    // HERO ITEMS
    // ============================
    public bool HasItem(string itemID, int qty = 1)
        => _heroItems.TryGetValue(itemID, out int have) && have >= qty;

    public int GetItemCount(string itemID)
        => _heroItems.TryGetValue(itemID, out int qty) ? qty : 0;

    public float CurrentHeroWeight
    {
        get
        {
            float w = 0;
            foreach (var kv in _heroItems)
                w += kv.Value * _itemWeights.GetValueOrDefault(kv.Key, 1f);
            return w;
        }
    }

    public int CurrentHeroSlots => _heroItems.Count;

    public bool CanAddHeroItem(string itemID, int qty = 1)
    {
        bool newSlot   = !_heroItems.ContainsKey(itemID);
        int  slots     = CurrentHeroSlots + (newSlot ? 1 : 0);
        float weight   = CurrentHeroWeight + qty * _itemWeights.GetValueOrDefault(itemID, 1f);
        if (slots  > maxHeroSlots)   { Debug.LogWarning("[Inventory] Slot ฮีโร่เต็ม!"); return false; }
        if (weight > maxHeroWeight)  { Debug.LogWarning($"[Inventory] น้ำหนักเกิน! ({weight:F1}/{maxHeroWeight})"); return false; }
        return true;
    }

    /// <param name="toWarehouse">true = เพิ่มเข้าคลังเมือง, false (default) = เพิ่มเข้า Hero</param>
    public bool AddItem(string itemID, int qty = 1, bool toWarehouse = false, string desc = "")
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        if (toWarehouse)
            return AddWarehouseItem(itemID, qty, desc);

        if (!CanAddHeroItem(itemID, qty)) return false;

        if (!_heroItems.ContainsKey(itemID)) _heroItems[itemID] = 0;
        _heroItems[itemID] += qty;
        OnHeroItemChanged?.Invoke(itemID, _heroItems[itemID]);
        OnWeightChanged?.Invoke(CurrentHeroWeight);
        EconomicLedger.Instance?.LogItem(itemID, qty, TransactionType.ItemAdded, desc);
        Debug.Log($"[Inventory] Hero +{qty} {itemID} (slot {CurrentHeroSlots}/{maxHeroSlots} weight {CurrentHeroWeight:F1}/{maxHeroWeight})");
        return true;
    }

    public bool RemoveItem(string itemID, int qty = 1, bool fromWarehouse = false, string desc = "")
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        if (fromWarehouse)
            return RemoveWarehouseItem(itemID, qty, desc);

        if (!HasItem(itemID, qty))
        {
            // [B4 FIX] ลบ silent fallback ไป warehouse ออก
            // เดิม: ถ้า hero ไม่มีจะลองดึงจาก warehouse โดยไม่แจ้ง caller
            // → log บอก "remove from hero" แต่จริงๆ ดึงจาก warehouse → debug ผิด
            // แก้: ให้ caller ระบุ fromWarehouse=true ถ้าต้องการดึงจากคลัง
            Debug.LogWarning($"[Inventory] Hero ไม่มี {itemID} x{qty} — ถ้าต้องการดึงจากคลัง ให้ระบุ fromWarehouse:true");
            return false;
        }
        _heroItems[itemID] -= qty;
        if (_heroItems[itemID] <= 0) _heroItems.Remove(itemID);
        OnHeroItemChanged?.Invoke(itemID, GetItemCount(itemID));
        OnWeightChanged?.Invoke(CurrentHeroWeight);
        EconomicLedger.Instance?.LogItem(itemID, -qty, TransactionType.ItemRemoved, desc);
        return true;
    }

    // ============================
    // WAREHOUSE
    // ============================
    public bool HasWarehouseItem(string itemID, int qty = 1)
        => _warehouseItems.TryGetValue(itemID, out int have) && have >= qty;

    public int GetWarehouseCount(string itemID)
        => _warehouseItems.TryGetValue(itemID, out int qty) ? qty : 0;

    public int CurrentWarehouseSlots => _warehouseItems.Count;
    public bool IsWarehouseFull => CurrentWarehouseSlots >= maxWarehouseSlots;

    public bool AddWarehouseItem(string itemID, int qty = 1, string desc = "")
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        bool newSlot = !_warehouseItems.ContainsKey(itemID);
        if (newSlot && IsWarehouseFull)
        {
            Debug.LogWarning("[Inventory] คลังสินค้าเต็ม!");
            return false;
        }
        if (!_warehouseItems.ContainsKey(itemID)) _warehouseItems[itemID] = 0;
        _warehouseItems[itemID] += qty;
        OnWarehouseItemChanged?.Invoke(itemID, _warehouseItems[itemID]);
        EconomicLedger.Instance?.LogItem(itemID, qty, TransactionType.ItemAdded, $"[Warehouse] {desc}");
        return true;
    }

    public bool RemoveWarehouseItem(string itemID, int qty = 1, string desc = "")
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        if (!HasWarehouseItem(itemID, qty))
        {
            Debug.LogWarning($"[Inventory] Warehouse ไม่มี {itemID} x{qty}");
            return false;
        }
        _warehouseItems[itemID] -= qty;
        if (_warehouseItems[itemID] <= 0) _warehouseItems.Remove(itemID);
        OnWarehouseItemChanged?.Invoke(itemID, GetWarehouseCount(itemID));
        EconomicLedger.Instance?.LogItem(itemID, -qty, TransactionType.ItemRemoved, $"[Warehouse] {desc}");
        return true;
    }

    /// <summary>ย้ายไอเทมจาก Hero → Warehouse (deposit)</summary>
    public bool DepositToWarehouse(string itemID, int qty)
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        // [B6 FIX] เช็ค hero มีไอเทมก่อน — เดิมไม่เช็ค HasItem() เลย
        if (!HasItem(itemID, qty)) return false;
        if (IsWarehouseFull && !_warehouseItems.ContainsKey(itemID)) return false;
        // transfer โดยตรงเพื่อหลีกเลี่ยง double-log (เหมือน B5)
        _heroItems[itemID] -= qty;
        if (_heroItems[itemID] <= 0) _heroItems.Remove(itemID);
        OnHeroItemChanged?.Invoke(itemID, GetItemCount(itemID));
        OnWeightChanged?.Invoke(CurrentHeroWeight);
        if (!_warehouseItems.ContainsKey(itemID)) _warehouseItems[itemID] = 0;
        _warehouseItems[itemID] += qty;
        OnWarehouseItemChanged?.Invoke(itemID, _warehouseItems[itemID]);
        EconomicLedger.Instance?.LogItem(itemID, 0, TransactionType.ItemAdded, $"[Transfer] hero→warehouse x{qty}");
        return true;
    }

    /// <summary>ย้ายไอเทมจาก Warehouse → Hero (withdraw)</summary>
    public bool WithdrawFromWarehouse(string itemID, int qty)
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return false;
        if (!HasWarehouseItem(itemID, qty)) return false;
        if (!CanAddHeroItem(itemID, qty)) return false;
        // transfer โดยตรงเพื่อให้ ledger ได้ข้อมูลครั้งเดียวและสถานะสองฝั่งไม่คลาดเคลื่อน
        _warehouseItems[itemID] -= qty;
        if (_warehouseItems[itemID] <= 0) _warehouseItems.Remove(itemID);
        OnWarehouseItemChanged?.Invoke(itemID, GetWarehouseCount(itemID));
        if (!_heroItems.ContainsKey(itemID)) _heroItems[itemID] = 0;
        _heroItems[itemID] += qty;
        OnHeroItemChanged?.Invoke(itemID, _heroItems[itemID]);
        OnWeightChanged?.Invoke(CurrentHeroWeight);
        EconomicLedger.Instance?.LogItem(itemID, 0, TransactionType.ItemAdded, $"[Transfer] warehouse→hero x{qty}");
        return true;
    }

    // ============================
    // REPAIR HELPERS (ใช้ใน DurabilitySystem)
    // ============================
    public bool CanAffordRepair(string item1ID, int item1Qty, string item2ID, int item2Qty, int goldCost)
    {
        bool ok1 = string.IsNullOrEmpty(item1ID) ||
                   GetTotalItemCount(item1ID) >= item1Qty;
        bool ok2 = string.IsNullOrEmpty(item2ID) ||
                   GetTotalItemCount(item2ID) >= item2Qty;
        return ok1 && ok2 && HasGold(goldCost);
    }

    public bool PayRepairCost(string item1ID, int item1Qty, string item2ID, int item2Qty, int goldCost)
    {
        if (!CanAffordRepair(item1ID, item1Qty, item2ID, item2Qty, goldCost)) return false;
        if (!TryConsumeRepairItem(item1ID, item1Qty, "repair")) return false;
        if (!TryConsumeRepairItem(item2ID, item2Qty, "repair")) return false;
        SpendGold(goldCost, TransactionType.Repair, "repair cost");
        return true;
    }

    // ============================
    // SAVE / LOAD (JSON)
    // ============================
    [System.Serializable]
    class SaveData
    {
        public int gold;
        public List<ItemStack> heroItems      = new();
        public List<ItemStack> warehouseItems = new();
    }

    public string ToJson()
    {
        var save = new SaveData { gold = gold };
        foreach (var kv in _heroItems)      save.heroItems.Add(new ItemStack(kv.Key, kv.Value));
        foreach (var kv in _warehouseItems) save.warehouseItems.Add(new ItemStack(kv.Key, kv.Value));
        return JsonUtility.ToJson(save, true);
    }

    public void FromJson(string json)
    {
        var previousHeroIds = new List<string>(_heroItems.Keys);
        var previousWarehouseIds = new List<string>(_warehouseItems.Keys);
        var save = JsonUtility.FromJson<SaveData>(json);
        if (save == null) save = new SaveData();
        gold = save.gold;
        _heroItems.Clear(); _warehouseItems.Clear();
        foreach (var s in save.heroItems ?? new List<ItemStack>())
            if (s != null && !string.IsNullOrWhiteSpace(s.itemID) && s.quantity > 0)
                _heroItems[s.itemID] = s.quantity;
        foreach (var s in save.warehouseItems ?? new List<ItemStack>())
            if (s != null && !string.IsNullOrWhiteSpace(s.itemID) && s.quantity > 0)
                _warehouseItems[s.itemID] = s.quantity;
        OnGoldChanged?.Invoke(gold);
        OnWeightChanged?.Invoke(CurrentHeroWeight);

        foreach (var itemID in previousHeroIds)
            if (!_heroItems.ContainsKey(itemID))
                OnHeroItemChanged?.Invoke(itemID, 0);
        foreach (var itemID in previousWarehouseIds)
            if (!_warehouseItems.ContainsKey(itemID))
                OnWarehouseItemChanged?.Invoke(itemID, 0);

        foreach (var kv in _heroItems)
            OnHeroItemChanged?.Invoke(kv.Key, kv.Value);
        foreach (var kv in _warehouseItems)
            OnWarehouseItemChanged?.Invoke(kv.Key, kv.Value);
    }

    public bool HasItemAcrossStorage(string itemID, int qty)
        => !string.IsNullOrWhiteSpace(itemID) && qty > 0 && GetTotalItemCount(itemID) >= qty;

    public bool ConsumeItemFromAnyStorage(string itemID, int qty, string desc = "")
        => TryConsumeRepairItem(itemID, qty, desc);

    int GetTotalItemCount(string itemID) => GetItemCount(itemID) + GetWarehouseCount(itemID);

    bool TryConsumeRepairItem(string itemID, int qty, string desc)
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return true;

        int remaining = qty;
        int heroQty = Mathf.Min(GetItemCount(itemID), remaining);
        if (heroQty > 0)
        {
            if (!RemoveItem(itemID, heroQty, desc: desc)) return false;
            remaining -= heroQty;
        }

        int warehouseQty = Mathf.Min(GetWarehouseCount(itemID), remaining);
        if (warehouseQty > 0)
        {
            if (!RemoveWarehouseItem(itemID, warehouseQty, desc)) return false;
            remaining -= warehouseQty;
        }

        return remaining == 0;
    }
}
