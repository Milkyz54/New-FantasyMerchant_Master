using FantasyMerchant.City;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.4 revised (owner decision 2026-12-05) — the production and waste buildings must pay.
    ///
    /// <para>§9.4 set PR001-003 and WT001 to zero income on purpose: their return was supposed to be
    /// the material they produce. The BuildingDB entries still describe it - "+Wood auto", "+Iron
    /// auto", "+Crystal", "Recycle plants", each with a capacity - but no runtime code mentions any of
    /// those four ids, so nothing was ever produced. A new player with 5,000 who bought a Sawmill and a
    /// Livestock Pen was 1,600 down and paying upkeep on it forever.</para>
    ///
    /// <para>So they now earn 70% of the §9.3 rate: enough to not be a trap, visibly worse than a
    /// building that only earns, and leaving room to come back down if the production ever lands.
    /// The point of this file is the window, not the four numbers - those are pinned next door in
    /// <see cref="BuildingDailyIncomeOpexV9Tests"/>.</para>
    ///
    /// <para>It has landed for PR001-003 (owner, 2026-12-27; <see cref="BuildingProduction"/>): their gold is back to zero as §9.4
    /// says, and what they make must be worth its keep (§9.4 "คือต้นทุนที่ผลผลิตต้องคุ้มค่า"). They are paid in goods now, not less, so
    /// their window is the one of §9.3 again. WT001 still makes nothing and keeps its gold.</para>
    /// </summary>
    public sealed class ProductionBuildingIncomeV9Tests
    {
        /// <summary>A building that only earns pays itself back in 16-21 days (§9.3, k = 0.08-0.10).</summary>
        private const int FastestAllowedPaybackDays = 22;

        private const int SlowestAllowedPaybackDays = 30;

        [TestCase("PR001")]
        [TestCase("PR002")]
        [TestCase("PR003")]
        public void AWorkshop_IsPaidInGoods_ThatAreWorthTheirKeep(string buildingId)
        {
            BuildingEntryJson def = Read(buildingId);
            Assert.AreEqual(0, def.incomePerDay, $"{buildingId} is paid twice, in goods and in gold.");
            int goods = BuildingDailyEconomicsDisplayRules.ResolveGoodsPerDay(def);
            Assert.Greater(goods, def.opexPerDay, $"{buildingId} costs more upkeep ({def.opexPerDay}) than its goods are worth ({goods}).");

            int paybackDays = PaybackDays(def.npcBuyPrice, goods - def.opexPerDay);
            Assert.AreEqual(paybackDays, BuildingDailyEconomicsDisplayRules.ResolvePaybackDays(def), "the shop tells something else");
            Assert.That(paybackDays, Is.InRange(16, 21), $"{buildingId} pays back in {paybackDays} days; §9.3 wants 16-21.");
        }

        [TestCase("WT001")]
        public void TheyEarn_AndTheEarningBeatsTheirUpkeep(string buildingId)
        {
            BuildingEntryJson def = Read(buildingId);

            Assert.Greater(
                def.incomePerDay,
                0,
                $"{buildingId} is back to earning nothing. It produces nothing either - no runtime code "
                + "references it - so at zero it is a building that only takes.");
            Assert.Greater(
                def.incomePerDay - def.opexPerDay,
                0,
                $"{buildingId} costs more upkeep ({def.opexPerDay}) than it earns ({def.incomePerDay}).");
        }

        [TestCase("WT001")]
        public void TheyPayThemselvesBack_SlowerThanABuildingThatOnlyEarns(string buildingId)
        {
            BuildingEntryJson def = Read(buildingId);
            int net = def.incomePerDay - def.opexPerDay;
            Assert.Greater(net, 0, $"{buildingId} never pays itself back at all.");

            int paybackDays = PaybackDays(def.npcBuyPrice, net);
            Assert.GreaterOrEqual(
                paybackDays,
                FastestAllowedPaybackDays,
                $"{buildingId} pays back in {paybackDays} days, as fast as a dedicated earner. These are "
                + "meant to sit behind those, or there is no reason to buy a Tavern.");
            Assert.LessOrEqual(
                paybackDays,
                SlowestAllowedPaybackDays,
                $"{buildingId} takes {paybackDays} days to pay back, which is a trap again by a slower route.");
        }

        [Test]
        public void TheLivestockPen_StillEarnsNothingInGold()
        {
            // AF001 is the one of the five that is wired: AnimalFarmSystem.LivestockPenBuildingId. It
            // pays in produce, so gold income here would pay for the same building twice.
            Assert.AreEqual(
                0,
                Read("AF001").incomePerDay,
                "AF001 now earns gold on top of the animals it already produces.");
        }

        private static BuildingEntryJson Read(string buildingId)
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(
                BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def) && def != null,
                $"BuildingDB.json has no '{buildingId}'.");
            return def;
        }

        /// <summary>Whole days, rounded up: a part day of earnings pays nothing off.</summary>
        private static int PaybackDays(int price, int netPerDay)
        {
            return (price + netPerDay - 1) / netPerDay;
        }
    }
}
