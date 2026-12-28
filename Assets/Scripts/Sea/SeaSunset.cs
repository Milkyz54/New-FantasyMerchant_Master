using System;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The sun going down, seen over the rail with the hero's back to us and a gull called Interest beside them. The hours go on, so the
    /// sun sinks as the evening does, for as long as one cares to look.
    /// </summary>
    public sealed class SeaSunset : MonoBehaviour
    {
        private const int Order = 30590, Wide = 480, High = 270;
        private const float Fade = .7f, SeaFps = 5f, WordsAfter = 3.2f;
        private static SeaSunset live;

        private CanvasGroup look;
        private RectTransform stage;
        private Image sky, sun, veil, water, gull, hero, rail;
        private Text words, key;
        private Sprite[] waves, birds;
        private float age, until, shut = -1f, typed, fade = Fade;
        private bool keep;
        private Action done;

        public static bool IsOpen => live;
        /// <summary>It closes by itself unless one wants to stay.</summary>
        public static bool Stays => live && live.keep;

        /// <param name="seconds">How long it plays by itself, from the first glimpse to the last; 0 stays until one turns away.</param>
        public static void Show(float seconds, Action done)
        {
            if (live) return;
            live = new GameObject("SeaSunset").AddComponent<SeaSunset>();
            (live.until, live.keep, live.done) = (seconds, seconds <= 0f, done);
            if (live.Brief) live.fade = .35f;
            live.Lay();
        }

        // Once a day after the first time, for whoever has seen it.
        private bool Brief => until > 0f && until < 4f;

        private void Lay()
        {
            var canvas = Overlay(transform, "Sunset", Order);
            look = canvas.gameObject.AddComponent<CanvasGroup>();
            look.alpha = 0f;
            Stretch(Box(canvas.transform, "Night", new Color(.10f, .06f, .16f)).rectTransform);
            stage = Node(canvas.transform, "Stage");
            stage.anchorMin = stage.anchorMax = stage.pivot = new Vector2(.5f, 0f);         // a very wide window takes from the sky, not from the deck
            stage.sizeDelta = new Vector2(Wide, High);
            sky = Put("Sky", SeaArt.Get("sunset_sky"), 0f, 0f);
            sun = Put("Sun", SeaArt.Get("sunset_sun"), 0f, 0f);
            veil = Put("Veil", SeaArt.Get("sunset_veil"), 0f, 0f);
            Stand(veil, 0f, 74f, 1f);
            waves = new[] { SeaArt.Get("sunset_sea-0"), SeaArt.Get("sunset_sea-1"), SeaArt.Get("sunset_sea-2"), SeaArt.Get("sunset_sea-3") };
            water = Put("Sea", waves[0], 0f, 128f);
            rail = Put("Rail", SeaArt.Get("sunset_rail"), 0f, 196f);
            birds = WorldArt.Frames("gullstand");
            gull = Put("Interest", birds.Length > 0 ? birds[0] : null, 0f, 0f);
            Stand(gull, 322f, 198f, 1f);
            // The heroes are drawn twice as large for this; one who is not yet, stands there in large dots.
            var near = SeaArt.Get("sunset_" + HeroStatsAndRingsRules.ActiveId);
            hero = Put("Hero", near ? near : WorldArt.Get(WorldArtCatalog.Hero(HeroStatsAndRingsRules.ActiveId) + "_back-0"), 0f, 0f);
            Stand(hero, 196f, 256f, near ? 1f : 2f);
            words = Label(canvas.transform, "Words", "", 28, Cream, TextAnchor.MiddleCenter);
            Low(words, 78f, 46f);
            PixelUiInk.Shade(words);
            key = Label(canvas.transform, "Key", "", SmallText, CreamSoft, TextAnchor.MiddleCenter);
            Low(key, 34f, 30f);
            PixelUiInk.Shade(key);
            Offer();
            Fit();
        }

        private void Offer() => key.text = ShortcutKeys.Label("E") + "  " + (keep ? SeaWords.Back : SeaWords.KeepWatching);

        private Image Put(string name, Sprite sprite, float x, float y)
        {
            var image = Icon(stage, name, sprite);
            image.preserveAspect = false;
            At(image, x, y, sprite ? sprite.rect.width : 0f, sprite ? sprite.rect.height : 0f);
            return image;
        }

        // By the feet, as pictures in the world stand.
        private static void Stand(Image image, float x, float y, float size)
        {
            if (!image.sprite) return;
            var part = image.sprite.rect;
            At(image, x - image.sprite.pivot.x * size, y - (part.height - image.sprite.pivot.y) * size, part.width * size, part.height * size);
        }

        private static void Low(Text text, float y, float high)
        {
            var rt = text.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, 0f);
            rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.sizeDelta = new Vector2(1500f, high);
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
            float low = Mathf.InverseLerp(SeaRules.SunsetFrom, SeaRules.SunsetUntil, SeaNow.Hour);
            // From well above the water to half a disc, and a little further while one looks.
            Stand(sun, 240f, Mathf.Round(Mathf.Lerp(73f, 129f, low) + Mathf.Min(age, 24f) * .35f), 1f);
            var dusk = Color.Lerp(Color.white, new Color(.70f, .52f, .72f), low * low);
            sky.color = water.color = veil.color = dusk;
            rail.color = Color.Lerp(Color.white, new Color(.66f, .52f, .66f), low);
            hero.color = gull.color = Color.Lerp(new Color(1f, .90f, .84f), new Color(.66f, .54f, .72f), low);
            water.sprite = waves[(int)(age * SeaFps) % waves.Length];
            if (birds.Length > 0) gull.sprite = birds[age % 4.6f > 4.1f ? birds.Length - 1 : 0];
            gull.rectTransform.localScale = new Vector3(age > WordsAfter + 1.6f ? -1f : 1f, 1f, 1f);  // then at your lunch
            Tell(dt);
            if (shut >= 0f)
            {
                shut += dt;
                look.alpha = 1f - Mathf.Clamp01(shut / fade);
                if (shut < fade) return;
                var after = done;
                Close();
                after?.Invoke();
                return;
            }
            look.alpha = Mathf.Clamp01(age / fade);
            if (age < .3f) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Turn();
            else if (ShortcutKeys.Down(KeyCode.E)) Press();
            else if (!keep && age >= until - fade) Turn();
        }

        private void Tell(float dt)
        {
            if (age < (Brief ? .2f : WordsAfter)) return;
            typed += dt * (Brief ? 90f : 30f);
            words.text = SeaWords.Interest.Substring(0, Mathf.Min(SeaWords.Interest.Length, (int)typed));
        }

        /// <summary>E stays when it would have ended by itself, and turns away when one stayed.</summary>
        public static void Press()
        {
            if (!live) return;
            if (live.keep) Turn();
            else
            {
                live.keep = true;
                live.Offer();
            }
        }

        public static void Turn()
        {
            if (live && live.shut < 0f) live.shut = 0f;
        }

        public static void Close()
        {
            if (live) Destroy(live.gameObject);
            live = null;
        }

        private void OnDestroy()
        {
            if (live == this) live = null;
        }
    }
}
