using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Which scenery can be gathered, for how much, and that a save remembers what was felled.</summary>
    public sealed class SceneryGatherRulesTests
    {
        [SetUp]
        [TearDown]
        public void Clean() => FarmGatherDepletionStore.ResetForTests();

        [TestCase("grand3", SceneryKind.Tree)]
        [TestCase("palm2-1", SceneryKind.Tree)]
        [TestCase("willow", SceneryKind.Tree)]
        [TestCase("orangetree", SceneryKind.Tree)]
        [TestCase("fir_snow", SceneryKind.Tree)]
        [TestCase("hollowlog", SceneryKind.Log)]
        [TestCase("stump", SceneryKind.Log)]
        [TestCase("rock2", SceneryKind.Rock)]
        [TestCase("boulder0", SceneryKind.Rock)]
        [TestCase("tallgrass", SceneryKind.Grass)]
        [TestCase("dunegrass1", SceneryKind.Grass)]
        [TestCase("bush1", SceneryKind.Grass)]
        public void PicturesOfPlantsAndStones_CanBeGathered(string picture, SceneryKind kind)
        {
            Assert.IsTrue(WorldArt.Has(picture.Split('-')[0]), "no such picture");
            Assert.IsTrue(SceneryGatherRules.TryKind(picture, out SceneryKind own));
            Assert.AreEqual(kind, own);
        }

        [TestCase("eldertree")]
        [TestCase("searock-0")]
        [TestCase("bench")]
        [TestCase("rockery")]
        [TestCase("flowers1")]
        [TestCase("torii")]
        [TestCase("")]
        [TestCase(null)]
        public void LandmarksAndFurniture_CanNot(string picture) => Assert.IsFalse(SceneryGatherRules.TryKind(picture, out _));

        [Test]
        public void Table_HasARowForEveryKind_AndUsesTheNodesToolsAndMaterials()
        {
            Dictionary<SceneryKind, SceneryGatherSpec> rows = SceneryGatherRules.Parse(Resources.Load<TextAsset>(SceneryGatherRules.TablePath).text);
            foreach (SceneryKind kind in System.Enum.GetValues(typeof(SceneryKind)))
            {
                Assert.IsTrue(rows.ContainsKey(kind), kind + " has no row");
                FarmGatherSpec node = FarmGatherRules.GetSpec(SceneryGatherRules.NodeKind(kind));
                Assert.IsTrue(node.IsValid);
                // A node gives its material on every one of three presses; scenery must stay the poorer place to work.
                Assert.Less(rows[kind].Items / (float)rows[kind].Presses, node.OutputQuantity, kind.ToString());
                Assert.Greater(rows[kind].StaminaPerPress, 0f, kind + " would be free");
            }
            Assert.IsEmpty(SceneryGatherRules.Parse(null));
            Assert.IsEmpty(SceneryGatherRules.Parse("Kind,Presses\nTree,x,2,1,3\nCastle,1,1,1,1"));
        }

        /// <summary>
        /// There are hundreds of trees, so what limits the income is the hero's stamina. A whole bar of it spent on the best of the
        /// four stays inside the plan's first week (§9.7: 200 to 500 gold a day).
        /// </summary>
        [Test]
        public void AWholeBarOfStamina_EarnsNoMoreThanTheFirstWeeksIncome()
        {
            ItemDatabase.EnsureLoaded();
            const float bar = 100f;
            foreach (SceneryKind kind in System.Enum.GetValues(typeof(SceneryKind)))
            {
                SceneryGatherSpec spec = SceneryGatherRules.Spec(kind);
                Assert.IsTrue(ItemDatabase.TryGetItem(FarmGatherRules.GetSpec(SceneryGatherRules.NodeKind(kind)).OutputItemId, out ItemDbEntry item));
                int pieces = Mathf.FloorToInt(bar / (spec.StaminaPerPress * spec.Presses)) * spec.Items, gold = 0;
                for (int i = 0; i < pieces; i++) gold += MarketPriceRules.QuoteUnit(item.sellPrice, 1.0, MarketPriceRules.Demand(i), 1.0, 1.0, 1.0);
                TestContext.WriteLine($"{kind}: {pieces} pieces, {gold} gold for {bar} stamina");
                Assert.Less(gold, 500, kind.ToString());
            }
        }

        [Test]
        public void Save_RemembersWhatWasFelled_AndForgetsOldDays()
        {
            var tree = new Vector3(12.3f, -4.5f) * 10f;
            var stone = new Vector3(3f, 8f) * 10f;
            var neighbour = new Vector3(12.9f, -4.5f) * 10f;
            FarmGatherDepletionStore.MarkDepleted("ForestZone~", tree, 40);
            FarmGatherDepletionStore.MarkDepleted("Main", new Vector3(5f, 5f), 40 - FarmGatherDepletionStore.KeepDays - 1);
            FarmGatherDepletionStore.RecordPartial("Main~", stone, 1);
            var file = new GameSaveFile { totalGameDaysElapsed = 40 };
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            string written = JsonUtility.ToJson(file);
            FarmGatherDepletionStore.ResetForTests();
            int version = FarmGatherDepletionStore.Version;

            EconomyV9SaveBridge.ApplyFromSaveFile(JsonUtility.FromJson<GameSaveFile>(written));
            Assert.Greater(FarmGatherDepletionStore.Version, version, "nobody is told");
            Assert.IsTrue(FarmGatherDepletionStore.TryGetDepletedDay("ForestZone~", tree, out int day));
            Assert.AreEqual(40, day);
            Assert.IsFalse(FarmGatherDepletionStore.TryGetDepletedDay("ForestZone~", neighbour, out _), "the tree beside it went too");
            Assert.IsFalse(FarmGatherDepletionStore.TryGetDepletedDay("Main", new Vector3(5f, 5f), out _), "long grown back");
            Assert.AreEqual(1, FarmGatherDepletionStore.Remaining("Main~", stone, 3));

            // A save from before this was written down.
            EconomyV9SaveBridge.ApplyFromSaveFile(JsonUtility.FromJson<GameSaveFile>("{}"));
            Assert.IsFalse(FarmGatherDepletionStore.TryGetDepletedDay("ForestZone~", tree, out _));
        }
    }
}
