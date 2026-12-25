using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintGiftNpcProximityRulesTests
    {
        [Test]
        public void GiftHint_HidesOnlyWhileProposalIsOpen()
        {
            var player = new GameObject("GiftHintPlayer") { tag = "Player" };
            var npc = new GameObject("GiftHintTarget");
            var proposal = new GameObject("ProposalHost");
            try
            {
                var gift = npc.AddComponent<GiftInteraction>();
                proposal.AddComponent<ProposeInteraction>();
                var modal = new GameObject("ProposeInteractionModal");
                modal.transform.SetParent(proposal.transform, false);
                modal.SetActive(false);
                Assert.IsTrue(InteractionHintGiftNpcProximityRules.IsPlayerNearGift(gift));
                modal.SetActive(true);
                Assert.IsTrue(InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(npc.transform));
                Assert.IsFalse(InteractionHintGiftNpcProximityRules.IsPlayerNearGift(gift));
                modal.SetActive(false);
                Assert.IsTrue(InteractionHintGiftNpcProximityRules.IsPlayerNearGift(gift));
            }
            finally
            {
                Object.DestroyImmediate(proposal);
                Object.DestroyImmediate(npc);
                Object.DestroyImmediate(player);
            }
        }

        [Test]
        public void IsPlayerNearTransform_FalseWhenTargetNull()
        {
            Assert.IsFalse(InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(null));
        }
    }
}
