using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftUnifiedPanelRecipeRulesTests
    {
        [Test]
        public void IsFoodRecipeId_FdPrefix_ReturnsTrue()
        {
            Assert.IsTrue(NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId("FD001"));
        }

        [Test]
        public void IsWeaponEquipmentRecipeId_WPrefix_ReturnsTrue()
        {
            Assert.IsTrue(NpcCraftUnifiedPanelRecipeRules.IsWeaponEquipmentRecipeId("W01_SteelSword"));
        }

        [Test]
        public void IsFoodRecipeId_WeaponPrefix_ReturnsFalse()
        {
            Assert.IsFalse(NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId("W01_SteelSword"));
        }
    }
}
