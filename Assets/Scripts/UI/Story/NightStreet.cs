using System;
using System.Collections.Generic;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The night market is a street, not a page: while the traveller is there it lies before the book and fills the whole picture, three units to a dot.
    /// Everything on it stands on its own feet; places are dots from the top left corner of the stage.
    /// </summary>
    public sealed partial class DebtJournalPanel
    {
        private static readonly TownArt Night = new(() => Time.unscaledTime, null, ("m_", "PixelArt/NightMarket"));
        private static readonly Vector2 Stage = new(-310, -352);            // its corner, seen from the page
        private static readonly string[] Strollers = { "c1", "c2", "c3", "c5", "c7", "c10", "c11", "c12", "c13", "c14" };
        private StreetLife life;

        internal static Sprite MarketArt(string id) => Night.Get("m_" + id);

        /// <summary>Lays a painted stage over the book. It takes every press that is meant for something on it.</summary>
        private void Backdrop(string id)
        {
            WayOut(true);
            var stage = Icon(page, "Stage", MarketArt(id));
            At(stage, Stage.x, Stage.y, 1920, 1080);
            stage.raycastTarget = true;
            life = stage.gameObject.AddComponent<StreetLife>();
        }

        /// <summary>Something that stands on the street with its foot at (x, y).</summary>
        private Image Stand(string name, string id, float x, float y, float speed = 0f)
        {
            var image = Icon(page, name, MarketArt(id));
            if (!image.sprite) return image;
            Vector2 size = image.sprite.rect.size * 3f, foot = image.sprite.pivot * 3f;
            At(image, Stage.x + x * 3f - foot.x, Stage.y + y * 3f - (size.y - foot.y), size.x, size.y);
            if (speed > 0f && life) life.Loop(image, Night.Frames("m_" + id), speed, x * .13f);
            return image;
        }

        /// <summary>The stall of one trader beside the sheet that is read.</summary>
        private Image Counter(string name, string id)
        {
            Backdrop("talk");
            return Stand(name, id, 154, 236, 4f);
        }

        /// <summary>A small board of lacquer with words on it, below the stall.</summary>
        private void Plaque(string name, string words, float y)
        {
            var board = Icon(page, name + "Board", null);
            JournalArt.Stretch(board, "s_wood", 18, 8);
            At(board, -14, y, 332, 66);
            At(Label(page, name, words, 31, Cream, TextAnchor.MiddleCenter), 0, y + 2, 304, 54);
        }

        /// <summary>A window on the street that can be pressed: the picture above, its name on the board below.</summary>
        private Button Window(string name, string words, string id, float x, Action run)
        {
            var face = Stand(name, id + "-0", x, 326);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            Relax(button);
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState { highlightedSprite = MarketArt(id + "-1") };
            button.onClick.AddListener(() => { if (button && button.isActiveAndEnabled && Live) run(); });
            At(Label(face.transform, "Label", words, 30, Cream, TextAnchor.MiddleCenter), 12, 126, 372, 48);
            return button;
        }

        /// <summary>Lanterns, stalls of tonight, their keepers, and people who walk past.</summary>
        private void Street(bool open)
        {
            Backdrop("street");
            Stand("Sign", "sign", 320, 62);
            At(Label(page, "MarketName", "Night Market", 46, Cream, TextAnchor.MiddleCenter), Stage.x + 690, Stage.y + 60, 540, 90);
            int here = 0;
            for (int i = 0; i < 8; i++) if (open && Fair.Here(i)) here++;
            bool scales = open && book.Final.ScaleDay(world.Day);
            float pitch = here == 0 ? 0f : Mathf.Min(150f, 632f / here), x = 320f - pitch * (here - 1) * .5f;
            for (int i = 0; i < 8; i++)
            {
                if (!open || !Fair.Here(i)) continue;
                int who = i;
                Stand("Stall" + i, "stall" + i, x, 256, 4f);
                float wide = Mathf.Min(330f, pitch * 3f - 24f);
                ActionAt("Shopkeeper" + i, LanternFair.Names[i], Stage.x + x * 3f - wide * .5f, Stage.y + 772, wide, () => Trader(who), Skin.Wood);
                x += pitch;
            }
            Passers(open ? 7 : 3);
            Stand("Eaves", "eaves", 320, 58);
            if (scales) Window("Honest", "Honest Scales", "weigh", Fair.Masked ? 394 : 320, HonestScales);
            if (open && Fair.Masked)
                Window("Mask", "Masked Merchant", "lane", scales ? 246 : 320, () => { if (book.Solved(5) && book.Third.Due(world.Day)) TwoTaps(); else Barter(); });
        }

        private void Passers(int count)
        {
            int first = world ? world.Day * 3 : 0;
            for (int i = 0; i < count; i++)
            {
                string id = Strollers[(first + i) % Strollers.Length];
                var body = Icon(page, "Stroller" + i, MarketArt("walk_" + id));
                if (!body.sprite) continue;
                body.rectTransform.sizeDelta = body.sprite.rect.size * 3f;
                life.Walk(body, Night.Frames("m_walk_" + id), Stage, 337f + i % 3 * 6f, (i % 2 == 0 ? 1f : -1f) * (13f + i * 3 % 7), i * 97f);
            }
            var run = NightpawWagon.Frames("n_run");
            if (run.Length == 0) return;
            var kitten = Icon(page, "Kitten", run[0]);
            kitten.rectTransform.sizeDelta = run[0].rect.size * 3f;
            life.Walk(kitten, run, Stage, 354f, 46f, 40f, 11f);
        }
    }

    /// <summary>What moves on the street while it is looked at: lanterns and steam, and those who stroll from one end to the other.</summary>
    internal sealed class StreetLife : MonoBehaviour
    {
        private struct Turn { public Image Face; public Sprite[] Frames; public float Speed, Late; }
        private struct Walker { public Image Face; public Sprite[] Frames; public Vector2 Corner; public float Y, Pace, Late, Beat; }

        private readonly List<Turn> turns = new();
        private readonly List<Walker> walkers = new();
        private float start;

        private void Awake() => start = Time.unscaledTime;

        /// <summary>What hangs in the air of a scene: petals by the water, sparks over a fire, dust in the light of a lamp.</summary>
        internal void Drift(Transform stage, string id)
        {
            if (id == "seatRain") return;                                      // it rains there
            var (bits, count) = id.StartsWith("last") && id is not ("lastCurtain" or "lastDawn" or "lastInk") || id.StartsWith("mirror1") || id is "cart" or "market" ? ("petal", 16)
                : id is "thirdPot" or "seatPot" or "lastInk" or "trail" ? ("glow", 18) : id is "thirdCity" ? ("bubble", 14) : ("dust", 12);
            for (int i = 0; i < count; i++)
            {
                var one = Icon(stage, "Air" + i, TaleArt.Get("air_" + bits + i % 2));
                if (!one.sprite) return;
                one.rectTransform.anchorMin = one.rectTransform.anchorMax = new Vector2(0f, 1f);
                one.rectTransform.sizeDelta = one.sprite.rect.size * TaleArt.Dot;
                air.Add((one.rectTransform, bits == "petal", i));
            }
        }

        private readonly List<(RectTransform Bit, bool Falls, int Seed)> air = new();

        private void Float(float now)
        {
            foreach (var (bit, falls, seed) in air)
            {
                if (!bit) continue;
                float pace = 7f + seed * 5 % 9, way = Mathf.Repeat(now * pace + seed * 53f, 230f), side = Mathf.Repeat(seed * 97f + (falls ? now * 11f : 0f) + 9f * Mathf.Sin(now * .8f + seed), 500f) - 10f;
                bit.anchoredPosition = new Vector2(Mathf.Round(side) * TaleArt.Dot, -Mathf.Round(falls ? way - 20f : 200f - way) * TaleArt.Dot);
            }
        }

        internal void Loop(Image face, Sprite[] frames, float speed, float late)
        {
            if (frames.Length > 1) turns.Add(new Turn { Face = face, Frames = frames, Speed = speed, Late = late });
        }

        internal void Walk(Image face, Sprite[] frames, Vector2 corner, float y, float pace, float late, float beat = 5f)
        {
            face.rectTransform.anchorMin = face.rectTransform.anchorMax = new Vector2(0f, 1f);
            walkers.Add(new Walker { Face = face, Frames = frames, Corner = corner, Y = y, Pace = pace, Late = late, Beat = beat });
            Step(walkers[^1], 0f);
        }

        private void Update()
        {
            float now = Time.unscaledTime - start;
            foreach (var one in turns)
                if (one.Face) one.Face.sprite = one.Frames[(int)Mathf.Repeat(now * one.Speed + one.Late, one.Frames.Length)];
            foreach (var one in walkers) Step(one, now);
            Float(now);
        }

        private static void Step(Walker one, float now)
        {
            if (!one.Face) return;
            float path = Mathf.Repeat(one.Late + now * Mathf.Abs(one.Pace), 720f) - 40f, x = Mathf.Round(one.Pace > 0f ? path : 640f - path);
            var body = one.Face.rectTransform;
            var frame = one.Frames[(int)Mathf.Repeat(now * one.Beat + one.Late, one.Frames.Length)];
            one.Face.sprite = frame;
            body.pivot = new Vector2(frame.pivot.x / frame.rect.width, frame.pivot.y / frame.rect.height);
            body.localScale = new Vector3(one.Pace > 0f ? 1f : -1f, 1f, 1f);
            body.anchoredPosition = new Vector2(one.Corner.x + x * 3f, -(one.Corner.y + one.Y * 3f));
        }
    }
}
