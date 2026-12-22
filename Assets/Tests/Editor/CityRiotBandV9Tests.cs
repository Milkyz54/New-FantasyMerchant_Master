using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §9.2-BAL1 — the Riot band was a trap, and a silent one.
    ///
    /// <para>21 of BuildingDB's 38 buildings score under 20, and city happiness is a plain average of
    /// what is placed. A player who built one animal pen sat at 11 and was therefore in Riot, which
    /// sets <c>blockProduction</c> and zeroes every building's income at once - with nothing on any
    /// screen saying so. The §9.2 playtest spent a round reading that as a broken formula.</para>
    ///
    /// <para>Riot now ends at 9 instead of 19, and Unhappy reaches down to 10 to meet it. Both halves
    /// matter: leaving Unhappy at 20 would open a dead band at 10-19 where no rule matches and
    /// <see cref="CityScoreManager.GetPassiveIncomeMultiplier"/> falls through to its 1.0 default -
    /// accidentally paying an unhappy city better than a merely mediocre one.</para>
    /// </summary>
    public sealed class CityRiotBandV9Tests
    {
        private readonly List<GameObject> spawned = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
            DestroyStrays<CityScoreManager>();
            DestroyStrays<BuildingSystem>();
            ResetSingleton(typeof(CityScoreManager));
            ResetSingleton(typeof(BuildingSystem));
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < spawned.Count; i++)
            {
                if (spawned[i] != null)
                {
                    Object.DestroyImmediate(spawned[i]);
                }
            }

            spawned.Clear();
            DestroyStrays<CityScoreManager>();
            DestroyStrays<BuildingSystem>();
            ResetSingleton(typeof(CityScoreManager));
            ResetSingleton(typeof(BuildingSystem));
        }

        // ---------- the band table itself ----------

        /// <summary>
        /// The guard that would have caught the mistake this change invites: move Riot's ceiling and
        /// forget Unhappy's floor, and scores 10-19 match nothing at all.
        /// </summary>
        [Test]
        public void EveryScoreFromZeroToHundred_MatchesExactlyOneBand()
        {
            SentimentBandJson[] bands = BuildingDataCatalog.Rules.sentimentBands;

            for (int score = 0; score <= 100; score++)
            {
                int matches = 0;
                for (int i = 0; i < bands.Length; i++)
                {
                    if (score >= bands[i].minInclusive && score <= bands[i].maxInclusive)
                    {
                        matches++;
                    }
                }

                Assert.AreEqual(1, matches,
                    "Happiness " + score + " matched " + matches + " bands. A gap falls through to the "
                    + "1.0 default and an overlap pays whichever band is listed first.");
            }
        }

        /// <summary>Riot has to stop below 10, or the starter city is still blocked.</summary>
        [Test]
        public void OnlyRiotBlocksProduction_AndItEndsAtNine()
        {
            SentimentBandJson[] bands = BuildingDataCatalog.Rules.sentimentBands;
            SentimentBandJson riot = null;
            int blockers = 0;

            for (int i = 0; i < bands.Length; i++)
            {
                if (bands[i].blockProduction)
                {
                    blockers++;
                    riot = bands[i];
                }
            }

            Assert.AreEqual(1, blockers, "Exactly one band may switch all income off.");
            Assert.AreEqual(0, riot.minInclusive);
            Assert.AreEqual(9, riot.maxInclusive,
                "Riot ending at 19 put a one-building city in permanent blackout.");
            Assert.AreEqual("Riot", riot.label);
        }

        // ---------- the live city ----------

        /// <summary>
        /// The owner's own round-1 save: one animal pen, happiness 11, every coin of building income
        /// switched off and no reason given anywhere.
        /// </summary>
        [Test]
        public void AnAnimalPenAlone_NoLongerBlacksOutTheCity()
        {
            CityScoreManager city = BuildCity("AF001");

            Assert.AreEqual(11f, city.GetLastSentimentScore(), 0.01f,
                "AF001 scores 6, plus the +5 EcoCity bonus a zero-carbon city gives every building.");
            Assert.IsFalse(city.BlocksProduction(),
                "One starter building must not zero the city's entire income.");
            Assert.AreEqual(0.9f, city.GetPassiveIncomeMultiplier(), 0.001f,
                "It is still an unhappy town - it pays 0.9, not the 1.0 a missing band would hand it.");
        }

        /// <summary>
        /// The gap this file used to record: the four utilities are prerequisites that score 0 each, so a city that
        /// built its infrastructure first averaged 5 and rioted. Deferred to §16.3 and closed there on 2026-12-20:
        /// they are not part of the average any more.
        /// </summary>
        [Test]
        public void Utilities_NeitherCalmNorAngerACity()
        {
            string[] utilities = { "UT001", "UT002", "UT003", "UT004" };
            Assert.AreEqual(50f, BuildCity(utilities).GetLastSentimentScore(), 0.01f, "Nothing to judge yet, like an empty city.");
            TearDown();
            SetUp();

            CityScoreManager houses = BuildCity("RS001", "RS001", "RS001", "RS001", "RS001", "RS001",
                "UT001", "UT002", "UT003", "UT004");
            Assert.AreEqual(10f, houses.GetLastSentimentScore(), 0.01f, "Six houses score the same with power and water as without.");
            Assert.IsFalse(houses.BlocksProduction(), "Plan §9.6 opens utilities at six buildings; they must not end the income of all six.");
            Assert.AreEqual(0.9f, houses.GetPassiveIncomeMultiplier(), 0.001f);
        }

        [TestCase("PR001", "PR001")]
        [TestCase("PR003", "PR002")]
        public void NegativeCityAverage_UsesZeroForBothRiotAndDashboard(string first, string second)
        {
            CityScoreManager city = BuildCity(first, second);
            Assert.AreEqual(0f, city.GetLastSentimentScore());
            Assert.IsTrue(city.BlocksProduction());
            Assert.AreEqual(0.9f, city.GetPassiveIncomeMultiplier(), 0.001f);

            var alerts = new List<string>();
            EconomyDashboardSentimentAlertBridge.CollectSentimentAlerts(alerts);
            Assert.AreEqual(1, alerts.Count);
            StringAssert.Contains("Riot", alerts[0]);
            StringAssert.Contains("happiness 0%", alerts[0]);
        }

        /// <summary>An average is rarely a whole number, and 9.2 matched no band: paid in full, no riot, no warning.</summary>
        [TestCase(9.2f, 0.9f, true)]
        [TestCase(9.8f, 0.9f, false)]
        [TestCase(49.4f, 0.9f, false)]
        [TestCase(79.6f, 1.1f, false)]
        [TestCase(104f, 1.1f, false)]
        public void AScoreBetweenTwoBands_CountsAsTheNumberOnTheScreen(float score, float multiplier, bool riot)
        {
            CityScoreManager city = BuildCity("AF001");
            typeof(CityScoreManager).GetField("lastSentimentScore", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(city, score);

            Assert.AreEqual(multiplier, city.GetPassiveIncomeMultiplier(), 0.001f);
            Assert.AreEqual(riot, (bool)typeof(CityScoreManager)
                .GetMethod("EvaluateBlockProduction", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { score }));
        }

        [Test]
        public void ACityInRiot_IsToldWhy()
        {
            // One house between two sawmills: (5 - 2 - 2) / 3, and the smoke costs the green bonus.
            CityScoreManager city = BuildCity("RS001", "PR001", "PR001");
            Assert.IsTrue(city.BlocksProduction());

            var alerts = new List<string>(4);
            EconomyDashboardSentimentAlertBridge.CollectSentimentAlerts(alerts);

            Assert.AreEqual(1, alerts.Count);
            StringAssert.Contains("Riot", alerts[0]);
            StringAssert.Contains("0%", alerts[0], "The player needs the actual number, not just the word.");
            StringAssert.Contains("blocked", alerts[0]);
        }

        /// <summary>A healthy city must not be told it is rioting.</summary>
        [Test]
        public void AHappyEnoughCity_GetsNoRiotLine()
        {
            BuildCity("AF001");

            var alerts = new List<string>(4);
            EconomyDashboardSentimentAlertBridge.CollectSentimentAlerts(alerts);

            Assert.AreEqual(0, alerts.Count);
        }

        /// <summary>
        /// Scenes without a score manager are normal - every editor test runs in one. The bridge has to
        /// stay silent there, or the dashboard's "no economy alerts" line never appears again.
        /// </summary>
        [Test]
        public void WithNoCityScoreManager_TheBridgeAddsNothing()
        {
            var alerts = new List<string>(4);

            Assert.DoesNotThrow(() => EconomyDashboardSentimentAlertBridge.CollectSentimentAlerts(alerts));
            Assert.AreEqual(0, alerts.Count);
        }

        // ---------- helpers ----------

        private CityScoreManager BuildCity(params string[] buildingIds)
        {
            GameObject buildingGo = new GameObject("__RiotBandTest_Buildings");
            spawned.Add(buildingGo);
            BuildingSystem buildings = buildingGo.AddComponent<BuildingSystem>();

            // Same reason as the score manager below: Awake does not run in edit mode, and
            // CityScoreManager reads the placed list off BuildingSystem.Instance. Left null it would
            // read "no buildings at all" and score a flat 50, which is neither city under test.
            SetSingleton(typeof(BuildingSystem), buildings);

            var snapshots = new PlacedBuildingSnapshot[buildingIds.Length];
            for (int i = 0; i < buildingIds.Length; i++)
            {
                snapshots[i] = new PlacedBuildingSnapshot
                {
                    instanceGuid = "riot-band-test-" + i,
                    buildingId = buildingIds[i],
                    placementSceneName = "Main"
                };
            }

            buildings.RestorePlacementsFromSave(snapshots);
            Assert.AreEqual(buildingIds.Length, buildings.GetPlacedBuildings().Count,
                "The test city did not get built; the rest of this test would measure nothing.");

            GameObject cityGo = new GameObject("__RiotBandTest_Score");
            spawned.Add(cityGo);
            CityScoreManager city = cityGo.AddComponent<CityScoreManager>();

            // Awake normally publishes the singleton. Without this the alert bridge looks up a null
            // Instance, finds nothing, and the "no Riot line" tests below would pass for the wrong
            // reason - they would be asserting that an absent city is quiet, not a happy one.
            SetSingleton(typeof(CityScoreManager), city);

            // At runtime LateUpdate recomputes this every frame; an edit-mode test has no frames and
            // Awake does not run here either, so the cache would sit at its zero default and every
            // assertion below would be measuring nothing. Drive the same private step the game drives.
            typeof(CityScoreManager)
                .GetMethod("RecomputeCache", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(city, null);

            return city;
        }

        private static void DestroyStrays<T>() where T : Component
        {
            foreach (T stray in Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(stray.gameObject);
            }
        }

        private static void ResetSingleton(System.Type type)
        {
            SetSingleton(type, null);
        }

        private static void SetSingleton(System.Type type, object value)
        {
            PropertyInfo property = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            property?.GetSetMethod(true)?.Invoke(null, new object[] { value });
        }
    }
}
