using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Season plan §9 moved onto the hoe tiles (owner 2026-12-21). The fungus only ever lived on the FP001 plot,
    /// which FarmEnhancement v1.3 took out of the shop, so it could not happen in a new game.
    /// </summary>
    public sealed class WorldFarmTileFungusV9Tests
    {
        private readonly List<GameObject> made = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in made)
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            made.Clear();
        }

        [Test]
        public void ACrop_CatchesFungus_OnlyTheMorningAfterHeavyRain_InTheRainySeason()
        {
            Assert.AreEqual(WorldFarmTileFungusOutcome.Infected, Tick(FungusSeverity.None, 0, SeasonType.Rainy, WeatherType.HeavyRain, 30, 29));
            Assert.AreEqual(WorldFarmTileFungusOutcome.None, Tick(FungusSeverity.None, 0, SeasonType.Rainy, WeatherType.HeavyRain, 30, 30));
            Assert.AreEqual(WorldFarmTileFungusOutcome.None, Tick(FungusSeverity.None, 0, SeasonType.Rainy, WeatherType.SteadyRain, 30, 0));
            Assert.AreEqual(WorldFarmTileFungusOutcome.None, Tick(FungusSeverity.None, 0, SeasonType.Summer, WeatherType.HeavyRain, 30, 0),
                "a forced HeavyRain outside the rainy season does not start a fungus");
        }

        [Test]
        public void AFungus_HalvesTheHarvestFromDayThree_AndKillsTheCropOnDayFive_WhateverTheSeason()
        {
            FungusSeverity severity = FungusSeverity.Initial;
            int days = 1;
            var seen = new List<FungusSeverity>();
            WorldFarmTileFungusOutcome last = WorldFarmTileFungusOutcome.None;
            for (int morning = 0; morning < 4; morning++)
            {
                last = WorldFarmTileFungusRules.MorningTick(ref severity, ref days, true, SeasonType.Winter, WeatherType.Sunny, 30, 99);
                seen.Add(severity);
            }

            CollectionAssert.AreEqual(
                new[] { FungusSeverity.Initial, FungusSeverity.Spreading, FungusSeverity.Spreading, FungusSeverity.None },
                seen);
            Assert.AreEqual(WorldFarmTileFungusOutcome.CropKilled, last);
            Assert.AreEqual(3, SeasonalFungusRules.ScaleYield(6, FungusSeverity.Spreading));
            Assert.AreEqual(6, SeasonalFungusRules.ScaleYield(6, FungusSeverity.Initial));
        }

        [Test]
        public void ATileWithoutACrop_HasNoFungus()
        {
            FungusSeverity severity = FungusSeverity.Spreading;
            int days = 3;
            Assert.AreEqual(WorldFarmTileFungusOutcome.None,
                WorldFarmTileFungusRules.MorningTick(ref severity, ref days, false, SeasonType.Rainy, WeatherType.HeavyRain, 30, 0));
            Assert.AreEqual(FungusSeverity.None, severity);
            Assert.AreEqual(0, days);
        }

        [Test]
        public void TheMorningRoll_IsTheSameForTheSameTileAndDay()
        {
            for (int day = 1; day < 200; day++)
            {
                int roll = WorldFarmTileFungusRules.RollFor(day, 3, -2);
                Assert.That(roll, Is.InRange(0, 99));
                Assert.AreEqual(roll, WorldFarmTileFungusRules.RollFor(day, 3, -2));
            }
        }

        [Test]
        public void ARealTile_GetsSick_ThenLosesItsCrop_AndTheMorningSaysSo()
        {
            WorldFarmTile tile = GrowingTomato(5f, 1f);
            int day = FirstDayRolling(5, 1, 0, 30);

            string message = WorldFarmTile.RunFungusMorning(new[] { tile }, SeasonType.Rainy, WeatherType.HeavyRain, day);
            Assert.AreEqual(FungusSeverity.Initial, tile.CurrentFungusSeverity);
            StringAssert.Contains("Fungus on 1 crop", message);
            Assert.IsNotNull(tile.transform.Find("FungusIndicator"), "the tile shows a mark");

            for (int morning = 1; morning <= 3; morning++)
            {
                WorldFarmTile.RunFungusMorning(new[] { tile }, SeasonType.Rainy, WeatherType.Drizzle, day + morning);
            }

            Assert.AreEqual(FungusSeverity.Spreading, tile.CurrentFungusSeverity);
            message = WorldFarmTile.RunFungusMorning(new[] { tile }, SeasonType.Rainy, WeatherType.Drizzle, day + 4);
            StringAssert.Contains("1 crop died from fungus", message);
            Assert.AreEqual(WorldFarmTileState.Tilled, tile.State);
            Assert.AreEqual(string.Empty, tile.PlantedCropId);
            Assert.IsFalse(tile.transform.Find("FungusIndicator").gameObject.activeSelf, "the mark goes with the crop");
        }

        [Test]
        public void WhileOneTileIsSick_TheOthersCatchItAtFiftyPercent()
        {
            WorldFarmTile sick = GrowingTomato(2f, 2f, "Initial", 1);
            WorldFarmTile healthy = GrowingTomato(3f, 2f);
            int day = FirstDayRolling(3, 2, 30, 50);

            WorldFarmTile.RunFungusMorning(new[] { sick, healthy }, SeasonType.Rainy, WeatherType.HeavyRain, day);
            Assert.AreEqual(FungusSeverity.Initial, healthy.CurrentFungusSeverity, "a roll of 30-49 only infects at 50%");
        }

        [Test]
        public void TheFungus_IsSavedWithTheTile()
        {
            WorldFarmTile tile = GrowingTomato(7f, -3f, "Spreading", 3);
            WorldFarmTileSnapshot snap = tile.BuildSnapshot();
            Assert.AreEqual("Spreading", snap.fungusSeverity);
            Assert.AreEqual(3, snap.fungusDaysSinceInfection);

            WorldFarmTile restored = Make().AddComponent<WorldFarmTile>();
            restored.RestoreFromSnapshot(snap);
            Assert.AreEqual(FungusSeverity.Spreading, restored.CurrentFungusSeverity);
            Assert.AreEqual(3, restored.FungusDaysSinceInfection);
            Assert.AreEqual(WorldFarmTileState.Growing, restored.State);

            snap.fungusSeverity = null;                                   // a save from before this change
            WorldFarmTile old = Make().AddComponent<WorldFarmTile>();
            old.RestoreFromSnapshot(snap);
            Assert.AreEqual(FungusSeverity.None, old.CurrentFungusSeverity);
        }

        [Test]
        public void HarvestingOrReplanting_StartsHealthy()
        {
            WorldFarmTile tile = GrowingTomato(1f, 1f, "Initial", 2);
            tile.ApplyHarvested();
            Assert.AreEqual(FungusSeverity.None, tile.CurrentFungusSeverity);
        }

        private static WorldFarmTileFungusOutcome Tick(FungusSeverity severity, int days, SeasonType season, WeatherType yesterday, int chance, int roll)
        {
            return WorldFarmTileFungusRules.MorningTick(ref severity, ref days, true, season, yesterday, chance, roll);
        }

        private static int FirstDayRolling(int cellX, int cellY, int atLeast, int below)
        {
            for (int day = 1; day < 10000; day++)
            {
                int roll = WorldFarmTileFungusRules.RollFor(day, cellX, cellY);
                if (roll >= atLeast && roll < below)
                {
                    return day;
                }
            }

            Assert.Fail("no day rolls in range");
            return -1;
        }

        private WorldFarmTile GrowingTomato(float x, float y, string fungus = null, int fungusDays = 0)
        {
            WorldFarmTile tile = Make().AddComponent<WorldFarmTile>();
            tile.RestoreFromSnapshot(new WorldFarmTileSnapshot
            {
                worldX = x,
                worldY = y,
                state = "Growing",
                plantedSeedItemId = "TomatoSeed",
                plantedCropId = "Tomato",
                harvestItemId = "Tomato",
                harvestYieldCount = 3,
                requiredGrowthDays = 2,
                elapsedGrowthDays = 1,
                plotGrowthProgress = 1f,
                lastGrowthDayIndex = 1,
                fungusSeverity = fungus,
                fungusDaysSinceInfection = fungusDays
            });
            return tile;
        }

        private GameObject Make()
        {
            var go = new GameObject("FungusTestTile");
            made.Add(go);
            return go;
        }
    }
}
