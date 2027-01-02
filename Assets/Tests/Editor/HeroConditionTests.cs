using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HeroConditionTests
    {
        private PlayerStats stats;
        private static MethodInfo Method(string name) => typeof(HeroConditionSaveBridge)
            .GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static);
        private static HeroCondition Capture() => (HeroCondition)Method("Capture").Invoke(null, null);
        private static void Load(HeroCondition data) => Method("Load").Invoke(null, new object[] { data });

        [SetUp]
        public void SetUp()
        {
            FoodBuffRuntimeBridge.ClearForTests();
            stats = new GameObject("Condition test").AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(stats);
            stats.ApplyRuntimeVitals(0, 0, 130, 125);
        }

        [TearDown]
        public void TearDown()
        {
            FoodBuffRuntimeBridge.ClearForTests();
            Object.DestroyImmediate(stats.gameObject);
        }

        [Test]
        public void ExhaustionDoesNotPersistAsZero()
        {
            var saved = Capture();
            Assert.AreEqual(1, saved.hp);
            Assert.AreEqual(1, saved.stamina);
            Load(new HeroCondition { kept = true });
            Assert.AreEqual(1, stats.CurrentHp);
            Assert.AreEqual(1, stats.CurrentStamina);
        }

        [Test]
        public void FullUsesNewLimitsAndPartialValuesClamp()
        {
            Load(new HeroCondition { kept = true, hpFull = true, staminaFull = true, hp = 50, stamina = 50 });
            Assert.AreEqual(stats.MaxHp, stats.CurrentHp);
            Assert.AreEqual(stats.MaxStamina, stats.CurrentStamina);
            Load(new HeroCondition { kept = true, hp = 500, stamina = 500 });
            Assert.AreEqual(stats.MaxHp, stats.CurrentHp);
            Assert.AreEqual(stats.MaxStamina, stats.CurrentStamina);
        }

        [Test]
        public void CoffeeRoundTripFiltersExpiredEffectsAndLegacyClears()
        {
            Load(new HeroCondition { kept = true, refreshFraction = .625, effects = new[]
            {
                new HeroCondition.Effect { stat = FoodBuffStatKind.Refresh, percent = 30, secondsLeft = 45, ofAHouse = true },
                new HeroCondition.Effect { percent = 8, secondsLeft = 0 },
                new HeroCondition.Effect { percent = 4, secondsLeft = float.PositiveInfinity },
                null
            }});
            var saved = JsonUtility.FromJson<HeroCondition>(JsonUtility.ToJson(Capture()));
            Assert.AreEqual(1, saved.effects.Length);
            Assert.IsTrue(saved.effects[0].ofAHouse);
            Assert.AreEqual(45, saved.effects[0].secondsLeft, .01);
            Assert.AreEqual(.625, saved.refreshFraction, .001);
            Load(null);
            Assert.IsEmpty(FoodBuffRuntimeBridge.GetActiveSnapshot());
            Assert.AreEqual(stats.MaxHp, stats.CurrentHp);
            Assert.AreEqual(stats.MaxStamina, stats.CurrentStamina);
        }
    }
}
