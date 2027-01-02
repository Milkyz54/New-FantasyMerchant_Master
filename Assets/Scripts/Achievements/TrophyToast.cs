using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Tells that a trophy has been earned: a walnut plaque that slides in at the right edge, between the purse and the weather, where the game has nothing of its
    /// own. A special one wears a crown and throws coins, and the last of all comes down in the middle with a golden rain. It catches no click and stops nothing;
    /// several wait for one another (<see cref="TrophyQueue"/>). Where the player wants less motion it only appears and goes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TrophyToast : MonoBehaviour
    {
        private const int OverlayCanvasSortingOrder = short.MaxValue - 3;                          // over every window, under the words at the mouse
        private const float SideGap = 8f, MiddleTop = 6f, ComeFor = .38f, GoFor = .30f;
        private static readonly Color Gilt = new(1f, .85f, .48f);

        private struct Flake
        {
            public Image Image;
            public string Picture;
            public int Frames;
            public Vector2 At, Going;
            public float Born, Lasts, Falls, Rate;
        }

        private readonly TrophyQueue queue = new();
        private readonly List<Flake> flakes = new();
        private Canvas rootCanvas;
        private CanvasGroup group;
        private RectTransform board, sky, behind;
        private Image rays, glint, art;
        private TrophyQueue.Notice notice;
        private Vector2 size;
        private float dot, age, shower;
        private bool up;

        public bool IsUp => up;
        public int Waiting => queue.Waiting;
        /// <summary>What is told now; only while <see cref="IsUp"/>.</summary>
        public TrophyQueue.Notice Now => notice;
        public Canvas Canvas => rootCanvas;
        public RectTransform Board => board;
        public int Flakes => flakes.Count;

        public static TrophyToast Make(Transform host)
        {
            var made = new GameObject("TrophyToast").AddComponent<TrophyToast>();
            if (host) made.transform.SetParent(host, false);
            return made;
        }

        private void Awake()
        {
            rootCanvas = PixelUi.Overlay(transform, "TrophyToastCanvas", OverlayCanvasSortingOrder);
            Destroy(rootCanvas.GetComponent<GraphicRaycaster>());                                   // nothing here is pressed
            group = rootCanvas.gameObject.AddComponent<CanvasGroup>();
            group.interactable = group.blocksRaycasts = false;
            rootCanvas.gameObject.SetActive(false);
        }

        /// <summary>This one has just been earned. Saying so twice tells it once.</summary>
        public bool Tell(int number) => queue.Add(number);

        /// <summary>Another save: nothing is waiting, nothing was told.</summary>
        public void Forget()
        {
            queue.Forget();
            Down();
        }

        // ---- how it is put together ----------------------------------------------------------------------------------------------------------

        private void Up(TrophyQueue.Notice next)
        {
            notice = next;
            up = true;
            age = shower = 0f;
            rootCanvas.gameObject.SetActive(true);
            Build();
            TrophySounds.Play(next.Show switch { TrophyShow.Last => TrophySounds.Last, TrophyShow.Loud => TrophySounds.Special, _ => TrophySounds.Earned });
            if (!TrophyInputs.Calm && next.Show == TrophyShow.Loud) Coins(10);
            Move(0f);
        }

        private void Down()
        {
            up = false;
            foreach (Flake one in flakes) if (one.Image) Destroy(one.Image.gameObject);
            flakes.Clear();
            rootCanvas.gameObject.SetActive(false);
        }

        private void Build()
        {
            for (int i = rootCanvas.transform.childCount - 1; i >= 0; i--) Destroy(rootCanvas.transform.GetChild(i).gameObject);
            flakes.Clear();
            bool last = notice.Show == TrophyShow.Last, loud = notice.Show == TrophyShow.Loud;
            string picture = last ? "board-last" : loud ? "board-loud" : "board-plain";
            Sprite sprite = TrophyPictures.Hall(picture);
            size = sprite ? sprite.rect.size : new Vector2(300f, 84f);
            dot = Dot();

            behind = PixelUi.Node(rootCanvas.transform, "Behind");
            PixelUi.Stretch(behind);
            board = PixelUi.Node(rootCanvas.transform, "Board");
            board.anchorMin = board.anchorMax = last ? new Vector2(.5f, 1f) : Vector2.one;
            board.pivot = last ? new Vector2(.5f, 1f) : Vector2.one;
            board.sizeDelta = size * dot;
            Picture(board, "Face", picture, 0f, 0f);
            RectTransform inside = At(PixelUi.Node(board, "Inside"), last ? 20f : 6f, last ? 46f : loud ? 22f : 6f, size.x - (last ? 40f : 12f), size.y - (last ? 58f : loud ? 28f : 12f));
            inside.gameObject.AddComponent<RectMask2D>();
            float artSize = last ? 128f : 64f, artX = last ? 22f : loud ? 16f : 10f, artY = last ? 30f : loud ? 10f : 4f;
            rays = loud || last ? Picture(inside, "Rays", last ? "royal-0" : "ray-0", 0f, 0f) : null;
            if (rays) At(rays, artX + artSize * .5f - rays.sprite.rect.width * .5f, artY + artSize * .5f - rays.sprite.rect.height * .5f, rays.sprite.rect.width, rays.sprite.rect.height);
            glint = Picture(inside, "Glint", "glint", -64f, 0f);                                     // under the words, so that they can be read all the time
            float textX = artX + artSize + (last ? 18f : 12f), textWide = size.x - (last ? 40f : 12f) - textX - (last ? 14f : 8f);
            if (notice.Together) Fan(inside, artX, artY, textWide, textX);
            else
            {
                art = PixelUi.Icon(inside, "Art", TrophyPictures.Trophy("on" + notice.First.Number));
                At(art, artX, artY, artSize, artSize);
                Words(inside, "Name", notice.First.Name, textX, last ? 40f : loud ? 20f : 15f, textWide, last ? 44f : 32f, last ? 20f : 15f, PixelUi.Cream);
                Words(inside, "Tale", notice.First.Tale, textX, last ? 90f : loud ? 53f : 48f, textWide, last ? 50f : 24f, 10f, PixelUi.CreamSoft, TextAnchor.UpperLeft);
            }

            string head = notice.Together ? notice.About.Count + " Trophies Earned!" : last ? "The Last Trophy!" : loud ? "A Special Trophy!" : "Trophy Earned!";
            if (last) Words(board, "Head", head, size.x * .5f - 116f, 20f, 232f, 26f, 20f, PixelUi.Cream, TextAnchor.MiddleCenter);
            else Words(inside, "Head", head, textX, loud ? 6f : 2f, textWide, 13f, 10f, Gilt);
            if (art)                                                                                // it grows from its middle
            {
                Vector2 half = art.rectTransform.sizeDelta * .5f;
                art.rectTransform.pivot = new Vector2(.5f, .5f);
                art.rectTransform.anchoredPosition += new Vector2(half.x, -half.y);
            }

            sky = PixelUi.Node(rootCanvas.transform, "Sky");
            PixelUi.Stretch(sky);
        }

        /// <summary>Several at once: the first few pictures half behind one another, and one line for all.</summary>
        private void Fan(RectTransform inside, float x, float y, float wide, float textX)
        {
            art = null;
            int shown = Mathf.Min(TrophyQueue.Shown, notice.About.Count);
            for (int i = shown - 1; i >= 0; i--)
            {
                Image one = PixelUi.Icon(inside, "Art" + i, TrophyPictures.Trophy("on" + notice.About[i].Number));
                At(one, textX + i * 34f, y + 22f, 32f, 32f);
                if (i == 0) At(art = PixelUi.Icon(inside, "Art", TrophyPictures.Trophy("group0")), x, y, 64f, 64f);
            }

            if (notice.About.Count > shown) Words(inside, "More", "+" + (notice.About.Count - shown), textX + shown * 34f, y + 22f, 40f, 32f, 15f, Gilt);
            Words(inside, "Tale", "They are all in your trophy hall.", textX, y + 57f, wide, 22f, 10f, PixelUi.CreamSoft, TextAnchor.UpperLeft);
        }

        /// <summary>
        /// In dots from the top. The purse, the small map and the row of buttons end 416 units under the edge and the weather begins 276 above the lower one; they
        /// and this stand on canvases of the same measure, so the place between them is the same in every window.
        /// </summary>
        private float SideTop => Mathf.Ceil(UnderTheButtons / dot);
        private const float UnderTheButtons = 424f;

        /// <summary>The dot of every other window, or a smaller one where the plaque would take more than three fifths of a narrow window.</summary>
        private float Dot()
        {
            float scale = Mathf.Max(.01f, rootCanvas.scaleFactor), wide = rootCanvas.pixelRect.width;
            return wide < 1f ? PixelUi.Dot(rootCanvas) : Mathf.Min(PixelUi.Dot(rootCanvas), wide / scale * .6f / size.x);
        }

        private RectTransform At(Component node, float x, float y, float w, float h) => PixelUi.At(node, x * dot, y * dot, w * dot, h * dot);

        private Image Picture(RectTransform on, string name, string picture, float x, float y)
        {
            Sprite sprite = TrophyPictures.Hall(picture);
            Image image = PixelUi.Icon(on, name, sprite);
            image.preserveAspect = false;
            Vector2 drawn = sprite ? sprite.rect.size : Vector2.zero;
            At(image, x, y, drawn.x, drawn.y);
            return image;
        }

        private void Words(RectTransform on, string name, string words, float x, float y, float w, float h, float letters, Color color, TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text text = PixelUi.Label(on, name, words, Mathf.RoundToInt(letters * dot), color, align);
            PixelUiInk.Shade(text);
            At(text, x, y, w, h);
        }

        // ---- the show ------------------------------------------------------------------------------------------------------------------------

        private void Update()
        {
            if (transform.parent && (PhaseUnlockPopup.IsVisible || ToastQueueManager.IsDisplaying))
            {
                if (up) rootCanvas.gameObject.SetActive(false);
                return;
            }
            if (up && !rootCanvas.gameObject.activeSelf) rootCanvas.gameObject.SetActive(true);
            if (!up && queue.Next(out TrophyQueue.Notice next)) Up(next);
            if (up) Move(Mathf.Min(.05f, Time.unscaledDeltaTime));
        }

        /// <summary>One step of the show. The tests turn it by hand.</summary>
        public void Move(float step)
        {
            if (!up) return;
            bool calm = TrophyInputs.Calm, last = notice.Show == TrophyShow.Last;
            age += step;
            if (age >= notice.Seconds)
            {
                Down();
                return;
            }

            if (!Mathf.Approximately(dot, Dot())) Build();
            float come = Mathf.Clamp01(age / ComeFor), go = Mathf.Clamp01((age - (notice.Seconds - GoFor)) / GoFor), away = calm ? 0f : Mathf.Pow(1f - come, 3f) + go * go;
            group.alpha = calm ? Mathf.Min(come, 1f - go) : 1f;
            float settle = calm || come < 1f ? 0f : Mathf.Sin(Mathf.Clamp01((age - ComeFor) / .22f) * Mathf.PI) * 4f;
            board.anchoredPosition = last
                ? new Vector2(0f, Mathf.Round(away * (size.y + MiddleTop) - MiddleTop - settle) * dot)
                : new Vector2(Mathf.Round(away * (size.x + SideGap) - SideGap + settle) * dot, -SideTop * dot);

            if (rays) rays.sprite = TrophyPictures.Hall((last ? "royal-" : "ray-") + (calm ? 0 : (int)(age * 5f) % 6));
            if (art)
            {
                float pop = calm ? 1f : Mathf.Clamp01((age - .22f) / .34f);
                art.rectTransform.localScale = Vector3.one * (pop >= 1f ? 1f : Mathf.Max(.02f, Mathf.Sin(pop * Mathf.PI * .62f) / Mathf.Sin(Mathf.PI * .62f)));
            }

            float glide = (age - .7f) / .6f;
            glint.enabled = !calm && glide is > 0f and < 1f;
            if (glint.enabled) glint.rectTransform.anchoredPosition = new Vector2(Mathf.Round(Mathf.Lerp(-64f, size.x, glide)) * dot, 0f);
            if (calm) return;
            if (last && age < notice.Seconds - 2.4f && (shower += step) >= .09f)
            {
                shower = 0f;
                Rain();
            }

            if (!last && age >= .5f && age - step < .5f) Sparks(notice.Show == TrophyShow.Plain ? 5 : 9);
            Fall(step);
        }

        // ---- coins, sparks and paper ---------------------------------------------------------------------------------------------------------

        private Vector2 Middle
        {
            get
            {
                Vector2 half = ((RectTransform)rootCanvas.transform).rect.size * .5f;
                return new Vector2(half.x / dot - SideGap - size.x + 54f, half.y / dot - SideTop - size.y * .5f);      // of the picture, from the middle of the screen
            }
        }

        private void Coins(int many)
        {
            for (int i = 0; i < many; i++)
            {
                float along = (i + Random.value * .6f) / many;                                       // they hop up behind the plaque, all along its upper edge
                Throw(behind, "coin-", 6, Middle + new Vector2(along * (size.x - 40f) - 34f, size.y * .5f - 26f), new Vector2((along - .5f) * 60f, Random.Range(150f, 195f)), .35f + i * .03f, 1.3f, 260f, 12f);
            }
        }

        private void Sparks(int many)
        {
            for (int i = 0; i < many; i++) Throw(sky, "spark-", 4, Middle + new Vector2(Random.Range(-36f, 36f), Random.Range(-34f, 34f)), Vector2.zero, i * .09f, .44f, 0f, 9f);
        }

        private void Rain()
        {
            Vector2 half = ((RectTransform)rootCanvas.transform).rect.size * .5f / dot;
            bool coin = Random.value < .34f;
            Throw(coin ? behind : sky, coin ? "coin-" : "paper-" + Random.Range(0, 6) + "-", coin ? 6 : 3, new Vector2(Random.Range(-half.x * .8f, half.x * .8f), half.y + 10f), new Vector2(Random.Range(-14f, 14f), Random.Range(-70f, -40f)), 0f, 5f, coin ? 60f : 8f, coin ? 11f : 5f);
        }

        private void Throw(RectTransform on, string picture, int frames, Vector2 from, Vector2 going, float wait, float lasts, float falls, float rate)
        {
            Image image = PixelUi.Icon(on, "Flake", TrophyPictures.Hall(picture + "0"));
            image.preserveAspect = false;
            RectTransform rt = image.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(.5f, .5f);
            rt.sizeDelta = image.sprite ? image.sprite.rect.size * dot : Vector2.zero;
            image.enabled = false;
            flakes.Add(new Flake { Image = image, Picture = picture, Frames = frames, At = from, Going = going, Born = age + wait, Lasts = lasts, Falls = falls, Rate = rate });
        }

        private void Fall(float step)
        {
            float floor = -((RectTransform)rootCanvas.transform).rect.height * .5f / dot - 12f;
            for (int i = flakes.Count - 1; i >= 0; i--)
            {
                Flake one = flakes[i];
                float since = age - one.Born;
                if (since < 0f) continue;
                if (!one.Image || since >= one.Lasts || one.At.y < floor)
                {
                    if (one.Image) Destroy(one.Image.gameObject);
                    flakes.RemoveAt(i);
                    continue;
                }

                one.Going.y -= one.Falls * step;
                one.At += one.Going * step;
                flakes[i] = one;
                int frame = (int)(since * one.Rate);
                one.Image.enabled = true;
                one.Image.sprite = TrophyPictures.Hall(one.Picture + (one.Frames == 4 ? Mathf.Min(3, frame) : frame % one.Frames));
                one.Image.rectTransform.anchoredPosition = new Vector2(Mathf.Round(one.At.x), Mathf.Round(one.At.y)) * dot;
                one.Image.color = new Color(1f, 1f, 1f, Mathf.Clamp01((one.Lasts - since) / .3f));
            }
        }
    }
}
