// BlackMarketManager.cs
// ระบบตลาดมืด & การเก็งกำไร — Insider Trading, Market Bubbles
// เชื่อมกับ DynamicMarket, Inventory, WarningSystem

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InsiderTip
{
    public string tipID;
    public string description;
    public string resourceID; // affected resource
    public float  priceMultiplier; // e.g., 0.5 = 50% discount, 2.0 = double
    public float  successChance; // 0-1, chance tip is accurate
    public int    costGold; // cost to buy tip
    public bool   isActive;
    public float  durationDays; // how long tip lasts
}

[System.Serializable]
public class MarketBubble
{
    public string bubbleID;
    public string description;
    public string resourceID;
    public float  peakMultiplier; // e.g., 5.0 = 500% price
    public float  durationDays;
    public bool   isActive;
    public float  timeRemaining;
}

public class BlackMarketManager : MonoBehaviour
{
    public static BlackMarketManager Instance { get; private set; }

    [Header("Insider Tips")]
    public List<InsiderTip> availableTips = new()
    {
        new() { tipID="TIP001", description="เหล็กจะขาดตลาดใน 3 วัน", resourceID="RS004", priceMultiplier=0.5f, successChance=0.7f, costGold=100, durationDays=3f },
        new() { tipID="TIP002", description="ผักจะราคาถูกในสัปดาห์นี้", resourceID="RS003", priceMultiplier=2.0f, successChance=0.6f, costGold=80, durationDays=7f },
        new() { tipID="TIP003", description="ยาจะแพงขึ้นเร็วๆ นี้", resourceID="RS005", priceMultiplier=1.5f, successChance=0.8f, costGold=150, durationDays=5f },
    };

    [Header("Market Bubbles")]
    public float bubbleRollChance = 0.05f; // daily chance to trigger bubble
    public List<MarketBubble> activeBubbles = new();

    private Dictionary<string, float> _tipModifiers = new();

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    // ==================== Insider Tips ====================

    /// <summary>ซื้อ tip จากตลาดมืด — return true ถ้าสำเร็จ</summary>
    public bool BuyInsiderTip(string tipID)
    {
        var tip = availableTips.Find(t => t.tipID == tipID);
        if (tip == null || tip.isActive) return false;
        if (Inventory.Instance == null || !Inventory.Instance.SpendGold(tip.costGold, TransactionType.GoldOut, $"insider-tip:{tipID}"))
            return false;

        tip.isActive = true;
        // apply modifier if successful
        if (Random.value <= tip.successChance)
        {
            _tipModifiers[tip.resourceID] = tip.priceMultiplier;
            DynamicMarket.Instance?.SetEventModifier(tip.resourceID, tip.priceMultiplier);
            Debug.Log($"[BlackMarket] ✅ Tip '{tip.description}' ถูกต้อง — {tip.resourceID} x{tip.priceMultiplier}");
            ComboPopup.Instance?.ShowTipSuccess(tip.resourceID, tip.priceMultiplier);
        }
        else
        {
            Debug.Log($"[BlackMarket] ❌ Tip '{tip.description}' หลอก — ไม่มีผล");
        }

        // schedule expiration
        StartCoroutine(ExpireTip(tip));
        return true;
    }

    System.Collections.IEnumerator ExpireTip(InsiderTip tip)
    {
        yield return new WaitForSeconds(tip.durationDays * 24f * 3600f); // approximate real seconds
        tip.isActive = false;
        _tipModifiers.Remove(tip.resourceID);
        DynamicMarket.Instance?.SetEventModifier(tip.resourceID, 1f);
        Debug.Log($"[BlackMarket] Tip '{tip.description}' หมดอายุ");
    }

    // ==================== Market Bubbles ====================

    void HandleDayEnd(CalendarDate date)
    {
        // roll for bubble
        if (Random.value <= bubbleRollChance)
            TriggerMarketBubble();

        // tick active bubbles
        for (int i = activeBubbles.Count - 1; i >= 0; i--)
        {
            var bubble = activeBubbles[i];
            bubble.timeRemaining -= 1f;
            if (bubble.timeRemaining <= 0f)
            {
                activeBubbles.RemoveAt(i);
                DynamicMarket.Instance?.SetEventModifier(bubble.resourceID, 1f);
                Debug.Log($"[BlackMarket] Bubble '{bubble.description}' แตกแล้ว");
            }
        }
    }

    void TriggerMarketBubble()
    {
        var resources = new[] { "RS003", "RS004", "RS005" }; // example resources
        string resID = resources[Random.Range(0, resources.Length)];
        var bubble = new MarketBubble
        {
            bubbleID = $"BUBBLE_{Random.Range(1000,9999)}",
            description = $"ทุกคนอยากได้ {resID}!",
            resourceID = resID,
            peakMultiplier = Random.Range(3f, 6f),
            durationDays = Random.Range(1f, 3f),
            isActive = true,
            timeRemaining = Random.Range(1f, 3f)
        };
        activeBubbles.Add(bubble);
        DynamicMarket.Instance?.SetEventModifier(resID, bubble.peakMultiplier);
        WarningSystem.Instance?.AddAlert(WarningType.CrisisEvent, bubble.bubbleID, bubble.description, 0.8f);
        Debug.Log($"[BlackMarket] 💥 Market Bubble: {bubble.description} — {resID} x{bubble.peakMultiplier} for {bubble.durationDays} days");
    }

    // ==================== Queries ====================

    public List<InsiderTip> GetAvailableTips() => availableTips.FindAll(t => !t.isActive);
    public List<MarketBubble> GetActiveBubbles() => activeBubbles;
}