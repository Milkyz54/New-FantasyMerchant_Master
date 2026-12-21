using FantasyMerchant.City;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BuildingSynergyPairsCatalogTests
    {
        [SetUp]
        public void SetUp()
        {
            BuildingSynergyPairsCatalog.ResetForTests();
            BuildingDataCatalog.EnsureLoaded();
        }

        [Test]
        public void Catalog_LoadsTenPairs_WithSchemaVersion()
        {
            BuildingSynergyPairsCatalog.EnsureLoaded();

            Assert.AreEqual(1, BuildingSynergyPairsCatalog.SchemaVersion);
            Assert.AreEqual(BuildingSynergyPairsCatalogRules.ExpectedPairCount, BuildingSynergyPairsCatalog.Pairs.Count);
        }

        [Test]
        public void Catalog_AllBuildingIds_ExistInBuildingDB()
        {
            Assert.IsTrue(BuildingSynergyPairsCatalogRules.AllReferencedBuildingIdsExistInBuildingDb());
        }

        [Test]
        public void Catalog_SY009_IsRareAttackPair()
        {
            Assert.IsTrue(BuildingSynergyPairsCatalogRules.TryGetRareSynergyPair(out BuildingSynergyPairJson pair));
            Assert.AreEqual("AM003", pair.buildingAID);
            Assert.AreEqual("AM006", pair.buildingBID);
            Assert.AreEqual("AttackPercent", pair.bonusType);
            Assert.AreEqual(0.05f, pair.bonusValue, 0.0001f);
        }

        [Test]
        public void Catalog_SY001_HasResidentialAlternativesAndCoffeeShop()
        {
            Assert.IsTrue(BuildingSynergyPairsCatalog.TryGetPair("SY001", out BuildingSynergyPairJson pair));
            Assert.IsNotNull(pair.buildingAIDs);
            Assert.AreEqual(3, pair.buildingAIDs.Length);
            Assert.AreEqual("RS001", pair.buildingAIDs[0]);
            Assert.AreEqual("RS002", pair.buildingAIDs[1]);
            Assert.AreEqual("RS003", pair.buildingAIDs[2]);
            Assert.AreEqual("SV003", pair.buildingBID);
            Assert.AreEqual("ResidentSpending", pair.bonusType);
            Assert.AreEqual(0.10f, pair.bonusValue, 0.0001f);
        }

        [Test]
        public void Catalog_TryGetPair_ReturnsKnownEntry()
        {
            Assert.IsTrue(BuildingSynergyPairsCatalog.TryGetPair("SY006", out BuildingSynergyPairJson pair));
            Assert.AreEqual("รีสอร์ทเมืองแฟนตาซี", pair.synergyName);
            Assert.AreEqual("TourismMultiplier", pair.bonusType);
            Assert.AreEqual(0.15f, pair.bonusValue, 0.0001f);
        }
    }
}
