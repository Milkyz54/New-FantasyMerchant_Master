using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Core combat math + <see cref="SimpleEnemy"/> HP rules (EditMode).
    /// </summary>
    public class CombatSystemTests
    {
        [Test]
        public void CombatResolver_ReducesDamageByDefense_AndFloorsAtOne()
        {
            const float eps = 1e-5f;
            Assert.AreEqual(6f, CombatResolver.ResolveDamage(10f, 4f), eps);
            Assert.AreEqual(1f, CombatResolver.ResolveDamage(10f, 10f), eps);
            Assert.AreEqual(1f, CombatResolver.ResolveDamage(2f, 10f), eps);
        }

        [Test]
        public void SimpleEnemy_TakeHit_ReducesHp_AndClampsAtZero()
        {
            GameObject go = new GameObject("CombatTestEnemy");
            SimpleEnemy enemy = go.AddComponent<SimpleEnemy>();
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(go);
            CombatEditModeTestUtil.EnsureSimpleEnemyHpForEditModeTest(enemy);

            float before = enemy.RemainingHp;
            Assert.Greater(before, 0f, "Enemy should spawn with positive HP before TakeHit.");
            enemy.TakeHit(7f);
            Assert.That(enemy.RemainingHp, Is.LessThan(before));
            Assert.That(enemy.RemainingHp, Is.GreaterThanOrEqualTo(0f));

            enemy.TakeHit(9999f);
            UnityEngine.Assertions.Assert.IsNull(go);

            if (go != null)
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
