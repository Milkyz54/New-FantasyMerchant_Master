using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class CityRaidSystemsAuthorityTests
    {
        private GameObject defenseHost;
        private GameObject strayHost;

        [SetUp]
        public void SetUp()
        {
            CityRaidSystemsAuthority.ClearCache();

            defenseHost = new GameObject("DefenseHost");
            CityDefenseSystem defense = defenseHost.AddComponent<CityDefenseSystem>();
            CityBuildingSystem linked = defenseHost.AddComponent<CityBuildingSystem>();

            strayHost = new GameObject("StrayCitySystem");
            strayHost.AddComponent<CityBuildingSystem>();

            typeof(CityDefenseSystem)
                .GetField("cityBuildingSystem", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(defense, linked);
        }

        [TearDown]
        public void TearDown()
        {
            CityRaidSystemsAuthority.ClearCache();
            if (defenseHost != null)
            {
                Object.DestroyImmediate(defenseHost);
            }

            if (strayHost != null)
            {
                Object.DestroyImmediate(strayHost);
            }
        }

        [Test]
        public void ResolveCityBuildingSystem_UsesDefenseLinkedSystem()
        {
            CityBuildingSystem resolved = CityRaidSystemsAuthority.ResolveCityBuildingSystem();

            Assert.IsNotNull(resolved);
            Assert.AreSame(defenseHost.GetComponent<CityBuildingSystem>(), resolved);
        }
    }
}
