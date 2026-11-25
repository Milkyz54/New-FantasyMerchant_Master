using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 C01 (§22): attacking a monster costs 1 stamina per connected hit (misses cost 0).
    /// Verifies the code defaults of both attack paths (PlayerController fallback + PlayerCombat module).
    /// Scene-serialized overrides are verified separately once the scene update is approved.
    /// </summary>
    public class AttackStaminaCostV9Tests
    {
        private static float ReadCost(Component component)
        {
            FieldInfo field = component.GetType().GetField("attackStaminaCost", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, component.GetType().Name + " must expose attackStaminaCost");
            return (float)field.GetValue(component);
        }

        [Test]
        public void PlayerController_DefaultAttackStaminaCost_IsOne()
        {
            var go = new GameObject("v9-c01-controller");
            try
            {
                var controller = go.AddComponent<PlayerController>();
                Assert.AreEqual(1f, ReadCost(controller));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void PlayerCombat_DefaultAttackStaminaCost_IsOne()
        {
            var go = new GameObject("v9-c01-combat");
            try
            {
                go.AddComponent<Rigidbody2D>();
                var combat = go.AddComponent<PlayerCombat>();
                Assert.AreEqual(1f, ReadCost(combat));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
