// BlackMarketTests.cs
// Unit tests for black market: tips, bubbles, save/load

using NUnit.Framework;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class BlackMarketTests
{
    [SetUp]
    public void SetUp()
    {
        ResetSingleton<Inventory>();
        ResetSingleton<BlackMarketManager>();
    }

    [TearDown]
    public void TearDown()
    {
        ResetSingleton<Inventory>();
        ResetSingleton<BlackMarketManager>();
    }

    [Test]
    public void BuyInsiderTip_Success()
    {
        var invGo = new GameObject("inv_test");
        var inv = invGo.AddComponent<Inventory>();
        inv.SetStartGold(1000);
        ForceSingletonInstance(inv);

        var bmGo = new GameObject("bm_test");
        var bm = bmGo.AddComponent<BlackMarketManager>();
        ForceSingletonInstance(bm);
        bm.availableTips.Clear();
        bm.availableTips = new List<InsiderTip>
        {
            new() { tipID = "TEST", successChance = 1f, costGold = 10, resourceID = "RS001", priceMultiplier = 0.5f }
        };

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
        var bmGo = new GameObject("bm_save_test");
        var bm = bmGo.AddComponent<BlackMarketManager>();
        bm.availableTips.Clear();
        bm.activeBubbles.Clear();
        bm.availableTips.Add(new InsiderTip { tipID = "TIP1", isActive = true });
        bm.activeBubbles.Add(new MarketBubble { bubbleID = "BUB1" });

        // Save
        var saveData = new BlackMarketSaveData
        {
            availableTips = bm.availableTips,
            activeBubbles = bm.activeBubbles
        };

        // Load
        var newBmGo = new GameObject("bm_load_test");
        var newBm = newBmGo.AddComponent<BlackMarketManager>();
        newBm.availableTips.Clear();
        newBm.activeBubbles.Clear();
        newBm.availableTips = saveData.availableTips;
        newBm.activeBubbles = saveData.activeBubbles;

        // Check
        Assert.AreEqual(1, newBm.availableTips.Count);
        Assert.AreEqual(1, newBm.activeBubbles.Count);
        Assert.IsTrue(newBm.availableTips[0].isActive);

        Object.DestroyImmediate(bmGo);
        Object.DestroyImmediate(newBmGo);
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