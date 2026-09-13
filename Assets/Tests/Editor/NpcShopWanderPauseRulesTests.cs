using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcShopWanderPauseRulesTests
    {
        [Test]
        public void PauseResume_TracksWanderInstance()
        {
            GameObject go = new GameObject("WanderPauseTest");
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();

            Assert.IsFalse(NpcShopWanderPauseRules.IsPaused(wander));
            NpcShopWanderPauseRules.Pause(wander);
            Assert.IsTrue(NpcShopWanderPauseRules.IsPaused(wander));
            NpcShopWanderPauseRules.Resume(wander);
            Assert.IsFalse(NpcShopWanderPauseRules.IsPaused(wander));

            Object.DestroyImmediate(go);
        }

        [Test]
        public void ResumeAll_ClearsPausedSet()
        {
            GameObject go = new GameObject("WanderPauseTest2");
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();
            NpcShopWanderPauseRules.Pause(wander);
            NpcShopWanderPauseRules.ResumeAll();
            Assert.IsFalse(NpcShopWanderPauseRules.IsPaused(wander));

            Object.DestroyImmediate(go);
        }
    }
}
