using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>[5a] §FE-5: farm decoration DC-* (21 items) in ItemDB.</summary>
    public sealed class FarmEquipmentDecorationItemDbTests
    {
        private static readonly (string id, string docId, int sell, int buy)[] AllDecorations =
        {
            ("FarmDecoSp01", "DC-SP01", 12, 25),
            ("FarmDecoSp02", "DC-SP02", 15, 0),
            ("FarmDecoSp03", "DC-SP03", 20, 0),
            ("FarmDecoWp01", "DC-WP01", 10, 20),
            ("FarmDecoWp02", "DC-WP02", 14, 0),
            ("FarmDecoWp03", "DC-WP03", 17, 0),
            ("FarmDecoSf01", "DC-SF01", 17, 35),
            ("FarmDecoSf02", "DC-SF02", 22, 0),
            ("FarmDecoSf03", "DC-SF03", 30, 0),
            ("FarmDecoWf01", "DC-WF01", 11, 22),
            ("FarmDecoWf02", "DC-WF02", 15, 0),
            ("FarmDecoWf03", "DC-WF03", 21, 0),
            ("FarmDecoBw01", "DC-BW01", 25, 50),
            ("FarmDecoBw02", "DC-BW02", 30, 0),
            ("FarmDecoBw03", "DC-BW03", 40, 0),
            ("FarmDecoCw01", "DC-CW01", 27, 55),
            ("FarmDecoCw02", "DC-CW02", 35, 0),
            ("FarmDecoCw03", "DC-CW03", 47, 0),
            ("FarmDecoLt01", "DC-LT01", 40, 80),
            ("FarmDecoLt02", "DC-LT02", 50, 0),
            ("FarmDecoLt03", "DC-LT03", 70, 0),
        };

        [Test]
        public void Fe5_AllTwentyOneDecorations_MatchSpec()
        {
            ItemDatabase.EnsureLoaded();
            Assert.AreEqual(21, AllDecorations.Length);
            foreach ((string id, string docId, int sell, int buy) row in AllDecorations)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(row.id, out ItemDbEntry e), row.id);
                Assert.AreEqual(row.docId, e.docId, row.id);
                Assert.AreEqual(FarmDecorationItemDbRules.Category, e.category, row.id);
                Assert.AreEqual(row.sell, e.sellPrice, row.id);
                Assert.AreEqual(row.buy, e.npcBuyPrice, row.id);
                Assert.IsTrue(FarmDecorationItemDbRules.IsFarmDecorationItemId(row.id), row.id);
            }
        }

        [Test]
        public void Fe5_TierOneItems_AreNpcBuyable()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string docId in FarmDecorationItemDbRules.TierOneDocIds)
            {
                ItemDbEntry entry = FindByDocId(docId);
                Assert.IsNotNull(entry, docId);
                Assert.IsTrue(FarmDecorationItemDbRules.IsTierOneBuyable(entry), docId);
            }
        }

        [Test]
        public void Fe5_TierTwoThree_AreCraftOnly()
        {
            ItemDatabase.EnsureLoaded();
            foreach ((string id, string docId, int sell, int buy) row in AllDecorations)
            {
                if (row.buy > 0)
                {
                    continue;
                }

                Assert.IsTrue(ItemDatabase.TryGetItem(row.id, out ItemDbEntry e), row.id);
                Assert.AreEqual(0, e.npcBuyPrice, row.id);
            }
        }

        private static ItemDbEntry FindByDocId(string docId)
        {
            foreach ((string id, string d, int sell, int buy) row in AllDecorations)
            {
                if (row.d == docId && ItemDatabase.TryGetItem(row.id, out ItemDbEntry e))
                {
                    return e;
                }
            }

            return null;
        }
    }
}
