using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeZoneContentLayoutTests
    {
        [TearDown]
        public void TearDown()
        {
            var shop = GameObject.Find(LakeZoneContentLayoutRules.ShopRootName);
            if (shop != null)
            {
                Object.DestroyImmediate(shop);
            }

            var bridge = GameObject.Find(LakeZoneContentLayoutRules.BridgeRootName);
            if (bridge != null)
            {
                Object.DestroyImmediate(bridge);
            }

            var root = GameObject.Find("ForestRoot");
            if (root != null)
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void LayoutRules_HasBridgePlanksAndShop()
        {
            Assert.Greater(LakeZoneContentLayoutRules.BridgePlankLocalOffsets.Length, 3);
            Assert.Less(LakeZoneContentLayoutRules.NolandShopLocalPosition.x, 0f);
        }

        [Test]
        public void EnsureLakeContent_CreatesNolandShopBridgeAndSpots()
        {
            var root = new GameObject("ForestRoot");
            LakeZoneContentBootstrap.EnsureLakeContent();

            Assert.IsNotNull(GameObject.Find("NolandShop"));
            Assert.IsNotNull(GameObject.Find("LakeFishingBridge"));
            Assert.IsNotNull(GameObject.Find("FishingSpot_Common"));
            Assert.IsNotNull(GameObject.Find("FishingSpot_Rare"));
            Assert.IsNotNull(GameObject.Find("FishingSpot_Legendary"));

            GameObject door = GameObject.Find("NolandShop_EntryDoor");
            Assert.IsNotNull(door);
            Assert.IsNotNull(door.GetComponent<LakeNolandShopEntryDoor>());

            FishingSpot common = GameObject.Find("FishingSpot_Common").GetComponent<FishingSpot>();
            Assert.AreEqual(FishRarity.Common, common.ZoneRarity);
            Assert.IsNotNull(GameObject.Find("FishingSpot_Common").GetComponent<FishingSpotLakeDriver>());
            Assert.IsNotNull(GameObject.Find(LakeFishingBridgeCastRules.BridgeCastSpotName));
            Assert.IsNotNull(GameObject.Find("LakeBeachPickup_Shell"));
            Assert.IsNotNull(GameObject.Find("LakeBeachPickup_Starfish"));
        }
    }
}
