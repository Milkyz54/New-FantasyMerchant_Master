using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HeroBuildingUnlockDataLoadTests
    {
        [Test]
        public void BuildingDb_Am006_HasHeroUnlockLevel15()
        {
            BuildingDataCatalog.EnsureLoaded();
            Assert.IsTrue(BuildingDataCatalog.TryGetBuilding("AM006", out BuildingEntryJson entry));
            Assert.AreEqual(15, entry.heroUnlockLevel);
            Assert.AreEqual(10, entry.unlockLevel);
        }
    }
}
