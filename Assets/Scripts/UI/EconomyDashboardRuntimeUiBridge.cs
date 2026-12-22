using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public static class EconomyDashboardRuntimeUiBridge
    {
        private const string CanvasChildName = "EconomyDashboardRuntimeCanvas";
        private static readonly List<string> AlertScratch = new List<string>(8);

        public static void EnsureRuntimeUi(EconomyDashboard dashboard)
        {
            if (dashboard == null || dashboard.HasRuntimePanel)
            {
                return;
            }

            EconomyDashboardUiBindings bindings = BuildPanel(dashboard.transform);
            dashboard.ApplyRuntimeBindings(bindings);
        }

        public static void RefreshPanel(
            EconomyDashboard dashboard,
            LedgerSystem ledger,
            CityFinanceSystem cityFinance,
            CityScoreManager cityScores,
            DayNightSystem dayNight)
        {
            if (dashboard == null)
            {
                return;
            }

            bool isNight = dayNight != null && dayNight.IsNight;
            EconomyDashboardMetricsSnapshot snapshot = EconomyDashboardMetricsSnapshotRules.BuildSnapshot(
                ledger,
                cityFinance,
                cityScores,
                isNight);

            if (dashboard.TimeOfDayText != null)
            {
                dashboard.TimeOfDayText.text = EconomyDashboardTimeIndicatorRules.FormatHeaderTime(dayNight);
            }

            if (dashboard.BalanceText != null)
            {
                dashboard.BalanceText.text = $"Balance: {snapshot.Balance}G";
            }

            if (dashboard.IncomeText != null)
            {
                dashboard.IncomeText.text = $"Income today: {snapshot.IncomeToday}G";
            }

            if (dashboard.ExpenseText != null)
            {
                dashboard.ExpenseText.text = $"Expense today: {snapshot.ExpenseToday}G";
            }

            if (dashboard.PnlText != null)
            {
                string sign = snapshot.PnlToday >= 0 ? "+" : string.Empty;
                dashboard.PnlText.text = $"Daily P&L: {sign}{snapshot.PnlToday}G\n"
                    + $"<size=75%>CapEx: {snapshot.CapitalExpenseToday}G   "
                    + $"Financing: +{snapshot.FinancingIncomeToday}G / -{snapshot.FinancingExpenseToday}G   "
                    + $"Refunds: {snapshot.RefundIncomeToday}G</size>";
            }

            if (dashboard.ConsumptionText != null)
            {
                dashboard.ConsumptionText.text = $"Consumption\n{snapshot.ConsumptionGold}G";
            }

            if (dashboard.ProductionText != null)
            {
                dashboard.ProductionText.text = $"Production\n{snapshot.ProductionGold}G";
            }

            if (dashboard.HappinessText != null)
            {
                dashboard.HappinessText.text = $"Happiness\n{snapshot.HappinessPercent}%";
            }

            if (dashboard.TaxesText != null)
            {
                dashboard.TaxesText.text = $"Taxes (est.)\n{snapshot.EstimatedTaxGold}G";
            }

            if (dashboard.MaintenanceText != null)
            {
                EconomyDashboardUtilityMaintenanceBridge.ApplyMaintenanceBreakdown(
                    dashboard.MaintenanceText,
                    snapshot.MaintenanceDebt);
            }

            if (dashboard.TourismText != null)
            {
                EconomyDashboardUtilityTourismBridge.ApplyTourismLine(
                    dashboard.TourismText,
                    snapshot.TourismVisitors,
                    isNight);
            }

            if (dashboard.CityBuffText != null)
            {
                EconomyDashboardCityBuffBridge.ApplyCityBuffBlock(dashboard.CityBuffText);
            }

            if (dashboard.AlertsText != null)
            {
                EconomyDashboardAlertRules.CollectAlerts(snapshot, cityFinance, isNight, AlertScratch);
                dashboard.AlertsText.text = string.Join("\n", AlertScratch);
            }
        }

        private static EconomyDashboardUiBindings BuildPanel(Transform host)
        {
            Transform existing = host.Find(CanvasChildName);
            if (existing != null)
            {
                Object.Destroy(existing.gameObject);
            }

            GameObject canvasHost = new GameObject(CanvasChildName);
            canvasHost.transform.SetParent(host, false);
            Canvas canvas = canvasHost.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 26;
            // V9 §9.2-UI: the scaler used to be left on its defaults, which are a 800x600 reference and
            // matchWidthOrHeight 0 - scale purely by width. In a Game view that is wide and short the
            // 640-tall panel was blown up past the top and bottom of the screen, taking the title, the
            // Balance row and "Income today" off-screen with it. Matching height instead keeps the whole
            // panel inside any viewport, including the full warning list at the bottom.
            CanvasScaler scaler = canvasHost.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            canvasHost.AddComponent<GraphicRaycaster>();

            GameObject backdrop = CreateUiObject("Backdrop", canvasHost.transform);
            StretchFull(backdrop.GetComponent<RectTransform>());
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0f, 0f, 0f, 0.5f);

            // Utilities, Riot, debt, maintenance, night/tourism and P&L can all report together.
            const float alertsHeight = 160f;
            Vector2 panelSize = new Vector2(720f, 600f + alertsHeight);
            GameObject panel = CreateUiObject("Panel", canvasHost.transform);
            RectTransform panelRt = panel.GetComponent<RectTransform>();
            panelRt.sizeDelta = panelSize;
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = Vector2.zero;
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0.08f, 0.10f, 0.16f, 0.98f);

            var bindings = new EconomyDashboardUiBindings { PanelRoot = canvasHost };

            bindings.TitleText = CreateLabel(panel.transform, "Title", "CITY ECONOMY DASHBOARD",
                new Vector2(0f, panelSize.y * 0.5f - 28f), 22, FontStyles.Bold);
            bindings.TimeOfDayText = CreateLabel(panel.transform, "TimeOfDay", "Day",
                new Vector2(220f, panelSize.y * 0.5f - 28f), 16, FontStyles.Normal);
            bindings.CloseButton = CreateCloseButton(panel.transform, panelSize);

            float top = panelSize.y * 0.5f - 70f;
            bindings.BalanceText = CreateLabel(panel.transform, "Balance", "Balance: 0G",
                new Vector2(-200f, top), 16, FontStyles.Normal);
            bindings.IncomeText = CreateLabel(panel.transform, "Income", "Income today: 0G",
                new Vector2(0f, top), 16, FontStyles.Normal);
            bindings.ExpenseText = CreateLabel(panel.transform, "Expense", "Expense today: 0G",
                new Vector2(200f, top), 16, FontStyles.Normal);
            bindings.PnlText = CreateLabel(panel.transform, "Pnl", "Daily P&L: 0G",
                new Vector2(0f, top - 46f), 18, FontStyles.Bold, 680f, 54f);
            float trendY = top - 100f;
            bindings.TrendHeaderText = CreateLabel(panel.transform, "TrendHeader",
                EconomyDashboardSparklineRules.FormatTrendHeader(),
                new Vector2(-200f, trendY), 13, FontStyles.Bold, 220f, 22f);
            bindings.SparklineText = CreateLabel(panel.transform, "Sparkline", "---",
                new Vector2(30f, trendY), 22, FontStyles.Bold, 380f, 26f);

            float metricsY = top - 152f;
            bindings.ConsumptionText = CreateMetricTile(panel.transform, "Consumption", new Vector2(-220f, metricsY));
            bindings.ProductionText = CreateMetricTile(panel.transform, "Production", new Vector2(-74f, metricsY));
            bindings.HappinessText = CreateMetricTile(panel.transform, "Happiness", new Vector2(72f, metricsY));
            bindings.TourismText = CreateMetricTile(panel.transform, "Tourism", new Vector2(226f, metricsY));
            bindings.TaxesText = CreateMetricTile(panel.transform, "Taxes", new Vector2(-220f, metricsY - 88f));
            float detailRowY = metricsY - 188f;
            bindings.MaintenanceText = CreateMaintenanceBlock(
                panel.transform,
                new Vector2(-200f, detailRowY));
            bindings.StatusHistoryText = CreateHistoryBlock(
                panel.transform,
                new Vector2(200f, detailRowY));

            float panelBottom = -panelSize.y * 0.5f;
            float alertsTop = panelBottom + 2f + alertsHeight;

            GameObject clearGo = CreateUiObject("ClearStatusButton", panel.transform);
            RectTransform clearRt = clearGo.GetComponent<RectTransform>();
            clearRt.sizeDelta = new Vector2(150f, 26f);
            clearRt.anchoredPosition = new Vector2(200f, detailRowY + 82f);
            Image clearImg = clearGo.AddComponent<Image>();
            clearImg.color = new Color(0.2f, 0.35f, 0.55f, 1f);
            bindings.ClearStatusButton = clearGo.AddComponent<Button>();
            CreateLabel(clearGo.transform, "Label", "Clear History", Vector2.zero, 14, FontStyles.Bold);

            // V9 §9.2-UI: four rows stacked bottom-up, each clear of the next. They used to sit at
            // +118 / +90 / +108 / +44 with heights 32 / 32 / 56 / 64, so the City buffs block ran straight
            // through both the loan line and the delinquency line and all three were unreadable at once.
            bindings.LoanStatusText = CreateLabel(panel.transform, "Loan", "Loan: none",
                new Vector2(0f, alertsTop + 98f), 14, FontStyles.Normal, 280f, 26f);
            bindings.DelinquencyStatusText = CreateLabel(panel.transform, "Delinquency", "Delinquency: 0 day(s)",
                new Vector2(0f, alertsTop + 68f), 14, FontStyles.Normal, 280f, 26f);
            bindings.CityBuffText = CreateLabel(panel.transform, "CityBuffs", "City buffs: —",
                new Vector2(0f, alertsTop + 28f), 13, FontStyles.Bold, 640f, 48f);
            bindings.AlertsText = CreateLabel(panel.transform, "Alerts", "OK: no economy alerts",
                new Vector2(0f, panelBottom + 2f + alertsHeight * 0.5f), 13, FontStyles.Italic, 640f, alertsHeight);

            canvasHost.SetActive(false);
            return bindings;
        }

        private static GameObject CreateUiObject(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static TextMeshProUGUI CreateLabel(
            Transform parent,
            string name,
            string text,
            Vector2 anchoredPos,
            float fontSize,
            FontStyles style,
            float width = 280f,
            float height = 32f)
        {
            GameObject go = CreateUiObject(name, parent);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = anchoredPos;
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            TryAssignDefaultFont(tmp);
            return tmp;
        }

        private static TextMeshProUGUI CreateMetricTile(Transform parent, string name, Vector2 pos)
        {
            GameObject tile = CreateUiObject(name + "Tile", parent);
            RectTransform rt = tile.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(130f, 72f);
            rt.anchoredPosition = pos;
            Image bg = tile.AddComponent<Image>();
            bg.color = new Color(0.14f, 0.18f, 0.26f, 1f);
            return CreateLabel(tile.transform, "Value", name, Vector2.zero, 14, FontStyles.Normal, 120f, 64f);
        }

        private static TextMeshProUGUI CreateMaintenanceBlock(Transform parent, Vector2 pos)
        {
            GameObject tile = CreateUiObject("MaintenanceBlock", parent);
            RectTransform rt = tile.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(280f, 148f);
            rt.anchoredPosition = pos;
            Image bg = tile.AddComponent<Image>();
            bg.color = new Color(0.14f, 0.18f, 0.26f, 1f);
            TextMeshProUGUI tmp = CreateLabel(
                tile.transform,
                "Maintenance",
                "Maintenance",
                Vector2.zero,
                11f,
                FontStyles.Normal,
                268f,
                138f);
            tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.lineSpacing = -2f;
            tmp.overflowMode = TextOverflowModes.Truncate;
            return tmp;
        }

        private static TextMeshProUGUI CreateHistoryBlock(Transform parent, Vector2 pos)
        {
            GameObject tile = CreateUiObject("HistoryBlock", parent);
            RectTransform rt = tile.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(280f, 148f);
            rt.anchoredPosition = pos;
            Image bg = tile.AddComponent<Image>();
            bg.color = new Color(0.14f, 0.18f, 0.26f, 1f);
            TextMeshProUGUI tmp = CreateLabel(
                tile.transform,
                "History",
                EconomyDashboardHistoryRules.FormatHistoryLines(),
                Vector2.zero,
                11f,
                FontStyles.Normal,
                268f,
                138f);
            tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.lineSpacing = 0f;
            tmp.overflowMode = TextOverflowModes.Truncate;
            return tmp;
        }

        private static Button CreateCloseButton(Transform parent, Vector2 panelSize)
        {
            GameObject go = CreateUiObject("CloseButton", parent);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(36f, 36f);
            rt.anchoredPosition = new Vector2(panelSize.x * 0.5f - 28f, panelSize.y * 0.5f - 28f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.45f, 0.15f, 0.15f, 1f);
            Button button = go.AddComponent<Button>();
            CreateLabel(go.transform, "X", "X", Vector2.zero, 18, FontStyles.Bold, 36f, 36f);
            return button;
        }

        private static void TryAssignDefaultFont(TextMeshProUGUI tmp)
        {
            if (tmp == null)
            {
                return;
            }

            TMP_FontAsset font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (font != null)
            {
                tmp.font = font;
            }
        }
    }
}
