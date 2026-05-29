using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>PF-2 — synergy table building ids exist in BuildingDB.json.</summary>
    public class BuildingSynergyBuildingIdValidationTests
    {
        private static readonly string[] RequiredSynergyBuildingIds =
        {
            "RS001", "RS002", "RS003",
            "SV002", "SV003", "SV004",
            "AM001", "AM002", "AM003", "AM004", "AM005", "AM006",
            "EC001", "EC002", "EC003",
            "PR002", "PR003",
            "SE001", "SE003",
            "WT002", "WT003"
        };

        [SetUp]
        public void SetUp()
        {
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void SynergyTable_AllBuildingIds_ExistInBuildingDB()
        {
            for (int i = 0; i < RequiredSynergyBuildingIds.Length; i++)
            {
                string id = RequiredSynergyBuildingIds[i];
                Assert.IsTrue(
                    BuildingDataCatalog.TryGetBuilding(id, out BuildingEntryJson _),
                    "Missing BuildingDB id for synergy PF-2: " + id);
            }
        }
    }
}
