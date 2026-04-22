using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class UpkeepDebtorIntegrationTests
{
    GameObject goInv;
    GameObject goDaily;
    GameObject goBank;
    GameObject goDebtor;
    GameObject goWarn;

    [SetUp]
    public void Setup()
    {
        ResetSingleton<Inventory>();
        ResetSingleton<DailyCycleManager>();
        ResetSingleton<BankruptcyManager>();
        ResetSingleton<WarningSystem>();
        ResetSingleton<DebtorNPC>();

        goInv = new GameObject("INV_TEST");
        goInv.AddComponent<Inventory>();

        goDaily = new GameObject("DAILY_TEST");
        goDaily.AddComponent<DailyCycleManager>();

        goBank = new GameObject("BANK_TEST");
        goBank.AddComponent<BankruptcyManager>();

        goWarn = new GameObject("WARN_TEST");
        goWarn.AddComponent<WarningSystem>();

        goDebtor = new GameObject("DEBTOR_TEST");
        var debtor = goDebtor.AddComponent<DebtorNPC>();
        ForceSingletonInstance(goInv.GetComponent<Inventory>());
        ForceSingletonInstance(goDaily.GetComponent<DailyCycleManager>());
        ForceSingletonInstance(goBank.GetComponent<BankruptcyManager>());
        ForceSingletonInstance(goWarn.GetComponent<WarningSystem>());
        ForceSingletonInstance(debtor);

        // Simulate Unity Start() in EditMode tests so event wiring is active.
        typeof(DebtorNPC)
            .GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.Invoke(debtor, null);

        // Add one city building so default penalties have tangible effect.
        var bdata = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        bdata.buildingID = "BLD_TEST";
        bdata.buildingNameTH = "อาคารทดสอบ";
        bdata.maxDurability = 120;
        bdata.decayPerDay = 1;
        bdata.passiveIncome_perDay = 10;
        bdata.upkeepCost_perDay = 8;
        DailyCycleManager.Instance?.cityBuildings.Add(new BuildingInstance(bdata));
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(goDebtor);
        Object.DestroyImmediate(goWarn);
        Object.DestroyImmediate(goBank);
        Object.DestroyImmediate(goDaily);
        Object.DestroyImmediate(goInv);

        ResetSingleton<DebtorNPC>();
        ResetSingleton<WarningSystem>();
        ResetSingleton<BankruptcyManager>();
        ResetSingleton<DailyCycleManager>();
        ResetSingleton<Inventory>();
    }

    [Test]
    public void UpkeepArrears_TwoDaysOrMore_SpawnsSingleDebtor()
    {
        var debtor = DebtorNPC.Instance;
        Assert.IsNotNull(debtor);

        debtor.OnCityUpkeepArrears(200, 1);
        Assert.AreEqual(0, debtor.activeDebtors.Count, "Should not spawn before 2 missed days");

        debtor.OnCityUpkeepArrears(200, 2);
        Assert.AreEqual(1, debtor.activeDebtors.Count, "Should spawn debtor when arrears reaches threshold");
        Assert.AreEqual("upkeep_arrears", debtor.activeDebtors[0].reasonKey);

        // Re-trigger same reason should not spam duplicates.
        debtor.OnCityUpkeepArrears(300, 4);
        Assert.AreEqual(1, debtor.activeDebtors.Count, "Should keep one active debtor per reason");
    }

    [Test]
    public void ResolveDebtor_RemovesActiveDebtor()
    {
        var debtor = DebtorNPC.Instance;
        Assert.IsNotNull(debtor);

        debtor.OnCityUpkeepArrears(180, 3);
        Assert.AreEqual(1, debtor.activeDebtors.Count);

        string id = debtor.activeDebtors[0].npcID;
        debtor.ResolveDebtor(id);
        Assert.AreEqual(0, debtor.activeDebtors.Count, "Resolved debtor should be removed from active list");
    }

    [Test]
    public void LoanDefault_EventFlow_SpawnsLoanDefaultDebtor()
    {
        var bank = BankruptcyManager.Instance;
        var inv = Inventory.Instance;
        var debtor = DebtorNPC.Instance;

        Assert.IsNotNull(bank);
        Assert.IsNotNull(inv);
        Assert.IsNotNull(debtor);

        inv.SetStartGold(500);
        Assert.IsTrue(bank.RequestEmergencyLoan(100), "Loan request should succeed in test setup");

        bank.ForceDefaultOnFirstLoan();

        Assert.IsTrue(debtor.activeDebtors.Exists(d => d.reasonKey == "loan_default"),
            "Loan default should create a debtor through subscribed event");
    }

    static void ResetSingleton<T>() where T : MonoBehaviour
    {
        var existing = Object.FindAnyObjectByType<T>();
        if (existing != null)
            Object.DestroyImmediate(existing.gameObject);

        var backingField = typeof(T).GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
        backingField?.SetValue(null, null);
    }

    static void ForceSingletonInstance<T>(T instance) where T : MonoBehaviour
    {
        var backingField = typeof(T).GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
        backingField?.SetValue(null, instance);
    }
}
