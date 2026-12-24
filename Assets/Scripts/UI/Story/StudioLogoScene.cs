using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The logo of Realmora Games, the first thing seen when the game is started: it is lit piece by piece, stands alive for a moment, and
    /// then the eye flies through its castle gate into the light, out of which the title screen comes. Any key or click goes there at once.
    /// The picture is the owner's; only light, movement and dust are added (StudioLogo.shader, <see cref="StudioLogoRules"/>).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StudioLogoScene : MonoBehaviour
    {
        private const int Order = short.MaxValue - 1;
        private const string Folder = "Studio/";

        private static StudioLogoScene live;
        private static bool shown;

        private static readonly int Seconds = Shader.PropertyToID("_T"), EyeId = Shader.PropertyToID("_Eye"), MoonId = Shader.PropertyToID("_Moon"), ShineId = Shader.PropertyToID("_Shine");

        private readonly List<Texture2D> textures = new List<Texture2D>();
        private readonly List<Material> materials = new List<Material>();
        private RectTransform screen, picture;
        private Material night, logo;
        private StudioLogoDust dust;
        private Image flood;
        private float clock, leftAt = -1f, dive = StudioLogoRules.Dive, before = 1f;
        private int waiting = 3, covered;
        private Vector3 eye, leftFrom, mouse;

        public static bool IsVisible => live != null;

        /// <summary>True until the light fills the screen: what comes next is made ready under it.</summary>
        public static bool Covers => live != null && live.covered < 1;

        /// <summary>Seconds into the story; -1 when the logo is not there.</summary>
        public static float Clock => live ? live.clock : -1f;

        /// <summary>Lets a film or a test turn the clock itself.</summary>
        public bool ByHand { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget()
        {
            live = null;
            shown = false;
        }

        /// <summary>Once for every start of the game.</summary>
        public static void PlayAtLaunch()
        {
            if (!StudioLogoRules.ShownAtLaunch(SceneManager.GetActiveScene().name, shown)) return;
            Play();
        }

        public static bool Play()
        {
            if (!Application.isPlaying || live) return live;
            var host = new GameObject("__StudioLogoScene");
            var scene = host.AddComponent<StudioLogoScene>();
            if (!scene.Build())
            {
                Destroy(host);
                return false;
            }
            DontDestroyOnLoad(host);
            shown = true;
            live = scene;
            scene.Draw(0f);
            return true;
        }

        private bool Build()
        {
            var born = Load("Born");
            var slope = Load("Slope");
            var halo = Load("Halo");
            var whole = Load("Logo");
            var pieces = Load("Fairies");
            var shaders = new[] { "StudioNight", "StudioLogo", "StudioSpark" };
            foreach (string name in shaders)
            {
                var shader = Resources.Load<Shader>(Folder + name);
                if (!shader || !shader.isSupported) return false;
                materials.Add(new Material(shader));
            }
            if (!born || !slope || !halo || !whole || !pieces || !born.isReadable) return false;
            night = materials[0];
            logo = materials[1];
            logo.SetTexture("_Born", born);
            logo.SetTexture("_Slope", slope);
            logo.SetTexture("_Halo", halo);

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = Order;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            gameObject.AddComponent<GraphicRaycaster>();
            screen = (RectTransform)transform;

            var back = Layer<RawImage>("Night");
            back.material = night;
            back.raycastTarget = true;
            Fill(back.rectTransform);
            var front = Layer<RawImage>("Logo");
            front.texture = whole;
            front.material = logo;
            picture = front.rectTransform;
            dust = Layer<StudioLogoDust>("Dust");
            dust.material = materials[2];
            dust.Fill(pieces, born);
            flood = Layer<Image>("Light");
            Fill(flood.rectTransform);

            before = Time.timeScale <= 0f ? 1f : Time.timeScale;
            Time.timeScale = 0f;
            return true;
        }

        private Texture2D Load(string name)
        {
            var texture = Resources.Load<Texture2D>(Folder + name);
            if (texture) textures.Add(texture);
            return texture;
        }

        private T Layer<T>(string name) where T : Graphic
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var it = go.AddComponent<T>();
            it.raycastTarget = false;
            return it;
        }

        private static void Fill(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private void OnDestroy()
        {
            foreach (var it in materials) Destroy(it);
            foreach (var it in textures) Resources.UnloadAsset(it);
            if (live == this) live = null;
            if (screen && Time.timeScale == 0f) Time.timeScale = before;
        }

        private void Update()
        {
            if (ByHand) return;
            if (clock > StudioLogoRules.SkipAfter && Input.anyKeyDown) Skip();
            // The first frames of the game are slow; the star waits until they are over.
            if (waiting > 0 && Time.unscaledDeltaTime < .1f) waiting--;
            if (waiting > 0 && Time.realtimeSinceStartup < 30f) { Draw(0f); return; }
            Stir(Input.mousePosition);
            Advance(StudioLogoRules.Step(Time.unscaledDeltaTime));
        }

        /// <summary>Straight to the light, from wherever the story is.</summary>
        public void Skip()
        {
            if (leftAt >= 0f) return;
            dive = StudioLogoRules.HurriedDive;
            Leave();
        }

        private void Leave()
        {
            leftAt = clock;
            leftFrom = StudioLogoRules.Eye(clock);
        }

        public void Advance(float delta)
        {
            clock += delta;
            if (leftAt < 0f && clock >= StudioLogoRules.Leaves) Leave();
            Draw(delta);
            float gone = leftAt < 0f ? -1f : clock - leftAt - dive;
            if (gone < 0f) return;
            // The title is built while there is nothing but light, then the light clears.
            covered++;
            if (covered < 4) clock = leftAt + dive;
            else if (gone >= StudioLogoRules.Clearing) Destroy(gameObject);
        }

        private void Draw(float delta)
        {
            float u = leftAt < 0f ? 0f : Mathf.Clamp01((clock - leftAt) / dive);
            eye = leftAt < 0f ? StudioLogoRules.Eye(clock) : StudioLogoRules.Through(leftFrom, u);
            bool gone = covered > 0;
            Vector2 size = screen.rect.size;
            if (size.x < 1f || size.y < 1f) size = new Vector2(1920f, 1080f);
            float unit = StudioLogoRules.Unit * eye.z;
            picture.sizeDelta = new Vector2(StudioLogoRules.Width, StudioLogoRules.Height) * unit;
            picture.anchoredPosition = OnScreen(new Vector2(StudioLogoRules.Width, StudioLogoRules.Height) * .5f);

            Vector2 ring = OnScreen(StudioLogoRules.Ring);
            night.SetFloat(Seconds, clock);
            night.SetVector(EyeId, new Vector4(ring.x / size.x + .5f, ring.y / size.y + .5f, eye.z * 1000f, StudioLogoRules.MoonAge(clock)));
            logo.SetFloat(Seconds, clock);
            logo.SetVector(MoonId, new Vector4(StudioLogoRules.MoonAge(clock), StudioLogoRules.Shapes(clock), 0f, 0f));
            logo.SetVector(ShineId, StudioLogoRules.Shine(clock));
            dust.Tell(clock, delta, u, eye);

            float light = leftAt < 0f ? 0f : gone ? 1f - Mathf.SmoothStep(0f, 1f, (clock - leftAt - dive) / StudioLogoRules.Clearing) : StudioLogoRules.Flood(u);
            flood.color = new Color(1f, .93f, .74f, light);
            if (gone) foreach (Transform layer in transform) if (layer != flood.transform) layer.gameObject.SetActive(false);
        }

        /// <summary>A point of the picture in units of the canvas from its middle.</summary>
        private Vector2 OnScreen(Vector2 point) => new Vector2(point.x - eye.x, eye.y - point.y) * (StudioLogoRules.Unit * eye.z);

        /// <summary>Gold dust follows the pointer.</summary>
        private void Stir(Vector3 pointer)
        {
            float moved = (pointer - mouse).magnitude;
            mouse = pointer;
            if (moved < 3f || moved > 400f || leftAt >= 0f || Screen.width < 1) return;
            Vector2 at = new Vector2(pointer.x / Screen.width - .5f, pointer.y / Screen.height - .5f) * screen.rect.size / (StudioLogoRules.Unit * eye.z);
            dust.Scatter(new Vector2(eye.x + at.x, eye.y - at.y), Mathf.Min(5, 1 + (int)(moved / 14f)));
        }
    }
}
