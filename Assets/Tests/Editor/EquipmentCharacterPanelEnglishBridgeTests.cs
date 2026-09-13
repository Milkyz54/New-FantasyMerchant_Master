using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class EquipmentCharacterPanelEnglishBridgeTests
    {
        [Test]
        public void GetItemDisplayName_AR_AC02_IsEnglish()
        {
            string name = EquipmentCharacterPanelEnglishBridge.GetItemDisplayName("AR-AC02");
            Assert.AreEqual("Leather Shirt", name);
        }

        [Test]
        public void FormatItemWithTier_WP_WR01_IncludesTier()
        {
            string line = EquipmentCharacterPanelEnglishBridge.FormatItemWithTier("WP-WR01", 2);
            StringAssert.Contains("Steel Sword", line);
            StringAssert.Contains("+2", line);
        }
    }
}
