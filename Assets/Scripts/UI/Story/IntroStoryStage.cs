using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Shows one page of moving pictures over the whole screen: clouds drift, hills pass, birds fly and dust hangs in the light. Runs on
    /// unscaled time, so the game behind it can stand still. It takes no clicks.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class IntroStoryStage : MonoBehaviour
    {
        private const int Specks = 26;
        private const float HeroStroll = .24f;

        private sealed class Piece { public StoryLayer layer; public RawImage raw; public Image hero; public Texture2D[] frames; }

        private readonly List<Piece> pieces = new();
        private readonly List<(Image dot, Vector2 at, Vector2 drift, float phase)> dust = new();
        private readonly List<(Image leaf, Vector2 at, float fall, float phase)> petals = new();
        private RectTransform scene;
        private CanvasGroup group;
        private StoryPage page;
        private float age;

        public StoryPage Page => page;
        public float Age => age;

        /// <summary>Moves the layers of kind Actor: (name, picture, seconds since the page opened).</summary>
        public System.Action<string, RawImage, float> Direct;

        public float Alpha { get => group.alpha; set => group.alpha = value; }

        public static IntroStoryStage Create(Transform parent, int order)
        {
            var go = new GameObject("StoryStage", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(IntroStoryRules.StageWidth, IntroStoryRules.StageHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Shrink;                    // fills any screen, cutting a little off the longer side
            go.AddComponent<PixelUiKeep>();
            var stage = go.AddComponent<IntroStoryStage>();
            var back = new GameObject("Dark", typeof(RectTransform)).AddComponent<Image>();
            back.transform.SetParent(go.transform, false);
            back.color = Color.black;
            back.raycastTarget = false;
            Fill(back.rectTransform);
            stage.scene = (RectTransform)new GameObject("Scene", typeof(RectTransform)).transform;
            stage.scene.SetParent(go.transform, false);
            stage.scene.anchorMin = stage.scene.anchorMax = stage.scene.pivot = new Vector2(.5f, .5f);
            stage.scene.sizeDelta = new Vector2(IntroStoryRules.StageWidth, IntroStoryRules.StageHeight);
            stage.group = stage.scene.gameObject.AddComponent<CanvasGroup>();
            stage.group.blocksRaycasts = false;
            return stage;
        }

        private static void Fill(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public void Show(StoryPage next)
        {
            page = next;
            age = 0f;
            pieces.Clear();
            dust.Clear();
            petals.Clear();
            for (int i = scene.childCount - 1; i >= 0; i--) Destroy(scene.GetChild(i).gameObject);
            if (page == null) return;
            foreach (StoryLayer layer in page.Layers)
            {
                var node = (RectTransform)new GameObject(layer.Picture, typeof(RectTransform)).transform;
                node.SetParent(scene, false);
                node.anchorMin = node.anchorMax = new Vector2(0f, 1f);
                node.pivot = new Vector2(0f, 1f);
                var piece = new Piece { layer = layer };
                if (layer.Kind == StoryLayer.Move.Hero)
                {
                    piece.hero = node.gameObject.AddComponent<Image>();
                    piece.hero.raycastTarget = false;
                    node.pivot = new Vector2(.5f, 0f);
                }
                else
                {
                    piece.frames = layer.Kind == StoryLayer.Move.Actor ? System.Array.Empty<Texture2D>() : Load(layer.Picture);
                    piece.raw = node.gameObject.AddComponent<RawImage>();
                    piece.raw.raycastTarget = false;
                    piece.raw.enabled = piece.frames.Length > 0;
                }
                pieces.Add(piece);
            }
            var dice = new System.Random(5);
            float Next(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());
            for (int i = 0; i < Specks; i++)
            {
                var dot = new GameObject("Speck", typeof(RectTransform)).AddComponent<Image>();
                dot.transform.SetParent(scene, false);
                dot.raycastTarget = false;
                dot.rectTransform.anchorMin = dot.rectTransform.anchorMax = dot.rectTransform.pivot = new Vector2(0f, 1f);
                dot.rectTransform.sizeDelta = Vector2.one * (i % 4 == 0 ? 2f : 1f);
                dust.Add((dot, new Vector2(Next(0f, IntroStoryRules.StageWidth), Next(0f, IntroStoryRules.StageHeight)), new Vector2(Next(-7f, 3f), page.Rise * Next(.5f, 1.4f)), Next(0f, 6f)));
            }
            for (int i = 0; page.Petals is { Length: > 0 } && i < page.PetalCount; i++)
            {
                var leaf = new GameObject("Leaf", typeof(RectTransform)).AddComponent<Image>();
                leaf.transform.SetParent(scene, false);
                leaf.raycastTarget = false;
                leaf.color = page.Petals[i % page.Petals.Length];
                leaf.rectTransform.anchorMin = leaf.rectTransform.anchorMax = new Vector2(0f, 1f);
                petals.Add((leaf, new Vector2(Next(0f, IntroStoryRules.StageWidth), Next(0f, IntroStoryRules.StageHeight)), Next(9f, 20f), Next(0f, 6f)));
            }
            Draw();
        }

        /// <summary>A picture, or its frames -0, -1 and so on.</summary>
        public static Texture2D[] Load(string picture)
        {
            var one = Resources.Load<Texture2D>("PixelArt/Story/" + picture);
            if (one) return new[] { one };
            var many = new List<Texture2D>();
            while (Resources.Load<Texture2D>($"PixelArt/Story/{picture}-{many.Count}") is { } frame && frame) many.Add(frame);
            return many.ToArray();
        }

        private void Update()
        {
            if (page == null) return;
            age += Mathf.Min(.1f, Time.unscaledDeltaTime);
            Draw();
        }

        private void Draw()
        {
            foreach (Piece piece in pieces)
            {
                StoryLayer layer = piece.layer;
                float bob = layer.Bob > 0f ? Mathf.Round(layer.Bob * Mathf.Sin(age * 1.9f + layer.At.x)) : 0f;
                if (piece.hero)
                {
                    int beat = (int)(age / HeroStroll) % 4;
                    bool walking = age < 1.6f;                                            // a few steps into the picture, then stands and looks
                    Sprite look = WorldArt.Get($"{MerchantLook.Id}-{(!walking ? 0 : beat == 1 ? 1 : beat == 3 ? 2 : 0)}");
                    piece.hero.enabled = look;
                    if (!look) continue;
                    piece.hero.sprite = look;
                    piece.hero.rectTransform.sizeDelta = look.rect.size;
                    piece.hero.rectTransform.anchoredPosition = new Vector2(Mathf.Round(layer.At.x - 22f * Mathf.Max(0f, 1f - age / 1.6f)), -layer.At.y);
                    continue;
                }
                if (layer.Kind == StoryLayer.Move.Actor) Direct?.Invoke(layer.Picture, piece.raw, age);
                if (piece.frames.Length == 0) continue;
                Texture2D frame = piece.frames[layer.Fps > 0f ? (int)Mathf.Repeat(age * layer.Fps + layer.At.x, piece.frames.Length) : 0];
                piece.raw.texture = frame;
                var size = new Vector2(frame.width, frame.height);
                float x = layer.At.x;
                piece.raw.uvRect = new Rect(0f, 0f, 1f, 1f);
                switch (layer.Kind)
                {
                    case StoryLayer.Move.Wrap:
                        float past = Mathf.Repeat(Mathf.Round(-layer.At.x - age * layer.Speed), frame.width);
                        piece.raw.uvRect = new Rect(past / frame.width, 0f, IntroStoryRules.StageWidth / (float)frame.width, 1f);
                        size.x = IntroStoryRules.StageWidth;
                        x = 0f;
                        break;
                    case StoryLayer.Move.Slide:
                        x += layer.Speed * Mathf.Min(age, 12f);                                // a slow look along the street, then it rests
                        break;
                    case StoryLayer.Move.Sway:                                                     // boughs in a light wind
                        x += Mathf.Round(1.6f * Mathf.Sin(age * .8f) + .7f * Mathf.Sin(age * 2.1f));
                        break;
                    case StoryLayer.Move.Light:                                                    // the sun comes and goes behind thin cloud
                        piece.raw.color = new Color(1f, 1f, 1f, .72f + .28f * Mathf.Sin(age * .7f));
                        break;
                    case StoryLayer.Move.Fly:
                        float way = IntroStoryRules.StageWidth + frame.width * 2f;
                        x = Mathf.Repeat(x + layer.Speed * age + frame.width, way) - frame.width;
                        break;
                }
                piece.raw.rectTransform.sizeDelta = size;
                piece.raw.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x), -layer.At.y + bob);
            }
            foreach (var (leaf, at, fall, phase) in petals)
            {
                float x = Mathf.Repeat(at.x - age * (5f + fall * .5f) + 12f * Mathf.Sin(age * 1.1f + phase), IntroStoryRules.StageWidth + 8f) - 4f, y = Mathf.Repeat(at.y + age * fall, IntroStoryRules.StageHeight + 8f) - 4f;
                float turn = Mathf.Sin(age * 3.2f + phase * 2f);                                   // it turns over as it falls
                leaf.rectTransform.sizeDelta = new Vector2(Mathf.Abs(turn) < .35f ? 1f : 3f, Mathf.Abs(turn) < .35f ? 3f : 2f);
                leaf.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x), -Mathf.Round(y));
            }
            foreach (var (dot, at, drift, phase) in dust)
            {
                float x = Mathf.Repeat(at.x + drift.x * age + 4f * Mathf.Sin(age * .9f + phase), IntroStoryRules.StageWidth), y = Mathf.Repeat(at.y - drift.y * age, IntroStoryRules.StageHeight);
                dot.rectTransform.anchoredPosition = new Vector2(Mathf.Round(x), -Mathf.Round(y));
                Color tone = page.Dust;
                tone.a *= Mathf.Clamp01(.35f + .65f * Mathf.Sin(age * 1.7f + phase));
                dot.color = tone;
            }
        }
    }
}
