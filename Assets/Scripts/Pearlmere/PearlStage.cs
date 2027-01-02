using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;
using Random = System.Random;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// The told scenes: painted layers of 640 by 360 dots that move past each other between two dark bars, with the words below. Everything on it is
    /// a matter of the time that has gone by, so a scene looks the same on every machine. Esc goes past it.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class PearlStage : MonoBehaviour
    {
        private const int Order = 30594;
        public const float Wide = 640f, High = 360f, Bar = 34f;
        private const float Fade = .6f;
        private static readonly Color Gold = new(1f, .80f, .42f);

        private static PearlStage live;
        private PearlScene scene;
        private Action done;
        private CanvasGroup look;
        private RectTransform stage, letters;
        private Text speaker, words;
        private AudioSource voice;
        private float age, shut = -1f, typed;
        private int line = -1, shown, cue;
        private readonly List<Text> inks = new();
        private Text title;
        private Image band;
        private bool holds;

        public static bool IsOpen => live;
        public static string Scene => live ? live.scene.Id : null;
        public static float Age => live ? live.age : 0f;
        public static float Length => live ? live.scene.Seconds : 0f;

        /// <summary>For pictures and tests: the scene stands at this moment and goes on from there.</summary>
        public static void Jump(float to)
        {
            if (live) live.age = to;
        }

        public static bool Show(string id, Action done)
        {
            var scene = PearlScene.Of(id);
            if (scene == null)
            {
                done?.Invoke();
                return false;
            }
            Close();
            live = new GameObject("PearlStage").AddComponent<PearlStage>();
            (live.scene, live.done) = (scene, done);
            MenuPause.Hold();
            live.holds = true;
            live.Lay();
            return true;
        }

        public static void Close()
        {
            if (!live) return;
            var old = live;
            live = null;
            old.Let();
            Destroy(old.gameObject);
        }

        /// <summary>To the end of it, softly.</summary>
        public static void Turn()
        {
            if (!live || live.shut >= 0f) return;
            live.shut = 0f;
            SoundHost.EndPiece(Fade);
        }

        private void Let()
        {
            if (holds) MenuPause.Release();
            holds = false;
        }

        private void Lay()
        {
            voice = gameObject.AddComponent<AudioSource>();
            var canvas = Overlay(transform, "Scene", Order);
            canvas.gameObject.AddComponent<PixelUiKeep>();         // the game's own frames stay away from a scene
            look = canvas.gameObject.AddComponent<CanvasGroup>();
            look.alpha = 0f;
            Stretch(Box(canvas.transform, "Night", new Color(.02f, .04f, .09f)).rectTransform);
            stage = Node(canvas.transform, "Stage");
            stage.anchorMin = stage.anchorMax = stage.pivot = Vector2.one * .5f;
            stage.sizeDelta = new Vector2(Wide, High);
            scene.Set(stage);
            // The bars belong to the screen, not to the picture: whatever shape the window has, the words lie on dark.
            foreach (bool top in new[] { true, false })
            {
                var bar = Box(canvas.transform, top ? "Above" : "Below", new Color(.02f, .03f, .06f)).rectTransform;
                bar.anchorMin = new Vector2(0f, top ? 1f : 0f);
                bar.anchorMax = new Vector2(1f, top ? 1f : 0f);
                bar.pivot = new Vector2(.5f, top ? 1f : 0f);
                bar.sizeDelta = new Vector2(0f, top ? 74f : 132f);
                bar.anchoredPosition = Vector2.zero;
            }
            // The painted layers move freely between the pixels of the screen; letters are sharp only when they stand on whole ones.
            letters = Node(canvas.transform, "Letters");
            Stretch(letters);
            var sharp = letters.gameObject.AddComponent<Canvas>();
            sharp.overridePixelPerfect = sharp.pixelPerfect = true;
            foreach (var ink in scene.Inks) inks.Add(Write(ink.Words, ink.Size, ink.Color));
            band = Icon(letters, "Band", PearlLights.Band);
            band.preserveAspect = false;
            band.rectTransform.sizeDelta = new Vector2(1500f, 170f);
            title = Write("", 100, Cream);
            PixelUiInk.Shade(title);
            speaker = Low("Who", 84f, 34f, 24, Gold);
            words = Low("Words", 34f, 48f, 30, Cream);
            var skip = Label(letters, "Skip", "Esc  " + PearlWords.Skip, SmallText, CreamSoft, TextAnchor.MiddleRight);
            var rt = skip.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.one;
            rt.anchoredPosition = new Vector2(-34f, -20f);
            rt.sizeDelta = new Vector2(300f, 34f);
            Fit();
            scene.Play(0f);
        }

        // Letters are as sharp as the screen allows, so they do not lie on the stage but over it.
        private Text Write(string what, int size, Color color)
        {
            var text = Label(letters, "Ink", what, size, color, TextAnchor.MiddleCenter);
            text.rectTransform.sizeDelta = new Vector2(1500f, 130f);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            return text;
        }

        private void Letters()
        {
            float one = stage.localScale.x;
            for (int i = 0; i < inks.Count; i++)
            {
                var ink = scene.Inks[i];
                int n = Mathf.Clamp(Mathf.FloorToInt((age - ink.At) * ink.Speed), 0, ink.Words.Length);
                inks[i].text = SeaTalk.Written(ink.Words, n);
                inks[i].rectTransform.anchoredPosition = new Vector2(ink.X - Wide * .5f, High * .5f - ink.Y) * one;
            }
            var (from, to, words, y) = scene.Title;
            bool on = words != null && age > from && age < to;
            title.enabled = band.enabled = on;
            if (!on) return;
            if (title.text != words) title.text = words;
            float there = Mathf.Clamp01(Mathf.Min((age - from) / 1.2f, (to - age) / .8f));
            title.color = new Color(Cream.r, Cream.g, Cream.b, there);
            band.color = new Color(.03f, .08f, .18f, there * .86f);
            title.rectTransform.anchoredPosition = band.rectTransform.anchoredPosition = new Vector2(0f, High * .5f - y) * one;
        }

        private Text Low(string name, float y, float high, int size, Color color)
        {
            var text = Label(letters, name, "", size, color, TextAnchor.MiddleCenter);
            var rt = text.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.sizeDelta = new Vector2(1760f, high);
            return text;
        }

        private void Fit()
        {
            Vector2 room = ((RectTransform)stage.parent).rect.size;
            if (room.x > 0f) stage.localScale = Vector3.one * Mathf.Max(room.x / Wide, room.y / High);
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            age += dt;
            Fit();
            scene.Play(Mathf.Min(age, scene.Seconds));
            while (cue < scene.Cues.Count && scene.Cues[cue].At <= age)
            {
                if (shut < 0f) scene.Cues[cue].Does();
                cue++;
            }
            Tell(dt);
            Letters();
            if (shut >= 0f)
            {
                shut += dt;
                look.alpha = 1f - Mathf.Clamp01(shut / Fade);
                if (shut < Fade) return;
                var after = done;
                Close();
                after?.Invoke();
                return;
            }
            look.alpha = scene.Hard ? 1f : Mathf.Clamp01(age / Fade);
            if (age > .3f && Input.GetKeyDown(KeyCode.Escape)) Turn();
            else if (age >= scene.Seconds)
            {
                if (shut < 0f && scene.Id == PearlSeat.Rings) UI.TrophyBook.Did(72);
                Turn();
            }
        }

        private void Tell(float dt)
        {
            int now = -1;
            for (int i = 0; i < scene.Lines.Count; i++) if (age >= scene.Lines[i].From && age < scene.Lines[i].To) now = i;
            if (now != line)
            {
                line = now;
                typed = 0f;
                shown = 0;
                speaker.text = now < 0 ? "" : PearlWords.Name(scene.Lines[now].Who);
                words.text = "";
            }
            if (now < 0) return;
            string whole = scene.Lines[now].Words;
            if (shown >= whole.Length) return;
            typed += dt * 34f;
            int here = Mathf.Min(whole.Length, (int)typed);
            if (here <= shown) return;
            shown = here;
            words.text = SeaTalk.Written(whole, shown);
            float pitch = PearlWords.Voice(scene.Lines[now].Who);
            if (here % 2 == 0 && pitch > 0f) RetroTextBlip.Speak(voice, whole[here - 1], pitch);
        }

        private void OnDestroy()
        {
            Let();
            if (live == this) live = null;
        }
    }

    /// <summary>One told scene: what is on it, where that is at a moment, what is said, and what is heard.</summary>
    public abstract class PearlScene
    {
        public string Id { get; private set; }
        public abstract float Seconds { get; }
        /// <summary>It begins at once, because the picture before was dark already.</summary>
        public virtual bool Hard => false;
        public readonly List<(float From, float To, string Who, string Words)> Lines = new();
        public readonly List<(float At, Action Does)> Cues = new();
        /// <summary>Words that are written on something in the picture, by their middle.</summary>
        public readonly List<(float At, float Speed, float X, float Y, string Words, int Size, Color Color)> Inks = new();
        /// <summary>One large word over the whole of it.</summary>
        public (float From, float To, string Words, float Y) Title { get; protected set; }
        protected RectTransform Stage { get; private set; }

        public static readonly string[] All = { "song", "dive", "up", "gate", "eye", "page", "rise", "home", "lullaby", "loaf" };

        public static PearlScene Of(string id)
        {
            PearlScene scene = id switch
            {
                "song" => new SongScene(), "dive" => new DiveScene(), "down" => new StairScene(true), "up" => new StairScene(false), "gate" => new GateScene(), "eye" => new EyeScene(), "page" => new PageScene(),
                "rise" => new RiseScene(), "home" => new HomeScene(), "lullaby" => new LullabyScene(), "loaf" => new LoafScene(), _ => SeaTales.Of(id) ?? PearlSeat.Of(id) ?? Pawprint.PawScenes.Of(id),
            };
            if (scene != null) scene.Id = id;
            return scene;
        }

        public void Set(RectTransform stage)
        {
            Stage = stage;
            Lay();
            Cues.Sort((a, b) => a.At.CompareTo(b.At));
        }

        protected abstract void Lay();
        public abstract void Play(float t);

        // ---- what the scenes are made of ----

        protected void Say(float from, float to, string who, string words) => Lines.Add((from, to, who, words));
        protected void Piece(float at, string id) => Cues.Add((at, () => SoundHost.Piece(id)));
        protected void Noise(float at, string id, float loud = 1f, float pitch = 1f) => Cues.Add((at, () => SoundHost.Noise(id, loud, pitch)));

        /// <summary>A picture by its foot point, in dots from the upper left corner.</summary>
        protected Actor Put(string art, float x, float y, float size = 1f, Transform on = null) => new(Icon(on ? on : Stage, art, PearlArt.Get(art)), PearlArt.Frames(art), x, y, size);

        protected Actor Hero(string pose, float x, float y, float size = 1f, Transform on = null)
        {
            string id = WorldArtCatalog.Hero(HeroStatsAndRingsRules.ActiveId) + pose;
            var frames = WorldArt.Frames(id);
            var one = frames.Length > 0 ? frames : new[] { WorldArt.Get(id) };
            return new Actor(Icon(on ? on : Stage, "Hero", one[0]), one, x, y, size);
        }

        protected Actor Own(string name, Sprite[] frames, float x, float y, float size = 1f, Transform on = null) => new(Icon(on ? on : Stage, name, frames.Length > 0 ? frames[0] : null), frames, x, y, size);

        /// <summary>A soft light, added to what lies under it.</summary>
        protected Actor Glow(float x, float y, float size, Color tone, Transform on = null)
        {
            var one = new Actor(Icon(on ? on : Stage, "Glow", PearlLights.Pool), new[] { PearlLights.Pool }, x, y, size);
            one.Image.material = PearlLights.Added;
            one.Image.color = tone;
            return one;
        }

        /// <summary>A layer that comes to light from one place outwards.</summary>
        protected Actor Dawn(string art, float x, float y, Vector2 from)
        {
            var one = Put(art, x, y);
            if (PearlLights.Dawn is not { } dawn) return one;
            var part = one.Image.sprite.rect;
            var own = new Material(dawn);
            own.SetVector("_Area", new Vector4(part.x, part.y, part.width, part.height));
            own.SetVector("_From", from);
            own.SetFloat("_Reach", -60f);
            one.Image.material = own;
            return one;
        }

        /// <summary>How far the light has come in a layer made by <see cref="Dawn"/>, in dots.</summary>
        protected static void Reach(Actor layer, float dots)
        {
            if (layer.Image.material.HasProperty("_Reach")) layer.Image.material.SetFloat("_Reach", dots);
        }

        protected Image Cover(Color color)
        {
            var image = Box(Stage, "Cover", color);
            Stretch(image.rectTransform);
            image.raycastTarget = false;
            return image;
        }

        /// <summary>0 before, 1 after, softly in between.</summary>
        protected static float Soft(float t, float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, t));

        protected static float Wave(float t, float every, float from = 0f) => Mathf.Sin((t / every + from) * Mathf.PI * 2f);

        /// <summary>Bubbles that go up from below, always the same ones.</summary>
        protected sealed class Bubbles
        {
            private readonly List<(Actor One, float X, float Start, float Speed, float Sway)> all = new();

            public Bubbles(PearlScene scene, int count, float left, float right, int seed)
            {
                var dice = new Random(seed);
                for (int i = 0; i < count; i++) all.Add((scene.Put("s_bubble" + (i % 7 == 0 ? 3 : i % 3 == 0 ? 2 : i % 2), 0f, 0f), left + (right - left) * (float)dice.NextDouble(), (float)dice.NextDouble() * 420f, 26f + 34f * (float)dice.NextDouble(), 3f + 6f * (float)dice.NextDouble()));
            }

            public void Play(float t, float faster = 1f)
            {
                foreach (var (one, x, start, speed, sway) in all) one.At(x + Mathf.Sin(t * 1.4f + start) * sway, 390f - Mathf.Repeat(start + t * speed * faster, 430f));
            }
        }

        /// <summary>Small fish that cross the picture together.</summary>
        protected sealed class School
        {
            private readonly List<(Actor One, Vector2 Off, float Beat)> all = new();
            private readonly float from, speed, y;

            public School(PearlScene scene, int kind, int count, float y, float from, float speed, int seed)
            {
                (this.from, this.speed, this.y) = (from, speed, y);
                var dice = new Random(seed);
                for (int i = 0; i < count; i++) all.Add((scene.Put("s_fish" + kind, 0f, 0f), new Vector2((float)dice.NextDouble() * 90f, (float)dice.NextDouble() * 44f), (float)dice.NextDouble() * 6f));
            }

            public void Play(float t, float lift = 0f)
            {
                foreach (var (one, off, beat) in all)
                {
                    one.Flip = speed < 0f;
                    one.Frame(t * 7f + beat);
                    one.At(from + off.x + speed * t, y + lift + off.y + 5f * Mathf.Sin(t * 1.6f + beat + off.x * .04f));
                }
            }
        }
    }

    /// <summary>One picture on the stage. It lies on whole pixels of the screen, so it glides without a blur.</summary>
    public sealed class Actor
    {
        public readonly Image Image;
        private readonly Sprite[] frames;
        private float x, y;

        public bool Flip { get; set; }
        public float Size { get; set; }
        public float Turn { get; set; }
        public float Alpha { set => Image.color = new Color(Image.color.r, Image.color.g, Image.color.b, value); }
        public Color Tone { set => Image.color = value; }
        public Vector2 Spot => new(x, y);
        public bool Shown { set => Image.enabled = value && Image.sprite; }

        public Actor(Image image, Sprite[] frames, float x, float y, float size)
        {
            (Image, this.frames, Size) = (image, frames ?? Array.Empty<Sprite>(), size);
            Image.preserveAspect = false;
            At(x, y);
        }

        public Actor At(float px, float py)
        {
            (x, y) = (px, py);
            var sprite = Image.sprite;
            if (!sprite) return this;
            var rt = Image.rectTransform;
            float one = Dot(rt.parent);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
            rt.sizeDelta = sprite.rect.size * (WorldArt.PixelsPerUnit / sprite.pixelsPerUnit);
            rt.anchoredPosition = new Vector2(Mathf.Round(px * one) / one, -Mathf.Round(py * one) / one);
            rt.localScale = new Vector3(Flip ? -Size : Size, Size, 1f);
            rt.localRotation = Quaternion.Euler(0f, 0f, Turn);
            return this;
        }

        /// <summary>How many pixels of the screen a dot of the stage is, whichever way the canvas is shown.</summary>
        public static float Dot(Transform stage)
        {
            var canvas = stage.GetComponentInParent<Canvas>();
            var root = canvas ? canvas.rootCanvas : null;
            float all = root ? root.transform.lossyScale.x : 0f;
            return Mathf.Max(.01f, all > 0f ? stage.lossyScale.x / all * root.scaleFactor : stage.lossyScale.x);
        }

        public Actor Frame(float n)
        {
            if (frames.Length > 1) Image.sprite = frames[(int)Mathf.Repeat(n, frames.Length) % frames.Length];
            return this;
        }

        public Actor Show(Sprite sprite)
        {
            if (sprite) Image.sprite = sprite;
            return this;
        }
    }

    /// <summary>The soft pool of light and the material that adds it, for windows as for the world.</summary>
    public static class PearlLights
    {
        private const int Fine = 4;
        private static Sprite pool, shaft, ring, band;
        private static Material added, dawn;

        /// <summary>A pool of light 64 dots across. In clean steps, as every light of the game's painted scenes, and finer than a dot, for it is often drawn large.</summary>
        public static Sprite Pool => pool ? pool : pool = Paint("PearlPool", 64, 64, Fine, (x, y) =>
        {
            float d = Mathf.Clamp01(1f - new Vector2(x - 32f, y - 32f).magnitude / 32f);
            return Steps(d * d, 14f);
        });

        /// <summary>A shaft of light from above: bright at its upper end, gone at the lower.</summary>
        public static Sprite Shaft => shaft ? shaft : shaft = Paint("PearlShaft", 48, 240, 2, (x, y) =>
        {
            float across = Mathf.Clamp01(1f - Mathf.Abs(x - 24f) / 24f), along = Mathf.Clamp01(y / 239f);
            return Steps(Mathf.Min(across * 1.8f, 1f) * Mathf.Pow(along, .8f), 12f);
        });

        /// <summary>Dark all around and a hole in the middle, in steps: what is left when the lamps are out.</summary>
        public static Sprite Ring => ring ? ring : ring = Paint("PearlHush", 256, 256, Fine, (x, y) => Steps(Mathf.InverseLerp(12f, 34f, new Vector2(x - 128f, (y - 128f) * 1.12f).magnitude), 9f));

        /// <summary>A strip that is dark in the middle and gone at both ends, for words that lie on a picture.</summary>
        public static Sprite Band => band ? band : band = Paint("PearlBand", 160, 16, 1, (x, y) => Steps(Mathf.Clamp01((1f - Mathf.Abs(x - 80f) / 80f) * 1.7f) * Mathf.Clamp01((8f - Mathf.Abs(y - 8f)) / 3f), 10f));

        private static float Steps(float t, float many) => Mathf.Floor(t * many + .5f) / many;

        /// <summary>For pictures on the stage: added to what is under them.</summary>
        public static Material Added => added ? added : added = Make(UnityEngine.Rendering.BlendMode.One);

        /// <summary>For pictures on the stage that come to light bit by bit.</summary>
        public static Material Dawn => dawn ? dawn : dawn = Make(UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

        private static Material Make(UnityEngine.Rendering.BlendMode below)
        {
            var shader = Resources.Load<Shader>("PixelArt/PearlStage");
            if (!shader || !shader.isSupported) return null;
            var made = new Material(shader) { name = "PearlStage" };
            made.SetFloat("_Below", (float)below);
            return made;
        }

        // So many dots across and high, each of them divided into fine ones.
        private static Sprite Paint(string name, int across, int high, int fine, Func<float, float, float> alpha)
        {
            int w = across * fine, h = high * fine;
            var sheet = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = name };
            var dots = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++) dots[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha((x + .5f) / fine, (y + .5f) / fine)) * 255f));
            sheet.SetPixels32(dots);
            sheet.Apply(false, true);
            return Sprite.Create(sheet, new Rect(0, 0, w, h), name == "PearlShaft" ? new Vector2(.5f, 1f) : Vector2.one * .5f, WorldArt.PixelsPerUnit * fine, 0, SpriteMeshType.FullRect);
        }
    }
}
