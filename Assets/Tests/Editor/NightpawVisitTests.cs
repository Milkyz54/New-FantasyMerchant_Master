using System.Collections.Generic;
using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NightpawVisitTests
    {
        [Test]
        public void FirstTwentyDaysAndTwelfthEligibleDay()
        {
            var book = DebtJournal.Start(1);
            for (int day = 1; day <= 27; day++)
            {
                bool expected = day == 10 || day == 27;
                Assert.AreEqual(expected, book.Wagon.Dawn(day, book, WagonLure.None, 99, false));
                book = JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(book)).Copy();
                Assert.AreEqual(expected, book.Wagon.Dawn(day, book, WagonLure.Dragon, 0, false));
            }
        }

        [Test]
        public void RaidAndHigherPriorityPostponeVisit()
        {
            var book = DebtJournal.Start(50);
            var w = book.Wagon;
            Assert.True(w.Dawn(52, book, WagonLure.None, 99, false));
            Assert.False(w.AtDoor(52, 13, false));
            Assert.True(w.AtDoor(52, 14, false));
            Assert.False(w.AtDoor(52, 16, true));
            Assert.False(w.AtDoor(52, 17, false));
            w.RaidAtClosing(52);
            Assert.False(w.Dawn(53, book, WagonLure.None, 99, true));
            Assert.True(w.Dawn(54, book, WagonLure.None, 99, false));
            for (int day = 55; day <= 59; day++) Assert.False(w.Dawn(day, book, WagonLure.None, 0, false));
            Assert.True(w.Dawn(60, book, WagonLure.None, 0, false));
        }

        [TestCase(WagonLure.None, 12)]
        [TestCase(WagonLure.Common, 18)]
        [TestCase(WagonLure.Rare, 24)]
        [TestCase(WagonLure.Dragon, 45)]
        public void Lure(WagonLure lure, int chance)
        {
            var book = DebtJournal.Start(1);
            Assert.AreEqual(chance, NightpawVisit.Chance(lure, book));
            book.RecordPage(1);
            book.Collect(DebtClue.Bell, 3);
            book.Collect(DebtClue.Collar, 10);
            book.Answer(1, DebtClue.Bell, DebtClue.Collar, 2, 10);
            Assert.AreEqual(chance + (lure == WagonLure.None ? 0 : 3), NightpawVisit.Chance(lure, book));
        }

        [Test]
        public void ShipmentUsesRealHarvestIdsAndCurrentStock()
        {
            var list = new Dictionary<string, int> { ["Tomato"] = 20, ["Cucumber"] = 20, ["Grass"] = 20 };
            Assert.False(NightpawVisit.Accepts(list, _ => 100));
            list["Grass"] = 10;
            list["RedBeanSeed"] = 10;
            Assert.False(NightpawVisit.Accepts(list, _ => 100));
            list.Remove("RedBeanSeed");
            list["RedBean"] = 10;
            Assert.True(NightpawVisit.Accepts(list, _ => 20));
            Assert.False(NightpawVisit.Accepts(list, id => id == "Tomato" ? 19 : 20));
            list["Tomato"] = 21;
            list["Grass"] = 9;
            Assert.False(NightpawVisit.Accepts(list, _ => 100));
        }
    }
}
