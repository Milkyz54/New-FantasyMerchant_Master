using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Owner, 2026-12-26: everything a shopkeeper sells has a drawn picture, and a player reads what it is called, never its code.</summary>
    public sealed class ShopGoodsTests
    {
        /// <summary>RD001, AN-NEW01, animal_feed, StrawFeed: what things are called in the data files.</summary>
        private static readonly Regex Code = new(@"\b[A-Z]{1,4}[-_]?[A-Z]*\d{2,3}\b|\b[A-Z][a-z]+(?:[A-Z][a-z0-9]+)+\b|\b[a-z]+_[a-z_]+\b");

        private static IEnumerable<BuildingEntryJson> Buildings
        {
            get
            {
                BuildingDataCatalog.EnsureLoaded();
                return BuildingDataCatalog.Database.buildings.Where(b => b != null && !string.IsNullOrWhiteSpace(b.id));
            }
        }

        private static IEnumerable<(string shop, string id, string name)> Goods()
        {
            foreach (NpcMerchantShopKind shop in Enum.GetValues(typeof(NpcMerchantShopKind)))
            {
                var stock = new List<ItemDbEntry>();
                ItemDatabase.CollectNpcMerchantShopInventory(shop, stock);
                foreach (ItemDbEntry item in stock) yield return (shop.ToString(), item.id.Trim(), ItemDatabase.GetItemDisplayName(item));
            }
            foreach (BuildingEntryJson building in Buildings) yield return ("BuildingShop", building.id.Trim(), BuildingDataCatalog.GetBuildingDisplayName(building));
            foreach (string id in new[] { "BridalDress", "GroomSuit", "WeddingRing", "Flowers" }) yield return ("Wedding", id, ItemDatabase.GetItemDisplayName(id));
        }

        [Test]
        public void EveryGoodOfEveryShop_IsDrawn_AndCalledByItsName()
        {
            var missing = new List<string>();
            int seen = 0;
            foreach ((string shop, string id, string name) in Goods())
            {
                seen++;
                if (!(WorldArtCatalog.Icon(id) is { } picture) || !ReferenceEquals(WorldArt.Get(picture), ShopPlaceholderSprites.GetOrCreate(id))) missing.Add(shop + " " + id + " has no picture");
                if (string.IsNullOrWhiteSpace(name) || Code.IsMatch(name)) missing.Add(shop + " " + id + " is called " + name);
            }
            CollectionAssert.IsEmpty(missing);
            Assert.Greater(seen, 65);
        }

        [Test]
        public void WhatTheCardSays_IsWords()
        {
            var codes = new List<string>();
            IEnumerable<string> all = ItemDatabase.GetAllItemEntriesSnapshot().Select(e => e.id).Concat(Buildings.Select(b => b.id)).Concat(ItemDatabase.GetAnimalDefinitions().Select(a => a.id));
            foreach (string id in all.Distinct())
            {
                string said = ItemDetailPanelUiRules.FormatTitle(id) + "\n" + ItemDetailPanelUiRules.FormatBody(id, 2);
                foreach (Match code in Code.Matches(said)) codes.Add(id + ": " + code.Value + " in " + said.Replace("\r", "").Replace("\n", " / "));
            }
            CollectionAssert.IsEmpty(codes);
        }

        [TestCase("animal_livestock", "Livestock")]
        [TestCase("animal_feed", "Animal feed")]
        [TestCase("npc_only", "Sold in shops only")]
        [TestCase("RD", "Research")]
        [TestCase(" fishing_supply ", "Fishing supply")]
        [TestCase("Service", "Service")]
        [TestCase("", "")]
        [TestCase(null, null)]
        public void ACategory_IsPutIntoWords(string code, string words) => Assert.AreEqual(words, ItemCategoryWords.Of(code));

        [Test]
        public void TheHousesOfLearning_AreAsSolidAndAsBreakableAsAnyHouse()
        {
            foreach (string id in new[] { "RD001", "RD002", "RD003" })
            {
                BuildingEntryJson building = Buildings.Single(b => b.id == id);
                Assert.IsTrue(WorldMovementCoverageSolidRules.TryResolvePlacedFootprintWorld(building.gridW, building.gridH, out _, out _), id + " can be walked through");
                Assert.AreEqual(WorldArt.Get("b_" + id).rect.width / 24f, building.gridW, 1f, id + " takes up the ground its picture covers");
                foreach (string state in new[] { "_dmg1", "_dmg2", "_ruin" }) Assert.IsTrue(WorldArt.Has("b_" + id + state), id + state);
                Assert.Greater(WorldArt.Lamps("b_" + id).Count, 0, id + " is dark at night");
            }
        }

        /// <summary>The click area over a name in Robin's window is all but invisible. Any stronger, and the window style paints a button over the name.</summary>
        [Test]
        public void TheClickAreaOverAName_IsNotTakenForAButton()
        {
            var host = new UnityEngine.GameObject("Row", typeof(UnityEngine.RectTransform));
            try
            {
                var label = new UnityEngine.GameObject("Label", typeof(UnityEngine.RectTransform));
                label.transform.SetParent(host.transform, false);
                RobinTabPanelRowDetailClickBridge.BindDetailTargets(null, label, "FarmDecoCw01", 1, false);
                var hit = label.transform.Find("DetailHit").GetComponent<UnityEngine.UI.Image>();
                Assert.Less(hit.color.a, .02f);
                Assert.IsTrue(hit.raycastTarget && hit.GetComponent<UnityEngine.UI.Button>());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
            }
        }
    }
}
