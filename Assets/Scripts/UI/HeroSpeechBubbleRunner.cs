using System.Collections;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Coroutine host for floating hero speech bubbles.</summary>
    [DisallowMultipleComponent]
    public sealed class HeroSpeechBubbleRunner : MonoBehaviour
    {
        private const string HostName = "__HeroSpeechBubbleRunner";
        private static Texture2D bubbleTexture;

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

        public void Play(Transform followTarget, string message, float durationSeconds)
        {
            if (followTarget == null || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            HeroSpeechBubbleSingleActiveGuardRules.ClearActive();
            StartCoroutine(BubbleRoutine(followTarget, message, durationSeconds));
        }

        private static IEnumerator BubbleRoutine(Transform followTarget, string message, float durationSeconds)
        {
            float duration = Mathf.Max(0.5f, durationSeconds);
            GameObject root = new GameObject("HeroSpeechBubble");
            HeroSpeechBubbleSingleActiveGuardRules.Register(root);
            Vector3 offset = new Vector3(0f, HeroSpeechBubbleVisualRules.HeadOffsetY, 0f);

            GameObject bg = new GameObject("BubbleBg");
            bg.transform.SetParent(root.transform, false);
            SpriteRenderer bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sprite = GetBubbleSprite();
            bgSr.color = new Color(1f, 1f, 1f, 0.94f);
            bgSr.sortingOrder = 520;

            GameObject textGo = new GameObject("BubbleText");
            textGo.transform.SetParent(root.transform, false);
            textGo.transform.localPosition = new Vector3(0f, 0.02f, -0.01f);
            TextMesh textMesh = textGo.AddComponent<TextMesh>();
            textMesh.text = message;
            textMesh.characterSize = 0.07f;
            textMesh.fontSize = 48;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = new Color(0.12f, 0.12f, 0.14f, 1f);
            textMesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            float textWidth = message.Length * 0.11f + 0.35f;
            bg.transform.localScale = new Vector3(Mathf.Clamp(textWidth, 1.2f, 4.5f), 0.55f, 1f);

            MeshRenderer textRenderer = textGo.GetComponent<MeshRenderer>();
            if (textRenderer != null)
            {
                textRenderer.sortingOrder = 521;
            }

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

                float fadeStart = duration * 0.75f;
                if (elapsed > fadeStart)
                {
                    float t = Mathf.InverseLerp(fadeStart, duration, elapsed);
                    float alpha = 1f - t;
                    if (bgSr != null)
                    {
                        Color c = bgSr.color;
                        c.a = 0.94f * alpha;
                        bgSr.color = c;
                    }

                    if (textMesh != null)
                    {
                        Color c = textMesh.color;
                        c.a = alpha;
                        textMesh.color = c;
                    }
                }

                yield return null;
            }

            if (root != null)
            {
                HeroSpeechBubbleSingleActiveGuardRules.Release(root);
                Destroy(root);
            }
        }

        private static Sprite GetBubbleSprite()
        {
            if (bubbleTexture == null)
            {
                bubbleTexture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
                bubbleTexture.filterMode = FilterMode.Bilinear;
                Color32 fill = new Color32(255, 255, 255, 255);
                for (int y = 0; y < 8; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        bubbleTexture.SetPixel(x, y, fill);
                    }
                }

                bubbleTexture.Apply(false, false);
            }

            return Sprite.Create(bubbleTexture, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 8f);
        }
    }
}
