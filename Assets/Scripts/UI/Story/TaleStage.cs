using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The painted scenes of The Forgotten Debt, one picture to a file, so that only what is looked at is loaded. A stage has 480 by 270 dots, four units
    /// each; small pictures that lie on a page are of any size.
    /// </summary>
    public static class TaleArt
    {
        internal const float Dot = 4f;
        private static readonly Dictionary<string, Sprite> known = new();

        public static Sprite Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (known.TryGetValue(id, out var one) && one) return one;
            var sheet = Resources.Load<Texture2D>("PixelArt/Tales/" + id);
            if (!sheet) return null;
            // Somebody who can stand on a stage has a foot to stand on.
            var foot = id.StartsWith("who_") ? new Vector2(.5f, .05f) : new Vector2(.5f, .5f);
            return known[id] = Sprite.Create(sheet, new Rect(0, 0, sheet.width, sheet.height), foot, 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>A picture that fills the whole stage.</summary>
        public static bool Whole(string id) => Get(id) is { } one && one.rect.width >= 480f;

        /// <summary>What a page shows for a name: a painted scene, a find in its frame, or a thing out of the world.</summary>
        public static Sprite Any(string id)
        {
            int find = id switch { "postMinute" => 4, "postInk" => 6, "postTrader" => 7, "postStamp" => 9, "postCuff" => 10, "postDue" => 11, _ => -1 };
            if (find >= 0) return JournalArt.Get("find" + find);
            var tale = Get(id);
            return tale ? tale : WorldArt.Get(id);
        }
    }

    /// <summary>Scenes of the story are played on a stage before the book: the picture fills the view and the words stand in a box at its foot.</summary>
    public sealed partial class DebtJournalPanel
    {
        private const float Sunk = 212;                                          // how much lower the page lies while somebody speaks
        private static readonly Vector2 Leaf = new(75, 232);

        private void Sink(bool down) => At(page, Leaf.x, Leaf.y + (down ? Sunk : 0), 1300, 500);

        /// <summary>On a stage the way out is in the corner, where it covers nobody.</summary>
        private void WayOut(bool stage)
        {
            if (page.parent.Find("Close") is { } close) At(close, stage ? 1449 : 1151, stage ? -94 : 24, 204, 81);
        }

        /// <summary>The picture alone. What is put on the page afterwards lies on it.</summary>
        private Image Theatre(string id, bool speech)
        {
            Clear();
            Sink(speech);
            WayOut(true);
            var stage = Icon(page, "Illustration", TaleArt.Get(id));
            At(stage, Stage.x, Stage.y - (speech ? Sunk : 0), 1920, 1080);
            stage.raycastTarget = true;
            life = stage.gameObject.AddComponent<StreetLife>();
            life.Drift(stage.transform, id);
            return stage;
        }

        /// <summary>The box with the words, and above it the board with the name of whoever says them.</summary>
        private void Speech(string name, string line)
        {
            var box = Icon(page, "SpeechBox", JournalArt.Get("say_" + JournalArt.Town));
            At(box, -256, 157, 1812, 351);
            At(Label(page, "Words", line, 38, Ink, TextAnchor.UpperLeft), -186, 220, 1672, 170);
            var plate = JournalArt.Put(page, "SpeakerPlate", "name_" + JournalArt.Town, -214, 118);
            At(Label(page, "Speaker", name, 36, Cream, TextAnchor.MiddleCenter), -170, 126, plate.rectTransform.sizeDelta.x - 88, 66);
        }

        /// <summary>Somebody of the world who stands on the stage; x is where, in units, and the feet are just above the box.</summary>
        private Image Actor(string name, Sprite look, float x, float feet, float dot, bool turned = false)
        {
            var body = Icon(page, name, look);
            if (!look) return body;
            Vector2 size = look.rect.size * dot;
            float foot = look.pivot.x * dot;
            // Whoever is on the stage stands behind the box with the words.
            foreach (Transform box in page)
                if (box.name == "SpeechBox" && box.gameObject.activeSelf) { body.transform.SetSiblingIndex(box.GetSiblingIndex()); break; }
            At(body, x - (turned ? size.x - foot : foot), feet - size.y + look.pivot.y * dot, size.x, size.y);
            if (turned)
            {
                body.rectTransform.pivot = new Vector2(.5f, body.rectTransform.pivot.y);
                body.rectTransform.anchoredPosition += new Vector2(size.x * .5f, 0f);
                body.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            }
            return body;
        }

        /// <summary>One of the two towns on the stage, drawn as near as the rest of it; whoever has no such picture comes as they are seen in the street.</summary>
        private Image Someone(string name, string id, float x, bool turned)
        {
            var near = TaleArt.Get("who_" + id);
            return near ? Actor(name, near, x, 154, TaleArt.Dot, turned) : Actor(name, FarlightScene.WitnessPortrait(id), x, 150, 6, turned);
        }

        /// <summary>Words at the stall of a trader.</summary>
        private void AtStall(string id, string name, string line)
        {
            Clear();
            Counter("Trader", id);
            At(Label(page, "Speaker", name, 40, InkGold), 426, 14, 850, 72);
            At(Label(page, "Words", line, 32, Ink, TextAnchor.UpperLeft), 426, 98, 850, 270);
        }
    }
}
