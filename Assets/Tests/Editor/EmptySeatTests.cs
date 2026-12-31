using System.IO;
using System.Linq;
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
    }
}
