using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EconomyDashboardUI : MonoBehaviour
{
    [Header("Summary")]
    public TextMeshProUGUI totalInText;
    public TextMeshProUGUI totalOutText;
    public TextMeshProUGUI netProfitText;
    public TextMeshProUGUI avgIncomeText;

    [Header("Industry Pie")]
    public Image passiveIncomeSlice;
    public Image marketSlice;
    public Image dungeonSlice;

    [Header("Recent P&L Bars")]
    public List<Image> pnlBars = new();
    public List<TextMeshProUGUI> pnlLabels = new();
    public Color profitColor = new(0.2f, 0.75f, 0.35f);
    public Color lossColor = new(0.85f, 0.25f, 0.2f);

    [Header("Strategic Context")]
    public TextMeshProUGUI seasonText;
    public TextMeshProUGUI weatherText;
    public TextMeshProUGUI environmentText;
    public TextMeshProUGUI activeEventText;
    public TextMeshProUGUI strategyHintText;

    void Start()
    {
        ValidateBindings();
        if (EconomicLedger.Instance != null)
        {
            EconomicLedger.Instance.OnTransaction += HandleLedgerChanged;
            EconomicLedger.Instance.OnDayClosed += HandleDayClosed;
        }
        if (WeatherManager.Instance != null)
            WeatherManager.Instance.OnWeatherChanged += HandleWeatherChanged;
        if (EnvironmentAffector.Instance != null)
            EnvironmentAffector.Instance.OnLevelChanged += HandleEnvironmentChanged;
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnEventStarted += HandleEventStarted;
            GameTimeManager.Instance.OnEventEnded += HandleEventEnded;
            GameTimeManager.Instance.OnHourChanged += HandleHourChanged;
        }
        Refresh();
    }

    void OnDestroy()
    {
        if (EconomicLedger.Instance != null)
        {
            EconomicLedger.Instance.OnTransaction -= HandleLedgerChanged;
            EconomicLedger.Instance.OnDayClosed -= HandleDayClosed;
        }
        if (WeatherManager.Instance != null)
            WeatherManager.Instance.OnWeatherChanged -= HandleWeatherChanged;
        if (EnvironmentAffector.Instance != null)
            EnvironmentAffector.Instance.OnLevelChanged -= HandleEnvironmentChanged;
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnEventStarted -= HandleEventStarted;
            GameTimeManager.Instance.OnEventEnded -= HandleEventEnded;
            GameTimeManager.Instance.OnHourChanged -= HandleHourChanged;
        }
    }

    void HandleLedgerChanged(Transaction tx) => Refresh();
    void HandleDayClosed(DailyEconomySummary summary) => Refresh();
    void HandleWeatherChanged(WeatherType weather) => Refresh();
    void HandleEnvironmentChanged(EnvironmentLevel level) => Refresh();
    void HandleEventStarted(ActiveSeasonalEvent ev) => Refresh();
    void HandleEventEnded(string ev) => Refresh();
    void HandleHourChanged(CalendarDate date) => Refresh();

    void ValidateBindings()
    {
        if (totalInText == null || totalOutText == null || netProfitText == null)
            Debug.LogWarning("[EconomyDashboardUI] summary bindings ยังไม่ครบ");
        if (passiveIncomeSlice == null || marketSlice == null || dungeonSlice == null)
            Debug.LogWarning("[EconomyDashboardUI] pie chart bindings ยังไม่ครบ");
        if (pnlLabels.Count > 0 && pnlBars.Count != pnlLabels.Count)
            Debug.LogWarning("[EconomyDashboardUI] pnlBars กับ pnlLabels จำนวนไม่เท่ากัน");
        if (seasonText == null || weatherText == null || environmentText == null || activeEventText == null || strategyHintText == null)
            Debug.LogWarning("[EconomyDashboardUI] strategic context bindings ยังไม่ครบ");
    }

    public void Refresh()
    {
        var ledger = EconomicLedger.Instance;
        if (ledger == null) return;

        var today = ledger.Today;
        if (totalInText != null) totalInText.text = $"+{today.totalGoldIn}";
        if (totalOutText != null) totalOutText.text = $"-{today.totalGoldOut}";
        if (netProfitText != null) netProfitText.text = $"{today.netProfit:+#;-#;0}";
        if (avgIncomeText != null) avgIncomeText.text = $"Avg7D {ledger.AverageDailyIncome(7):F0}";

        float totalIndustry = Mathf.Max(1f, today.passiveIncome + today.marketRevenue + today.dungeonRewards);
        if (passiveIncomeSlice != null) passiveIncomeSlice.fillAmount = today.passiveIncome / totalIndustry;
        if (marketSlice != null) marketSlice.fillAmount = today.marketRevenue / totalIndustry;
        if (dungeonSlice != null) dungeonSlice.fillAmount = today.dungeonRewards / totalIndustry;

        var recent = ledger.GetRecentNetProfit(5);
        int maxAbs = 1;
        foreach (var point in recent)
            maxAbs = Mathf.Max(maxAbs, Mathf.Abs(point.net));

        for (int i = 0; i < pnlBars.Count; i++)
        {
            bool hasPoint = i < recent.Count;
            if (pnlBars[i] != null)
            {
                pnlBars[i].gameObject.SetActive(hasPoint);
                if (hasPoint)
                {
                    float ratio = Mathf.Clamp01(Mathf.Abs(recent[i].net) / (float)maxAbs);
                    pnlBars[i].fillAmount = Mathf.Max(0.05f, ratio);
                    pnlBars[i].color = recent[i].net >= 0 ? profitColor : lossColor;
                }
            }

            if (i < pnlLabels.Count && pnlLabels[i] != null)
            {
                pnlLabels[i].gameObject.SetActive(hasPoint);
                if (hasPoint) pnlLabels[i].text = recent[i].label;
            }
        }

        if (seasonText != null)
            seasonText.text = $"Season: {(GameTimeManager.Instance?.CurrentSeason.ToString() ?? "Unknown")}";
        if (weatherText != null)
            weatherText.text = $"Weather: {(WeatherManager.Instance?.GetWeatherNameTH() ?? "Unknown")}";
        if (environmentText != null)
            environmentText.text = $"Env: {(EnvironmentAffector.Instance?.CurrentLevel.ToString() ?? "Unknown")} | Carbon {EnvironmentAffector.Instance?.CarbonLevel ?? 0}";
        if (activeEventText != null)
        {
            var events = GameTimeManager.Instance?.ActiveEvents;
            activeEventText.text = events != null && events.Count > 0
                ? $"Event: {events[0].nameTH}"
                : "Event: None";
        }
        if (strategyHintText != null)
            strategyHintText.text = BuildStrategyHint(today);
    }

    string BuildStrategyHint(DailyEconomySummary today)
    {
        if (GameTimeManager.Instance?.IsInCrisisEvent() == true)
            return "เมืองอยู่ในวิกฤต ควรเก็บทอง สำรองฮีโร่ว่าง และเตรียมซ่อมอาคาร";

        if ((WeatherManager.Instance?.CurrentWeather ?? WeatherType.Clear) == WeatherType.Rain)
            return "ฝนตก เหมาะเร่งฟาร์มและกักตุนอาหาร เฝ้าราคาตลาด RS003";

        if ((WeatherManager.Instance?.CurrentWeather ?? WeatherType.Clear) == WeatherType.Storm)
            return "พายุมาแล้ว ฟาร์ม/เก็บทรัพยากรเสี่ยงขึ้น ควรรักษาสภาพเมืองและคุมรายจ่าย";

        if ((EnvironmentAffector.Instance?.CurrentLevel ?? EnvironmentLevel.Neutral) >= EnvironmentLevel.Polluted)
            return "สิ่งแวดล้อมแย่ ฮีโร่จะล้าง่ายขึ้น ควรพักฮีโร่และเลี่ยงใช้ stamina ฟุ่มเฟือย";

        if (today.netProfit < 0)
            return "วันนี้ขาดทุน ลองลด upkeep, ชะลอคราฟแพง และขายของที่อยู่ในฤดู";

        return "สภาพเมืองปกติ เหมาะวางแผนคราฟ, อัปเกรด และเก็บกำไรตามฤดูกาล";
    }
}
