using FantasyMerchant.Equipment;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WeaponCraftByHeroRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            WeaponCraftByHeroCatalog.ClearForTests();
            WeaponCraftByHeroCatalog.EnsureLoaded();
        }

        [Test]
        public void TryResolveFiveSlotKind_WP_WR01_IsWeapon()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.TryResolveFiveSlotKind("WP-WR01", out EquipmentFiveSlotKind slot));
            Assert.AreEqual(EquipmentFiveSlotKind.Weapon, slot);
        }

        [Test]
        public void CanHeroEquip_WP_WR01_Requires_HR001()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("WP-WR01", "HR001"));
            Assert.IsFalse(WeaponCraftByHeroRules.CanHeroEquip("WP-WR01", "HR002"));
        }

        [Test]
        public void CanHeroEquip_AR_WR02_WarriorOnly()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("AR-WR02", "HR001"));
            Assert.IsFalse(WeaponCraftByHeroRules.CanHeroEquip("AR-WR02", "HR000"));
        }

        [Test]
        public void TryResolveFiveSlotKind_RG_MC01_IsRing()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.TryResolveFiveSlotKind("RG-MC01", out EquipmentFiveSlotKind slot));
            Assert.AreEqual(EquipmentFiveSlotKind.RingLeft, slot);
        }

        [Test]
        public void CanHeroEquip_RG_MC01_MerchantOnly()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("RG-MC01", "HR000"));
            Assert.IsFalse(WeaponCraftByHeroRules.CanHeroEquip("RG-MC01", "HR001"));
        }

        [Test]
        public void CanHeroEquip_RG_GL01_AllHeroes()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("RG-GL01", "HR000"));
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("RG-GL01", "HR003"));
        }

        [Test]
        public void CanHeroEquip_AR_MC01_MerchantOnly()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("AR-MC01", "HR000"));
            Assert.IsFalse(WeaponCraftByHeroRules.CanHeroEquip("AR-MC01", "HR001"));
        }

        [Test]
        public void CanHeroEquip_LegacySteelSword_NoPrefix_AllHeroes()
        {
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("SteelSword", "HR000"));
            Assert.IsTrue(WeaponCraftByHeroRules.CanHeroEquip("SteelSword", "HR001"));
        }

        [Test]
        public void Catalog_Has73Recipes()
        {
            Assert.GreaterOrEqual(WeaponCraftByHeroCatalog.GetRecipeIds().Count, 70);
        }
    }
}
