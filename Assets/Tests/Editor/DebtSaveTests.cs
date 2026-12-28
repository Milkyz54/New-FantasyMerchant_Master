using FantasyMerchant.Core;
using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DebtSaveTests
    {
        private SaveSystem save;

        [SetUp]
        public void Create() => save = new GameObject("JournalTest").AddComponent<SaveSystem>();

        [TearDown]
        public void Cleanup() => Object.DestroyImmediate(save.gameObject);

        [TestCase(1, 0, 9)]
        [TestCase(9, 8, 9)]
        [TestCase(10, 9, 11)]
        [TestCase(120, 0, 121)]
        [TestCase(1, 119, 121)]
        public void LegacyDatesSurviveResave(int day, int elapsed, int expected)
        {
            var old = JsonUtility.FromJson<GameSaveFile>("{\"saveDataVersion\":1,\"currentDay\":" +
                day + ",\"totalGameDaysElapsed\":" + elapsed + "}");
            save.ApplySaveFile(old);
            Assert.AreEqual(expected, DebtSaveBridge.Current(save).ReceiptDay);
            var captured = save.CaptureCurrentState();
            captured.totalGameDaysElapsed = 200;
            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(captured)));
            Assert.AreEqual(expected + 1, DebtSaveBridge.Current(save).FirstWagonDay);
        }

        [Test]
        public void CapturedAndLoadedCopiesStayIndependent()
        {
            var j = DebtSaveBridge.Current(save);
            j.RecordPage(1);
            j.Collect(DebtClue.Bell, 3);
            j.Collect(DebtClue.Collar, 10);
            j.Wagon.Dawn(10, j, WagonLure.None, 99, false);
            j.Answer(1, DebtClue.Bell, DebtClue.Collar, 1, 10);
            var file = save.CaptureCurrentState();
            j.Wagon.RaidAtClosing(10);
            j.Answer(1, DebtClue.Bell, DebtClue.Collar, 2, 11);
            for (int i = 0; i < 2; i++)
            {
                save.ApplySaveFile(file);
                var restored = DebtSaveBridge.Current(save);
                Assert.True(restored.Wagon.Arrives(10));
                Assert.AreEqual(1, restored.Mistakes(1));
                Assert.AreEqual(DebtAnswer.WaitUntilTomorrow, restored.Answer(1, DebtClue.Bell, DebtClue.Collar, 2, 10));
                Assert.AreEqual(DebtAnswer.Solved, restored.Answer(1, DebtClue.Bell, DebtClue.Collar, 2, 11));
                restored.Wagon.RaidAtClosing(10);
            }
        }

        [Test]
        public void SeparateOwnersAndEmptyPayload()
        {
            var other = new GameObject("AnotherWorld").AddComponent<SaveSystem>();
            try
            {
                DebtSaveBridge.Current(save).Collect(DebtClue.Bell, 3);
                Assert.False(DebtSaveBridge.Current(other).Has(DebtClue.Bell));
                save.ApplySaveFile(new GameSaveFile { currentDay = 75, forgottenDebt = new DebtSaveSnapshot() });
                Assert.False(DebtSaveBridge.Current(save).Has(DebtClue.Bell));
                Assert.AreEqual(76, DebtSaveBridge.Current(save).ReceiptDay);
            }
            finally { Object.DestroyImmediate(other.gameObject); }
        }
    }
}
