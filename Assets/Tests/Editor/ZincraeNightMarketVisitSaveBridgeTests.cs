using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeNightMarketVisitSaveBridgeTests
    {
        [TearDown]
        public void TearDown()
        {
            ZincraeNightMarketVisitSaveBridge.ClearForTests();
        }

        [Test]
        public void MissWithoutHearts_RemembersAnEmptyMarketForThisNightOnly()
        {
            ZincraeNightMarketVisitSaveBridge.ClearForTests();
            var host = new GameObject("EmptyNightTest");
            Random.State before = Random.state;
            try
            {
                var friendship = host.AddComponent<ZincraeFriendshipSystem>();
                friendship.RegisterInstanceForEditModeTests();
                friendship.ApplySavedState(0, false, false);
                var visits = host.AddComponent<ZincraeNightMarketSpawnController>();
                var resolve = typeof(ZincraeNightMarketSpawnController).GetMethod("TryResolveVisitSpawn",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Assert.IsNotNull(resolve);
                // Same miss as the CityIndoor player check. Replay it through the actual controller.
                Random.InitState(1);
                Random.State miss = Random.state;
                Assert.GreaterOrEqual(Random.value, ZincraeSpawnRules.GetSpawnChancePerNightMarket());
                Random.state = miss;
                Assert.IsTrue((bool)resolve.Invoke(visits, new object[] { host.scene }));
                int today = ZincraeNightMarketVisitSaveBridge.ResolveDayTick();
                Assert.IsTrue(ZincraeNightMarketVisitSaveBridge.TryGetVisitForDayTick(today, out var kind, out _),
                    "Leaving and returning must not give a second chance tonight");
                Assert.AreEqual(ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Empty, kind);
                Assert.IsFalse(ZincraeNightMarketVisitSaveBridge.TryGetVisitForDayTick(today + 1, out _, out _));
            }
            finally
            {
                Random.state = before;
                Object.DestroyImmediate(host);
            }
        }

        [TestCase(0)]
        [TestCase(4)]
        public void MissingOrUnknownKind_IsNotAVisit(int value)
        {
            ZincraeNightMarketVisitSaveBridge.CaptureVisit(42, (ZincraeNightMarketVisitSaveBridge.VisitSpawnKind)value, 0);
            Assert.IsFalse(ZincraeNightMarketVisitSaveBridge.TryGetVisitForDayTick(42, out _, out _));
        }

        [Test]
        public void CaptureVisit_RestoresZincraeSpawnForSameDayTick()
        {
            ZincraeNightMarketVisitSaveBridge.CaptureVisit(42, ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Zincrae, 2);

            Assert.IsTrue(ZincraeNightMarketVisitSaveBridge.TryGetVisitForDayTick(
                42,
                out ZincraeNightMarketVisitSaveBridge.VisitSpawnKind kind,
                out int rolls));
            Assert.AreEqual(ZincraeNightMarketVisitSaveBridge.VisitSpawnKind.Zincrae, kind);
            Assert.AreEqual(2, rolls);
        }
    }
}
