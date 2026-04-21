// DebtorNPC.cs
// จัดการ Debtor NPCs ที่มาหา Player เมื่อค้างค่าบำรุงเมือง

using System.Collections.Generic;
using UnityEngine;

public class DebtorNPC : MonoBehaviour
{
    public static DebtorNPC Instance { get; private set; }

    [System.Serializable]
    public class DebtorData
    {
        public string npcID;
        public string name;
        public string demandMessage;
        public int goldDemanded;
        public bool isActive;
    }

    public List<DebtorData> activeDebtors = new();

    [Header("Office Integration")]
    public Transform officeDoor; // where NPCs appear
    public GameObject debtorPrefab; // NPC visual

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // Subscribe to bankruptcy events
        if (BankruptcyManager.Instance != null)
            BankruptcyManager.Instance.OnDefault += OnPlayerDefault;
    }

    // ==================== API ====================

    public void OnPlayerDefault()
    {
        // Add a new debtor
        var debtor = new DebtorData
        {
            npcID = $"DEBTOR_{Random.Range(1000,9999)}",
            name = GetRandomDebtorName(),
            demandMessage = "จ่ายค่าบำรุงเมืองด้วย! ไม่งั้นบ้านนายจะโดนเผา!",
            goldDemanded = Random.Range(50, 200),
            isActive = true
        };
        activeDebtors.Add(debtor);

        // Visual: spawn NPC at office
        if (debtorPrefab != null && officeDoor != null)
        {
            Instantiate(debtorPrefab, officeDoor.position, Quaternion.identity);
        }

        // Alert
        WarningSystem.Instance?.AddAlert(WarningType.Crisis, debtor.npcID, $"{debtor.name}: {debtor.demandMessage}", 0.9f);

        Debug.Log($"[Debtor] 👤 {debtor.name} มาหา: {debtor.demandMessage} ({debtor.goldDemanded} gold)");
    }

    public void ResolveDebtor(string npcID)
    {
        var debtor = activeDebtors.Find(d => d.npcID == npcID);
        if (debtor != null)
        {
            debtor.isActive = false;
            activeDebtors.Remove(debtor);
            Debug.Log($"[Debtor] ✅ Resolved {debtor.name}");
        }
    }

    // ==================== Helpers ====================

    string GetRandomDebtorName()
    {
        var names = new[] { "นายทองสุข", "นางเงินจันทร์", "ลุงดำรง", "ป้าเล็ก" };
        return names[Random.Range(0, names.Length)];
    }
}