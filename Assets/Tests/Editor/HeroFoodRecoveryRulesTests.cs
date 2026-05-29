using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroFoodRecoveryRulesTests
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            ItemDatabase.EnsureLoaded();
        }

        [Test]
        public void GrilledFish_HasHpBonus()
        {
            Assert.IsTrue(ItemDatabase.TryGetItem("GrilledFish", out ItemDbEntry entry));
            Assert.AreEqual(30, entry.hpBonus);
            Assert.IsTrue(HeroFoodRecoveryRules.HasRecoveryBonus(entry));
        }

        [Test]
        public void FriedEgg_NoRecoveryBonus()
        {
            Assert.IsTrue(ItemDatabase.TryGetItem("FriedEgg", out ItemDbEntry entry));
            Assert.IsFalse(HeroFoodRecoveryRules.HasRecoveryBonus(entry));
        }

        [Test]
        public void ComputeAppliedHp_DoesNotExceedRoom()
        {
            Assert.AreEqual(10, HeroFoodRecoveryRules.ComputeAppliedHp(90f, 100f, 30));
            Assert.AreEqual(0, HeroFoodRecoveryRules.ComputeAppliedHp(100f, 100f, 30));
        }

        [Test]
        public void ChickenSalad_HasStaminaBonus()
        {
            Assert.IsTrue(ItemDatabase.TryGetItem("ChickenSalad", out ItemDbEntry entry));
            Assert.AreEqual(30, entry.staminaBonus);
            Assert.AreEqual(25, HeroFoodRecoveryRules.ComputeAppliedStamina(170f, 195f, entry.staminaBonus));
        }
    }
}
