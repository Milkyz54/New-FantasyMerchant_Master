#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Whether the notice has found a free place: it is laid over the real town with the real purse, clock, health and weather, which are only looked at. The
    /// trophies in it are invented.
    /// </summary>
    public sealed class TrophyPlacePlayModeTests
    {
        private TrophyToast toast;

        [UnitySetUp]
        public IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingTitleScreenModal.Hide();
            float until = Time.realtimeSinceStartup + 8f;
            yield return new WaitForSecondsRealtime(1.5f);
            while (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && Time.realtimeSinceStartup < until) yield return null;
            toast = Object.FindFirstObjectByType<TrophyToast>();
            Assert.NotNull(toast);
            PhaseUnlockPopup.Hide();
            // Start on the normal HUD after any notifications from the preceding fixture.
            for (int i = ToastQueueManager.PendingCount; i >= 0 && ToastQueueManager.IsDisplaying; i--)
                ToastQueueManager.NotifyDisplayComplete();
            yield return new WaitForSecondsRealtime(3f);
            toast.Forget();
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (toast) toast.Forget();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterThePlace"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        public IEnumerator APhaseAndAnAlertHoldTheTrophyUntilBothHaveGone()
        {
            try
            {
                PhaseUnlockPopup.Show(Core.GamePhase.Phase3);
                Assert.IsTrue(PhaseUnlockPopup.IsVisible);
                Assert.IsTrue(toast.Tell(1));
                Assert.IsTrue(toast.Tell(2));
                yield return null;
                yield return null;
                Assert.IsFalse(toast.IsUp);
                Assert.AreEqual(2, toast.Waiting);
                ToastQueueManager.Enqueue(ToastQueuePriority.P3_Normal, "Bag full!", durationOverrideSeconds: 10f);
                PhaseUnlockPopup.Hide();
                yield return null;
                Assert.IsTrue(ToastQueueManager.IsDisplaying);
                Assert.IsFalse(toast.IsUp);
                ToastQueueManager.NotifyDisplayComplete();
                yield return null;
                yield return null;
                Assert.IsTrue(toast.IsUp && toast.Canvas.gameObject.activeInHierarchy);
                PhaseUnlockPopup.Show(Core.GamePhase.Phase2);
                yield return null;
                yield return null;
                Assert.IsFalse(toast.Canvas.gameObject.activeInHierarchy);
                PhaseUnlockPopup.Hide();
                yield return null;
                yield return null;
                Assert.IsTrue(toast.Canvas.gameObject.activeInHierarchy);
            }
            finally
            {
                PhaseUnlockPopup.Hide();
                toast.Forget();
            }
        }

        public static Rect On(Canvas canvas, RectTransform rt)
        {
            var corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            Camera eye = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Vector2 a = RectTransformUtility.WorldToScreenPoint(eye, corners[0]), b = RectTransformUtility.WorldToScreenPoint(eye, corners[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        /// <summary>Everything the game itself draws over the town, as it stands on the screen.</summary>
        public static List<(string name, Rect at)> Hud(Canvas but)
        {
            var found = new List<(string, Rect)>();
            foreach (Graphic one in Object.FindObjectsByType<Graphic>(FindObjectsSortMode.None))
            {
                Canvas root = one.canvas ? one.canvas.rootCanvas : null;
                if (!root || root == but || root.renderMode == RenderMode.WorldSpace || !one.isActiveAndEnabled || one.color.a * one.canvasRenderer.GetInheritedAlpha() < .05f) continue;
                Rect at = On(root, one.rectTransform);
                if (at.width < 2f || at.height < 2f || at.width * at.height > root.pixelRect.width * root.pixelRect.height * .5f) continue;
                found.Add((root.name + "/" + one.transform.parent.name + "/" + one.name, at));
            }

            return found;
        }

        [UnityTest]
        public IEnumerator TheNotice_CoversNothingOfTheHud([Values(2, 1)] int number, [Values("640x480", "1024x768", "1280x720", "1920x1080", "2560x1080", "3440x1440")] string size)
        {
            string[] p = size.Split('x');
            var eye = new GameObject("Eye").AddComponent<Camera>();
            eye.transform.SetParent(toast.transform);
            eye.transform.position = new Vector3(5000f, 5000f, -10f);
            eye.orthographic = true;
            var glass = new RenderTexture(int.Parse(p[0]), int.Parse(p[1]), 24);
            eye.targetTexture = glass;
            foreach (Canvas one in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!one.isRootCanvas || one.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                one.renderMode = RenderMode.ScreenSpaceCamera;                                      // a window of that size, for the HUD and for the notice alike
                one.worldCamera = eye;
            }

            for (int i = 0; i < 4; i++) yield return null;
            List<(string name, Rect at)> hud = Hud(toast.Canvas);
            Assert.Greater(hud.Count, 5, "The game shows nothing over the town; this looked in the wrong place.");
            toast.Tell(number);
            yield return null;
            yield return null;
            for (int i = 0; i < 20; i++) toast.Move(.05f);
            Rect board = On(toast.Canvas, toast.Board);
            string[] under = hud.Where(h => h.at.Overlaps(board)).Select(h => $"{h.name} {h.at}").ToArray();
            Assert.IsTrue(new Rect(0f, 0f, glass.width, glass.height).Contains(board.min) && new Rect(0f, 0f, glass.width, glass.height).Contains(board.max), $"The notice at {board} is not in the window.");
            foreach (Canvas one in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!one.isRootCanvas || one.worldCamera != eye) continue;
                one.renderMode = RenderMode.ScreenSpaceOverlay;
                one.worldCamera = null;
            }
            eye.targetTexture = null;
            Object.Destroy(glass);
            Object.Destroy(eye.gameObject);
            Assert.IsEmpty(under, $"The notice at {board} covers:\n" + string.Join("\n", under));
        }
    }
}
#endif
