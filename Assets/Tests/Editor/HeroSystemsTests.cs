using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSystemsTests
    {
        [Test]
        public void HeroRoster_CanSwitchDungeonHero_AndAssignCityDefense()
        {
            var rosterGo = new GameObject("roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();

            var heroA = ScriptableObject.CreateInstance<HeroData>();
            var heroB = ScriptableObject.CreateInstance<HeroData>();
            SetField(heroA, "heroId", "HERO_A");
            SetField(heroA, "grade", HeroGrade.C);
            SetField(heroB, "heroId", "HERO_B");
            SetField(heroB, "grade", HeroGrade.B);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { heroA, heroB });

            roster.Initialize();
            Assert.IsTrue(roster.SetActiveDungeonHero("HERO_B"));
            Assert.AreEqual("HERO_B", roster.ActiveDungeonHeroId);
            Assert.IsTrue(roster.AssignHeroToCityDefense("HERO_A", true));
            Assert.AreEqual(1, roster.GetCityDefenseHeroes().Count);

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(heroB);
            Object.DestroyImmediate(rosterGo);
        }

        [Test]
        public void HeroRoster_SwapHasCooldown()
        {
            var rosterGo = new GameObject("roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();

            var heroA = ScriptableObject.CreateInstance<HeroData>();
            var heroB = ScriptableObject.CreateInstance<HeroData>();
            SetField(heroA, "heroId", "HERO_A");
            SetField(heroA, "grade", HeroGrade.C);
            SetField(heroB, "heroId", "HERO_B");
            SetField(heroB, "grade", HeroGrade.B);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { heroA, heroB });
            SetField(roster, "switchCooldownSeconds", 600f);

            roster.Initialize();
            Assert.IsTrue(roster.SetActiveDungeonHero("HERO_B"));
            Assert.IsFalse(roster.SetActiveDungeonHero("HERO_A"));
            Assert.Greater(roster.GetRemainingSwitchCooldownSeconds(), 0f);

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(heroB);
            Object.DestroyImmediate(rosterGo);
        }

        [Test]
        public void HeroGradeExchange_ConsumesHeart_AndUpgradesGrade()
        {
            var rosterGo = new GameObject("roster");
            var invGo = new GameObject("inventory");
            var exchangeGo = new GameObject("exchange");

            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var exchange = exchangeGo.AddComponent<HeroGradeExchangeSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", HeroGrade.C);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            roster.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T2", 1);
            exchange.Initialize(roster, inventory);

            bool ok = exchange.ExchangeBossHeartForGrade("HERO_A", "HEART_T2");
            Assert.IsTrue(ok);
            Assert.AreEqual(0, inventory.GetCount("HEART_T2"));
            Assert.AreEqual(HeroGrade.A, roster.Heroes[0].grade);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(exchangeGo);
        }

        [Test]
        public void HeroGradeExchange_InvalidHero_DoesNotConsumeHeart()
        {
            var rosterGo = new GameObject("roster");
            var invGo = new GameObject("inventory");
            var exchangeGo = new GameObject("exchange");

            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var exchange = exchangeGo.AddComponent<HeroGradeExchangeSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", HeroGrade.C);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            roster.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            exchange.Initialize(roster, inventory);

            bool ok = exchange.ExchangeBossHeartForGrade("HERO_UNKNOWN", "HEART_T1");
            Assert.IsFalse(ok);
            Assert.AreEqual(1, inventory.GetCount("HEART_T1"));

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(exchangeGo);
        }

        [Test]
        public void HeroSpecialization_ConsumesHeart_AndAppliesTraderModifier()
        {
            var rosterGo = new GameObject("roster");
            var invGo = new GameObject("inventory");
            var exchangeGo = new GameObject("exchange");

            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var exchange = exchangeGo.AddComponent<HeroGradeExchangeSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", HeroGrade.C);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            roster.Initialize();
            inventory.Initialize();
            inventory.AddItem("HEART_T1", 1);
            exchange.Initialize(roster, inventory);

            bool ok = exchange.ApplyHeartSpecialization("HERO_A", "HEART_T1", HeroSpecialization.Trader);
            Assert.IsTrue(ok);
            Assert.AreEqual(0, inventory.GetCount("HEART_T1"));
            Assert.AreEqual(HeroSpecialization.Trader, roster.Heroes[0].specialization);
            Assert.Greater(roster.GetActiveHeroMarketProfitMultiplier(), 1f);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(exchangeGo);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
