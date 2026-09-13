using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>FT-2b: depletion store remembers depleted node spots across scene reloads.</summary>
    public sealed class FarmGatherDepletionStoreTests
    {
        [SetUp]
        public void Reset()
        {
            FarmGatherDepletionStore.ResetForTests();
        }

        [Test]
        public void MarkAndQuery_ReturnsRecordedDay()
        {
            FarmGatherDepletionStore.MarkDepleted("Main", new Vector3(5f, 3f, 0f), 12);
            Assert.IsTrue(FarmGatherDepletionStore.TryGetDepletedDay("Main", new Vector3(5f, 3f, 0f), out int day));
            Assert.AreEqual(12, day);
        }

        [Test]
        public void Query_TolerantToSmallPositionDrift()
        {
            FarmGatherDepletionStore.MarkDepleted("Main", new Vector3(5.0f, 3.0f, 0f), 7);
            // A tiny re-spawn drift still maps to the same rounded key.
            Assert.IsTrue(FarmGatherDepletionStore.TryGetDepletedDay("Main", new Vector3(5.12f, 2.91f, 0f), out int day));
            Assert.AreEqual(7, day);
        }

        [Test]
        public void Clear_RemovesEntry()
        {
            FarmGatherDepletionStore.MarkDepleted("Main", new Vector3(5f, 3f, 0f), 3);
            FarmGatherDepletionStore.ClearDepleted("Main", new Vector3(5f, 3f, 0f));
            Assert.IsFalse(FarmGatherDepletionStore.TryGetDepletedDay("Main", new Vector3(5f, 3f, 0f), out _));
        }

        [Test]
        public void DistinctScenesAndSpotsDoNotCollide()
        {
            FarmGatherDepletionStore.MarkDepleted("Main", new Vector3(5f, 3f, 0f), 1);
            FarmGatherDepletionStore.MarkDepleted("ForestZone", new Vector3(5f, 3f, 0f), 2);
            FarmGatherDepletionStore.MarkDepleted("Main", new Vector3(-4f, 1f, 0f), 3);

            Assert.IsTrue(FarmGatherDepletionStore.TryGetDepletedDay("Main", new Vector3(5f, 3f, 0f), out int a));
            Assert.IsTrue(FarmGatherDepletionStore.TryGetDepletedDay("ForestZone", new Vector3(5f, 3f, 0f), out int b));
            Assert.IsTrue(FarmGatherDepletionStore.TryGetDepletedDay("Main", new Vector3(-4f, 1f, 0f), out int c));
            Assert.AreEqual(1, a);
            Assert.AreEqual(2, b);
            Assert.AreEqual(3, c);
        }
    }
}
