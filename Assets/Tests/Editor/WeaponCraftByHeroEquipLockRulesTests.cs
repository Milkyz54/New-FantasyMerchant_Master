using FantasyMerchant.Equipment;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class WeaponCraftByHeroEquipLockRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            WeaponCraftByHeroCatalog.ClearForTests();
            WeaponCraftByHeroCatalog.EnsureLoaded();
        }

        [Test]
        public void ResolveHeroLockList_WP_WR01_UsesCatalog()
        {
            string[] locks = WeaponCraftByHeroEquipLockRules.ResolveHeroLockList("WP-WR01");
            Assert.IsNotNull(locks);
            Assert.AreEqual(1, locks.Length);
            Assert.AreEqual("HR001", locks[0]);
        }

        [Test]
        public void ResolveHeroLockList_RG_GL01_IsNull_AllHeroes()
        {
            Assert.IsNull(WeaponCraftByHeroEquipLockRules.ResolveHeroLockList("RG-GL01"));
        }
    }
}
