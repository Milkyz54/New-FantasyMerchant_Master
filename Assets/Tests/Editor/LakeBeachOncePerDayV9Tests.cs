using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The beach laid out a starfish and two shells on every scene load. In the real scene three visits on one day gave
    /// three starfish; walking in and out all day was worth 3,375-4,599 gold a day (2026-12-20).
    /// </summary>
    public sealed class LakeBeachOncePerDayV9Tests
    {
        private GameObject _root;

        [SetUp]
        public void SetUp()
        {
            FarmGatherDepletionStore.ResetForTests();
            _root = new GameObject("ForestRoot");
        }

        [TearDown]
        public void TearDown()
        {
            FarmGatherDepletionStore.ResetForTests();
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void ATakenStarfish_IsNotLaidOutAgainTheSameDay()
        {
            LakeBeachMaterialBootstrap.EnsureBeachPickups(_root.transform);
            Transform starfish = GameObject.Find("LakeBeachPickup_Starfish").transform;
            Vector3 at = starfish.position;
            string scene = starfish.gameObject.scene.name;

            LakeBeachMaterialDailyRules.MarkTakenOnDay(scene, at, 0);
            Object.DestroyImmediate(starfish.gameObject);
            LakeBeachMaterialBootstrap.EnsureBeachPickups(_root.transform);

            Assert.IsNull(GameObject.Find("LakeBeachPickup_Starfish"), "back in the lake on the same day: nothing to take");
            Assert.IsNotNull(GameObject.Find("LakeBeachPickup_Shell"), "what was not taken is still there");
            Assert.IsNotNull(GameObject.Find("LakeBeachPickup_Shell2"));
        }

        [Test]
        public void TheNextDay_ItIsThereAgain()
        {
            Vector3 at = new Vector3(6.2f, -3.3f, 0f);
            LakeBeachMaterialDailyRules.MarkTakenOnDay("LakeZone", at, 4);
            Assert.IsTrue(LakeBeachMaterialDailyRules.WasTakenOnDay("LakeZone", at, 4));
            Assert.IsFalse(LakeBeachMaterialDailyRules.WasTakenOnDay("LakeZone", at, 5));
            Assert.IsFalse(LakeBeachMaterialDailyRules.WasTakenOnDay("ForestZone", at, 4), "kept per scene");
        }
    }
}
