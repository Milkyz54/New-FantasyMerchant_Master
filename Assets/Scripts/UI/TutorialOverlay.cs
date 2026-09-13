using System.Collections;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using TMPro;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public class TutorialOverlay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI tutorialText;
        [SerializeField] private float pollIntervalSeconds = 0.1f;
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private FarmPanel farmPanel;
        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private DungeonSystem dungeonSystem;
        private Coroutine tutorialRoutine;
        private bool completed;

        private void OnEnable()
        {
            if (OnboardingLegacyTutorialSuppressBridge.ShouldSuppressLegacyTutorialOverlay)
            {
                SetVisible(false);
                return;
            }

            if (GamePhaseManager.Current != GamePhase.Phase1)
            {
                SetVisible(false);
                return;
            }

            SetVisible(true);
            if (!completed)
            {
                tutorialRoutine = StartCoroutine(RunTutorial());
            }
        }

        private void OnDisable()
        {
            if (tutorialRoutine != null)
            {
                StopCoroutine(tutorialRoutine);
                tutorialRoutine = null;
            }
        }

        private IEnumerator RunTutorial()
        {
            yield return ShowStep("Walk to the Farm Zone (WASD).", () => zoneManager != null && zoneManager.CurrentZone == ZoneType.Farm);
            yield return ShowStep("Press E in Farm Zone and plant crops.", () => farmPanel != null && farmPanel.TotalPlanted > 0);
            yield return ShowStep("Water and harvest crops from the farm panel.", () => farmPanel != null && farmPanel.TotalHarvested > 0);
            yield return ShowStep("Sell one item at market.", () => ledger != null && ledger.GetBalance() > 0);
            yield return ShowStep("Clear a dungeon run.", () => dungeonSystem != null && dungeonSystem.ClearCount > 0);
            SetTutorialText("Tutorial complete. Keep growing your city!");
            completed = true;
        }

        private IEnumerator ShowStep(string message, System.Func<bool> completed)
        {
            SetTutorialText(message);
            while (completed == null || !completed.Invoke())
            {
                yield return new WaitForSecondsRealtime(Mathf.Max(0.05f, pollIntervalSeconds));
            }
        }

        private void SetTutorialText(string message)
        {
            if (tutorialText != null)
            {
                tutorialText.text = message ?? string.Empty;
            }

            UIManager.Instance?.ShowGlobalStatus(message);
        }

        private void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }
        }
    }
}
