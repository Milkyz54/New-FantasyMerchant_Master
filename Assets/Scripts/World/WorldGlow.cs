using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Light from the windows, lanterns and fires drawn in a picture: faint by day, strong after dark.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldGlow : MonoBehaviour
    {
        public const int Order = 410;
        private const string LightName = "Light";

        /// <summary>One light in a picture, in units from its pivot.</summary>
        public readonly struct Lamp
        {
            public readonly Vector2 At;
            public readonly float Radius;
            public readonly char Kind;
            public Lamp(Vector2 at, float radius, char kind) { At = at; Radius = radius; Kind = kind; }
        }

        private static Material material;
        private static Sprite pool;
        private readonly List<(SpriteRenderer light, Lamp lamp)> lights = new();
        private SpriteRenderer picture;
        private float beat;

        public int Count => lights.Count;

        /// <summary>How far the lamp at a place is lit, 0 to 1, where somebody goes round and lights them one after the other. Without it all of them are.</summary>
        public static System.Func<Vector2, float> Kindled { get; set; }

        public static void On(SpriteRenderer picture, string id) => With(picture, WorldArt.Lamps(id));

        /// <summary>The same for a picture from a sheet that only one place has.</summary>
        public static void With(SpriteRenderer picture, IReadOnlyList<Lamp> lamps)
        {
            bool known = picture.TryGetComponent<WorldGlow>(out var glow);
            if (!Application.isPlaying || (lamps.Count == 0 && !known)) return;
            if (!known) glow = picture.gameObject.AddComponent<WorldGlow>();
            glow.Light(picture, lamps);
        }

        private void Light(SpriteRenderer owner, IReadOnlyList<Lamp> lamps)
        {
            picture = owner;
            beat = Mathf.Repeat(GetInstanceID() * .37f, 10f);
            foreach (var (light, _) in lights) if (light) Destroy(light.gameObject);
            lights.Clear();
            if (!Shine()) return;
            foreach (Lamp lamp in lamps)
            {
                var light = new GameObject(LightName).AddComponent<SpriteRenderer>();
                light.transform.SetParent(transform, false);
                light.transform.localPosition = lamp.At;
                light.transform.localScale = Vector3.one * (lamp.Radius * 2f);
                light.sharedMaterial = material;
                light.sprite = pool;
                light.sortingLayerID = owner.sortingLayerID;
                light.sortingOrder = Order;
                lights.Add((light, lamp));
            }
        }

        public static Color Tone(char kind) => kind switch
        {
            'f' => new Color(1f, .46f, .13f),      // fire
            'c' => new Color(.25f, .85f, 1f),      // crystals and portals
            'v' => new Color(.72f, .40f, 1f),      // magic
            'g' => new Color(.45f, 1f, .45f),
            'w' => new Color(1f, .95f, .80f),
            _ => new Color(1f, .62f, .24f),        // lamps and windows
        };

        /// <summary>How bright a light is at its middle. The light is added to the picture, so many lamps side by side must not wash the street out.</summary>
        public static float Strength(bool fire, float dark) => Mathf.Lerp(fire ? .34f : .14f, fire ? .42f : .23f, dark);

        /// <summary>How far it reaches, in radii of the lamp that is painted.</summary>
        public static float Reach(bool fire, float dark) => fire ? 1.9f : Mathf.Lerp(1.6f, 2.1f, dark);

        private void LateUpdate()
        {
            if (!picture) return;
            float dark = WorldMood.Darkness;
            for (int i = 0; i < lights.Count; i++)
            {
                var (light, lamp) = lights[i];
                light.enabled = picture.enabled;
                light.transform.localPosition = new Vector3(picture.flipX ? -lamp.At.x : lamp.At.x, lamp.At.y);     // whoever looks the other way takes it along
                bool fire = lamp.Kind == 'f';
                float t = Time.time * (fire ? 7f : 1.3f) + beat + i * 1.7f;
                float flicker = 1f + (fire ? .16f : .04f) * (Mathf.PerlinNoise(t, i) * 2f - 1f);
                Color tone = !fire && FantasyMerchant.Story.FinalRewards.Current?.Result==FantasyMerchant.Story.Settlement.Pay
                    ? new Color(1f,.82f,.31f) : Tone(lamp.Kind);
                tone.a = Strength(fire, dark) * flicker * picture.color.a * (fire || Kindled == null ? 1f : Kindled(transform.position));
                light.color = tone;
                light.transform.localScale = Vector3.one * (lamp.Radius * Reach(fire, dark));
            }
        }

        private static bool Shine()
        {
            if (material && pool) return true;
            var shader = Resources.Load<Shader>("PixelArt/WorldLight");
            if (!shader || !shader.isSupported) return false;
            material = new Material(shader) { name = "WorldLight" };
            pool = Disc(64);
            return true;
        }

        public static Material Shining => Shine() ? material : null;

        // A soft pool of light, one unit across.
        private static Sprite Disc(int n)
        {
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "LightPool" };
            var dots = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Clamp01(1f - new Vector2(x + .5f - n * .5f, y + .5f - n * .5f).magnitude / (n * .5f));
                    dots[y * n + x] = new Color(1f, 1f, 1f, d * d * (.55f + .45f * d));
                }
            tex.SetPixels32(dots);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, n, n), Vector2.one * .5f, n, 0, SpriteMeshType.FullRect);
        }
    }
}
