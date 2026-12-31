using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DebtJournalTests
    {
        [Test]
        public void DailyNewsStaysOnReloadAndNeverRepeatsWithinFifteenDays()
        {
            var journal=DebtJournal.Start(1);
            var previous=new int[DebtJournal.Rumors];
            for(int day=1;day<=180;day++)
            {
                int id=journal.DailyRumor(day,day%6==0);
                Assert.That(id,Is.InRange(0,DebtJournal.Rumors-1));
                Assert.True(previous[id]==0 || day-previous[id]>15);
                previous[id]=day;
                journal=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(journal.Copy()));
                Assert.AreEqual(id,journal.DailyRumor(day,day%6!=0));
            }
            var visitor=DebtJournal.Start(1);
            Assert.True(visitor.Fourth.Dawn(30,false,true,99));
            Assert.That(visitor.DailyRumor(30),Is.InRange(15,19));
        }

        [TestCase(1, 9)]
        [TestCase(8, 9)]
        [TestCase(9, 9)]
        [TestCase(10, 11)]
        [TestCase(150, 151)]
        public void Arrival(int start, int receipt)
        {
            var journal = DebtJournal.Start(start);
            Assert.False(journal.Collect(DebtClue.Bell, 2));
            Assert.False(journal.Collect(DebtClue.Letter, 4));
            Assert.False(journal.Collect(DebtClue.Receipt, receipt - 1));
            Assert.True(journal.Collect(DebtClue.Receipt, receipt));
            Assert.False(journal.Collect(DebtClue.Receipt, receipt));
            Assert.AreEqual(receipt + 1, journal.FirstWagonDay);
            Assert.False(journal.Collect(DebtClue.Collar, receipt + 1));
            Assert.True(journal.RecordPage(1));
            Assert.True(journal.Collect(DebtClue.Collar, receipt + 1));
            Assert.True(journal.Collect(DebtClue.Bell, receipt + 2));
            Assert.True(journal.Collect(DebtClue.Letter, receipt + 2));
        }

        [TestCase("234"), TestCase("243"), TestCase("324"), TestCase("342"), TestCase("423"), TestCase("432")]
        public void LedgerOrder(string order)
        {
            var j = DebtJournal.Start(1);
            Assert.False(j.RecordPage(2));
            Assert.True(j.RecordPage(1));
            foreach (char page in order)
            {
                Assert.False(j.RecordPage(5));
                Assert.True(j.RecordPage(page - 48));
            }
            Assert.True(j.RecordPage(5));
            Assert.False(j.RecordPage(5));
        }

        [Test]
        public void AnswersAndRewardsAreSingleUse()
        {
            var j = DebtJournal.Start(1);
            j.RecordPage(1);
            for (int i = 0; i < 12; i++) Assert.True(j.Collect((DebtClue)i, 80));
            Assert.AreEqual(DebtAnswer.Unavailable, j.Answer(5, DebtClue.Letter, DebtClue.Note, 2, 80));
            Assert.Zero(j.FishBonus);
            var pairs = new[] { "AB2", "DE3", "GH1", "IJ4", "CF2", "KL3" };
            for (int i = 0; i < pairs.Length; i++)
            {
                string p = pairs[i];
                var first = (DebtClue)(p[0] - 65);
                var second = (DebtClue)(p[1] - 65);
                Assert.AreEqual(DebtAnswer.Solved, j.Answer(i + 1, second, first, p[2] - 48, 80));
                Assert.AreEqual(DebtAnswer.Unavailable, j.Answer(i + 1, first, second, p[2] - 48, 81));
            }
            Assert.AreEqual(3, j.FishBonus);
        }

        [Test]
        public void SaveCopyAndRetry()
        {
            var j = DebtJournal.Start(1);
            var a = DebtClue.Bell;
            var b = DebtClue.Collar;
            j.Collect(a, 3);
            Assert.AreEqual(DebtAnswer.Unavailable, j.Answer(1, a, b, 2, 10));
            j.RecordPage(1);
            j.Collect(b, 10);
            var before = j.Copy();
            for (int day = 10; day <= 12; day++)
            {
                Assert.IsNull(j.Underline(1));
                Assert.AreEqual(DebtAnswer.Incorrect, j.Answer(1, a, b, 1, day));
                j = JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(j)).Copy();
                Assert.AreEqual(DebtAnswer.WaitUntilTomorrow, j.Answer(1, a, b, 2, day));
            }
            Assert.Zero(before.Mistakes(1));
            Assert.AreEqual(a, j.Underline(1));
            Assert.AreEqual(DebtAnswer.Solved, j.Answer(1, a, b, 2, 13));
            Assert.IsNull(j.Underline(1));
        }
    }
}
