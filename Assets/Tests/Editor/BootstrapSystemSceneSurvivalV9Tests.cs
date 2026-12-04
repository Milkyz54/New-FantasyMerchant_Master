using System.Reflection;
using System.Text.RegularExpressions;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2 — the income systems have to still exist after the player walks through a door.
    ///
    /// <para>Found during the §9.2 playtest on 2026-12-04, after two rounds that looked like a balance
    /// problem. GameBootstrapper spawns PassiveIncomeSystem and CityBuildingSystem on root GameObjects
    /// via EnsureComponent; neither is DontDestroyOnLoad and neither appears in any scene, so the first
    /// single-scene load destroyed both. GameBootstrapper itself survives, keeps the dead reference, and
    /// DailySettlementCoordinator's <c>passiveIncome != null</c> guard reads a destroyed component as
    /// null - so the income step was skipped without a word. Opex was still charged (BuildingSystem is
    /// kept alive) and the settlement still logged a line, which is why three rounds of console output
    /// looked like a day that had simply earned nothing.</para>
    ///
    /// <para>BootstrapOrphanSystemParentFix is the project's existing answer to exactly this bug - its
    /// own comment records BossHeartManager hitting it first. These tests pin the two systems §9.2 needs
    /// into that list, and pin the settlement to saying out loud when it skips paying.</para>
    /// </summary>
    public class BootstrapSystemSceneSurvivalV9Tests
    {
        private GameObject bootstrapGo;
        private GameObject orphanGo;

        [SetUp]
        public void SetUp()
        {
            bootstrapGo = new GameObject("__BootstrapHost_Test");
            GameBootstrapper bootstrap = bootstrapGo.AddComponent<GameBootstrapper>();
            SetBootstrapInstance(bootstrap);
        }

        [TearDown]
        public void TearDown()
        {
            SetBootstrapInstance(null);
            foreach (GameObject go in new[] { orphanGo, bootstrapGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();
        }

        /// <summary>
        /// The one that was actually broken: without this the daily settlement has nothing to pay
        /// building income through from the first door onwards.
        /// </summary>
        [Test]
        public void PassiveIncomeSystem_IsPulledUnderTheBootstrapThatSurvives()
        {
            orphanGo = new GameObject("PassiveIncomeSystem");
            orphanGo.AddComponent<PassiveIncomeSystem>();
            Assert.IsNull(orphanGo.transform.parent, "The spawned system starts as a root orphan.");

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreSame(
                bootstrapGo.transform,
                orphanGo.transform.parent,
                "Left at the root it is destroyed by the next scene load, and the income step goes quiet.");
        }

        /// <summary>
        /// CityBuildingSystem owns the city tier and the delinquency penalty - the two §9.2 factors the
        /// previous commit wired up. Dead, the resolver finds nothing and both factors are pinned at 1.
        /// </summary>
        [Test]
        public void CityBuildingSystem_IsPulledUnderTheBootstrapThatSurvives()
        {
            orphanGo = new GameObject("CityBuildingSystem");
            orphanGo.AddComponent<CityBuildingSystem>();

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreSame(bootstrapGo.transform, orphanGo.transform.parent);
        }

        /// <summary>
        /// CityFinanceSystem holds the active loan, the unpaid maintenance debt and the delinquent-day
        /// count. Losing it on a scene load meant TickDailyFinance never ran, so a loan taken from the
        /// Ape evaporated the next time the player walked through a door.
        /// </summary>
        [Test]
        public void CityFinanceSystem_IsPulledUnderTheBootstrapThatSurvives()
        {
            orphanGo = new GameObject("CityFinanceSystem");
            orphanGo.AddComponent<CityFinanceSystem>();

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreSame(bootstrapGo.transform, orphanGo.transform.parent);
        }

        /// <summary>
        /// Every bridge that reads delinquency - the Ape warning panel, the sleep panel, the repay
        /// bridge, the sabotage bridge - finds it with FindFirstObjectByType, so a dead one is not an
        /// error anywhere, just silence.
        /// </summary>
        [Test]
        public void DelinquencySystem_IsPulledUnderTheBootstrapThatSurvives()
        {
            orphanGo = new GameObject("DelinquencySystem");
            orphanGo.AddComponent<DelinquencySystem>();

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreSame(bootstrapGo.transform, orphanGo.transform.parent);
        }

        /// <summary>
        /// The whole daily settlement in one assertion. Settle() reads four systems, and each one that
        /// dies takes its step down in silence rather than raising anything, so they are listed together
        /// here: a future edit that keeps three of the four still fails.
        /// </summary>
        [Test]
        public void EverySystemTheDailySettlementReads_SurvivesTheSceneLoad()
        {
            var hosts = new[]
            {
                NewOrphan<PassiveIncomeSystem>("PassiveIncomeSystem"),
                NewOrphan<CityBuildingSystem>("CityBuildingSystem"),
                NewOrphan<CityFinanceSystem>("CityFinanceSystem"),
                NewOrphan<DelinquencySystem>("DelinquencySystem"),
            };

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            foreach (GameObject go in hosts)
            {
                Assert.AreSame(
                    bootstrapGo.transform,
                    go.transform.parent,
                    go.name + " is left at the root, so its settlement step goes quiet after one door.");
                Object.DestroyImmediate(go);
            }
        }

        private static GameObject NewOrphan<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.AddComponent<T>();
            return go;
        }

        /// <summary>A system the scene already placed somewhere must not be torn out of its hierarchy.</summary>
        [Test]
        public void ASystemThatAlreadyHasAParent_IsLeftWhereItIs()
        {
            var sceneParent = new GameObject("__ScenePlaced_Test");
            orphanGo = new GameObject("PassiveIncomeSystem");
            orphanGo.transform.SetParent(sceneParent.transform, false);
            orphanGo.AddComponent<PassiveIncomeSystem>();

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreSame(sceneParent.transform, orphanGo.transform.parent);
            Object.DestroyImmediate(sceneParent);
        }

        /// <summary>
        /// The silence is the part that cost the playtest rounds, not the missing gold. A skipped income
        /// step must name its reason, so the next console read takes seconds rather than a round.
        /// </summary>
        [Test]
        public void TheSkippedIncomeStep_SaysWhy_InsteadOfGoingQuiet()
        {
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();

            LogAssert.Expect(LogType.Log, new Regex(@"\[BuildingIncome\] skipped - not a real play day"));

            DailySettlementCoordinator.Settle(1, null, null, null);
        }

        /// <summary>
        /// The finance step has the same problem the income step had: on a save with no loan and
        /// nothing unlocked, "nothing changed" is both the correct outcome and what a dead system
        /// looks like. It has to name which one it was, or the playtest cannot fail.
        /// </summary>
        [Test]
        public void TheSkippedFinanceStep_SaysWhy_InsteadOfGoingQuiet()
        {
            DailySettlementCoordinator.ResetForTests();
            ActivePlayDayTracker.ResetForNewDay();

            LogAssert.Expect(LogType.Log, new Regex(@"\[CityFinance\] skipped - no CityFinanceSystem"));

            DailySettlementCoordinator.Settle(2, null, null, null);
        }

        private static void SetBootstrapInstance(GameBootstrapper value)
        {
            PropertyInfo property = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(property, "GameBootstrapper.Instance was renamed; this guard needs updating.");
            property.GetSetMethod(true).Invoke(null, new object[] { value });
        }
    }
}
