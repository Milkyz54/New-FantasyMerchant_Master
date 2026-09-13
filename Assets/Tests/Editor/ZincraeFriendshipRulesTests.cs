using FantasyMerchant.Hero;
using FantasyMerchant.NPC;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ZincraeFriendshipRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
        }

        [Test]
        public void TryGetHeartsForMushroom_KnownIds()
        {
            Assert.IsTrue(ZincraeFriendshipRules.TryGetHeartsForMushroom("CommonMushroom", out int c));
            Assert.AreEqual(1, c);
            Assert.IsTrue(ZincraeFriendshipRules.TryGetHeartsForMushroom("GoldenMushroom", out int g));
            Assert.AreEqual(5, g);
            Assert.IsTrue(ZincraeFriendshipRules.TryGetHeartsForMushroom("PoisonousMushroom", out int p));
            Assert.AreEqual(-1, p);
        }

        [Test]
        public void ClampHearts_StaysWithinMax()
        {
            Assert.AreEqual(10, ZincraeFriendshipRules.ClampHearts(99));
            Assert.AreEqual(0, ZincraeFriendshipRules.ClampHearts(-3));
            Assert.AreEqual(8, ZincraeFriendshipRules.ClampHearts(8));
        }

        [Test]
        public void IsRejectedGift_PoisonAndUnknown()
        {
            Assert.IsTrue(ZincraeFriendshipRules.IsRejectedGift("PoisonousMushroom"));
            Assert.IsFalse(ZincraeFriendshipRules.IsRejectedGift("CommonMushroom"));
            Assert.IsTrue(ZincraeFriendshipRules.IsRejectedGift("NotAMushroom"));
        }

        [Test]
        public void ResolveTierLabel_MatchesDataBands()
        {
            Assert.AreEqual("Stranger", ZincraeFriendshipRules.ResolveTierLabel(0));
            Assert.AreEqual("Acquaintance", ZincraeFriendshipRules.ResolveTierLabel(3));
            Assert.AreEqual("Trusted", ZincraeFriendshipRules.ResolveTierLabel(10));
        }
    }
}
