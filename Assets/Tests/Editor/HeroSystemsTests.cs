using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Reflection;
using TMPro;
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
            SetField(roster, "switchCooldownDays", 1);

            roster.Initialize();
            Assert.IsTrue(roster.SetActiveDungeonHero("HERO_B"));
            Assert.IsFalse(roster.SetActiveDungeonHero("HERO_A"));
            Assert.Greater(roster.GetRemainingSwitchCooldownSeconds(), 0f);

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(heroB);
            Object.DestroyImmediate(rosterGo);
        }

        [Test]
        public void HeroRoster_Reinitialize_ResetsCooldown()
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
            Assert.Greater(roster.GetRemainingSwitchCooldownSeconds(), 0f);

            roster.Initialize();
            Assert.AreEqual(0f, roster.GetRemainingSwitchCooldownSeconds());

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
            var tableGo = new GameObject("heroSpecTable");

            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var exchange = exchangeGo.AddComponent<HeroGradeExchangeSystem>();
            var table = tableGo.AddComponent<HeroSpecializationBalanceTable>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", HeroGrade.C);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });
            SetField(roster, "specializationBalance", table);
            SetField(table, "specializationCsv", new TextAsset(
                "Specialization,CombatMultiplier,ResourceCostMultiplier,MarketProfitMultiplier\n" +
                "None,1.00,1.00,1.00\n" +
                "Berserker,1.35,1.25,1.00\n" +
                "Guardian,0.90,1.00,0.90\n" +
                "Trader,0.75,1.00,1.20\n"));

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
            Object.DestroyImmediate(tableGo);
        }

        [Test]
        public void HeroSpecialization_NonePath_DoesNotConsumeHeart()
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

            bool ok = exchange.ApplyHeartSpecialization("HERO_A", "HEART_T1", HeroSpecialization.None);
            Assert.IsFalse(ok);
            Assert.AreEqual(1, inventory.GetCount("HEART_T1"));

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(exchangeGo);
        }

        [Test]
        public void HeroGradeExchange_CanAutoResolveDependencies()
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
            exchange.Initialize(roster, inventory);
            inventory.AddItem("HEART_T2", 1);

            bool ok = exchange.ExchangeBossHeartForGrade("HERO_A", "HEART_T2");
            Assert.IsTrue(ok);
            Assert.AreEqual(HeroGrade.A, roster.Heroes[0].grade);
            Assert.AreEqual(0, inventory.GetCount("HEART_T2"));

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(exchangeGo);
        }

        [Test]
        public void HeroManagementPanel_InputValidation_WorksForExpectedFormats()
        {
            var panelGo = new GameObject("panel");
            var panel = panelGo.AddComponent<HeroManagementPanel>();

            var heroInputGo = new GameObject("heroInput");
            var heartInputGo = new GameObject("heartInput");
            var heroInput = heroInputGo.AddComponent<TMP_InputField>();
            var heartInput = heartInputGo.AddComponent<TMP_InputField>();
            SetField(panel, "heroIdInput", heroInput);
            SetField(panel, "heartIdInput", heartInput);

            heroInput.text = "invalid";
            heartInput.text = "HEART_T1";
            Assert.IsFalse(panel.CanExecuteSpecializationAction());

            heroInput.text = "HERO_A";
            heartInput.text = "HEART_T2";
            Assert.IsTrue(panel.CanExecuteSpecializationAction());

            heroInput.text = "HERO_B";
            heartInput.text = "HEART_X";
            Assert.IsFalse(panel.CanExecuteSpecializationAction());

            Object.DestroyImmediate(panelGo);
            Object.DestroyImmediate(heroInputGo);
            Object.DestroyImmediate(heartInputGo);
        }

        [Test]
        public void HeroRoster_DelinquentDebt_BlocksDungeonAndDefenseAssignments()
        {
            var rosterGo = new GameObject("roster");
            var financeGo = new GameObject("finance");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            var heroA = ScriptableObject.CreateInstance<HeroData>();
            var heroB = ScriptableObject.CreateInstance<HeroData>();
            SetField(heroA, "heroId", "HERO_A");
            SetField(heroA, "grade", HeroGrade.C);
            SetField(heroB, "heroId", "HERO_B");
            SetField(heroB, "grade", HeroGrade.B);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { heroA, heroB });
            SetField(roster, "cityFinance", finance);

            SetField(finance, "delinquentDays", 6);
            roster.Initialize();

            bool switchOk = roster.SetActiveDungeonHero("HERO_B");
            bool defenseOk = roster.AssignHeroToCityDefense("HERO_B", true);

            Assert.IsFalse(switchOk);
            Assert.IsFalse(defenseOk);

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(heroB);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(financeGo);
        }

        [Test]
        public void HeroRoster_Reroll_DoesNotMutateUnityGlobalRandomState()
        {
            var rosterGo = new GameObject("roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetField(hero, "heroId", "HERO_A");
            SetField(hero, "grade", HeroGrade.C);
            SetField(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });
            roster.Initialize();

            Random.InitState(12345);
            float expectedFirst = Random.value;
            float expectedSecond = Random.value;

            Random.InitState(12345);
            float actualFirst = Random.value;
            roster.RerollHeroGrade("HERO_A", 999);
            float actualSecond = Random.value;

            Assert.AreEqual(expectedFirst, actualFirst);
            Assert.AreEqual(expectedSecond, actualSecond);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(rosterGo);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
