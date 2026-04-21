using NUnit.Framework;
using UnityEngine;

public class BankruptcyTests
{
    GameObject goInv, goDaily, goBank, goSave;

    [SetUp]
    public void Setup()
    {
        goInv = new GameObject("INV"); goInv.AddComponent<Inventory>();
        goDaily = new GameObject("DAILY"); goDaily.AddComponent<DailyCycleManager>();
        goBank = new GameObject("BANK"); goBank.AddComponent<BankruptcyManager>();
        goSave = new GameObject("SAVE"); var sm = goSave.AddComponent<SaveManager>(); sm.saveFileName = "test_save_bankruptcy";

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
        // cleanup singleton instances
        typeof(Inventory).GetProperty("Instance").SetValue(null, null);
        typeof(DailyCycleManager).GetProperty("Instance").SetValue(null, null);
        typeof(BankruptcyManager).GetProperty("Instance").SetValue(null, null);
        typeof(SaveManager).GetProperty("Instance").SetValue(null, null);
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
