using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Hint-only proximity for gift / interior service NPCs (does not change gift input).</summary>
    public static class InteractionHintGiftNpcProximityRules
    {
        private const string PlayerTag = "Player";
        private const float DefaultExtraReach = 1.25f;
        private static Transform proposalModal;

        public static bool IsPlayerNearGift(GiftInteraction gift)
        {
            if (gift == null || !IsPlayerNearTransform(gift.transform, DefaultExtraReach))
            {
                return false;
            }

            // ProposeInteraction keeps its confirmation canvas and toggles it on open/close.
            // Only suppress the gift hint, leaving gift input and other NPC hints alone.
            if (proposalModal == null)
            {
                var proposal = Object.FindFirstObjectByType<ProposeInteraction>();
                if (proposal != null) proposalModal = proposal.transform.Find("ProposeInteractionModal");
            }
            return proposalModal == null || !proposalModal.gameObject.activeInHierarchy;
        }

        public static bool IsPlayerNearTransform(Transform target, float extraReach = DefaultExtraReach)
        {
            if (target == null)
            {
                return false;
            }

            GameObject player = PlayerStats.Instance != null
                ? PlayerStats.Instance.gameObject
                : GameObject.FindWithTag(PlayerTag);
            if (player == null)
            {
                return false;
            }

            float reach = extraReach;
            Collider2D col = target.GetComponent<Collider2D>();
            if (col != null)
            {
                reach += Mathf.Max(col.bounds.extents.x, col.bounds.extents.y);
            }
            else
            {
                reach += 1.5f;
            }

            return Vector3.Distance(player.transform.position, target.position) <= reach;
        }
    }
}
