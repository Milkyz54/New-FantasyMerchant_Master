using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §10.4 — starting gold is 5,000 on a fresh save (owner approved 2026-12-04, down from 15,000).
    /// The point of the change is not the number: at 15,000 nobody ever had to borrow, so the Ape's
    /// overdue chain could never run in a real session. These pin both sides of that - low enough that
    /// the city is out of reach on day one, high enough that the opening of the game still works.
    /// </summary>
    public class StartingGoldV9Tests
    {
        private const int ExpectedStartingGold = 5000;

        /// <summary>The constant is private; read it the way the bootstrap would, not a copy of the number.</summary>
        private static int ReadDefaultPlayStartingGold()
        {
            FieldInfo field = typeof(GameBootstrapper)
                .GetField("DefaultPlayStartingGold", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(
                field,
                "GameBootstrapper.DefaultPlayStartingGold is gone. It is a locked file - if it was renamed "
                + "on purpose, point this test at the new name rather than deleting it.");
            return (int)field.GetRawConstantValue();
        }

        private static int BuyPrice(string buildingId)
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(
                BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def) && def != null,
                $"BuildingDB.json has no '{buildingId}'.");
            return def.npcBuyPrice;
        }

        [Test]
        public void AFreshSave_Starts_WithFiveThousandGold()
        {
            Assert.AreEqual(
                ExpectedStartingGold,
                ReadDefaultPlayStartingGold(),
                "Starting gold was changed. 15,000 is the value this was lowered from on purpose - "
                + "at that level the loan shark never mattered.");
        }

        [Test]
        public void StartingGold_StillAffords_TheFirstIncomeBuilding()
        {
            // SV001 Tavern is the cheapest building that earns anything (150G). If starting gold ever
            // drops below the opening purchase the player has no way to begin earning at all, which is a
            // softlock, not difficulty.
            int tavern = BuyPrice("SV001");
            Assert.Less(
                tavern,
                ReadDefaultPlayStartingGold(),
                $"The cheapest income building (SV001, {tavern}G) is no longer affordable at the start.");
        }

        [Test]
        public void StartingGold_DoesNotCover_AWholeStarterCity()
        {
            // The reason for the change: a nine-building opening runs to about 6,500G. Starting gold has
            // to sit below that, or the loan is decoration again.
            string[] opening = { "SE003", "AM006", "EC003", "AM004", "SE001", "EC001", "SV001", "SV002", "SV003" };
            int total = 0;
            for (int i = 0; i < opening.Length; i++)
            {
                total += BuyPrice(opening[i]);
            }

            Assert.Greater(
                total,
                ReadDefaultPlayStartingGold(),
                $"A full opening build-out costs {total}G, which starting gold now covers outright. "
                + "Borrowing is optional again and the Ape never shows up.");
        }

        [Test]
        public void TheStarterLoan_IsWorthMoreThanStartingGold()
        {
            // 10,000 borrowed against 5,000 in hand makes borrowing a real decision rather than a rounding
            // error on a pile the player already has. Read the plan from the CSV, not from a literal here.
            CityFinanceSystem finance = new UnityEngine.GameObject("__StartingGoldTest_Finance")
                .AddComponent<CityFinanceSystem>();
            try
            {
                // Awake does not run on AddComponent in edit mode and the plans are only read inside
                // Initialize, which would drag in a ledger and the city system for no gain here. Drive
                // the loader itself so the numbers still come from LoanPlans.csv through the real parser.
                typeof(CityFinanceSystem)
                    .GetMethod("LoadLoanPlans", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(finance, null);

                Assert.IsTrue(
                    finance.TryGetLoanPlanTerms("STARTER_LOAN", out CityFinanceSystem.LoanPlanTerms terms),
                    "STARTER_LOAN is missing from LoanPlans.csv.");
                Assert.Greater(
                    terms.principal,
                    ReadDefaultPlayStartingGold(),
                    $"STARTER_LOAN lends {terms.principal}G against {ReadDefaultPlayStartingGold()}G in hand. "
                    + "When the loan is smaller than the opening purse there is no reason to take it.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(finance.gameObject);
            }
        }
    }
}
