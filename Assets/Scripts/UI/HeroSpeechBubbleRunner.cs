using System.Collections;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Coroutine host for floating hero speech bubbles.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroSpeechBubbleRunner : MonoBehaviour
    {
        private const string HostName = "__HeroSpeechBubbleRunner";

        public static HeroSpeechBubbleRunner EnsureHost()
        {
            HeroSpeechBubbleRunner existing = FindFirstObjectByType<HeroSpeechBubbleRunner>();
            if (existing != null)
            {
                return existing;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            return go.AddComponent<HeroSpeechBubbleRunner>();
        }

        public void Play(Transform followTarget, string message, float durationSeconds, float lift = 0f, float scale = 1f)
        {
            if (followTarget == null || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            HeroSpeechBubbleSingleActiveGuardRules.ClearActive();
            StartCoroutine(BubbleRoutine(followTarget, message, durationSeconds, lift, scale));
        }

        private static IEnumerator BubbleRoutine(Transform followTarget, string message, float durationSeconds, float lift, float scale)
        {
            float duration = Mathf.Max(0.5f, durationSeconds);
            GameObject root = Build(message, out CanvasGroup look);
            root.transform.localScale *= scale;
            HeroSpeechBubbleSingleActiveGuardRules.Register(root);
            var art = followTarget.GetComponentInChildren<WorldArtSkin>();
            Vector3 offset = new Vector3(0f, Mathf.Max(HeroSpeechBubbleVisualRules.HeadOffsetY, art ? art.Height + .1f : 0f) + lift, 0f);

            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (root == null || followTarget == null)
                {
                    HeroSpeechBubbleSingleActiveGuardRules.Release(root);
                    yield break;
                }

                elapsed += Time.deltaTime;
                root.transform.position = followTarget.position + offset
                    + Vector3.up * (elapsed * HeroSpeechBubbleVisualRules.RiseSpeed);

                look.alpha = 1f - Mathf.InverseLerp(duration * 0.75f, duration, elapsed);
                yield return null;
            }

            if (root != null)
            {
                HeroSpeechBubbleSingleActiveGuardRules.Release(root);
                Destroy(root);
            }
        }

        /// <summary>A slip of paper with the words on it, as wide as they need and never wider than a few tiles.</summary>
        private static GameObject Build(string message, out CanvasGroup look)
        {
            const float Widest = 300f, Side = 14f, Top = 9f;
            var root = new GameObject("HeroSpeechBubble", typeof(RectTransform));
            root.transform.localScale = Vector3.one / 48f;
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 520;
            look = root.AddComponent<CanvasGroup>();
            look.blocksRaycasts = false;

            Image paper = PixelUi.Frame(root.transform, "Paper", PixelUi.Skin.Card);
            paper.raycastTarget = false;
            Text words = PixelUi.Label(paper.transform, "BubbleText", message, PixelUi.SmallText, PixelUi.Ink, TextAnchor.MiddleCenter);
            float width = Mathf.Min(Widest, LanguageText.Wide(words) + 2f);
            words.rectTransform.sizeDelta = new Vector2(width, 20f);
            float height = LanguageText.High(words);
            words.rectTransform.sizeDelta = new Vector2(width, height);
            paper.rectTransform.pivot = new Vector2(.5f, 0f);
            paper.rectTransform.sizeDelta = new Vector2(width + 2f * Side, height + 2f * Top);
            return root;
        }
    }
}
