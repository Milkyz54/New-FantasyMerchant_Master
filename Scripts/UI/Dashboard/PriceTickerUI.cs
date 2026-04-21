using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PriceTickerUI : MonoBehaviour
{
    [Header("Rendering")]
    public TextMeshProUGUI tickerText;
    public TextMeshProUGUI marketContextText;
    public List<string> trackedResourceIDs = new();
    public bool includeAllMarketItems = false;
    private readonly Dictionary<string, float> _lastSeenPrices = new();

    void Start()
    {
        if (tickerText == null)
            Debug.LogWarning("[PriceTickerUI] tickerText ยังไม่ได้ assign");
        if (marketContextText == null)
            Debug.LogWarning("[PriceTickerUI] marketContextText ยังไม่ได้ assign");
        if (DynamicMarket.Instance != null)
            DynamicMarket.Instance.OnPriceChanged += HandlePriceChanged;
        if (WeatherManager.Instance != null)
            WeatherManager.Instance.OnWeatherChanged += HandleWeatherChanged;
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnEventStarted += HandleEventStarted;
            GameTimeManager.Instance.OnEventEnded += HandleEventEnded;
        }
        Refresh();
    }

    void OnDestroy()
    {
        if (DynamicMarket.Instance != null)
            DynamicMarket.Instance.OnPriceChanged -= HandlePriceChanged;
        if (WeatherManager.Instance != null)
            WeatherManager.Instance.OnWeatherChanged -= HandleWeatherChanged;
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnEventStarted -= HandleEventStarted;
            GameTimeManager.Instance.OnEventEnded -= HandleEventEnded;
        }
    }

    void HandlePriceChanged(string resourceID, float newPrice) => Refresh();
    void HandleWeatherChanged(WeatherType weather) => Refresh();
    void HandleEventStarted(ActiveSeasonalEvent ev) => Refresh();
    void HandleEventEnded(string ev) => Refresh();

    public void Refresh()
    {
        if (tickerText == null || DynamicMarket.Instance == null) return;

        var ids = new List<string>();
        if (includeAllMarketItems)
        {
            ids.AddRange(DynamicMarket.Instance.GetAllEntries().Keys);
            ids.Sort();
        }
        else
        {
            ids.AddRange(trackedResourceIDs);
        }
        ids = ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();

        if (ids.Count == 0)
        {
            tickerText.text = "No tracked prices";
            if (marketContextText != null)
                marketContextText.text = BuildContextText();
            return;
        }

        var parts = new List<string>();
        foreach (var id in ids)
        {
            float price = DynamicMarket.Instance.GetPrice(id);
            if (price <= 0f) continue;
            bool activeSeason = DynamicMarket.Instance.IsAvailableInCurrentSeason(id);
            string delta = BuildDeltaText(id, price);
            parts.Add($"{id}:{price:F1}{delta}{(activeSeason ? "" : " [Off]")}");
            _lastSeenPrices[id] = price;
        }

        tickerText.text = parts.Count > 0 ? string.Join(" | ", parts) : "No market data";
        if (marketContextText != null)
            marketContextText.text = BuildContextText();
    }

    string BuildDeltaText(string id, float price)
    {
        if (!_lastSeenPrices.TryGetValue(id, out var lastPrice) || Mathf.Approximately(lastPrice, price))
            return "";
        return price > lastPrice ? " ↑" : " ↓";
    }

    string BuildContextText()
    {
        string season = GameTimeManager.Instance?.CurrentSeason.ToString() ?? "Unknown";
        string weather = WeatherManager.Instance?.GetWeatherNameTH() ?? "Unknown";
        string eventName = GameTimeManager.Instance != null && GameTimeManager.Instance.ActiveEvents.Count > 0
            ? GameTimeManager.Instance.ActiveEvents[0].nameTH
            : "None";
        return $"Season {season} | Weather {weather} | Event {eventName}";
    }
}
