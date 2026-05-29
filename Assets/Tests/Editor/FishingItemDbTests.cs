using System.Collections.Generic;
using FantasyMerchant.Economy;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingItemDbTests
    {
        private static readonly string[] LakeItemIds =
        {
            "fish_red",
            "fish_carp",
            "fish_gold",
            "fish_marlin",
            "fish_dragon",
            "fish_sword",
            "shell",
            "starfish",
        };

        [Test]
        public void FishItems_LoadFromItemDB_NoNullEntries()
        {
            ItemDatabase.EnsureLoaded();
            foreach (string id in LakeItemIds)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry entry), "missing id: " + id);
                Assert.IsNotNull(entry, "null entry: " + id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(entry.id), "empty id");
                Assert.IsFalse(string.IsNullOrWhiteSpace(entry.nameTh), "empty nameTh: " + id);
            }
        }

        [Test]
        public void FishItems_SellPrice_IsCorrect()
        {
            ItemDatabase.EnsureLoaded();
            var expected = new Dictionary<string, int>
            {
                { "fish_red", 9 },
                { "fish_carp", 13 },
                { "fish_gold", 45 },
                { "fish_marlin", 63 },
                { "fish_dragon", 270 },
                { "fish_sword", 225 },
                { "shell", 13 },
                { "starfish", 90 },
            };

            foreach (KeyValuePair<string, int> pair in expected)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(pair.Key, out ItemDbEntry entry), pair.Key);
                Assert.AreEqual(pair.Value, entry.sellPrice, pair.Key + " sellPrice");
            }
        }

        [Test]
        public void FishItems_Rarity_IsCorrect()
        {
            ItemDatabase.EnsureLoaded();
            var expected = new Dictionary<string, string>
            {
                { "fish_red", "Common" },
                { "fish_carp", "Common" },
                { "fish_gold", "Rare" },
                { "fish_marlin", "Rare" },
                { "fish_dragon", "Legendary" },
                { "fish_sword", "Legendary" },
                { "shell", "Common" },
                { "starfish", "Rare" },
            };

            foreach (KeyValuePair<string, string> pair in expected)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(pair.Key, out ItemDbEntry entry), pair.Key);
                Assert.AreEqual(pair.Value, entry.rarity, pair.Key + " rarity");
            }
        }
    }
}
