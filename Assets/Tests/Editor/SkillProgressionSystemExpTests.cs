using FantasyMerchant.Hero;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class SkillProgressionSystemExpTests
    {
        private GameObject _host;

        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            SkillProgressionSystem.ClearInstanceForTests();
            _host = new GameObject("SkillHost");
            _host.AddComponent<SkillProgressionSystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            SkillProgressionSystem.ClearInstanceForTests();
            Object.DestroyImmediate(_host);
        }

        [Test]
        public void FarmingExp_100_ReachesLevel2()
        {
            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            skills.AddFarmingExp(HeroProgressionRules.MerchantHeroId, 100);
            Assert.AreEqual(2, skills.GetFarmingLevel(HeroProgressionRules.MerchantHeroId));
        }

        [Test]
        public void FarmingExp_OnlyActiveHeroRowChanges()
        {
            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            skills.AddFarmingExp("HR001", 50);
            Assert.AreEqual(50, skills.GetFarmingTotalExp("HR001"));
            Assert.AreEqual(0, skills.GetFarmingTotalExp("HR002"));
        }
    }
}
