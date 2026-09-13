using FantasyMerchant.Equipment;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcCraftWorkstationGearHeroFilterBridgeTests
    {
        [SetUp]
        public void SetUp()
        {
            WeaponCraftByHeroCatalog.ClearForTests();
            WeaponCraftByHeroCatalog.EnsureLoaded();
        }

        [Test]
        public void ShouldShowCraftOutput_RG_MC01_MerchantOnly()
        {
            Assert.IsTrue(NpcCraftWorkstationGearHeroFilterBridge.ShouldShowCraftOutput("RG-MC01", "HR000"));
            Assert.IsFalse(NpcCraftWorkstationGearHeroFilterBridge.ShouldShowCraftOutput("RG-MC01", "HR001"));
        }

        [Test]
        public void ShouldShowCraftOutput_RG_GL01_AllHeroes()
        {
            Assert.IsTrue(NpcCraftWorkstationGearHeroFilterBridge.ShouldShowCraftOutput("RG-GL01", "HR000"));
            Assert.IsTrue(NpcCraftWorkstationGearHeroFilterBridge.ShouldShowCraftOutput("RG-GL01", "HR003"));
        }

    }
}
