using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The Empty Seat joins the towns with pages between scenes that were there before: they give nothing, cost nothing and are told in every language.</summary>
    public sealed class EmptySeatTests
    {
        private static void Heard(string id)
        {
            Assert.IsTrue(Resources.Load<AudioClip>("Sound/Noises/" + id), id);
            StringAssert.Contains("\n" + id + ",noise,", Resources.Load<TextAsset>("Data/Sounds").text.Replace("\r", string.Empty), id);
        }

        private static void Told(string line)
        {
            foreach (var one in GameLanguage.All)
            {
                if (one.Code == "en") continue;
                Assert.AreNotEqual(line, LanguageBook.Read(one.Code).Say(line), one.Code + ": " + line);
            }
        }

        /// <summary>Every row of the chapter's own list is whole, and no language has kept the English of a sentence.</summary>
        [Test]
        public void EveryLineOfTheChapter_IsToldInTenLanguages()
        {
            string[] rows = File.ReadAllLines("Doc/Dev/Languages/words/Seat.txt").Where(r => r.Length > 0 && r[0] != '#').ToArray();
            Assert.Greater(rows.Length, 3);
            foreach (string row in rows)
            {
                string[] cells = row.Split('|');
                Assert.AreEqual(9, cells.Length, row);
                if (cells[0].Contains(' ')) Told(cells[0].Replace("\\n", "\n"));
            }
        }

        // ---- Amberlake -----------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void TheOpening_ClosesTheWheelwright_BeforeTheLetterComes()
        {
            string[] ids = IntroStoryRules.Pages.Select(p => p.Id).ToArray();
            CollectionAssert.AreEqual(new[] { "raid", "chairs", "letter", "asked" }, ids.Skip(2).Take(4));
            foreach (StoryPage page in IntroStoryRules.Pages.Where(p => p.Id is "chairs" or "asked")) Told(page.Text);
            foreach (string noise in IntroStoryRules.Pages.Select(p => p.Sound).Where(s => s != null)) Heard(noise);
        }

        [Test]
        public void OnlyTheLastWordsAboutTheLetter_StayOnItsPicture()
        {
            for (int i = -1; i <= IntroStoryRules.Pages.Length; i++)
                Assert.AreEqual(i >= 0 && i < IntroStoryRules.Pages.Length && IntroStoryRules.Pages[i].Id == "asked", IntroStoryRules.StaysOn(i), "page " + i);
        }

        /// <summary>He is the same man in the opening as in the letter in the chest.</summary>
        [Test]
        public void GrandfatherHasOneName_InThai()
        {
            foreach (string file in new[] { "Story", "Debt", "Seat" })
                StringAssert.DoesNotContain("คุณตา", Resources.Load<TextAsset>("Languages/" + file).text.Replace("\u200b", string.Empty), file);
        }

        [Test]
        public void TheCartersNews_ComesInItsTurn_AlsoInAnOldSave()
        {
            var old = JsonUtility.FromJson<DebtJournal>("{\"firstReceiptDay\":9,\"rumorDay\":4,\"rumorId\":29,\"lastHeard\":[" + string.Join(",", Enumerable.Range(0, 40).Select(i => i == 29 ? 4 : 0)) + "]}");
            Assert.AreEqual(29, old.DailyRumor(4), "the news of the day it was saved on");
            var heard = Enumerable.Range(5, 60).Select(day => old.DailyRumor(day)).ToArray();
            CollectionAssert.Contains(heard, DebtJournal.CarterRumor);
            Assert.False(heard.Take(15).Contains(29), "nothing is told twice in fifteen days");
            string[] lines = Resources.Load<TextAsset>("Data/DebtWhispers").text.Trim().Split('\n');
            StringAssert.Contains("flour", lines[DebtJournal.CarterRumor]);
            Assert.IsTrue(TaleArt.Whole("seatFlour"));
            Heard("seat_leaves");
        }

        // ---- the pages in the journal ----------------------------------------------------------------------------------------------------------------

        /// <summary>Whatever a page names is there: its picture, its words in ten languages, its sound.</summary>
        [Test]
        public void EveryPageInTheJournal_HasItsPicture_ItsWords_AndItsSound()
        {
            string code = File.ReadAllText("Assets/Scripts/UI/Story/EmptySeat.cs");
            var pages = Regex.Matches(code, "\\(\"(\\w+)\",(?:\"([^\"]+)\"|\\w+),\"([^\"]+)\"\\)").Cast<Match>().ToArray();
            Assert.Greater(pages.Length, 25);
            foreach (Match page in pages)
            {
                string art = page.Groups[1].Value, who = page.Groups[2].Value;
                if (art.StartsWith("find")) StringAssert.Contains("\nj_" + art + " ", Resources.Load<TextAsset>("PixelArt/Journal").text, art);
                else Assert.IsTrue(TaleArt.Any(art), art);
                if (art.StartsWith("seat")) Assert.IsTrue(TaleArt.Whole(art), art + " fills the stage");
                if (who.Contains(' ')) Told(who);
                Told(page.Groups[3].Value);
            }
            foreach (Match noise in Regex.Matches(code, "SoundHost\\.Noise\\(\"(\\w+)\"")) Heard(noise.Groups[1].Value);
            foreach (string half in new[] { "seatShade0", "seatShade1", "seatShade2", "seatLamp" }) Assert.IsTrue(TaleArt.Whole(half), half);
        }

        /// <summary>A face or a name that is only found after the end adds itself, once. The account it belongs to is not closed, paid or signed again.</summary>
        [Test]
        public void WhatIsFoundAfterTheEnd_PaysNothingTwice([Values(Settlement.Pay, Settlement.Town, Settlement.Sign)] Settlement path, [Values(5, 6)] int question)
        {
            var book = DebtJournal.Start(1);
            for (int page = 1; page <= 4; page++) Assert.True(book.RecordPage(page));
            for (int day = 71; day <= 75; day++) book.Final.Observe(day, 80);
            Assert.True(book.Final.Mix(book));
            Assert.True(book.Final.Decide(book, 75, 2, 0, 25000, path, new[] { "niko", "marisa", "set", "astra" }));
            Assert.False(book.Final.Face || book.Final.Name);
            JsonUtility.FromJsonOverwrite("{\"solved\":" + (1 << question - 1) + "}", book);
            Assert.True(book.Solved(question));
            string Account() => string.Join(" ", book.Final.Result, book.Final.SignedOn, book.Final.Paid, book.Final.Next, string.Join(",", Enumerable.Range(0, 4).Select(book.Final.Witness)));
            string before = Account();
            if (question == 5) JsonUtility.FromJsonOverwrite("{\"tapped\":true}", book.Third);
            Assert.AreEqual(book.Third.Tapped || question == 6, book.Final.CatchUp(book, question == 5));
            Assert.False(book.Final.CatchUp(book, question == 5), "a second time");
            Assert.False(book.Final.CatchUp(book, question != 5), "the other question is still open");
            Assert.AreEqual(before, Account());
            Assert.False(book.Final.Decide(book, 76, 2, 0, 25000, path, new[] { "niko", "marisa", "set", "astra" }));
        }

        // ---- Plumhollow --------------------------------------------------------------------------------------------------------------------------------

        /// <summary>The other shore, the kept cup, the step that stops and the chair on the far side: three lines each, whole pictures, a sound of their own.</summary>
        [Test]
        public void TheFourPagesOfPlumhollow_AreWhole()
        {
            string code = File.ReadAllText("Assets/Scripts/UI/Story/EmptySeat.cs");
            var lines = Regex.Matches(code, "\\((-1|6|7),\"([^\"]+)\"\\)").Cast<Match>().Select(m => m.Groups[2].Value).ToArray();
            Assert.AreEqual(12, lines.Length);
            foreach (string line in lines) Told(line);
            foreach (string art in new[] { "seatCup", "seatStep0", "seatStep1", "seatStep2", "seatFar" }) Assert.IsTrue(TaleArt.Whole(art), art);
            for (int i = 0; i < 4; i++) Assert.IsTrue(TaleArt.Get("seatSteam" + i), "steam " + i);
            foreach (string noise in new[] { "seat_cup", "seat_stone", "debt_water", "step_stone" }) Heard(noise);
        }

        // ---- Pearlmere ----------------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void TheScenesOfPearlmere_HaveTheirPictures_TheirWords_AndTheirSounds()
        {
            string code = File.ReadAllText("Assets/Scripts/Pearlmere/PearlSeat.cs");
            foreach (string id in PearlSeat.All)
            {
                var scene = PearlScene.Of(id);
                Assert.AreEqual(id, scene.Id);
                Assert.IsNotEmpty(scene.Lines, id);
                Assert.That(scene.Seconds, Is.InRange(8f, 24f), id);
                float last = 0f;
                foreach (var (from, to, who, words) in scene.Lines)
                {
                    Assert.GreaterOrEqual(from, last, id + ": two speak at once");
                    Assert.Greater(to - from, words.Length / 34f + 1f, id + ": gone before it is read: " + words);
                    Assert.IsNotEmpty(PearlWords.Name(who), who);
                    Told(words);
                    last = to;
                }
                Assert.LessOrEqual(last, scene.Seconds, id);
            }
            Assert.IsNull(PearlScene.Of(PearlSeat.Morning), "which morning it is has to be known");
            Assert.AreEqual((PearlSeat.Cold, PearlSeat.Warm), (PearlSeat.After(1), PearlSeat.After(2)));
            foreach (string art in new[] { "seatChair", "seatScale", "seatCold", "seatWarm", "seatSea" }) Assert.IsTrue(TaleArt.Get(art) is { } whole && whole.rect.width >= 640f && whole.rect.height >= 360f, art + " fills the stage");
            foreach (string art in new[] { "seatSister", "seatPan", "seatWeed", "seatCast", "seatSide", "seatClothStill", "air_dust0" }) Assert.IsTrue(TaleArt.Get(art), art);
            foreach (string art in new[] { "seatFish", "seatFoam", "seatCloth", "seatFire", "seatEmber" }) for (int i = 0; i < 4; i++) Assert.IsTrue(TaleArt.Get(art + i), art + i);
            for (int i = 0; i < 8; i++) Assert.IsTrue(TaleArt.Get("seatSoak" + i), "the water on the receipt, " + i);
            foreach (Match noise in Regex.Matches(code, "\"(seat_(?:hull|timber|draught)|pearl_note|bubbles)\"")) Heard(noise.Groups[1].Value);
            foreach (var line in PearlWords.Talk(PearlSeat.Promise)) Told(line.Words);
        }

        /// <summary>The pages stand in their place: after the dusted chair, before the blue comes back, before the choice, and when the story is told already.</summary>
        [Test]
        public void ThePagesOfPearlmere_StandWhereTheyBelong()
        {
            string[] page = PearlStory.Of("r3_page").Do, waking = PearlStory.Of("r5_waking").Do, pan = PearlStory.Of("r4_debts").Each[1];
            Assert.AreEqual("I kept it dusted.", PearlWords.Talk("asked8").Last().Words);
            CollectionAssert.AreEqual(new[] { "talk asked8", "stage seat_chair", "talk scales", "rest" }, page.Skip(System.Array.IndexOf(page, "ask 8") + 1));
            CollectionAssert.AreEqual(new[] { "talk pan", "stage seat_pan", "back Blue", "talk panafter" }, pan);
            CollectionAssert.AreEqual(new[] { "quake", "talk waking", "talk promise", "choose" }, waking.Take(4));
            Assert.AreEqual("stage seat_morning", waking[System.Array.IndexOf(waking, "end") + 1], "the present is in the house before the last page");
            Assert.AreEqual(1, waking.Count(act => act == "end"));
            Assert.AreEqual(1, waking.Count(act => act == "gift"));
        }

        /// <summary>The shoal turns for whoever is on the way to the song for the first time, and only once.</summary>
        [Test]
        public void TheShoal_TurnsOnce_AndOnlyBeforeTheSong()
        {
            var log = new PearlLog();
            string before = JsonUtility.ToJson(log);
            Assert.IsTrue(PearlSeat.Turns(log));
            Assert.IsFalse(PearlSeat.Turns(log), "a second time");
            Assert.AreEqual(before, JsonUtility.ToJson(log), "something of it is kept");
            foreach (var step in PearlStory.Steps.Where(step => step.Id != PearlStory.Listen)) Assert.IsFalse(PearlSeat.Turns(new PearlLog { at = step.Id }), step.Id);
            Assert.IsFalse(PearlSeat.Turns(new PearlLog { ending = 1, toldDay = 40, at = "r5_waking" }), "the story is told");
        }

        /// <summary>The chapter has no purse, no bag and no page in the save: it may not name them.</summary>
        [Test]
        public void ThePagesOfTheChapter_TouchNoMoney_NoGoods_AndNoSave()
        {
            string code = File.ReadAllText("Assets/Scripts/UI/Story/EmptySeat.cs") + File.ReadAllText("Assets/Scripts/Pearlmere/PearlSeat.cs");
            foreach (string word in new[] { "PearlMarket", "BuyBack", "Commit(", "TryRecord", "RecordIncome", "AddItem", "TryAddItem", "Deliver(", ".Save(", "SerializeField", "PlayerPrefs", "ApplyGift" })
                StringAssert.DoesNotContain(word, code, word);
        }
    }
}
