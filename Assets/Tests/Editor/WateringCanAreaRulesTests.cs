using System.Collections.Generic;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WateringCanAreaRulesTests
    {
        [Test]
        public void ResolveLineCells_PrefersHorizontalWhenMoreWaterable()
        {
            var waterable = new HashSet<Vector2Int>
            {
                new Vector2Int(0, 0),
                new Vector2Int(1, 0),
                new Vector2Int(2, 0),
                new Vector2Int(0, 1),
            };

            List<Vector2Int> line = WateringCanAreaRules.ResolveLineCells(
                new Vector2Int(1, 0),
                cell => waterable.Contains(cell));

            Assert.AreEqual(3, line.Count);
            Assert.Contains(new Vector2Int(1, 0), line);
            Assert.Contains(new Vector2Int(0, 0), line);
            Assert.Contains(new Vector2Int(2, 0), line);
        }

        [Test]
        public void ResolveLineCells_PrefersVerticalWhenMoreWaterable()
        {
            var waterable = new HashSet<Vector2Int>
            {
                new Vector2Int(0, 0),
                new Vector2Int(0, 1),
                new Vector2Int(0, 2),
                new Vector2Int(1, 0),
            };

            List<Vector2Int> line = WateringCanAreaRules.ResolveLineCells(
                new Vector2Int(0, 1),
                cell => waterable.Contains(cell));

            Assert.AreEqual(3, line.Count);
            Assert.Contains(new Vector2Int(0, 1), line);
            Assert.Contains(new Vector2Int(0, 0), line);
            Assert.Contains(new Vector2Int(0, 2), line);
        }

        [Test]
        public void UsesAreaWatering_TrueOnlyForRare()
        {
            Assert.IsTrue(WateringCanAreaRules.UsesAreaWatering("RareWateringCan"));
            Assert.IsFalse(WateringCanAreaRules.UsesAreaWatering("WateringCan"));
        }
    }
}
