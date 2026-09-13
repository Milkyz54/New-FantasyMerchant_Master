using FantasyMerchant.Hero;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroExpDungeonKillRulesTests
    {
        [Test]
        public void GetBaseKillExp_Slime_IsFour()
        {
            Assert.AreEqual(4, HeroExpDungeonKillRules.GetBaseKillExp("MS001"));
        }

        [Test]
        public void GetBaseKillExp_Phantom_IsThirtyFive()
        {
            Assert.AreEqual(35, HeroExpDungeonKillRules.GetBaseKillExp("MS007"));
        }

        [Test]
        public void ApplyNightMultiplier_RoundsUpSlimeBonus()
        {
            Assert.AreEqual(4, HeroExpDungeonKillRules.ApplyNightMultiplier(4, true));
        }

        [Test]
        public void GetFloorClearBonus_FloorThree_IsForty()
        {
            Assert.AreEqual(40, HeroExpDungeonKillRules.GetFloorClearBonus(3));
        }
    }
}
