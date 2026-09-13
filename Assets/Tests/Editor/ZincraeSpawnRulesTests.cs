using FantasyMerchant.Hero;
using FantasyMerchant.NPC;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeSpawnRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void RollZincraeSpawnsThisVisit_RespectsDataChance()
        {
            Assert.IsTrue(ZincraeSpawnRules.RollZincraeSpawnsThisVisit(0f));
            Assert.IsFalse(ZincraeSpawnRules.RollZincraeSpawnsThisVisit(0.99f));
        }

        [Test]
        public void ShouldSpawnNote_WhenRollFailsAndHeartsAtLeastOne()
        {
            Assert.IsTrue(ZincraeSpawnRules.ShouldSpawnNoteInsteadOfZincrae(3, false));
            Assert.IsFalse(ZincraeSpawnRules.ShouldSpawnNoteInsteadOfZincrae(0, false));
            Assert.IsFalse(ZincraeSpawnRules.ShouldSpawnNoteInsteadOfZincrae(5, true));
        }
    }
}
