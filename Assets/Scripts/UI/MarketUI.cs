using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MarketUI : MonoBehaviour
{
    public Transform marketContainer;
    public GameObject itemCellPrefab;
    public TextMeshProUGUI projectedRevenueText;
    private readonly List<GameObject> _rows = new();

    void Start()
    {
        if (DynamicMarket.Instance != null)
            DynamicMarket.Instance.OnPriceChanged += HandlePriceChanged;
        Rebuild();
    }

    void OnDestroy()
    {
        if (DynamicMarket.Instance != null)
            DynamicMarket.Instance.OnPriceChanged -= HandlePriceChanged;
    }

    void HandlePriceChanged(string _, float __) => Rebuild();

    public void Rebuild()
    {
        foreach (var r in _rows) if (r != null) Destroy(r);
        _rows.Clear();
        if (DynamicMarket.Instance == null || marketContainer == null || itemCellPrefab == null) return;

        foreach (var kv in DynamicMarket.Instance.GetAllEntries())
        {
            var id = kv.Key;
            var entry = kv.Value;
            var go = Instantiate(itemCellPrefab, marketContainer);
            _rows.Add(go);
            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            bool season = DynamicMarket.Instance.IsAvailableInCurrentSeason(id);
            if (label != null)
                label.text = $"{id} {entry.currentPrice:F1}" + (season ? "" : " (off-season)");
        }
    }

    public int EstimateRevenue(string resourceID, int qty)
    {
        if (DynamicMarket.Instance == null || qty <= 0) return 0;
        int value = Mathf.RoundToInt(DynamicMarket.Instance.GetPrice(resourceID) * qty);
        if (projectedRevenueText != null) projectedRevenueText.text = $"Projected: {value}";
        return value;
    }

    public void Sell(string resourceID, int qty) => DynamicMarket.Instance?.SellItem(resourceID, qty);
    public void Buy(string resourceID, int qty) => DynamicMarket.Instance?.BuyItem(resourceID, qty);
}
