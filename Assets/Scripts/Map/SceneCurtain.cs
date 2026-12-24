using System;
using System.Collections;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// A short dark curtain over the world while the hero goes from one place to another (owner, 2026-12-25: no jerk at a warp, a
    /// change of zone or a door). It closes, the change is made behind it, it stays until the pictures come evenly again, and opens.
    /// It lies below every window and the bars, which stay where they are. The game stands still while it closes, so that nothing
    /// happens between the moment the old place is remembered and the moment it is left.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SceneCurtain : MonoBehaviour
    {
        public const float CloseSeconds = .16f, OpenSeconds = .3f;
        /// <summary>The scene comes on the frame after it is asked for, and what stands in it is made solid in the four after that.</summary>
        public const int LeastFrames = 7;
        private const int EvenFrames = 2;
        private const float Even = .045f, LongestHold = 1.5f, LongestStep = .05f;
        private const int Order = -500;
        private static readonly Color Dark = new(.035f, .025f, .055f);

        private static SceneCurtain live;

        private Image cloth;
        private Action change;
        private float shut, before = 1f;
        private bool stopped;
        private Coroutine run;

        /// <summary>Closing or closed: the keys of the world wait.</summary>
        public static bool Covers { get; private set; }

        /// <summary>How much of the world it hides, 0 to 1.</summary>
        public static float Shut => live ? live.shut : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            live = null;
            Covers = false;
        }

        /// <summary>Makes a change of place behind the curtain. Of two asked for while it closes, the later one is made.</summary>
        public static void Drop(Action place)
        {
            if (place == null) return;
            if (!Application.isPlaying)
            {
                place();
                return;
            }

            if (!live)
            {
                var host = new GameObject("__SceneCurtain");
                DontDestroyOnLoad(host);
                live = host.AddComponent<SceneCurtain>();
                live.Hang();
            }

            live.Go(place);
        }

        private void Hang()
        {
            Canvas canvas = PixelUi.Overlay(transform, "Curtain", Order);
            cloth = PixelUi.Box(canvas.transform, "Cloth", Color.clear);
            PixelUi.Stretch(cloth.rectTransform);
            cloth.raycastTarget = false;
            cloth.enabled = false;
        }

        private void Go(Action place)
        {
            bool closing = change != null;
            change = place;
            if (closing) return;
            if (run != null) StopCoroutine(run);
            run = StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            Covers = true;
            before = Time.timeScale;
            stopped = true;
            Time.timeScale = 0f;
            while (shut < 1f)
            {
                yield return null;
                Show(shut + Step(CloseSeconds));
            }

            yield return null; // seen shut before the long frame
            Resume();
            Action place = change;
            change = null;
            try { place(); }
            catch (Exception problem) { Debug.LogException(problem, this); } // whatever went wrong, it must not leave the player in the dark

            float since = Time.unscaledTime;
            for (int frame = 0, even = 0; frame < LeastFrames || (even < EvenFrames && Time.unscaledTime - since < LongestHold); frame++)
            {
                yield return null;
                even = Time.unscaledDeltaTime < Even ? even + 1 : 0;
            }

            Covers = false;
            while (shut > 0f)
            {
                yield return null;
                Show(shut - Step(OpenSeconds));
            }

            run = null;
        }

        // A long frame does not swallow the whole movement.
        private static float Step(float seconds) => Mathf.Min(LongestStep, Time.unscaledDeltaTime) / seconds;

        private void Show(float amount)
        {
            shut = Mathf.Clamp01(amount);
            cloth.enabled = shut > 0f;
            cloth.color = new Color(Dark.r, Dark.g, Dark.b, Mathf.SmoothStep(0f, 1f, shut));
        }

        private void Resume()
        {
            if (stopped && Time.timeScale == 0f) Time.timeScale = before;
            stopped = false;
        }

        private void OnDestroy()
        {
            Resume();
            if (live != this) return;
            live = null;
            Covers = false;
        }
    }
}
