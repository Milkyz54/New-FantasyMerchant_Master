using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class LoanSharkPersistenceTests
    {
        [Test]
        public void TryTakeLoan_IncreasesLedgerGoldByPrincipal()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "GOLD_TEST,400,0.10,4,0.10\n"));
            finance.Initialize(ledger, city, daily);

            int goldBefore = ledger.Gold;
            Assert.IsTrue(finance.TryTakeLoan("GOLD_TEST"));
            Assert.Greater(ledger.Gold, goldBefore);
            Assert.AreEqual(goldBefore + 400, ledger.Gold);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
        }

        [Test]
        public void SaveLoad_AfterTakeLoan_RestoresLoanState()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "PERSIST_LOAN,250,0.10,5,0.10\n"));
            finance.Initialize(ledger, city, daily);
            Assert.IsTrue(finance.TryTakeLoan("PERSIST_LOAN"));
            int debtBefore = finance.OutstandingLoanDebt;

            GameSaveFile file = save.CaptureCurrentState();
            finance.ClearLoanForTesting();
            Assert.IsFalse(finance.HasActiveLoan);

            save.ApplySaveFile(file);

            Assert.IsTrue(finance.HasActiveLoan);
            Assert.AreEqual(debtBefore, finance.OutstandingLoanDebt);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void SaveLoad_AfterRepayLoan_RestoresNoActiveLoan()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "REPAY_TEST,80,0.00,2,0.10\n"));
            finance.Initialize(ledger, city, daily);
            Assert.IsTrue(finance.TryTakeLoan("REPAY_TEST"));
            Assert.IsTrue(finance.TryRepayOutstandingDebt(500));
            Assert.IsFalse(finance.HasActiveLoan);

            GameSaveFile clearedFile = save.CaptureCurrentState();
            Assert.IsFalse(clearedFile.isLoanActive);

            Assert.IsTrue(finance.TryTakeLoan("REPAY_TEST"));
            Assert.IsTrue(finance.HasActiveLoan);

            save.ApplySaveFile(clearedFile);
            Assert.IsFalse(finance.HasActiveLoan);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void SaveLoad_AfterLoanMiss_DelinquencyAndDebtPersist()
        {
            var ledgerGo = new GameObject("ledger");
            var invGo = new GameObject("inventory");
            var cityGo = new GameObject("city");
            var dailyGo = new GameObject("daily");
            var financeGo = new GameObject("finance");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var inventory = invGo.AddComponent<InventorySystem>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var finance = financeGo.AddComponent<CityFinanceSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            inventory.Initialize();
            daily.Initialize();
            city.Initialize(ledger, inventory);
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            SetField(finance, "loanPlansCsv", new TextAsset(
                "PlanId,Principal,InterestRate,TermDays,MissPenaltyRate\n" +
                "MISS_LOAN,200,0.10,4,0.10\n"));
            finance.Initialize(ledger, city, daily);
            Assert.IsTrue(finance.TryTakeLoan("MISS_LOAN"));
            if (ledger.Gold > 0)
            {
                ledger.TryRecordExpense("TestDrain", ledger.Gold);
            }

            finance.TickDailyFinance();
            Assert.Greater(finance.DelinquentDays, 0, "Expected delinquency after missed installment.");
            int debtAfterMiss = finance.OutstandingLoanDebt;
            int delinq = finance.DelinquentDays;

            GameSaveFile file = save.CaptureCurrentState();
            Assert.IsTrue(file.isLoanActive);
            Assert.AreEqual(delinq, file.loanDelinquentDays);

            finance.ClearLoanForTesting();
            Assert.IsFalse(finance.HasActiveLoan);

            save.ApplySaveFile(file);

            Assert.IsTrue(finance.HasActiveLoan);
            Assert.AreEqual(debtAfterMiss, finance.OutstandingLoanDebt);
            Assert.AreEqual(delinq, finance.DelinquentDays);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(invGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(financeGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static void SetFieldValue(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            field.SetValue(target, value);
        }
    }
}
