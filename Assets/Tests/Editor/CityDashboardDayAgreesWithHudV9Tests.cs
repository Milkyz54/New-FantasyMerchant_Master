using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2-UI3 — the [C] panel and the HUD must not report different days.
    ///
    /// <para>Seen in every §9.2 playtest: the City Dashboard read <c>Day: 1</c> while the HUD two
    /// centimetres away read <c>Day: 10</c>. It was first written up as CityIndoor not finding a
    /// TimeSystem, which was wrong - round 4 showed it in Main as well. The cause is that the game has
    /// two clocks. DailyCycleSystem.TotalDaysElapsed is the one sleeping advances, the one the save
    /// restores and the one DailySettlementCoordinator is keyed to; TimeSystem.CurrentDay only moves
    /// when AdvanceHour runs, so on a loaded save it sits at its starting value forever.</para>
    ///
    /// <para>RuntimeEconomyHudStrip already resolves the pair correctly. These tests pin the panel to
    /// the same answer, driving the real RefreshStats rather than asserting on the source.</para>
    /// </summary>
    public class CityDashboardDayAgreesWithHudV9Tests
    {
        private GameObject panelGo;
        private GameObject dailyGo;
        private CityDashboardPanel panel;
        private DailyCycleSystem daily;

        [SetUp]
        public void SetUp()
        {
            DestroyStrays<DailyCycleSystem>();
            DestroyStrays<TimeSystem>();

            dailyGo = new GameObject("DailyCycleSystem");
            daily = dailyGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();

            // Inactive so the hotkey Update loop never runs: this file is about the number, not the key.
            panelGo = new GameObject("__CityDashboardPanel_Test");
            panelGo.SetActive(false);
            panel = panelGo.AddComponent<CityDashboardPanel>();
            Invoke("BuildUi");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in new[] { panelGo, dailyGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        /// <summary>A fresh cycle is day 1, the same number the HUD prints on a new game.</summary>
        [Test]
        public void AFreshCycle_ReadsAsDayOne()
        {
            Assert.AreEqual(1, ReadPanelDay());
        }

        /// <summary>
        /// The case the playtest kept hitting: a save restored at day 10. TimeSystem never saw those
        /// days pass, so reading it gave 1 no matter how far the player had got.
        /// </summary>
        [Test]
        public void ASaveRestoredAtDayTen_ReadsAsDayTen_NotOne()
        {
            daily.ApplyLoadedTotalDaysElapsed(9);

            Assert.AreEqual(10, ReadPanelDay(), "This is the number the HUD shows beside the panel.");
        }

        /// <summary>Sleeping has to move the panel, which is what made the bug visible in the first place.</summary>
        [Test]
        public void SleepingMovesThePanelOn()
        {
            int before = ReadPanelDay();

            daily.AdvanceDay();

            Assert.AreEqual(before + 1, ReadPanelDay());
        }

        /// <summary>
        /// The panel and the HUD must compute the day the same way, or they drift apart again the next
        /// time one of them is touched.
        /// </summary>
        [Test]
        public void ThePanelAndTheHud_AgreeOnTheSameDay()
        {
            daily.ApplyLoadedTotalDaysElapsed(41);

            Assert.AreEqual(
                daily.TotalDaysElapsed + 1,
                ReadPanelDay(),
                "RuntimeEconomyHudStrip prints TotalDaysElapsed + 1; the panel must match it.");
        }

        /// <summary>Reads the day the real RefreshStats computed, from the label it wrote it into.</summary>
        private int ReadPanelDay()
        {
            Invoke("RefreshStats");

            FieldInfo field = typeof(CityDashboardPanel).GetField(
                "dayText",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "dayText was renamed; this guard needs updating.");

            var label = field.GetValue(panel) as Text;
            Assert.IsNotNull(label, "BuildUi must have created the day label before it can be read.");

            string text = label.text;
            StringAssert.StartsWith("Day: ", text);
            return int.Parse(text.Substring("Day: ".Length));
        }

        private void Invoke(string methodName)
        {
            MethodInfo method = typeof(CityDashboardPanel).GetMethod(
                methodName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, methodName + " was renamed; this guard needs updating.");
            method.Invoke(panel, null);
        }

        private static void DestroyStrays<T>() where T : Component
        {
            foreach (T stray in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }
        }
    }
}
