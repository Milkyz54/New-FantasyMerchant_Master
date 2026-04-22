using NUnit.Framework;
using System.Reflection;
using UnityEngine;

public class BankruptcyTests
{
    GameObject goInv, goDaily, goBank, goSave;

    [SetUp]
    public void Setup()
    {
        ResetSingleton<Inventory>();
        ResetSingleton<DailyCycleManager>();
        ResetSingleton<BankruptcyManager>();
        ResetSingleton<SaveManager>();

        goInv = new GameObject("INV"); goInv.AddComponent<Inventory>();
        goDaily = new GameObject("DAILY"); goDaily.AddComponent<DailyCycleManager>();
        goBank = new GameObject("BANK"); goBank.AddComponent<BankruptcyManager>();
        goSave = new GameObject("SAVE"); var sm = goSave.AddComponent<SaveManager>(); sm.saveFileName = "test_save_bankruptcy";
        ForceSingletonInstance(goInv.GetComponent<Inventory>());
        ForceSingletonInstance(goDaily.GetComponent<DailyCycleManager>());
        ForceSingletonInstance(goBank.GetComponent<BankruptcyManager>());
        ForceSingletonInstance(goSave.GetComponent<SaveManager>());

        // Create a simple building and register to DailyCycleManager
        var bdata = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        bdata.buildingID = "BLD_TEST"; bdata.buildingNameTH = "ทดสอบ";
        bdata.maxDurability = 100; bdata.decayPerDay = 1; bdata.passiveIncome_perDay = 10; bdata.upkeepCost_perDay = 5;
        var inst = new BuildingInstance(bdata);
        DailyCycleManager.Instance?.cityBuildings.Add(inst);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(goInv);
        Object.DestroyImmediate(goDaily);
        Object.DestroyImmediate(goBank);
        Object.DestroyImmediate(goSave);
        ResetSingleton<Inventory>();
        ResetSingleton<DailyCycleManager>();
        ResetSingleton<BankruptcyManager>();
        ResetSingleton<SaveManager>();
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

    [Test]
    public void DefaultPenalty_AppliesAndPersists()
    {
        var bank = BankruptcyManager.Instance;
        var daily = DailyCycleManager.Instance;
        var inv = Inventory.Instance;
        Assert.IsNotNull(bank);
        Assert.IsNotNull(daily);
        Assert.IsNotNull(inv);

        int beforeDebt = daily.OutstandingUpkeepDebt;
        int beforeDur = daily.cityBuildings[0].SaveDurability();

        // request loan and force default
        bool ok = bank.RequestEmergencyLoan(100);
        Assert.IsTrue(ok);

        bank.ForceDefaultOnFirstLoan();

        Assert.IsTrue(bank.PassivePenaltyActive, "passive penalty should be active after default");
        Assert.Greater(daily.OutstandingUpkeepDebt, beforeDebt, "outstanding upkeep debt should increase after default");
        Assert.Less(daily.cityBuildings[0].SaveDurability(), beforeDur, "building should receive immediate damage on default");

        // Save and reload
        var sm = SaveManager.Instance;
        Assert.IsNotNull(sm);
        sm.SaveGame();

        // mutate then reload
        daily.LoadUpkeepPenaltyState(0, 0);
        Assert.AreEqual(0, daily.OutstandingUpkeepDebt);
        bool loaded = sm.LoadGame();
        Assert.IsTrue(loaded, "load should succeed");
        Assert.Greater(daily.OutstandingUpkeepDebt, 0, "debt should be restored after load");
    }

    [Test]
    public void RepayLoan_RemovesPenaltyWhenNoDefaultedLoansRemain()
    {
        var bank = BankruptcyManager.Instance;
        Inventory.Instance?.SetStartGold(500);
        Assert.IsNotNull(bank);

        bank.RequestEmergencyLoan(100);
        bank.ForceDefaultOnFirstLoan();
        Assert.IsTrue(bank.PassivePenaltyActive);

        // Repay will remove the loan and clear penalty if no defaulted loans remain
        bool repaid = bank.RepayLoan();
        Assert.IsTrue(repaid);
        Assert.IsFalse(bank.PassivePenaltyActive, "penalty should be cleared when no defaulted loans remain");
    }
}
