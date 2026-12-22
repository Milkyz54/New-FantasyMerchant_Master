using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Two faults the EditMode suite cannot see, because it builds these objects by hand and Awake does
    /// not run there. Both were found in the owner's playtest of 2026-12-19: midnight struck in the city
    /// and nobody went to bed.
    /// </summary>
    public sealed class ForcedSleepPlayModeTests
    {
        private GameObject root;
        private GameObject cycleHost;
        private GameObject heroHost;
        private string savedUtilityPlacements;

        [SetUp]
        public void SetUp()
        {
            // A sleep snapshots the utility buildings into PlayerPrefs; put back in TearDown.
            savedUtilityPlacements = PlayerPrefs.HasKey(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey)
                ? PlayerPrefs.GetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey)
                : null;
            SleepSequence.FadeDurationScaleForTests = 0f;
            SleepSaveOrdering.Reset();

            // The sequence uses whichever summary panel it finds, or makes one; a leftover would be it.
            foreach (DailySummaryPanel stray in Object.FindObjectsByType<DailySummaryPanel>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }
        }

        [TearDown]
        public void TearDown()
        {
            SleepSequence.FadeDurationScaleForTests = 1f;
            foreach (SleepSequence sequence in Object.FindObjectsByType<SleepSequence>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(sequence.gameObject);
            }

            if (root != null)
            {
                Object.DestroyImmediate(root);
            }

            if (cycleHost != null)
            {
                Object.DestroyImmediate(cycleHost);
            }

            if (heroHost != null)
            {
                Object.DestroyImmediate(heroHost);
            }

            DailySummaryPanelVisibilityBridge.SetOpen(false);
            SleepDaySummaryBaselineStore.Clear();
            if (savedUtilityPlacements == null)
            {
                PlayerPrefs.DeleteKey(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey);
            }
            else
            {
                PlayerPrefs.SetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey, savedUtilityPlacements);
            }

            PlayerPrefs.Save();
        }

        [UnityTest]
        public IEnumerator WhoeverSendsTheHeroToBed_OutlivesTheFirstScene()
        {
            yield return null;

            Assert.IsTrue(StaminaDepletionHandler.Instance != null, "Nothing is listening for midnight.");
            Assert.AreEqual(
                "DontDestroyOnLoad",
                StaminaDepletionHandler.Instance.gameObject.scene.name,
                "It is created once, when the game starts. In an ordinary scene the first door destroys it.");
        }

        /// <summary>Plan V9 §24.1, 24:00 — "บังคับนอน, เซฟ, คืน HP/stamina". Only stamina used to come back.</summary>
        [UnityTest]
        public IEnumerator TheHeroWakesUp_WithBothBarsFull()
        {
            cycleHost = new GameObject("Cycle");
            cycleHost.AddComponent<DailyCycleSystem>().Initialize();
            heroHost = new GameObject("Hero");
            PlayerStats hero = heroHost.AddComponent<PlayerStats>();
            hero.ApplyRuntimeVitals(40f, 10f, 130f, 125f);
            // Own the summary for the whole sleep. A transient HUD from another test can
            // otherwise disappear with the callback before the player wakes.
            root = new GameObject("SleepTestCanvas", typeof(Canvas));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var panel = new GameObject("DailySummaryPanel", typeof(RectTransform));
            panel.SetActive(false);
            panel.transform.SetParent(root.transform, false);
            panel.AddComponent<DailySummaryPanel>();

            SleepSequence.Begin();
            for (int i = 0; i < 240 && !SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut); i++)
            {
                foreach (DailySummaryPanel open in Object.FindObjectsByType<DailySummaryPanel>(FindObjectsSortMode.None))
                {
                    open.Hide();
                }

                yield return null;
            }

            Assert.IsTrue(SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut));
            Assert.AreSame(hero, PlayerStats.Instance);
            Assert.AreEqual(130, hero.CurrentHp);
            Assert.AreEqual(125f, hero.CurrentStamina, 0.01f);
        }

        [UnityTest]
        public IEnumerator Bed_FirstShowOpensInactivePanel_AndCloseDoesNotEndTheDay()
        {
            root = new GameObject("Canvas", typeof(Canvas));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            if (UnityEngine.EventSystems.EventSystem.current == null)
            {
                root.AddComponent<UnityEngine.EventSystems.EventSystem>();
            }

            // Main starts with the bed panel inactive. The first Show triggers its Awake.
            var panel = new GameObject("SleepPanel", typeof(RectTransform));
            panel.SetActive(false);
            panel.transform.SetParent(root.transform, false);
            SleepPanel bed = panel.AddComponent<SleepPanel>();

            bed.Show();
            yield return null;
            Assert.IsTrue(panel.activeInHierarchy, "One interaction at the bed should be enough.");
            Assert.IsTrue(panel.transform.Find("SleepButton").GetComponent<Button>().IsInteractable());
            panel.transform.Find("CloseButton").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(panel.activeSelf);
            Assert.IsFalse(bed.IsEndingTheDay);

            bed.Show();
            yield return null;
            Assert.IsTrue(panel.activeInHierarchy);
        }

        [UnityTest]
        public IEnumerator TheSummary_IsOnScreen_EvenWhenItsPanelWasNeverOpenedBefore()
        {
            cycleHost = new GameObject("Cycle");
            cycleHost.AddComponent<DailyCycleSystem>().Initialize();

            root = new GameObject("Canvas", typeof(Canvas));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            // As Main.unity has it: switched off, so its Awake has not run.
            var panelGo = new GameObject("DailySummaryPanel", typeof(RectTransform));
            panelGo.SetActive(false);
            panelGo.transform.SetParent(root.transform, false);
            DailySummaryPanel panel = panelGo.AddComponent<DailySummaryPanel>();

            SleepSequence.Begin();
            for (int i = 0; i < 120 && !SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterAdvanceDay); i++)
            {
                yield return null;
            }

            yield return null;

            Assert.IsTrue(panel.gameObject.activeInHierarchy,
                "Its first Awake switched it off again and the player was left with a black screen.");

            // Its own button is the only way out, so that button has to lead out.
            panel.GetComponentInChildren<Button>().onClick.Invoke();
            for (int i = 0; i < 120 && !SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut); i++)
            {
                yield return null;
            }

            Assert.IsTrue(SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut),
                "Close was pressed and the hero never woke up.");
        }
    }
}
