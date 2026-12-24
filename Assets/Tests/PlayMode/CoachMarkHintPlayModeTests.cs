using System.Collections;
using System.Linq;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>A hint of the tutorial goes away by itself, or at once with its button (owner, 2026-12-25).</summary>
    public sealed class CoachMarkHintPlayModeTests
    {
        private HighlightOverlay box;

        [SetUp]
        public void SetUp()
        {
            box = new GameObject("__HintTest").AddComponent<HighlightOverlay>();
            box.EnsureBuilt(box.transform);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(box.gameObject);

        [UnityTest]
        public IEnumerator AHint_LeavesWhenItsTimeIsOver()
        {
            int read = 0;
            box.Present("With the Hoe equipped...", "Got it", false, null, null, false, () => { }, .5f, () => read++);
            yield return new WaitForSeconds(.25f);
            Assert.IsTrue(box.IsVisible, "It left too early.");
            Assert.AreEqual(0, read);
            yield return new WaitForSeconds(.45f);
            Assert.IsFalse(box.IsVisible, "It stayed.");
            Assert.AreEqual(1, read);
        }

        [UnityTest]
        public IEnumerator TheTimeStandsStill_WhileTheGameIsPaused()
        {
            float pace = Time.timeScale;
            box.Present("With the Hoe equipped...", "Got it", false, null, null, false, () => { }, .3f);
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(.5f);
            Time.timeScale = pace;
            Assert.IsTrue(box.IsVisible);
        }

        [UnityTest]
        public IEnumerator SkipTutorial_IsAButtonInsideTheBox()
        {
            int skipped = 0;
            box.Present("With the Hoe equipped...", "Got it", false, null, null, true, () => skipped++, 5f);
            yield return null;
            Canvas.ForceUpdateCanvases();
            Button skip = box.GetComponentsInChildren<Button>().Single(b => b.name == "SkipButton");
            Button next = box.GetComponentsInChildren<Button>().Single(b => b.name == "ActionButton");
            Assert.AreEqual("Skip tutorial", skip.GetComponentInChildren<Text>().text);
            Rect board = Area(skip.transform.parent), own = Area(skip.transform), other = Area(next.transform);
            Assert.IsTrue(board.Contains(own.min) && board.Contains(own.max), "The button sticks out of the box.");
            Assert.IsFalse(own.Overlaps(other), "The two buttons lie on each other.");
            skip.onClick.Invoke();
            Assert.AreEqual(1, skipped);
        }

        private static Rect Area(Transform what)
        {
            var corners = new Vector3[4];
            ((RectTransform)what).GetWorldCorners(corners);
            return new Rect(corners[0], corners[2] - corners[0]);
        }
    }
}
