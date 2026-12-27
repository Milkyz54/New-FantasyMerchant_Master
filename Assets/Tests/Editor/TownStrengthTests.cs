using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What the parks promise reaches the hero: fewer wounds, more critical hits, more stamina, a faster walk (owner, 2026-12-27).</summary>
    public sealed class TownStrengthTests
    {
        private GameObject host;

        [SetUp]
        public void SetUp()
        {
            BuildingCityBuffP2RuntimeStore.ClearForTests();
            BuildingCityBuffDefenseBridge.ResetForTests();
            FoodBuffRuntimeBridge.ClearForTests();
            host = new GameObject("Hero");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            BuildingCityBuffP2RuntimeStore.ClearForTests();
            BuildingCityBuffDefenseBridge.ResetForTests();
            FoodBuffRuntimeBridge.ClearForTests();
        }

        private static BuildingCityBuffTotals Of(params (string id, int copies)[] town)
        {
            BuildingDataCatalog.EnsureLoaded();
            BuildingCityBuffAggregateRules.TryCompute(BuildingDataCatalog.CityBuff, id =>
            {
                foreach ((string one, int copies) in town) if (one == id) return copies;
                return 0;
            }, out BuildingCityBuffTotals totals);
            return totals;
        }

        [Test]
        public void AWaterPark_GivesTheStaminaThatItsRowNames()
        {
            Assert.AreEqual(15, Of(("AM005", 1)).StaminaPercent);
            Assert.AreEqual(30, Of(("AM005", 5)).StaminaPercent, "there is a most, as for everything else");
            Assert.AreEqual(0, Of(("AM001", 1)).StaminaPercent);
        }

        [Test]
        public void StaminaGrowsWithTheTown_AndShrinksWithIt()
        {
            var hero = host.AddComponent<PlayerStats>();
            hero.ApplyRuntimeVitals(200f, 200f, 200f, 200f);
            BuildingCityBuffP2RuntimeStore.Set(Of(("AM005", 1)));
            hero.StretchStamina();
            Assert.AreEqual(230f, hero.MaxStamina, .01f);
            Assert.AreEqual(230f, hero.CurrentStamina, .01f, "a full bar stays full");
            hero.SpendStamina(130f);
            BuildingCityBuffP2RuntimeStore.Set(Of(("AM005", 1), ("AM006", 1)));
            hero.StretchStamina();
            Assert.AreEqual(253f, hero.MaxStamina, .01f, "the tenth of the Theme Park comes last of all");
            Assert.AreEqual(100f, hero.CurrentStamina, .01f, "and gives no stamina away");
            BuildingCityBuffP2RuntimeStore.ClearForTests();
            hero.StretchStamina();
            Assert.AreEqual(200f, hero.MaxStamina, .01f);
            Assert.AreEqual(100f, hero.CurrentStamina, .01f);
        }

        /// <summary>The next scene has a new hero in it who is told the numbers of the old one; the town's part must not be counted twice.</summary>
        [Test]
        public void GoingThroughADoor_DoesNotCountTheTownTwice()
        {
            var hero = host.AddComponent<PlayerStats>();
            hero.ApplyRuntimeVitals(200f, 200f, 200f, 200f);
            BuildingCityBuffP2RuntimeStore.Set(Of(("AM005", 1)));
            hero.StretchStamina();
            PlayerVitalsPersistSnapshot kept = PlayerVitalsScenePersistRules.Capture(hero);
            Assert.AreEqual(200f, kept.maxStamina, .01f);
            var other = new GameObject("Next");
            try
            {
                var next = other.AddComponent<PlayerStats>();
                next.StretchStamina();
                next.ApplyRuntimeVitals(kept.currentHp, kept.currentStamina, kept.maxHp, kept.maxStamina);
                Assert.AreEqual(230f, next.MaxStamina, .01f);
                Assert.AreEqual(230f, next.CurrentStamina, .01f);
            }
            finally
            {
                Object.DestroyImmediate(other);
            }
        }

        [Test]
        public void ManySmallHits_AreSoftenedAsMuchAsOneLargeOne()
        {
            int[] taken = { 0, 0 };
            for (int i = 0; i < 100; i++) taken[0] += BuildingCityBuffDefenseBridge.Soften(5, 10, 0);
            BuildingCityBuffDefenseBridge.ResetForTests();
            taken[1] = BuildingCityBuffDefenseBridge.Soften(500, 10, 0);
            Assert.AreEqual(450, taken[1]);
            Assert.AreEqual(450, taken[0], "a tenth less of a hundred hits of five");
            BuildingCityBuffDefenseBridge.ResetForTests();
            Assert.AreEqual(500, BuildingCityBuffDefenseBridge.Soften(500, 0, 0));
            Assert.AreEqual(405, BuildingCityBuffDefenseBridge.Soften(500, 10, 10), "a tenth less, and of that a tenth less");
        }

        [Test]
        public void AnArena_IsFeltInAFight()
        {
            var hero = host.AddComponent<PlayerStats>();
            hero.ApplyRuntimeVitals(200f, 200f, 200f, 200f);
            hero.TakeDamage(50);
            int plain = 200 - hero.CurrentHp;
            Assert.Greater(plain, 0);
            hero.ApplyRuntimeVitals(200f, 200f, 200f, 200f);
            BuildingCityBuffTotals arena = Of(("AM008", 1));
            Assert.AreEqual(10, arena.DefPercent);
            hero.SetCityAmusementBuffs(arena.AtkPercent, arena.DefPercent, arena.CritPercent, arena.AllStatsPercent);
            hero.TakeDamage(50);
            Assert.AreEqual(Mathf.FloorToInt(plain * .9f), 200 - hero.CurrentHp);
        }

        [Test]
        public void AGoodFright_AddsToTheAssassinsOwnQuarter()
        {
            Assert.AreEqual(.25f, HeroSwing.CriticalChance("HR005"), .0001f);
            Assert.AreEqual(0f, HeroSwing.CriticalChance("HR000"), .0001f);
            Assert.AreEqual(.05f, HeroSwing.CriticalChance("HR000", Of(("AM003", 1)).CritPercent), .0001f);
            Assert.AreEqual(.30f, HeroSwing.CriticalChance("HR005", 5), .0001f);
            Assert.AreEqual(.33f, HeroSwing.CriticalChance("HR005", 5, 10), .0001f);
            Assert.AreEqual(150f, HeroSwing.Damage("HR000", 100f, .04f, .05f), .01f);
            Assert.AreEqual(100f, HeroSwing.Damage("HR000", 100f, .06f, .05f), .01f);
        }

        [Test]
        public void AThemePark_MakesTheWalkATenthFasterToo()
        {
            BuildingCityBuffP2RuntimeStore.Set(Of(("AM006", 1)));
            Assert.AreEqual(1.1f, BuildingCityBuffSpeedBridge.GetSpeedMultiplier(), .0001f);
            BuildingCityBuffP2RuntimeStore.Set(Of(("AM006", 1), ("AM010", 1)));
            Assert.AreEqual(1.188f, BuildingCityBuffSpeedBridge.GetSpeedMultiplier(), .0001f);
        }
    }
}
