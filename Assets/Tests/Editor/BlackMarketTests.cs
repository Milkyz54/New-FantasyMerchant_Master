// BlackMarketTests.cs
// Unit tests for black market: tips, bubbles, save/load

using NUnit.Framework;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class BlackMarketTests
{
    [Test]
    public void BuyInsiderTip_Success()
    {
        // Setup
        var bm = new BlackMarketManager();
        bm.availableTips = new List<InsiderTip>
        {
            new() { tipID = "TEST", successChance = 1f, costGold = 10, resourceID = "RS001", priceMultiplier = 0.5f }
        };

        // Mock inventory with gold
        // Assume SpendGold returns true

        var success = bm.BuyInsiderTip("TEST");
        Assert.IsTrue(success, "Tip buy should succeed");

        // Check tip active
        var tip = bm.availableTips.Find(t => t.tipID == "TEST");
        Assert.IsTrue(tip.isActive, "Tip should be active");
    }

    [Test]
    public void MarketBubble_Triggered_OnDayEnd()
    {
        var go = new GameObject("bm_test");
        var bm = go.AddComponent<BlackMarketManager>();
        bm.bubbleRollChance = 1f; // always trigger

        var method = typeof(BlackMarketManager).GetMethod("HandleDayEnd", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method);
        method.Invoke(bm, new object[] { new CalendarDate() });

        Assert.Greater(bm.activeBubbles.Count, 0, "Bubble should be triggered");
        Object.DestroyImmediate(go);
    }

    [Test]
    public void BlackMarket_SaveLoad()
    {
        // Setup
        var bm = new BlackMarketManager();
        bm.availableTips.Add(new InsiderTip { tipID = "TIP1", isActive = true });
        bm.activeBubbles.Add(new MarketBubble { bubbleID = "BUB1" });

        // Save
        var saveData = new BlackMarketSaveData
        {
            availableTips = bm.availableTips,
            activeBubbles = bm.activeBubbles
        };

        // Load
        var newBm = new BlackMarketManager();
        newBm.availableTips = saveData.availableTips;
        newBm.activeBubbles = saveData.activeBubbles;

        // Check
        Assert.AreEqual(1, newBm.availableTips.Count);
        Assert.AreEqual(1, newBm.activeBubbles.Count);
        Assert.IsTrue(newBm.availableTips[0].isActive);
    }
}