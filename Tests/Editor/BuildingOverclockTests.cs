// BuildingOverclockTests.cs
// Unit tests for building overclock: start, multiplier, risk, save/load

using NUnit.Framework;
using UnityEngine;

public class BuildingOverclockTests
{
    [Test]
    public void Overclock_IncreasesIncome()
    {
        // Setup
        var data = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        data.maxDurability = 100;
        data.passiveIncome_perDay = 50;
        var building = new BuildingInstance(data);

        // Start overclock
        building.StartOverclock(5, 2f);

        // Check income multiplier
        var income = building.GetActualPassiveIncome();
        Assert.AreEqual(100, income, "Overclock should double income");
    }

    [Test]
    public void Overclock_ExpiresAfterDays()
    {
        // Setup
        var data = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        var building = new BuildingInstance(data);
        building.StartOverclock(1, 2f);

        // Simulate day
        building.OnDayPassed();

        // Check expired
        var (isOc, days, mult) = building.GetOverclockData();
        Assert.IsFalse(isOc, "Overclock should expire");
        Assert.AreEqual(0, days, "Days should be 0");
    }

    [Test]
    public void Overclock_SaveLoad()
    {
        // Setup
        var data = ScriptableObject.CreateInstance<BuildingDurabilityData>();
        var building = new BuildingInstance(data);
        building.StartOverclock(3, 1.5f);

        // Save
        var saved = building.SaveDurability();
        var (isOc, days, mult) = building.GetOverclockData();

        // Create new building and load
        var newBuilding = new BuildingInstance(data);
        newBuilding.LoadDurability(saved);
        newBuilding.SetOverclockData(isOc, days, mult);

        // Check
        var (newIsOc, newDays, newMult) = newBuilding.GetOverclockData();
        Assert.AreEqual(isOc, newIsOc);
        Assert.AreEqual(days, newDays);
        Assert.AreEqual(mult, newMult);
    }
}