using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The words and pictures of the money lender's letter, and on which days it comes (plan V9 §21.2).</summary>
    public class ApeLetterRulesTests
    {
        private static readonly string[] Occasions = { ApeLetterRules.Morning, ApeLetterRules.Hammer, ApeLetterRules.Empty, ApeLetterRules.Bedtime, ApeLetterRules.Paid, ApeLetterRules.Late, ApeLetterRules.Short };

        [Test]
        public void EveryOccasion_HasWords_AStampAndAnAnswer()
        {
            foreach (string when in Occasions)
            {
                ApeLetterRules.Letter letter = ApeLetterRules.Pick(when, 4, 0);
                Assert.IsNotEmpty(letter.Words, when);
                Assert.IsNotEmpty(letter.Answer, when);
                Assert.IsTrue(ApePictures.Has("stamp-" + letter.Stamp), when + " has no stamp");
            }
        }

        [Test]
        public void EachOfTheThreeWarningDays_HasItsOwnWords()
        {
            string[] first = { ApeLetterRules.Pick(ApeLetterRules.Morning, 1, 0).Words, ApeLetterRules.Pick(ApeLetterRules.Morning, 2, 0).Words, ApeLetterRules.Pick(ApeLetterRules.Morning, 3, 0).Words };
            Assert.AreEqual(3, first.Distinct().Count());
            StringAssert.Contains("tomorrow", first[2], "the last warning says when he comes");
            Assert.AreEqual("last", ApeLetterRules.Pick(ApeLetterRules.Morning, 3, 0).Stamp);
        }

        [Test]
        public void RowsForTheSameDay_TakeTurns()
        {
            for (int day = 1; day <= 3; day++)
            {
                Assert.AreNotEqual(ApeLetterRules.Pick(ApeLetterRules.Morning, day, 0).Words, ApeLetterRules.Pick(ApeLetterRules.Morning, day, 1).Words);
                Assert.AreEqual(ApeLetterRules.Pick(ApeLetterRules.Morning, day, 0).Words, ApeLetterRules.Pick(ApeLetterRules.Morning, day, 2).Words);
            }
            Assert.IsNotEmpty(ApeLetterRules.Pick(ApeLetterRules.Morning, 1, -3).Words);
        }

        [Test]
        public void TheWords_AreEnglish_FitThePaper_AndLeaveNothingUnfilled()
        {
            foreach (ApeLetterRules.Letter letter in ApeLetterRules.Letters)
            {
                string words = ApeLetterRules.Fill(letter.Words, 230400, 1250, "Weapon Shop");
                Assert.IsFalse(words.Contains("{"), words);
                Assert.IsTrue(words.All(c => c < 128), words);
                Assert.LessOrEqual(words.Length, 118, words);
            }
        }

        [Test]
        public void Fill_PutsInTheSumsAndTheBuilding()
        {
            Assert.AreEqual("1,250 of 10,450 for the Bakery", ApeLetterRules.Fill("{gold} of {debt} for the {building}", 10450, 1250, "Bakery"));
            Assert.AreEqual("your town", ApeLetterRules.Fill("your {building}", 1, 1, null));
        }

        [Test]
        public void TheList_StillStartsWithDaysAndWords()
        {
            List<ApeLetterRules.Letter> read = ApeLetterRules.Read("overdue_days,message_en,when,stamp,later_en\n0,,,,\n2,Hello,morning,tiny,Bye\nnonsense\n");
            Assert.AreEqual(1, read.Count);
            Assert.AreEqual(2, read[0].Days);
            Assert.AreEqual("Hello", read[0].Words);
        }

        [Test]
        public void BedtimeWarning_ComesOnTheLastEveningBeforeHeDoes()
        {
            Assert.IsFalse(ApeLetterRules.WarnsAtBedtime(true, 2), "one more miss is still only a warning");
            Assert.IsTrue(ApeLetterRules.WarnsAtBedtime(true, 3));
            Assert.IsTrue(LoanApeSabotageExecutor.ShouldSabotage(3 + 1), "the morning after that evening is one on which he comes");
            Assert.IsFalse(LoanApeSabotageExecutor.ShouldSabotage(3));
            Assert.IsFalse(ApeLetterRules.WarnsAtBedtime(false, 9));
        }

        [Test]
        public void HeGrowsCrosserByTheDay()
        {
            Assert.AreEqual("sweet", ApeLetterRules.Mood(ApeLetterRules.Morning, 1));
            Assert.AreEqual("cross", ApeLetterRules.Mood(ApeLetterRules.Morning, 2));
            Assert.AreEqual("hammer", ApeLetterRules.Mood(ApeLetterRules.Morning, 3));
            Assert.AreEqual("laugh", ApeLetterRules.Mood(ApeLetterRules.Paid, 3));
            Assert.AreEqual("1 day late", ApeLetterRules.DaysLate(1));
            Assert.AreEqual("4 days late", ApeLetterRules.DaysLate(4));
        }

        [Test]
        public void TheBoard_SaysSomethingElseAsHeComesNearer()
        {
            Assert.AreEqual(3, new[] { 10, 5, 2 }.Select(s => ApeLetterRules.Pick(ApeLetterRules.Road, s, 0).Words).Distinct().Count());
        }

        [Test]
        public void Pictures_AreAllOnTheSheet()
        {
            foreach (string mood in new[] { "sweet", "cross", "hammer", "laugh" })
                for (int i = 0; i < 2; i++) Assert.IsTrue(ApePictures.Has($"ape-{mood}-{i}"), mood);
            foreach (string name in new[] { "paper", "board", "day-0", "day-1", "smash-0", "smash-1", "poof-0", "poof-1", "poof-2", "poof-3" }) Assert.IsTrue(ApePictures.Has(name), name);
            Assert.AreEqual(326f, ApePictures.Get("paper").rect.width, "the sheet was scaled on its way in");
            Assert.AreEqual(220f, ApePictures.Get("paper").rect.height, "the sheet was scaled on its way in");
        }
    }
}
