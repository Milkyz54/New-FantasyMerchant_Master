using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>A seed, a crumb or a drop of water on its short way to the ground, where it lies for a moment or splashes. Takes itself away.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldBit : MonoBehaviour
    {
        private const float LieSeconds = .22f, SplashSeconds = .24f;

        private SpriteRenderer art;
        private Sprite[] splash;
        private Vector2 from, to;
        private float started, length, hop;

        public static void Fly(string id, Vector2 from, Vector2 to, float seconds, float hop, string splash = null)
        {
            if (!WorldArt.Has(id)) return;
            var bit = new GameObject("WorldBit").AddComponent<WorldBit>();
            bit.transform.position = from;
            bit.art = bit.gameObject.AddComponent<SpriteRenderer>();
            bit.art.sprite = WorldArt.Get(id);
            bit.art.sortingOrder = WorldArt.Standing + 1;
            bit.splash = splash == null ? null : WorldArt.Frames(splash);
            (bit.from, bit.to, bit.length, bit.hop, bit.started) = (from, to, seconds, hop, Time.time);
        }

        private void Update()
        {
            float age = Time.time - started, t = Mathf.Clamp01(age / length), after = age - length;
            // Slow at first and faster and faster, with a small hop on the way.
            Vector2 at = new(Mathf.Lerp(from.x, to.x, t), Mathf.Lerp(from.y, to.y, t * t) + hop * 4f * t * (1f - t));
            transform.position = at;
            if (after < 0f) return;
            if (splash is { Length: > 0 }) art.sprite = splash[Mathf.Min(splash.Length - 1, (int)(after / SplashSeconds * splash.Length))];
            if (after >= (splash is { Length: > 0 } ? SplashSeconds : LieSeconds)) Destroy(gameObject);
        }
    }
}
