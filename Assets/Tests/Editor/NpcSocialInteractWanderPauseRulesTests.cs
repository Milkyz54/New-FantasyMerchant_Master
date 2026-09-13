using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class NpcSocialInteractWanderPauseRulesTests
    {
        [Test]
        public void PauseResume_TogglesIsPaused()
        {
            GameObject go = new GameObject("WanderNpc");
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();

            Assert.IsFalse(NpcSocialInteractWanderPauseRules.IsPaused(wander));
            NpcSocialInteractWanderPauseRules.Pause(wander);
            Assert.IsTrue(NpcSocialInteractWanderPauseRules.IsPaused(wander));
            NpcSocialInteractWanderPauseRules.Resume(wander);
            Assert.IsFalse(NpcSocialInteractWanderPauseRules.IsPaused(wander));

            Object.DestroyImmediate(go);
        }

        [Test]
        public void Bridge_DialogueOpenClose_PausesAndResumesWanderOnAnchor()
        {
            GameObject go = new GameObject("GiftNpc");
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();

            NpcSocialInteractWanderPauseBridge.OnDialogueOpened(go.transform);
            Assert.IsTrue(NpcSocialInteractWanderPauseRules.IsPaused(wander));

            NpcSocialInteractWanderPauseBridge.OnDialogueClosed();
            Assert.IsFalse(NpcSocialInteractWanderPauseRules.IsPaused(wander));

            Object.DestroyImmediate(go);
        }

        [Test]
        public void Bridge_GiftMenuOpenClose_PausesAndResumesWanderOnAnchor()
        {
            GameObject go = new GameObject("GiftNpc");
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();

            NpcSocialInteractWanderPauseBridge.OnGiftMenuOpened(go.transform);
            Assert.IsTrue(NpcSocialInteractWanderPauseRules.IsPaused(wander));

            NpcSocialInteractWanderPauseBridge.OnGiftMenuClosed(go.transform);
            Assert.IsFalse(NpcSocialInteractWanderPauseRules.IsPaused(wander));

            Object.DestroyImmediate(go);
        }
    }
}
