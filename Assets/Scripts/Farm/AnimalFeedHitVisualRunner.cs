using System.Collections;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Coroutine host for <see cref="AnimalFeedHitVisualBridge"/>.</summary>
    public sealed class AnimalFeedHitVisualRunner : MonoBehaviour
    {
        private const string HostName = "__AnimalFeedHitVisualRunner";

        public static AnimalFeedHitVisualRunner EnsureHost()
        {
            AnimalFeedHitVisualRunner existing = FindFirstObjectByType<AnimalFeedHitVisualRunner>();
            if (existing != null)
            {
                return existing;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            return go.AddComponent<AnimalFeedHitVisualRunner>();
        }

        public void PlayHit(SpriteRenderer sr, Color flashColor, float seconds, float scalePulse)
        {
            if (sr == null)
            {
                return;
            }

            StopAllCoroutines();
            StartCoroutine(HitRoutine(sr, flashColor, seconds, scalePulse));
        }

        private static IEnumerator HitRoutine(SpriteRenderer sr, Color flashColor, float seconds, float scalePulse)
        {
            Color baseColor = sr.color;
            Vector3 baseScale = sr.transform.localScale;
            sr.color = flashColor;
            sr.transform.localScale = baseScale * scalePulse;
            yield return new WaitForSeconds(Mathf.Max(0.01f, seconds));
            if (sr != null)
            {
                sr.color = baseColor;
                sr.transform.localScale = baseScale;
            }
        }
    }
}
