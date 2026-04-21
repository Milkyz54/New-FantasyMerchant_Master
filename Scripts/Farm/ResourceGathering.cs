using System;
using System.Collections.Generic;
using UnityEngine;

public enum GatheringNodeType { Mining, Fishing, Logging }

[Serializable]
public class GatheringNodeState
{
    public string nodeID;
    public GatheringNodeType nodeType;
    public string resourceItemID;
    public string resourceNameTH;
    public int baseYield = 2;
    public int staminaCost = 15;
    public int remainingDurability = 5;
    public int maxDurability = 5;
    public Season favoredSeason = Season.Summer;
}

public class ResourceGathering : MonoBehaviour
{
    public static ResourceGathering Instance { get; private set; }

    [Header("Gathering Settings")]
    [Range(0.5f, 2f)] public float weatherYieldMultiplier = 1f;
    [Range(0.5f, 2f)] public float favoredSeasonBonus = 1.25f;

    public List<GatheringNodeState> nodes = new();

    public event Action<GatheringNodeState, int> OnGatherCompleted;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        EnsureDefaultNodes();

        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    public bool Gather(string nodeID, HeroInstance hero = null, int attempts = 1)
    {
        var inventory = Inventory.Instance;
        if (attempts <= 0 || inventory == null) return false;

        var node = nodes.Find(n => n.nodeID == nodeID);
        if (node == null || node.remainingDurability <= 0) return false;

        if (hero == null)
            hero = HeroManager.Instance?.GetAvailableHeroes()?.Find(h => h.HasStamina(node.staminaCost * attempts));
        if (hero == null || !hero.HasStamina(node.staminaCost * attempts)) return false;

        int totalYield = 0;
        for (int i = 0; i < attempts && node.remainingDurability > 0; i++)
        {
            if (!hero.SpendStamina(node.staminaCost)) break;
            int yield = GetYield(node);
            if (!inventory.AddItem(node.resourceItemID, yield, toWarehouse: true, desc: $"gather:{node.nodeID}"))
                break;

            totalYield += yield;
            node.remainingDurability--;
        }

        if (totalYield <= 0) return false;
        OnGatherCompleted?.Invoke(node, totalYield);
        return true;
    }

    public void SetWeatherYieldMultiplier(float multiplier)
        => weatherYieldMultiplier = Mathf.Clamp(multiplier, 0.5f, 2f);

    int GetYield(GatheringNodeState node)
    {
        float weatherBonus = WeatherManager.Instance?.GatheringYieldMultiplier ?? 1f;
        float seasonBonus = (GameTimeManager.Instance?.CurrentSeason ?? Season.Spring) == node.favoredSeason
            ? favoredSeasonBonus
            : 1f;
        return Mathf.Max(1, Mathf.RoundToInt(node.baseYield * weatherYieldMultiplier * weatherBonus * seasonBonus));
    }

    void HandleDayEnd(CalendarDate date)
    {
        foreach (var node in nodes)
            node.remainingDurability = Mathf.Min(node.maxDurability, node.remainingDurability + 1);
    }

    public List<GatheringNodeState> GetSaveData() => new(nodes);

    public void LoadNodes(List<GatheringNodeState> savedNodes)
    {
        nodes = savedNodes ?? new List<GatheringNodeState>();
        EnsureDefaultNodes();
    }

    public void EnsureDefaultNodes()
    {
        if (nodes == null) nodes = new List<GatheringNodeState>();
        if (!nodes.Exists(n => n.nodeID == "NODE_MINE_01"))
            nodes.Add(new GatheringNodeState { nodeID = "NODE_MINE_01", nodeType = GatheringNodeType.Mining, resourceItemID = "RS004", resourceNameTH = "Iron", favoredSeason = Season.Autumn });
        if (!nodes.Exists(n => n.nodeID == "NODE_FISH_01"))
            nodes.Add(new GatheringNodeState { nodeID = "NODE_FISH_01", nodeType = GatheringNodeType.Fishing, resourceItemID = "RS003", resourceNameTH = "Food", favoredSeason = Season.Summer });
        if (!nodes.Exists(n => n.nodeID == "NODE_LOG_01"))
            nodes.Add(new GatheringNodeState { nodeID = "NODE_LOG_01", nodeType = GatheringNodeType.Logging, resourceItemID = "RS002", resourceNameTH = "Wood", favoredSeason = Season.Spring });
    }
}
