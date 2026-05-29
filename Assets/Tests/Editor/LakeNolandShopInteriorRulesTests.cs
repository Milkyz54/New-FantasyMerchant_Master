using FantasyMerchant.Map;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeNolandShopInteriorRulesTests
    {
        [Test]
        public void SpawnedExitObjectName_MatchesShopInteriorNpcSpawner()
        {
            Assert.AreEqual("Exit_Door", LakeNolandShopInteriorRules.SpawnedExitObjectName);
        }

        [Test]
        public void NolandInteriorSceneName_MatchesRegistryFishingScene()
        {
            Assert.AreEqual("ShopInterior_Fishing", LakeShopNavContext.NolandInteriorSceneName);
            Assert.IsTrue(ShopInteriorRegistry.TryGetBySceneName(
                LakeShopNavContext.NolandInteriorSceneName,
                out ShopInteriorDef def));
            Assert.AreEqual("Door_Fishing", def.DoorName);
        }

        [Test]
        public void CounterObjectName_IsStableForLakeInterior()
        {
            Assert.AreEqual("NolandShop_Counter", LakeNolandShopInteriorVisualBootstrap.CounterObjectName);
        }

        [Test]
        public void NolandNpcScale_IsSmallerThanLegacyShopNpc()
        {
            Assert.Less(LakeNolandShopInteriorRules.NolandNpcScale.x, 2f);
            Assert.Less(LakeNolandShopInteriorRules.NolandNpcScale.y, 2f);
        }
    }
}
