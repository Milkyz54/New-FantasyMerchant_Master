using System;
using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// A nap beside somebody, and what they dream: half a minute each, and nothing in it can go wrong. The first time costs four tokens; whoever has slept
    /// there before sleeps for nothing.
    /// </summary>
    public sealed class PawNaps : PawPanel
    {
        public const int Naps = 6;
        private const float Zoom = 3f, Wide = 640f, High = 360f;
        /// <summary>How long after the beat a stroke still counts, and how long the beat is.</summary>
        public const float Every = 1.6f, Late = .38f;

        private int nap, step, count;
        private float age, at, wait, over = -1f;
        private RectTransform stage;
        private readonly List<Actor> things = new();
        private Text says, asks;
        private Image strip;
        private Transform numbers;
        private bool asked;

        private static PawLog Log => SeaSaveBridge.Now.Paw;

        public static bool Pay(PawLog log, int nap)
        {
            if ((log.naps & 1 << nap) != 0) return true;
            if (log.tokens < PawRules.NapPrice) return false;
            log.tokens -= PawRules.NapPrice;
            log.naps |= 1 << nap;
            return true;
        }

        public static void Begin(int nap)
        {
            if (!Pay(Log, nap)) return;
            var panel = Open<PawNaps>();
            panel.nap = nap;
            panel.Lay();
        }

        private Actor Thing(string id, float x, float y, float size = 1f)
        {
            var frames = PawArt.Frames(id);
            if (frames.Length == 0) frames = new[] { PawArt.Get(id) };
            var one = new Actor(Icon(stage, id, frames[0]), frames, x, y, size);
            things.Add(one);
            return one;
        }

        private void Lay()
        {
            Page = Node(Canvas.transform, "Nap");
            Stretch((RectTransform)Page);
            Stretch(Box(Page, "Dark", new Color(.05f, .05f, .12f)).rectTransform);
            stage = Node(Page, "Stage");
            stage.sizeDelta = new Vector2(Wide, High);
            stage.localScale = Vector3.one * Zoom;
            stage.gameObject.AddComponent<RectMask2D>();
            var sheet = Resources.Load<Texture2D>("PixelArt/Paw_Nap" + nap);
            if (sheet)
            {
                var back = Icon(stage, "Back", Sprite.Create(sheet, new Rect(0, 0, sheet.width, sheet.height), Vector2.one * .5f, 24f));
                back.preserveAspect = false;
                At(back, 0f, 0f, Wide, High);
            }
            switch (nap)
            {
                case 0: at = 470f; Thing("pu_lightkit", 190f, 300f); Thing("pu_bigbowl", at, 306f); break;
                case 1: Thing("pu_town", 320f, 150f); Thing("pu_rower", 320f, 330f); break;
                case 2: at = 120f; for (int i = 0; i < 3; i++) Thing("pu_knot", 170f + i * 150f, 150f + i % 2 * 40f); Thing("pu_needle", at, 160f); break;
                case 3: count = 5 + (int)(Time.unscaledTime * 7f) % 5; for (int i = 0; i < count; i++) Thing("pu_walkpost", 700f + i * 92f, 300f); break;
                case 4: at = 92f; Thing("pu_halfsal", 160f, 190f); Thing("pu_halfpepper", 480f, 190f); break;
                default: Thing("pu_stamping", 330f, 250f); break;
            }
            says = Label(Page, "Says", "", 34, Cream, TextAnchor.MiddleCenter);
            Low(says.rectTransform, 118f, 1500f, 70f);
            PixelUiInk.Shade(says);
            strip = PawSkin.Frame(Page, "Strip", "hud");
            strip.raycastTarget = false;
            asks = Label(Page, "Asks", "", 26, Cream, TextAnchor.MiddleCenter);
            Low(asks.rectTransform, 40f, 1500f, 60f);
            PixelUiInk.Shade(asks);
            string key = nap switch { 0 => "A", 1 or 2 => "E", 4 => "A / D", 5 => "W", _ => "" }, what = nap switch { 0 => PawWords.NapSlide, 1 => PawWords.NapRow, 2 => PawWords.NapKnot, 3 => PawWords.NapCount, 4 => PawWords.NapMatch, _ => PawWords.NapLook };
            asks.text = (key.Length > 0 ? ShortcutKeys.Labels(key) + "   " : "") + GameLanguage.Say(what) + "      " + GameLanguage.Say(PawWords.NapSkip);
            Low(strip.rectTransform, 40f, Mathf.Round((LanguageText.Wide(asks) + 80f) * .5f) * 2f, 60f);
            SoundHost.Noise("paw_purr", .5f, .8f);
            wait = 1.2f;
        }

        private static void Low(RectTransform rt, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private void End()
        {
            if (over >= 0f) return;
            over = 0f;
            says.text = PawWords.NapEnds[nap];
            asks.text = "";
            strip.enabled = false;
            SoundHost.Noise("paw_dew_truth", .5f, .8f);
        }

        /// <summary>For E, and for the tests.</summary>
        public void Press()
        {
            if (over >= 0f || wait > 0f) return;
            if (nap == 1)
            {
                bool on = Mathf.Repeat(age, Every) is < Late or > Every - Late;
                SoundHost.Noise(on ? "paw_oars" : "paw_water", .6f);
                if (on && ++count >= 3) End();
            }
            else if (nap == 2)
            {
                float knot = 170f + step * 150f;
                if (Mathf.Abs(at - knot) > 26f) { SoundHost.Noise("paw_dew_bounce", .4f); return; }
                things[step].Frame(1f);
                SoundHost.Noise("paw_bell_" + (step + 2), .5f);
                if (++step >= 3) End();
            }
        }

        /// <summary>How many posts there were, as one of three numbers.</summary>
        public void Answer(int number)
        {
            if (nap != 3 || over >= 0f) return;
            if (numbers) Destroy(numbers.gameObject);
            numbers = null;
            asked = false;
            if (number == count) { End(); return; }
            SoundHost.Noise("paw_dew_bounce", .5f);
            step = 0;
            age = 0f;                                              // they come by once more
        }

        protected override void Yes() => Press();
        protected override void No() => Close();

        private void Close()
        {
            Shut();
        }

        protected override void Step()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            wait -= dt;
            if (over >= 0f)
            {
                over += dt;
                if (nap == 0) things[1].At(at, 306f);
                if (nap == 5) stage.localScale = Vector3.one * (Zoom + over * .1f);
                if (over > 3.6f) Close();
                return;
            }
            age += dt;
            float side = ShortcutKeys.Axis("Horizontal", KeyCode.A, KeyCode.D, "left", "right"), up = ShortcutKeys.Axis("Vertical", KeyCode.S, KeyCode.W, "down", "up");
            switch (nap)
            {
                case 0:
                    at = Mathf.Clamp(at + side * 90f * dt, 262f, 560f);
                    things[1].At(at, 306f);
                    things[0].Frame(age * 1.6f);
                    if (at <= 266f) End();
                    break;
                case 1:
                    float beat = Mathf.Repeat(age, Every) / Every;
                    things[1].Frame(beat < .3f ? 1f : 0f).At(320f, 330f + Mathf.Round(Mathf.Sin(age * 2f) * 2f));
                    // With every stroke the town is farther away.
                    things[0].Size = Mathf.MoveTowards(things[0].Size, 1f - count * .25f, dt * .3f);
                    things[0].At(320f, 150f);
                    says.text = beat < .24f ? "•" : "";
                    break;
                case 2:
                    at = Mathf.Clamp(at + side * 130f * dt, 100f, 560f);
                    things[3].At(at, 150f + Mathf.Sin(age * 3f) * 4f);
                    break;
                case 3: Count(dt); break;
                case 4:
                    at = Mathf.Clamp(at + side * 60f * dt, -110f, 110f);
                    things[0].At(160f + 80f - at * .5f, 190f);
                    things[1].At(480f - 80f + at * .5f, 190f);
                    wait = Mathf.Abs(at) < 5f ? Mathf.Max(0f, wait) + dt * 2f : 0f;
                    if (wait > .5f) End();
                    break;
                default:
                    things[0].Frame(age * 1.2f);
                    if (age > 4f && up > .3f || age > 24f) End();
                    break;
            }
        }

        private void Count(float dt)
        {
            for (int i = 0; i < count; i++)
            {
                float x = 700f + i * 92f - age * 74f;
                things[i].Frame(age * 4f + i).At(x, 300f - Mathf.Abs(Mathf.Sin(age * 4f + i)) * 5f);
                if (i == step && x < 320f)
                {
                    step++;
                    SoundHost.Noise("paw_bell_" + (1 + i % 8), .6f);
                }
            }
            if (asked || 700f + (count - 1) * 92f - age * 74f > -40f) return;
            asked = true;
            numbers = Node(Page, "Numbers");
            int first = Mathf.Max(3, count - 1 - (int)(age * 10f) % 2);
            for (int i = 0; i < 3; i++)
            {
                int number = first + i;
                var button = Press(numbers, "N" + number, number.ToString(), Skin.Wood, 40);
                ((RectTransform)button.transform).anchoredPosition = new Vector2((i - 1) * 220f, -120f);
                ((RectTransform)button.transform).sizeDelta = new Vector2(190f, 90f);
                button.onClick.AddListener(() => Answer(number));
            }
        }
    }
}
