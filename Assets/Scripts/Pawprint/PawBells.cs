using System;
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
    /// The way over the water. Three times a bell is heard from the left, from straight ahead or from the right, and the boat goes where one says. Every bell is
    /// a sound from that side, rings on the water there, and words; there is no hurry, and E lets it ring again.
    /// </summary>
    public sealed class PawBells : PawPanel
    {
        private static readonly float[] Side = { -520f, 0f, 520f };
        private Action done;
        private RectTransform sea, boat;
        private readonly Image[] rings = new Image[3];
        private readonly Button[] ways = new Button[3];
        private Text heard, said, skip;
        private float since = 9f, wait, held, sway, leans;
        private bool over;

        private static PawLog Log => SeaSaveBridge.Now.Paw;

        public static void Play(Action done)
        {
            var panel = Open<PawBells>();
            panel.done = done;
            panel.Lay();
        }

        private void Lay()
        {
            Page = Node(Canvas.transform, "Crossing");
            Stretch((RectTransform)Page);
            Stretch(Box(Page, "Night", new Color(.10f, .11f, .24f)).rectTransform);
            sea = Node(Page, "Sea");
            sea.sizeDelta = new Vector2(1920f, 1080f);
            var picture = Resources.Load<Sprite>("PixelArt/Paw_Crossing");
            var texture = picture ? null : Resources.Load<Texture2D>("PixelArt/Paw_Crossing");
            if (texture) picture = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * .5f, 24f);
            var back = Icon(sea, "Picture", picture);
            back.preserveAspect = false;
            At(back, -60f, -34f, 2040f, 1148f);
            for (int i = 0; i < 3; i++)
            {
                rings[i] = Icon(sea, "Ring" + i, PawArt.Get("pp_ring"));
                rings[i].rectTransform.anchoredPosition = new Vector2(Side[i], 60f);
                rings[i].enabled = false;
            }
            boat = Node(sea, "Boat");
            boat.anchoredPosition = new Vector2(0f, -250f);
            var hull = PawArt.Get("pp_boatback");
            var body = Icon(boat, "Hull", hull);
            if (hull) body.rectTransform.sizeDelta = hull.rect.size * 5f;
            heard = Label(Page, "Heard", "", 40, Cream, TextAnchor.MiddleCenter);
            Mid(heard.rectTransform, 0f, 330f, 1400f, 70f);
            PixelUiInk.Shade(heard);
            said = Label(Page, "Said", PawWords.BellsTitle, 32, new Color(1f, .80f, .42f), TextAnchor.MiddleCenter);
            Mid(said.rectTransform, 0f, 410f, 1400f, 60f);
            PixelUiInk.Shade(said);
            string[] words = { PawWords.Left, PawWords.Ahead, PawWords.Right }, keys = { "A", "W", "D" };
            for (int i = 0; i < 3; i++)
            {
                int way = i;
                ways[i] = Press(Page, words[i], ShortcutKeys.Label(keys[i]) + "   " + GameLanguage.Say(words[i]), Skin.Wood, 30);
                Mid((RectTransform)ways[i].transform, (i - 1) * 360f, -400f, 330f, 78f);
                ways[i].onClick.AddListener(() => Go(way));
            }
            var again = Press(Page, "Again", ShortcutKeys.Label("E") + "   " + GameLanguage.Say(PawWords.Again), Skin.Plum, 26);
            Mid((RectTransform)again.transform, 0f, -484f, 480f, 62f);
            again.onClick.AddListener(Ring);
            skip = Label(Page, "Skip", string.Format(GameLanguage.Say(PawWords.HoldSkip), ShortcutKeys.Label("Space")), 24, CreamSoft, TextAnchor.MiddleRight);
            Mid(skip.rectTransform, 600f, 484f, 620f, 40f);
            skip.enabled = Log.MaySkip;
            wait = 1f;
        }

        private static void Mid(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
        }

        /// <summary>The bell once more, from the same side.</summary>
        public void Ring()
        {
            if (over || !Log.Listening) return;
            int way = Log.bellDirection;
            since = 0f;
            heard.text = PawWords.Bell(way);
            SoundHost.Noise("paw_bell_" + (1 + (Log.crossingsDone * 3 + Log.bellRound) % 8), .9f, 1f, (way - 1) * .85f);
        }

        /// <summary>The boat goes to the left (0), straight on (1) or to the right (2).</summary>
        public void Go(int way)
        {
            if (over || wait > 0f || !Log.Listening) return;
            var answer = Log.Answer(way, SeaSaveBridge.Now.seed);
            leans = way - 1;
            SoundHost.Noise("paw_oars", .6f);
            heard.text = "";
            said.text = answer switch { BellAnswer.Wrong => PawWords.Told("oar_wrong"), BellAnswer.OarPicks => PawWords.Told("oar_picks"), _ => Log.bellRound + " / " + PawRules.Rounds };
            wait = answer == BellAnswer.Right ? 1.4f : 2.2f;
            if (!Log.Listening) over = true;
        }

        protected override void Yes() => Ring();
        protected override void No() { }                             // one does not get out in the middle of a lake

        protected override void Step()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            sway += dt;
            since += dt;
            leans = Mathf.MoveTowards(leans, 0f, dt * .5f);
            boat.anchoredPosition = new Vector2(leans * 160f, -250f + Mathf.Round(Mathf.Sin(sway * 1.4f) * 4f));
            boat.localRotation = Quaternion.Euler(0f, 0f, -leans * 5f);
            int from = Log.bellDirection;
            for (int i = 0; i < 3; i++)
            {
                rings[i].enabled = i == from && since < 2.2f && !over;
                float k = Mathf.Repeat(since, .74f) / .74f;
                rings[i].rectTransform.sizeDelta = new Vector2(420f, 150f) * (.35f + .65f * k);
                rings[i].color = new Color(1f, .86f, .56f, (1f - k) * .9f);
            }
            if (wait > 0f)
            {
                if ((wait -= dt) > 0f) return;
                if (over) { Finish(); return; }
                Ring();
            }
            if (ShortcutKeys.Down(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) Go(0);
            else if (ShortcutKeys.Down(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) Go(1);
            else if (ShortcutKeys.Down(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) Go(2);
            held = Log.MaySkip && Input.GetKey(ShortcutKeys.For(KeyCode.Space)) ? held + dt : 0f;
            if (held < .8f) return;
            Log.Skip();
            Finish();
        }

        private void Finish()
        {
            var go = done;
            done = null;
            Shut();
            go?.Invoke();
        }
    }
}
