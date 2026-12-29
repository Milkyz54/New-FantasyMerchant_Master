using FantasyMerchant.Hero;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// One of the six special ones: it leaps out of the water into a bubble before a turning sunburst, and whoever caught it is beside
    /// themselves. The first of a kind gets the whole scene, a later one a short one. The clock stands still for it.
    /// </summary>
    [DefaultExecutionOrder(510)]
    public sealed class SeaCatchScene : MonoBehaviour
    {
        private const int Order = 30592, Wide = 480, High = 270;
        private const float Leap = .75f, Short = 2.6f;
        private static SeaCatchScene live;

        private SeaFish fish;
        private int size;
        private bool first, record, words, show;
        private float age, shut = -1f;
        private CanvasGroup look;
        private RectTransform stage, prize, title;
        private Image burst, splash, bubble;
        private RawImage hero;
        private Text go, wake;
        private CanvasGroup card;
        private Sprite[] rays, drops, skins;
        private Texture2D awake, glad;
        private Rect awakePart, gladPart;

        public static bool IsOpen => live;

        public static void Show(SeaFish fish, int size, bool first, bool record)
        {
            Close();
            live = new GameObject("SeaCatchScene").AddComponent<SeaCatchScene>();
            (live.fish, live.size, live.first, live.record) = (fish, size, first, record);
            MenuPause.Hold();
            live.Lay();
        }

        private static Sprite[] Reel(string id, int n)
        {
            var reel = new Sprite[n];
            for (int i = 0; i < n; i++) reel[i] = SeaArt.Get(id + "-" + i);
            return reel;
        }

        private void Lay()
        {
            rays = Reel("joy_rays", 6);
            drops = Reel("joy_splash", 8);
            skins = Reel("joy_bubble", 2);
            var canvas = Overlay(transform, "Joy", Order);
            look = canvas.gameObject.AddComponent<CanvasGroup>();
            look.alpha = 0f;
            Stretch(Box(canvas.transform, "Night", new Color(.98f, .80f, .50f)).rectTransform);
            stage = Node(canvas.transform, "Stage");
            stage.anchorMin = stage.anchorMax = stage.pivot = Vector2.one * .5f;
            stage.sizeDelta = new Vector2(Wide, High);
            burst = Put(stage, "Rays", rays[0], Wide * .5f, High * .5f);
            splash = Put(stage, "Splash", drops[0], 240f, 200f);
            prize = Node(stage, "Prize");
            prize.anchorMin = prize.anchorMax = new Vector2(0f, 1f);
            bubble = Put(prize, "Bubble", skins[0], 0f, 0f);
            Put(prize, "Fish", SeaArt.Get("big_" + fish.Art), 0f, 0f);
            string who = HeroStatsAndRingsRules.ActiveId;
            (awake, awakePart) = HeroPortrait.Get(who);
            (glad, gladPart) = HeroPortrait.Get(who, true);
            hero = Node(stage, "Hero").gameObject.AddComponent<RawImage>();
            hero.raycastTarget = false;
            hero.enabled = awake;
            At(hero, 0f, 0f, HeroPortrait.Width, HeroPortrait.Height);

            // The words, on paper, once the fish hangs still.
            title = Node(canvas.transform, "Title");
            title.anchorMin = title.anchorMax = new Vector2(.5f, 1f);
            title.sizeDelta = new Vector2(660f, 92f);
            var sign = Frame(title, "Sign", Skin.Plum);       // a sign of its own: bare letters would lie across the rim of the bubble
            Stretch(sign.rectTransform);
            var head = Label(title, "Words", SeaWords.Special, 48, Cream, TextAnchor.MiddleCenter);
            Stretch(head.rectTransform);
            PixelUiInk.Shade(head);
            var paper = Frame(canvas.transform, "Card", Skin.Window);
            card = paper.gameObject.AddComponent<CanvasGroup>();
            var rt = paper.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, 0f);
            rt.anchoredPosition = new Vector2(150f, 36f);
            rt.sizeDelta = new Vector2(980f, 254f);
            At(Label(paper.transform, "Name", fish.Name, TitleText, Ink), 44f, 22f, 640f, 50f);
            At(Label(paper.transform, "About", fish.About, 26, InkSoft), 44f, 76f, 892f, 40f);
            At(Label(paper.transform, "Size", string.Format(SeaWords.Long, size) + (record && !first ? "   " + SeaWords.Record : ""), 24, InkGold), 44f, 122f, 480f, 36f);
            At(Label(paper.transform, "Price", string.Format(SeaWords.Pays, fish.Price), 24, InkGold, TextAnchor.MiddleRight), 540f, 122f, 396f, 36f);
            At(Label(paper.transform, "Book", string.Format(SeaWords.BookCount, SeaSaveBridge.Now.Fish.Known, SeaFish.Kinds) + (first ? "   " + SeaWords.New : ""), 24, first ? InkGreen : InkSoft), 44f, 160f, 892f, 36f);
            go = Label(paper.transform, "Go", ShortcutKeys.Label("E") + "  " + SeaWords.GoOn, 24, InkSoft, TextAnchor.MiddleRight);
            At(go, 500f, 200f, 436f, 36f);
            // There is somebody aboard one can show it to. He does not open his eyes for it.
            wake = Label(paper.transform, "Wake", ShortcutKeys.Label("F") + "  " + SeaWords.ShowWake, 24, InkSoft);
            At(wake, 44f, 200f, 436f, 36f);
            Fit();
            Move(0f);
            SoundHost.Noise("splash", .9f, 1.1f);
            SoundHost.Piece("joy_catch");
        }

        private static Image Put(RectTransform parent, string name, Sprite sprite, float x, float y)
        {
            var image = Icon(parent, name, sprite);
            image.preserveAspect = false;
            var rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = parent.name == "Stage" ? new Vector2(0f, 1f) : Vector2.one * .5f;
            rt.pivot = Vector2.one * .5f;
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = sprite ? sprite.rect.size : Vector2.zero;
            return image;
        }

        private void Fit()
        {
            Vector2 room = ((RectTransform)stage.parent).rect.size;
            if (room.x > 0f) stage.localScale = Vector3.one * Mathf.Max(room.x / Wide, room.y / High);
        }

        private void Move(float t)
        {
            burst.sprite = rays[(int)(age * 7f) % rays.Length];
            int drop = (int)((t - .10f) / .09f);
            splash.enabled = drop >= 0 && drop < drops.Length && drops[Mathf.Clamp(drop, 0, drops.Length - 1)];
            if (splash.enabled)
            {
                var now = drops[drop];
                splash.sprite = now;
                splash.rectTransform.sizeDelta = now.rect.size;
                splash.rectTransform.anchoredPosition = new Vector2(262f, -(High + 6f - now.rect.height * .5f));
            }
            // Out of the water, a little too high, and then it hangs and sways.
            float up = Mathf.Clamp01(t / Leap), over = up - 1f;
            float rise = 1f + 2.2f * over * over * over + 1.2f * over * over;
            float sway = up < 1f ? 0f : Mathf.Round(Mathf.Sin((t - Leap) * 2.4f) * 3f);
            prize.anchoredPosition = new Vector2(262f, -Mathf.Round(Mathf.Lerp(High + 80f, 92f, rise) + sway));
            bubble.enabled = t > .45f;
            float grown = Mathf.Clamp01((t - .45f) / .25f);
            bubble.rectTransform.localScale = Vector3.one * Mathf.Lerp(.3f, 1f, grown);
            bubble.sprite = skins[(int)(age * 2.5f) % skins.Length];
            // The hero comes up beside it and cannot keep still.
            float comes = Mathf.SmoothStep(0f, 1f, (t - .35f) / .4f), hop = t > .8f ? Mathf.Abs(Mathf.Sin((t - .8f) * 5.2f)) * 5f * Mathf.Clamp01(3.4f - t) : 0f;
            bool happy = t > .8f && (t < 3.2f || age % 4f > 3.8f);
            hero.texture = happy ? glad : awake;
            hero.uvRect = happy ? gladPart : awakePart;
            At(hero, -4f, Mathf.Round(Mathf.Lerp(High + 4f, High - HeroPortrait.Height + 8f, comes) - hop), HeroPortrait.Width, HeroPortrait.Height);
            float drops_ = Mathf.Clamp01((t - .7f) / .35f), back = drops_ - 1f;
            title.anchoredPosition = new Vector2(0f, Mathf.Lerp(70f, -66f, 1f + 2.4f * back * back * back + 1.4f * back * back));
            card.alpha = Mathf.Clamp01((t - 1.05f) / .3f);
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            age += dt;
            Fit();
            Move(age);
            if (shut >= 0f)
            {
                shut += dt;
                look.alpha = 1f - Mathf.Clamp01(shut / .3f);
                if (shut < .3f) return;
                var said = new System.Collections.Generic.List<(string, string)>();
                if (first && words || show) said.Add((SeaWords.You, SeaWords.HoldUp));
                if (first && words) said.Add((SeaWords.Wake, SeaWords.WellDone));
                if (show) said.Add((SeaWords.Wake, SeaWords.Shown(fish.Art)));
                Close();
                if (said.Count > 0) SeaTalk.Play(null, said.ToArray());
                return;
            }
            look.alpha = Mathf.Clamp01(age / .22f);
            go.enabled = age > 1.4f && age % 1.2f < .8f;
            wake.enabled = age > 1.4f;
            if (age < .5f) return;
            if (ShortcutKeys.Down(KeyCode.F))
            {
                Show();
                return;
            }
            if (SeaTalk.Pressed || Input.GetKeyDown(KeyCode.Escape) || !first && age > Short + 1.4f) Turn();
        }

        /// <summary>The first press brings everything to its place, the next one goes back to the boat.</summary>
        public static void Turn()
        {
            if (!live || live.shut >= 0f) return;
            if (live.age < 1.4f && live.first)
            {
                live.age = 1.4f;
                return;
            }
            live.words = SeaSaveBridge.Now.Fish.joys++ == 0;
            live.shut = 0f;
        }

        /// <summary>Under the captain's nose with it, instead of straight back to the rail.</summary>
        public static void Show()
        {
            if (!live || live.shut >= 0f) return;
            live.age = Mathf.Max(live.age, 1.4f);
            live.show = true;
            Turn();
        }

        public static void Close()
        {
            if (!live) return;
            var scene = live;
            live = null;
            MenuPause.Release();
            Destroy(scene.gameObject);
        }

        private void OnDestroy()
        {
            if (live != this) return;
            live = null;
            MenuPause.Release();
        }
    }

    /// <summary>Every other catch: a small card at the edge of the picture that goes by itself.</summary>
    public sealed class SeaCatchCard : MonoBehaviour
    {
        private const int Order = 30480;
        private const float Stays = 3.4f, New = 5f;
        private static SeaCatchCard live;
        private RectTransform card;
        private float age, until;

        public static bool IsOpen => live;

        /// <summary>What it says, for tests.</summary>
        public static string Words { get; private set; }

        public static void Show(SeaFish fish, int size, bool first, bool record)
        {
            Close();
            live = new GameObject("SeaCatchCard").AddComponent<SeaCatchCard>();
            live.Lay(fish, size, first, record);
        }

        /// <summary>What some of them have to say besides: tomorrow's weather, an old story, a letter that never arrived.</summary>
        public static string Tells(SeaFish fish, SeaLog log) => fish.Art switch
        {
            "oarfish" => string.Format(SeaWords.Tomorrow, SeaWords.SkyName(SeaForecast.Tomorrow)),
            "uncle" => SeaWords.Uncle[(log.Fish.Times(fish) - 1 + SeaWords.Uncle.Length) % SeaWords.Uncle.Length],
            "isopod" when log.Fish.letters > 0 => SeaWords.Letters[Mathf.Min(log.Fish.letters, SeaWords.Letters.Length) - 1],
            _ => null,
        };

        private void Lay(SeaFish fish, int size, bool first, bool record)
        {
            string more = Tells(fish, SeaSaveBridge.Now);
            until = (first ? New : Stays) + (more != null ? 3f : 0f);
            Words = more ?? fish.About;
            var canvas = Overlay(transform, "Catch", Order);
            canvas.GetComponent<GraphicRaycaster>().enabled = false;
            var paper = Frame(canvas.transform, "Card", Skin.Window);
            card = paper.rectTransform;
            card.anchorMin = card.anchorMax = card.pivot = new Vector2(.5f, 0f);
            float high = more != null ? 224f : 186f;
            card.sizeDelta = new Vector2(860f, high);
            var frame = Frame(paper.transform, "Frame", Skin.Slot);
            At(frame, 26f, 24f, 212f, 138f);
            var picture = Icon(frame.transform, "Picture", SeaArt.Get("sea_" + fish.Art));
            Stretch(picture.rectTransform, 10f, 5f, 10f, 5f);
            At(Label(paper.transform, "Name", fish.Name, HeadText, Ink), 262f, 20f, 400f, 40f);
            if (first) At(Label(paper.transform, "New", SeaWords.New, SmallText + 2, InkGreen, TextAnchor.MiddleRight), 560f, 22f, 270f, 36f);
            At(Label(paper.transform, "About", fish.About, 22, InkSoft, TextAnchor.UpperLeft), 262f, 62f, 570f, 58f);
            string foot = fish.Tier == SeaTier.Trash ? SeaWords.Litter : string.Format(SeaWords.Long, size) + (record && !first ? "  " + SeaWords.Record : "");
            At(Label(paper.transform, "Size", foot, 22, InkGold), 262f, 126f, 330f, 34f);
            if (fish.Price > 0) At(Label(paper.transform, "Price", string.Format(SeaWords.Pays, fish.Price), 22, InkGold, TextAnchor.MiddleRight), 560f, 126f, 270f, 34f);
            if (more != null) At(Label(paper.transform, "More", more, 22, InkSoft, TextAnchor.MiddleCenter), 30f, 168f, 800f, 40f);
            Place();
        }

        private void Place()
        {
            float comes = Mathf.Clamp01(age / .25f), goes = Mathf.Clamp01((age - until) / .25f);
            card.anchoredPosition = new Vector2(0f, Mathf.Lerp(-240f, SeaHud.Low, Mathf.SmoothStep(0f, 1f, comes - goes)));
        }

        private void Update()
        {
            age += Mathf.Min(Time.unscaledDeltaTime, .05f);
            Place();
            if (age > until + .3f || FishingBusy && age > 1f) Close();
        }

        private static bool FishingBusy => Fishing.FishingLakePlaySession.IsActive;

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
