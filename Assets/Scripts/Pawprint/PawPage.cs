using System;
using System.Collections.Generic;
using System.Linq;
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
    /// The page of the harbor in the merchant's journal: the words in the bottle and what they come to, the clues and their three questions, the braids of
    /// nine friends, and what lay in the box. It can be read wherever the journal is.
    /// </summary>
    public sealed class PawPage : PawPanel
    {
        public enum Tab { Words, Clues, Friends, Letters }

        private static PawLog Log => SeaSaveBridge.Now.Paw;
        private Tab tab;
        private readonly List<int> held = new();
        private readonly List<PawClue> chosen = new();
        private int question = -1, answer = -1;
        private string says;

        /// <summary>There is something to read as soon as the first prints have come.</summary>
        public static bool Opens(PawLog log) => log.unlocked && log.ferryDay > 0;

        public static void Show(Tab first = Tab.Words)
        {
            var page = Open<PawPage>();
            page.tab = first;
            page.Draw();
            SoundHost.Noise("page", .6f);
        }

        private void Draw()
        {
            Paper(PawWords.HarborPage, 1360f, 800f);
            string[] names = { PawWords.TabWords, PawWords.TabClues, PawWords.TabFriends, PawWords.TabLetters };
            for (int i = 0; i < names.Length; i++)
            {
                var to = (Tab)i;
                Knob(names[i], 44f + i * 256f, 56f, 246f, 62f, tab == to ? Skin.Gold : Skin.Wood, () => Turn(to), true, 26);
            }
            Knob(PawWords.Close, 1094f, 56f, 222f, 62f, Skin.Red, Shut, true, 26);
            switch (tab)
            {
                case Tab.Words: Words(); break;
                case Tab.Clues: if (question >= 0) Ask(); else Clues(); break;
                case Tab.Friends: Friends(); break;
                default: Letters(); break;
            }
        }

        public void Turn(Tab to)
        {
            (tab, question, answer, says) = (to, -1, -1, null);
            held.Clear();
            chosen.Clear();
            Draw();
        }

        private Text Wrap(Text text)
        {
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            return text;
        }

        // ---- words ------------------------------------------------------------------------------------------------------------------------

        private void Words()
        {
            Write(PawWords.Bottle, 48f, 134f, 580f, 44f, 28, InkGold);
            for (int i = 0; i < PawRules.BottleSize; i++)
            {
                float x = 48f + i % 2 * 316f, y = 186f + i / 2 * 142f;
                if (i >= Log.dew.Length)
                {
                    At(Frame(Sheet, "Empty", Skin.Well), x, y, 306f, 132f);
                    continue;
                }
                int id = Log.dew[i];
                var card = Press(Sheet, "Word" + id, "", held.Contains(id) ? Skin.CardOn : Skin.Card);
                At(card, x, y, 306f, 132f);
                card.onClick.AddListener(() => Hold(id));
                Show(card.transform, PawArt.Get("pp_dew-0"), 8f, 10f, 44f, 44f, 2);
                At(Wrap(Label(card.transform, "Words", "“" + GameLanguage.Say(PawDew.Words(id)) + "”", 24, Ink)), 56f, 10f, 238f, 110f);
            }
            Wrap(Write(says ?? PawWords.BottleHint, 48f, 624f, 622f, 60f, 24, says == null ? InkSoft : InkRed));
            bool pours = held.Count == 1 && !PawDew.OfStory(held[0]);
            Knob(PawWords.PourBack, 48f, 700f, 306f, 62f, Skin.Blue, Pour, pours, 24);
            Write(PawWords.Truths, 700f, 134f, 600f, 44f, 28, InkGold);
            for (int i = 0; i < PawDew.Drops / 2; i++)
            {
                bool known = PawDew.Known(Log, i);
                At(Frame(Sheet, "Truth", known ? Skin.CardOn : Skin.Well), 700f, 186f + i * 72f, 612f, 64f);
                Wrap(Write(known ? PawDew.Truth(i, Log.nibNamed) : PawWords.Unknown, 722f, 188f + i * 72f, 570f, 60f, 24, known ? Ink : InkSoft));
            }
        }

        /// <summary>Takes a word up or puts it back. The second one is held against the first at once.</summary>
        public void Hold(int id)
        {
            says = null;
            if (held.Remove(id)) { Draw(); return; }
            held.Add(id);
            if (held.Count == 2)
            {
                int truth = PawDew.Join(Log, held[0], held[1]);
                held.Clear();
                if (truth < 0)
                {
                    says = PawWords.Bounce;
                    SoundHost.Noise("paw_dew_bounce", .8f);
                }
                else SoundHost.Noise("paw_dew_truth", .9f);
            }
            else SoundHost.Noise("paw_dew_pick", .5f);
            Draw();
        }

        private void Pour()
        {
            if (held.Count == 1 && PawDew.PourBack(Log, held[0])) SoundHost.Noise("paw_dew_bounce", .5f, 1.3f);
            held.Clear();
            Draw();
        }

        // ---- clues ------------------------------------------------------------------------------------------------------------------------

        private void Card(Transform on, PawClue clue, float w)
        {
            Show(on, PawArt.Get("pu_clue" + (int)clue), 10f, 10f, w - 20f, 128f, 2);
            At(Wrap(Label(on, "Name", PawWords.Clues[(int)clue], 23, Ink, TextAnchor.MiddleCenter)), 8f, 140f, w - 16f, 36f);
        }

        private void Clues()
        {
            for (int i = 0; i < PawWords.Clues.Length; i++)
            {
                float x = 44f + i % 3 * 426f, y = 134f + i / 3 * 208f;
                bool has = Log.Has((PawClue)i);
                var card = Frame(Sheet, "Clue" + i, has ? Skin.Card : Skin.Well);
                At(card, x, y, 416f, 198f);
                if (!has) { Write(PawWords.Unknown, x, y, 416f, 198f, 48, InkSoft, TextAnchor.MiddleCenter); continue; }
                Show(card.transform, PawArt.Get("pu_clue" + i), 10f, 10f, 200f, 132f, 2);
                At(Wrap(Label(card.transform, "Name", PawWords.Clues[i], 23, Ink)), 218f, 12f, 190f, 60f);
                At(Wrap(Label(card.transform, "Line", PawWords.ClueLines[i], 20, InkSoft, TextAnchor.UpperLeft)), 218f, 74f, 190f, 116f);
            }
            for (int i = 0; i < PawLog.Questions; i++)
            {
                int which = i;
                float y = 556f + i * 74f;
                bool solved = Log.Solved(i), known = Knows(i);
                At(Frame(Sheet, "Question", solved ? Skin.CardOn : Skin.Card), 44f, y, 1272f, 66f);
                Write(known || solved ? PawWords.Questions[i] : PawWords.Unknown, 70f, y + 4f, 620f, 58f, 25, Ink);
                if (solved) Write(PawWords.Answers[i][PawWords.Keys[i].Answer], 700f, y + 4f, 590f, 58f, 25, InkGreen, TextAnchor.MiddleRight);
                else if (known)
                {
                    bool may = Log.MayAnswer(i, SeaSaveBridge.Day);
                    Knob(may ? PawWords.Answer : PawWords.TryTomorrow, 900f, y + 5f, 400f, 56f, Skin.Green, () => { (question, answer) = (which, -1); chosen.Clear(); says = null; Draw(); }, may, 22);
                }
            }
        }

        /// <summary>A question can be asked as soon as both of its clues have been found.</summary>
        public static bool Knows(int question) => Log.Has(PawWords.Keys[question].One) && Log.Has(PawWords.Keys[question].Other);

        private void Ask()
        {
            var key = PawWords.Keys[question];
            Write(PawWords.Questions[question], 44f, 132f, 1272f, 50f, 30, InkGold, TextAnchor.MiddleCenter);
            Write(PawWords.ClueHint, 44f, 180f, 1272f, 34f, 22, InkSoft, TextAnchor.MiddleCenter);
            var found = ((PawClue[])Enum.GetValues(typeof(PawClue))).Where(Log.Has).ToList();
            float wide = 204f, x = 680f - (found.Count * (wide + 8f) - 8f) * .5f;
            foreach (var clue in found)
            {
                var one = clue;
                var card = Press(Sheet, "Pick" + clue, "", chosen.Contains(clue) ? Skin.CardOn : Skin.Card);
                At(card, x, 222f, wide, 188f);
                card.onClick.AddListener(() => Pick(one));
                Card(card.transform, clue, wide);
                // Whoever has been wrong three times sees one of the two underlined.
                if (Log.misses[question] >= 3 && clue == key.One) At(Box(card.transform, "Hint", InkGold), 24f, 176f, wide - 48f, 4f);
                x += wide + 8f;
            }
            for (int i = 0; i < 4; i++)
            {
                int which = i;
                Knob(PawWords.Answers[question][i], 200f + i % 2 * 490f, 432f + i / 2 * 80f, 470f, 70f, answer == i ? Skin.Gold : Skin.Wood, () => { answer = which; Draw(); }, true, 25);
            }
            if (says != null) Write(says, 44f, 604f, 1272f, 46f, 26, InkRed, TextAnchor.MiddleCenter);
            Knob(PawWords.Answer, 430f, 668f, 500f, 74f, Skin.Green, Try, answer >= 0 && chosen.Count == 2);
            Knob(PawWords.Back, 44f, 680f, 240f, 62f, Skin.Red, () => { question = -1; Draw(); }, true, 26);
        }

        public void Begin(int which)
        {
            (tab, question, answer, says) = (Tab.Clues, which, -1, null);
            chosen.Clear();
            Draw();
        }

        public void Pick(PawClue clue)
        {
            if (!chosen.Remove(clue))
            {
                if (chosen.Count == 2) chosen.RemoveAt(0);
                chosen.Add(clue);
            }
            Draw();
        }

        public void Say(int which)
        {
            answer = which;
            Draw();
        }

        public void Try()
        {
            if (question < 0 || answer < 0 || chosen.Count != 2) return;
            var key = PawWords.Keys[question];
            bool right = answer == key.Answer && chosen.Contains(key.One) && chosen.Contains(key.Other);
            Log.Solve(question, right, SeaSaveBridge.Day);
            (question, answer) = (-1, -1);
            chosen.Clear();
            if (right) SoundHost.Piece("found");
            else SoundHost.Noise("paw_dew_bounce", .8f, .8f);
            Draw();
            if (!right) Write(PawWords.NotIt, 44f, 514f, 1272f, 40f, 24, InkRed, TextAnchor.MiddleCenter);
            if (PawHarbor.Live) PawHarbor.Live.Cast();
        }

        // ---- friends ----------------------------------------------------------------------------------------------------------------------

        private static readonly string[] Nine = { PawPeople.Tansy, PawPeople.Smudge, PawPeople.Biscuit, PawPeople.Purl, PawPeople.Kettle, PawPeople.Kitten, PawPeople.Oar, PawPeople.Twins, PawPeople.Thimble };

        private void Friends()
        {
            for (int i = 0; i < Nine.Length; i++)
            {
                float x = 44f + i % 3 * 426f, y = 138f + i / 3 * 208f;
                bool met = Log.Met((PawCat)i);
                At(Frame(Sheet, Nine[i], met ? Skin.Card : Skin.Well), x, y, 416f, 198f);
                if (!met) { Write(PawWords.Unknown, x, y, 416f, 198f, 48, InkSoft, TextAnchor.MiddleCenter); continue; }
                At(Frame(Sheet, "Pane", Skin.Slot), x + 12f, y + 14f, 128f, 128f);
                Show(Sheet, PawPeople.Face(Nine[i], ""), x + 18f, y + 20f, 116f, 116f, 2);
                Write(PawPeople.Called(Nine[i]), x + 152f, y + 14f, 254f, 44f, 27, Ink);
                for (int k = 0; k < PawRules.GiftKnot; k++) At(Icon(Sheet, "Knot", PawArt.Get(k < Log.Knots((PawCat)i) ? "pp_heart" : "pp_heartless")), x + 150f + k * 50f, y + 66f, 44f, 44f);
                var likes = PawPeople.Likes[(PawCat)i];
                if (likes.Length == 0 || Log.Knots((PawCat)i) < 1) continue;
                Write(PawWords.Likes, x + 152f, y + 118f, 100f, 30f, 20, InkSoft);
                Write(string.Join(", ", likes.Take(2).Select(id => GameLanguage.Say(PawShop.NameOf(id)))), x + 16f, y + 150f, 388f, 36f, 21, InkGold);
            }
        }

        // ---- letters ----------------------------------------------------------------------------------------------------------------------

        private void Letters()
        {
            Write(string.Format(PawWords.Boats, Log.crossingsDone), 48f, 134f, 800f, 44f, 26, InkSoft);
            if (Log.ending == PawEnding.Keep)
            {
                Show(Sheet, PawArt.Get("pu_stamp"), 1090f, 126f, 100f, 66f, 2);
                Write(PawWords.StampKept, 700f, 134f, 380f, 44f, 24, InkGold, TextAnchor.MiddleRight);
            }
            if (Log.letters == 0)
            {
                Write(PawWords.NoLetters, 48f, 380f, 1264f, 60f, 27, InkSoft, TextAnchor.MiddleCenter);
                return;
            }
            Log.lettersRead = Log.letters;
            for (int i = 0; i < Mathf.Min(4, Log.letters); i++)
            {
                float x = 44f + i % 2 * 640f, y = 196f + i / 2 * 280f;
                At(Frame(Sheet, "Letter" + i, Skin.Leaf), x, y, 628f, 268f);
                string id = i == 2 && Log.nibNamed ? "letter_3_named" : "letter_" + (i + 1);
                string words = string.Join("\n\n", PawWords.Lines(id).Select(line => GameLanguage.Say(line.Words).Trim('[', ']')));
                Wrap(Write(words, x + 34f, y + 26f, 560f, 196f, 25, Ink, TextAnchor.UpperLeft));
                Show(Sheet, PawArt.Get("pp_own"), x + 540f, y + 206f, 56f, 48f, 2);
            }
        }

        protected override void No()
        {
            if (question < 0) { Shut(); return; }
            question = -1;
            Draw();
        }
    }
}
