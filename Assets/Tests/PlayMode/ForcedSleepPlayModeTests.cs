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
