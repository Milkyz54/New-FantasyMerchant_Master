using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 C01 (§22): 1 stamina per attack that connects, 0 on a miss. The cost is a code constant so the
    /// legacy serialized <c>attackStaminaCost: 5</c> in scenes cannot override it.
    /// Real attack path (PlayerController.TryAttack) is covered by PlayMode AttackStaminaCostV9PlayModeTests.
    /// </summary>
    public class AttackStaminaCostV9Tests
    {
        [Test]
        public void ResolveCost_Hit_IsOne()
        {
            Assert.AreEqual(1f, PlayerAttackStaminaRules.ResolveCost(hitMonster: true));
            Assert.AreEqual(1f, PlayerAttackStaminaRules.StaminaCostPerConnectedHit);
            Assert.AreEqual(1f, PlayerAttackStaminaRules.StaminaRequiredToAttack);
        }

        [Test]
        public void ResolveCost_Miss_IsZero()
        {
            Assert.AreEqual(0f, PlayerAttackStaminaRules.ResolveCost(hitMonster: false));
        }

        [Test]
        public void PlayerController_And_PlayerCombat_NoLongerSerializeAttackStaminaCost()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            Assert.IsNull(typeof(PlayerController).GetField("attackStaminaCost", flags),
                "scene value attackStaminaCost: 5 must not be able to override the V9 constant");
            Assert.IsNull(typeof(PlayerCombat).GetField("attackStaminaCost", flags));
        }

        [Test]
        public void TenHits_CostTen_TenMisses_CostZero()
        {
            float spent = 0f;
            for (int i = 0; i < 10; i++)
            {
                spent += PlayerAttackStaminaRules.ResolveCost(true);
            }

            Assert.AreEqual(10f, spent);

            spent = 0f;
            for (int i = 0; i < 10; i++)
            {
                spent += PlayerAttackStaminaRules.ResolveCost(false);
            }

            Assert.AreEqual(0f, spent);
        }
    }
}
