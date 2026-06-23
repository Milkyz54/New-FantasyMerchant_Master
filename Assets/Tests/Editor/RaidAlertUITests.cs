using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class RaidAlertUITests
    {
        private GameObject canvasRoot;
        private RaidAlertUI alertUi;
        private GamePhase previousPhase;

        [SetUp]
        public void SetUp()
        {
            previousPhase = GamePhaseManager.Current;
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            canvasRoot = CreateCanvasWithRaidAlert(out alertUi);
        }

        [TearDown]
        public void TearDown()
        {
            if (canvasRoot != null)
            {
                Object.DestroyImmediate(canvasRoot);
            }

            GamePhaseManager.SetPhase(previousPhase);
            alertUi = null;
            canvasRoot = null;
        }

        [Test]
        public void ShowWarning_DisplaysCorrectText()
        {
            alertUi.ShowWarning(3f);

            Assert.AreEqual("Raid incoming in 3s", GetCountdownText(alertUi));
        }

        [UnityTest]
        public IEnumerator ShowWarning_CountsDown()
        {
            EnsureDefaultPresentation(alertUi);
            MethodInfo warningRoutine = typeof(RaidAlertUI).GetMethod(
                "ShowWarningRoutine",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(warningRoutine);

            GetCountdownTextComponent(alertUi).gameObject.SetActive(true);
            IEnumerator routine = (IEnumerator)warningRoutine.Invoke(alertUi, new object[] { 3f });
            var seen = new List<string>();
            yield return RunCoroutineCapturingCountdown(routine, seen);

            Assert.Contains("Raid incoming in 3s", seen);
            Assert.Contains("Raid incoming in 2s", seen);
            Assert.Contains("Raid incoming in 1s", seen);
            Assert.AreEqual("Raid active!", GetCountdownText(alertUi));
        }

        [Test]
        public void ShowVictory_ShowsText()
        {
            alertUi.ShowVictory();

            TextMeshProUGUI victoryText = GetVictoryText(alertUi);
            Assert.IsNotNull(victoryText);
            Assert.IsTrue(victoryText.gameObject.activeSelf);
            Assert.AreEqual("Victory!", victoryText.text);
        }

        [UnityTest]
        public IEnumerator ShowVictory_HidesAfter5s()
        {
            EnsureDefaultPresentation(alertUi);
            TextMeshProUGUI victoryText = GetVictoryText(alertUi);
            Assert.IsNotNull(victoryText);
            victoryText.text = "Victory!";
            victoryText.gameObject.SetActive(true);

            MethodInfo hideRoutine = typeof(RaidAlertUI).GetMethod(
                "HideTransientMessagesRoutine",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(hideRoutine, "HideTransientMessagesRoutine not found.");

            // Use a short delay in EditMode — production still uses transientBannerSeconds (5f).
            IEnumerator routine = (IEnumerator)hideRoutine.Invoke(alertUi, new object[] { 0.15f });
            yield return RunCoroutineToEnd(routine);

            Assert.IsFalse(victoryText.gameObject.activeSelf);
        }

        [Test]
        public void SetRaidPresentationActive_False_BeforePhase3()
        {
            SetShowRegardlessOfPhase(alertUi, false);
            GamePhaseManager.SetPhase(GamePhase.Phase1);
            alertUi.gameObject.SetActive(true);

            alertUi.SetRaidPresentationActive(false);

            Assert.IsFalse(alertUi.gameObject.activeSelf);
        }

        [Test]
        public void SetRaidPresentationActive_True_Phase3()
        {
            SetShowRegardlessOfPhase(alertUi, false);
            GamePhaseManager.SetPhase(GamePhase.Phase3);
            alertUi.SetRaidPresentationActive(true);
            alertUi.gameObject.SetActive(true);

            Assert.IsTrue(alertUi.gameObject.activeSelf);
            Assert.IsTrue(alertUi.ShouldRemainVisibleRegardlessOfPhase());
        }

        private static GameObject CreateCanvasWithRaidAlert(out RaidAlertUI alert)
        {
            GameObject canvasGo = new GameObject(
                "RaidAlertTests_Canvas",
                typeof(RectTransform),
                typeof(Canvas));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            GameObject alertGo = new GameObject(
                "RaidAlertUI",
                typeof(RectTransform),
                typeof(RaidAlertUI));
            alertGo.transform.SetParent(canvasGo.transform, false);
            alert = alertGo.GetComponent<RaidAlertUI>();
            SetShowRegardlessOfPhase(alert, false);
            alertGo.SetActive(true);
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(canvasGo);
            return canvasGo;
        }

        private static string GetCountdownText(RaidAlertUI ui)
        {
            TextMeshProUGUI countdown = GetCountdownTextComponent(ui);
            return countdown != null ? countdown.text : string.Empty;
        }

        private static TextMeshProUGUI GetCountdownTextComponent(RaidAlertUI ui)
        {
            FieldInfo field = typeof(RaidAlertUI).GetField(
                "countdownText",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field?.GetValue(ui) as TextMeshProUGUI;
        }

        private static TextMeshProUGUI GetVictoryText(RaidAlertUI ui)
        {
            FieldInfo field = typeof(RaidAlertUI).GetField(
                "victoryText",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field?.GetValue(ui) as TextMeshProUGUI;
        }

        private static void SetShowRegardlessOfPhase(RaidAlertUI ui, bool value)
        {
            FieldInfo field = typeof(RaidAlertUI).GetField(
                "showRegardlessOfPhase",
                BindingFlags.Instance | BindingFlags.NonPublic);
            field?.SetValue(ui, value);
        }

        private static void EnsureDefaultPresentation(RaidAlertUI ui)
        {
            MethodInfo method = typeof(RaidAlertUI).GetMethod(
                "EnsureDefaultPresentation",
                BindingFlags.Instance | BindingFlags.NonPublic);
            method?.Invoke(ui, null);
        }

        private IEnumerator RunCoroutineCapturingCountdown(IEnumerator routine, List<string> seen)
        {
            seen.Add(GetCountdownText(alertUi));
            while (routine != null && routine.MoveNext())
            {
                seen.Add(GetCountdownText(alertUi));
                object current = routine.Current;
                if (current is IEnumerator nested)
                {
                    yield return RunCoroutineCapturingCountdown(nested, seen);
                }
                else if (current is WaitForSecondsRealtime wait)
                {
                    yield return wait;
                }
                else
                {
                    yield return current;
                }
            }

            seen.Add(GetCountdownText(alertUi));
        }

        private static IEnumerator RunCoroutineToEnd(IEnumerator routine)
        {
            while (routine != null && routine.MoveNext())
            {
                object current = routine.Current;
                if (current is IEnumerator nested)
                {
                    yield return RunCoroutineToEnd(nested);
                }
                else if (current is WaitForSecondsRealtime wait)
                {
                    yield return wait;
                }
                else
                {
                    yield return current;
                }
            }
        }
    }
}
