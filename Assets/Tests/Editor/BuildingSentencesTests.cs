using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What a building does is told in whole sentences, and the numbers in them are the ones the game counts with (owner, 2026-12-26).</summary>
    public sealed class BuildingSentencesTests
    {
        private const string Fertilizer = "RD001";

        private static BuildingEntryJson[] All
        {
            get
            {
                BuildingDataCatalog.EnsureLoaded();
                return BuildingDataCatalog.Database.buildings;
            }
        }

        private static string Told(string id)
        {
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson one), id);
            return one.primaryEffect + " " + one.secondaryEffect;
        }

        private static void Says(string id, string words) => StringAssert.Contains(words, Told(id), id);

        [Test]
        public void EveryBuilding_IsToldAboutInWholeSentences()
        {
            var wrong = new List<string>();
            foreach (BuildingEntryJson one in All)
                foreach (string words in new[] { one.primaryEffect, one.secondaryEffect })
                {
                    if (words == one.secondaryEffect && ResearchBuildingRules.TryGetDurationDays(one, out _)) continue;
                    if (!Regex.IsMatch(words ?? string.Empty, @"^[A-Z][^+/|;:·×→_]*\.$") || words.Split(' ').Length < 5) wrong.Add($"{one.id}: {words}");
                }
            Assert.That(wrong, Is.Empty);
            Assert.That(All.Where(b => ResearchBuildingRules.TryGetDurationDays(b, out _)).Select(b => b.id), Is.EqualTo(new[] { Fertilizer }), "the only one that keeps a number of days there");
        }

        [Test]
        public void TheCard_TellsThemOneBelowTheOther_WithoutAWordInFront()
        {
            foreach (BuildingEntryJson one in All)
            {
                string[] rows = ItemDetailPanelUiRules.FormatBody(one.id, 1).Split('\n').Select(r => r.Trim()).ToArray();
                Assert.That(rows, Does.Contain(one.primaryEffect), one.id);
                Assert.That(rows.Where(r => r.StartsWith("Effect") || r.StartsWith("Also")), Is.Empty, one.id);
                if (one.id != Fertilizer) Assert.That(rows, Does.Contain(one.secondaryEffect), one.id);
            }
        }

        [Test]
        public void TheFertilizer_WorksAsLongAsItsCardSays()
        {
            BuildingEntryJson one = All.Single(b => b.id == Fertilizer);
            Assert.IsTrue(ResearchBuildingRules.TryGetDurationDays(one, out int days));
            Assert.AreEqual(30, days);
            string card = ItemDetailPanelUiRules.FormatBody(Fertilizer, 1);
            StringAssert.Contains("It works for 30 days after you place it.", card);
            StringAssert.DoesNotContain("30d", card);
            Says(Fertilizer, $"{Mathf.RoundToInt((ResearchBuildingRules.FertilizerGrowthSpeed - 1f) * 100f)}% faster");
        }

        [Test]
        public void TwoThatHelpEachOther_SayHowMuch_AndHowNear()
        {
            string near = $"within {BuildingSynergyRangeRules.MaxManhattanTiles} tiles";
            foreach (BuildingSynergyPairJson pair in BuildingSynergyPairsCatalog.Pairs)
            {
                string[] first = pair.buildingAIDs is { Length: > 0 } ? pair.buildingAIDs : new[] { pair.buildingAID };
                string much = pair.bonusValue < 1f ? Mathf.RoundToInt(pair.bonusValue * 100f) + "%" : Mathf.RoundToInt(pair.bonusValue).ToString();
                foreach (string id in first)
                {
                    Says(id, $"within {BuildingSynergyRangeRules.Reach(id, pair.buildingBID)} tiles");
                    Says(id, BuildingDataCatalog.GetBuildingDisplayName(pair.buildingBID));
                    Assert.That(Told(id), Does.Match($@"\b{Regex.Escape(much)}(?!\w)"), $"{id} and {pair.buildingBID}");
                    if (pair.secondaryValue > 0) Assert.That(Told(id), Does.Match($@"\b{pair.secondaryValue}\b"), $"{id} and {pair.buildingBID}");
                }
                Says(pair.buildingBID, near);
                string other = first.Length > 1 ? "homes" : BuildingDataCatalog.GetBuildingDisplayName(first[0]);
                if (Told(pair.buildingBID).Contains(other)) Assert.That(Told(pair.buildingBID), Does.Match($@"\b{Regex.Escape(much)}(?!\w)"), $"{pair.buildingBID} and {other}");
            }
            Says("SV003", $"Up to {BuildingSynergyPairsCatalog.Pairs.Single(p => p.buildingBID == "SV003").partnerCapacity} homes");
        }

        [Test]
        public void WhatTheParksGive_AndWhatIsInTheAir_IsWhatTheGameCounts()
        {
            foreach (AmusementBuffRowJson row in BuildingDataCatalog.CityBuff.perBuilding)
            {
                if (row.atkPercentPerCopy > 0) Says(row.buildingId, $"attacks {row.atkPercentPerCopy}% stronger");
                if (row.allStatsPercentIfAny > 0) Says(row.buildingId, $"attacks {row.allStatsPercentIfAny}% stronger");
                if (row.staminaRegenFlatPerCopy > 0) Says(row.buildingId, $"{row.staminaRegenFlatPerCopy} stamina every hour");
                if (row.tourismPercentPerCopy > 0) Says(row.buildingId, $"{row.tourismPercentPerCopy}% more tourists");
                if (row.speedPercentPerCopy > 0) Says(row.buildingId, $"walk {row.speedPercentPerCopy}% faster");
                if (row.cooldownReducePercentPerCopy > 0) Says(row.buildingId, $"{row.cooldownReducePercentPerCopy}% sooner");
                if (row.defPercentPerCopy > 0) Says(row.buildingId, $"{row.defPercentPerCopy}% less damage");
                if (row.critPercentPerCopy > 0) Says(row.buildingId, $"{row.critPercentPerCopy}% more of your hits are critical");
                if (row.staminaPercentPerCopy > 0) Says(row.buildingId, $"{row.staminaPercentPerCopy}% more stamina");
                if (row.allStatsPercentIfAny > 0) Says(row.buildingId, $"Your defense, critical hits, stamina and speed get {row.allStatsPercentIfAny}% better, too.");
                if (row.happinessPerCopy > 0) Says(row.buildingId, "happier");
            }
            foreach (BuildingEntryJson one in All)
            {
                int carbon = Mathf.Max(0, one.carbonProduction) + Mathf.Max(0, one.carbonOffset, -one.carbonProduction);
                if (carbon == 1) continue;                                                       // the CRM system's computers, too little for a word
                if (carbon > 0) Assert.That(Told(one.id), Does.Match($@"\b{carbon} (less )?carbon\b"), one.id);
                else Assert.That(Told(one.id), Does.Not.Contain("carbon"), one.id);
            }
        }

        [Test]
        public void AWorkshop_SaysWhatItMakes_AndHowOften()
        {
            foreach (BuildingProduction.Round round in BuildingProduction.All)
            {
                string goods = ItemDatabase.GetItemDisplayName(round.ItemId) + (round.Amount > 1 ? "s" : string.Empty);
                Says(round.BuildingId, $"{round.Amount} {goods} for you every {(round.Days == 1 ? "day" : round.Days + " days")}.");
                StringAssert.DoesNotContain("gold", Told(round.BuildingId), round.BuildingId);
            }
        }

        [Test]
        public void AHouseWithAButton_SaysWhatItGives_AndWhatItCosts()
        {
            foreach (BuildingServices.Service one in BuildingServices.All)
            {
                string told = Told(one.BuildingId);
                Says(one.BuildingId, $"{one.Cost} gold");
                if (one.Full) Says(one.BuildingId, "gives you back all your health and stamina");
                else Assert.That(told, Does.Match($@"\b{one.Stamina} stamina\b"), one.BuildingId);
                if (one.Over > 0f) Says(one.BuildingId, $"within {one.Over:0} minutes");
                if (one.Buff == null) continue;
                Says(one.BuildingId, $"for {one.Minutes:0} minutes");
                Says(one.BuildingId, one.Buff switch
                {
                    FoodBuffStatKind.ATK => $"attacks {one.Percent}% stronger",
                    FoodBuffStatKind.DEF => $"{one.Percent}% less damage",
                    _ => $"{one.Percent}% more"
                });
            }
        }
    }
}
