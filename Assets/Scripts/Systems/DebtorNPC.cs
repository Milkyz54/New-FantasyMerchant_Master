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
        public string reasonKey;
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
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Subscribe to bankruptcy events
        if (BankruptcyManager.Instance != null)
            BankruptcyManager.Instance.OnLoanDefaulted += HandleLoanDefaulted;
    }

    void OnDestroy()
    {
        if (BankruptcyManager.Instance != null)
            BankruptcyManager.Instance.OnLoanDefaulted -= HandleLoanDefaulted;
    }

    // ==================== API ====================

    void HandleLoanDefaulted(LoanRecord _)
    {
        SpawnDebtor(
            "loan_default",
            "จ่ายหนี้เงินกู้ด้วย! ถ้าผิดนัดอีก เมืองจะพังหนักกว่าเดิม!",
            Random.Range(50, 200),
            WarningType.CrisisEvent);
    }

    public void OnCityUpkeepArrears(int outstandingDebt, int missedDays)
    {
        // เริ่มส่งเจ้าหนี้ทวงค่าบำรุงเมื่อค้าง 2 วันขึ้นไป
        if (missedDays < 2 || outstandingDebt <= 0) return;

        int demand = Mathf.Clamp(Mathf.RoundToInt(outstandingDebt * 0.25f), 40, 300);
        SpawnDebtor(
            "upkeep_arrears",
            $"ค่าบำรุงเมืองค้าง {missedDays} วันแล้ว! รีบชำระก่อนโครงสร้างจะพัง",
            demand,
            WarningType.CityUpkeepArrears);
    }

    public void OnPlayerDefault()
    {
        // backward compatibility: รองรับโค้ดเก่าที่เรียกชื่อเดิม
        HandleLoanDefaulted(null);
    }

    void SpawnDebtor(string reasonKey, string message, int demandGold, WarningType warningType)
    {
        if (activeDebtors.Exists(d => d.isActive && d.reasonKey == reasonKey))
            return;

        var debtor = new DebtorData
        {
            npcID = $"DEBTOR_{Random.Range(1000,9999)}",
            name = GetRandomDebtorName(),
            reasonKey = reasonKey,
            demandMessage = message,
            goldDemanded = demandGold,
            isActive = true
        };
        activeDebtors.Add(debtor);

        // Visual: spawn NPC at office
        if (debtorPrefab != null && officeDoor != null)
        {
            Instantiate(debtorPrefab, officeDoor.position, Quaternion.identity);
        }

        // Alert
        WarningSystem.Instance?.AddAlert(warningType, debtor.npcID, $"{debtor.name}: {debtor.demandMessage}", 0.9f);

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