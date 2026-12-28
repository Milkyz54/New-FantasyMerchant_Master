using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DebtMorningTests
    {
        [Test]
        public void OnlyOneFishForAnEligibleMorning()
        {
            var j = DebtJournal.Start(1);
            j.Wagon.ObserveMorning(10,j);
            Assert.True(j.Wagon.Arrives(10));
            Assert.False(j.Wagon.Offer(14,j,WagonLure.Common));
            Assert.True(j.Wagon.Offer(15,j,WagonLure.Rare));
            Assert.False(j.Wagon.Offer(15,j,WagonLure.Dragon));
            var retry = JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(j));
            Assert.AreEqual(WagonLure.Rare,retry.Wagon.OfferedFor(16));
            Assert.False(retry.Wagon.Offer(15,retry,WagonLure.Dragon));
            for(int d=16;d<=120;d++)
            {
                j.Wagon.ObserveMorning(d,j);
                retry.Wagon.ObserveMorning(d,retry);
                Assert.AreEqual(j.Wagon.Arrives(d),retry.Wagon.Arrives(d));
            }
        }

        [Test]
        public void ReturnToMainDoesNotSkipWaitingDays()
        {
            var j = DebtJournal.Start(1);
            j.Wagon.ObserveMorning(10,j);
            var copy = j.Copy();
            for(int d=11;d<=40;d++) j.Wagon.ObserveMorning(d,j);
            copy.Wagon.ObserveMorning(40,copy);
            Assert.AreEqual(JsonUtility.ToJson(j), JsonUtility.ToJson(copy));
        }
    }
}
