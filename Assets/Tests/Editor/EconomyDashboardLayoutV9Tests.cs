using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2-UI — the [L] dashboard has to be readable, not merely present.
    ///
    /// <para>Found during the §9.2 playtest on 2026-12-04. The panel opened, but its CanvasScaler was
    /// left on Unity's defaults - an 800×600 reference matched purely on width - so in a wide, short
    /// Game view the fixed 640-tall panel was scaled past the top and bottom of the screen. The title,
    /// the Balance row and <c>Income today</c> went with it, and <c>Income today</c> is the one number
    /// the §9.2 test is read from. Separately, the City buffs block overlapped both the loan line and
    /// the delinquency line, so all three rendered on top of each other.</para>
    ///
    /// <para>This builds the real panel and measures it, rather than asserting on the source, because
    /// an overlap is a property of the rectangles and not of any line of code.</para>
    /// </summary>
    public sealed class EconomyDashboardLayoutV9Tests
    {
        private GameObject host;
        private EconomyDashboard dashboard;

        [SetUp]
        public void SetUp()
        {
            host = new GameObject("__EconomyDashboardLayout_Test");

            // Inactive so OnEnable does not run: this file is about geometry, not about the
            // subscriptions and system lookups the dashboard does when it wakes up for real.
            host.SetActive(false);
            dashboard = host.AddComponent<EconomyDashboard>();
            EconomyDashboardRuntimeUiBridge.EnsureRuntimeUi(dashboard);
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void Alerts_FitRiotAlongsideUtilitiesAndFinancialWarnings()
        {
            RectTransform row = FindChild("Alerts");
            var label = row.GetComponent<TextMeshProUGUI>();
            string warnings = string.Join("\n", new[]
            {
                "Warning: no city power — build Power Station (UT001)",
                "Warning: city sanitation offline — build Waste Center (UT002)",
                "Warning: no water works — build Water Works (UT003)",
                "Warning: no transport hub — build Transport Hub (UT004)",
                "Warning: city in Riot (happiness 0%) — ALL building income blocked; raise happiness to restart it",
                "Warning: loan delinquency 3 day(s)",
                "Warning: unpaid maintenance 500G",
                "Info: night economy — city traffic reduced",
                "Warning: negative P&L today"
            });
            host.SetActive(true);
            dashboard.PrepareAndToggle();
            label.text = warnings;
            label.ForceMeshUpdate();
            Assert.GreaterOrEqual(label.textInfo.lineCount, 9);
            Assert.IsFalse(label.isTextTruncated);
            Assert.LessOrEqual(label.textBounds.size.y, row.rect.height, "All warnings must fit without clipping.");
            Assert.GreaterOrEqual(Bottom(row), -FindChild("Panel").rect.height * 0.5f);
            Assert.LessOrEqual(Top(row), Bottom(FindChild("CityBuffs")));
        }

        [Test]
        public void WorldHint_HidesOnlyWhileDashboardIsVisible()
        {
            host.SetActive(true);
            var player = new GameObject("HintPlayer") { tag = "Player" };
            player.transform.SetParent(host.transform);
            var camera = new GameObject("HintCamera", typeof(Camera)) { tag = "MainCamera" };
            camera.transform.SetParent(host.transform);
            camera.transform.position = new Vector3(0f, 0f, -10f);
            var hints = player.AddComponent<InteractionHintUI>();
            // EditMode does not dispatch MonoBehaviour messages for a runtime-only component.
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            typeof(InteractionHintUI).GetMethod("BuildUi", flags).Invoke(hints, null);
            var update = typeof(InteractionHintUI).GetMethod("LateUpdate", flags);
            Canvas canvas = hints.GetComponentInChildren<Canvas>(true);
            InteractionHintRegistry.Register(hints, player.transform, null, 1, "E", "Interact");
            try
            {
                update.Invoke(hints, null);
                Assert.IsTrue(canvas.enabled, "The hint must be visible before opening L.");
                dashboard.PrepareAndToggle();
                Assert.IsTrue(FindChild("Panel").gameObject.activeInHierarchy);
                update.Invoke(hints, null);
                Assert.IsFalse(canvas.enabled, "The hint would cover the dashboard metrics.");
                FindChild("CloseButton").GetComponent<Button>().onClick.Invoke();
                update.Invoke(hints, null);
                Assert.IsTrue(canvas.enabled, "The hint must return after X.");
            }
            finally
            {
                InteractionHintRegistry.Unregister(hints);
            }
        }

        [Test]
        public void ThePanelIsBuiltAtAll()
        {
            Assert.IsTrue(dashboard.HasRuntimePanel, "EnsureRuntimeUi did not build the panel.");
            Assert.IsNotNull(FindChild("Income"), "Income today is the number the §9.2 test is read from.");
        }

        /// <summary>
        /// Matching on height is what keeps the panel inside the viewport. Matching on width - the
        /// default, and what was there before - scales a short, wide window up until the panel runs off
        /// the top and bottom.
        /// </summary>
        [Test]
        public void TheScalerMatchesHeight_SoAShortWideWindowCannotCropThePanel()
        {
            CanvasScaler scaler = host.GetComponentInChildren<CanvasScaler>(true);

            Assert.IsNotNull(scaler);
            Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode);
            Assert.AreEqual(1f, scaler.matchWidthOrHeight, 0.001f,
                "matchWidthOrHeight 0 (the default) scales by width and crops the panel vertically.");
            Assert.AreEqual(1080f, scaler.referenceResolution.y, 0.001f,
                "Left unset, the reference is 800x600 and every viewport scales the panel up.");

            RectTransform panel = FindChild("Panel");
            Assert.Less(panel.sizeDelta.y, scaler.referenceResolution.y,
                "The panel must be shorter than the height it scales against, or it cannot ever fit.");
        }

        /// <summary>
        /// Plan §14.1 row 2 — the P&L row gained a second line for CapEx, financing and refunds. It has to
        /// carry the real figures and stay clear of the rows above and below it.
        /// </summary>
        [Test]
        public void ThePnlRow_ShowsTheSeparatedFlows_AndOverlapsNothing()
        {
            LedgerOperatingIncomeTracker.ResetSessionForTests();
            var ledgerGo = new GameObject("Ledger_LayoutTest");
            try
            {
                LedgerSystem ledger = ledgerGo.AddComponent<LedgerSystem>();
                ledger.SetStartingGold(5000);
                ledger.Initialize();
                ledger.RecordIncome("LoanDisbursement", 10000);
                Assert.IsTrue(ledger.TryRecordExpense("NpcBuildingBuy", 1500));
                ledger.RecordIncome("BuildingSellBack", 750);
                Assert.IsTrue(ledger.TryRecordExpense("LoanInstallment", 550));
                Assert.IsTrue(ledger.TryRecordExpense("DailyMaintenance", 50));

                EconomyDashboardRuntimeUiBridge.RefreshPanel(dashboard, ledger, null, null, null);

                RectTransform row = FindChild("Pnl");
                var label = row.GetComponent<TextMeshProUGUI>();
                StringAssert.Contains("Daily P&L: -50G", label.text);
                StringAssert.Contains("CapEx: 1500G", label.text);
                StringAssert.Contains("Financing: +10000G / -550G", label.text);
                StringAssert.Contains("Refunds: 750G", label.text);
                Assert.AreEqual("Balance: 13650G", FindChild("Balance").GetComponent<TextMeshProUGUI>().text);
                Assert.AreEqual("Expense today: 50G", FindChild("Expense").GetComponent<TextMeshProUGUI>().text);

                foreach (string other in new[] { "Balance", "Income", "Expense", "TrendHeader", "Sparkline" })
                {
                    RectTransform neighbour = FindChild(other);
                    Assert.IsFalse(
                        VerticallyOverlap(row, neighbour),
                        "Pnl and " + other + " overlap: " + Describe(row) + " vs " + Describe(neighbour));
                }

                Assert.LessOrEqual(row.sizeDelta.x, FindChild("Panel").sizeDelta.x, "Wider than the panel.");
                Vector2 needed = label.GetPreferredValues(label.text);
                Assert.LessOrEqual(needed.x, row.sizeDelta.x, "The second line does not fit on one line.");
                Assert.LessOrEqual(needed.y, row.sizeDelta.y, "Two lines do not fit in the row.");
            }
            finally
            {
                Object.DestroyImmediate(ledgerGo);
                LedgerOperatingIncomeTracker.ResetSessionForTests();
            }
        }

        /// <summary>The four single-line rows along the bottom must not sit on top of one another.</summary>
        [Test]
        public void TheBottomRows_DoNotOverlap()
        {
            string[] rows = { "Loan", "Delinquency", "CityBuffs", "Alerts" };

            for (int i = 0; i < rows.Length; i++)
            {
                for (int j = i + 1; j < rows.Length; j++)
                {
                    RectTransform a = FindChild(rows[i]);
                    RectTransform b = FindChild(rows[j]);

                    Assert.IsFalse(
                        VerticallyOverlap(a, b),
                        rows[i] + " and " + rows[j] + " overlap: " + Describe(a) + " vs " + Describe(b));
                }
            }
        }

        /// <summary>Every row has to be inside the panel it is parented to, not hanging off the edge.</summary>
        [Test]
        public void EveryBottomRow_SitsInsideThePanel()
        {
            RectTransform panel = FindChild("Panel");
            float half = panel.sizeDelta.y * 0.5f;

            foreach (string name in new[] { "Loan", "Delinquency", "CityBuffs", "Alerts" })
            {
                RectTransform row = FindChild(name);
                Assert.GreaterOrEqual(Bottom(row), -half, name + " hangs below the panel: " + Describe(row));
                Assert.LessOrEqual(Top(row), half, name + " runs above the panel: " + Describe(row));
            }
        }

        /// <summary>
        /// The bottom rows must also clear the maintenance and history blocks above them, which are
        /// 148 tall and were what the loan line was being squeezed against.
        /// </summary>
        [Test]
        public void TheBottomRows_ClearTheBlocksAboveThem()
        {
            float blocksBottom = Mathf.Min(
                Bottom(FindChild("MaintenanceBlock")),
                Bottom(FindChild("HistoryBlock")));

            foreach (string name in new[] { "Loan", "Delinquency", "CityBuffs", "Alerts" })
            {
                RectTransform row = FindChild(name);
                Assert.LessOrEqual(
                    Top(row),
                    blocksBottom,
                    name + " runs into the maintenance/history blocks: " + Describe(row));
            }
        }

        private static bool VerticallyOverlap(RectTransform a, RectTransform b)
        {
            return Top(a) > Bottom(b) && Top(b) > Bottom(a);
        }

        private static float Top(RectTransform rt)
        {
            return rt.anchoredPosition.y + (rt.sizeDelta.y * 0.5f);
        }

        private static float Bottom(RectTransform rt)
        {
            return rt.anchoredPosition.y - (rt.sizeDelta.y * 0.5f);
        }

        private static string Describe(RectTransform rt)
        {
            return rt.name + "[" + Bottom(rt).ToString("0.#") + ".." + Top(rt).ToString("0.#") + "]";
        }

        private RectTransform FindChild(string name)
        {
            var queue = new Queue<Transform>();
            queue.Enqueue(host.transform);
            while (queue.Count > 0)
            {
                Transform current = queue.Dequeue();
                for (int i = 0; i < current.childCount; i++)
                {
                    Transform child = current.GetChild(i);
                    if (child.name == name)
                    {
                        return child as RectTransform;
                    }

                    queue.Enqueue(child);
                }
            }

            Assert.Fail("No child named '" + name + "' in the built panel.");
            return null;
        }
    }
}
