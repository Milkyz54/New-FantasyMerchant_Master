using System.Collections.Generic;
using FantasyMerchant.Sounds;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What Sal and Pepper draw into the sand beside the shelter, where no palm hangs over it: his sun first, and then her bridge, which goes on from it. It stays for as long as they do.</summary>
    public sealed class PawSand : MonoBehaviour
    {
        private const float SunTakes = .7f, BridgeTakes = 1f;
        private const int Steps = 16;

        private readonly List<Sprite> sunLines = new(), bridgeLines = new();
        private SpriteRenderer sun, bridge;
        private float since = -1f;

        /// <summary>How much of the two pictures is there, 0 to 1 each.</summary>
        public (float Sun, float Bridge) Drawn => since < 0f ? (0f, 0f) : (Mathf.Clamp01(since / SunTakes), Mathf.Clamp01((since - SunTakes) / BridgeTakes));

        public static PawSand Put(Transform parent, Vector2 at)
        {
            var sand = new GameObject("Sand").AddComponent<PawSand>();
            sand.transform.SetParent(parent, false);
            sand.sun = PawArt.Put(sand.transform, "Sun", null, at + new Vector2(3.35f, -.95f), WorldArt.Path + 1);
            sand.bridge = PawArt.Put(sand.transform, "Bridge", null, at + new Vector2(5.55f, -.95f), WorldArt.Path + 1);
            Cut(PawArt.Get("pp_drawsun"), sand.sunLines);
            Cut(PawArt.Get("pp_drawbridge"), sand.bridgeLines);
            return sand;
        }

        /// <summary>Today's picture, once.</summary>
        public void Draw()
        {
            if (since >= 0f) return;
            since = 0f;
            SoundHost.Noise("seat_sand", .7f, 1.12f);
        }

        public void Clear()
        {
            since = -1f;
            sun.sprite = bridge.sprite = null;
        }

        private void Update()
        {
            if (since < 0f || since > SunTakes + BridgeTakes) return;
            bool before = since < SunTakes;
            since += Mathf.Min(Time.unscaledDeltaTime, .1f);            // the clock stands still while they talk
            if (before && since >= SunTakes) SoundHost.Noise("seat_sand", 1f);
            var (one, other) = Drawn;
            Show(sun, sunLines, one);
            Show(bridge, bridgeLines, other);
        }

        private static void Show(SpriteRenderer line, List<Sprite> steps, float much)
        {
            int n = Mathf.FloorToInt(much * steps.Count);
            line.sprite = n <= 0 ? null : steps[Mathf.Min(n, steps.Count) - 1];
        }

        // The same picture sixteen times, a little more of it each time, from the left to the right.
        private static void Cut(Sprite whole, List<Sprite> into)
        {
            if (!whole) return;
            var part = whole.rect;
            for (int i = 1; i <= Steps; i++)
            {
                float wide = Mathf.Max(1f, Mathf.Round(part.width * i / Steps));
                into.Add(Sprite.Create(whole.texture, new Rect(part.x, part.y, wide, part.height), new Vector2(whole.pivot.x / wide, whole.pivot.y / part.height), whole.pixelsPerUnit, 0, SpriteMeshType.FullRect));
            }
        }

        private void OnDestroy()
        {
            foreach (var one in sunLines) Destroy(one);
            foreach (var one in bridgeLines) Destroy(one);
        }
    }
}
