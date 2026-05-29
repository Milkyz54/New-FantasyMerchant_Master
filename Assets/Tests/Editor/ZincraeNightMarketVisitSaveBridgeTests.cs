using FantasyMerchant.NPC;
using NUnit.Framework;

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
