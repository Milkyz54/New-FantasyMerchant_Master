using System;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.Utilities;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Resolves merchant / NPC display names for interaction hints (§P1-B).</summary>
    public static class InteractionHintNpcNameRules
    {
        public static bool TryResolveNpcTitle(MonoBehaviour owner, out string npcTitle)
        {
            npcTitle = string.Empty;
            if (owner == null)
            {
                return false;
            }

            // Beside a shop the hint only says what the key does: nobody asked whose shop it is (owner 2026-12-26).
            if (owner is ShopInteriorDoor or LoanSharkShopEntrance or LakeNolandShopEntryDoor or MikChangShopInteractable or WeddingShopNpc)
            {
                return false;
            }

            if (owner is IInteractionHintNpcTitleProvider titleProvider
                && !string.IsNullOrWhiteSpace(titleProvider.HintNpcTitle))
            {
                npcTitle = titleProvider.HintNpcTitle.Trim();
                return true;
            }

            if (owner is NpcShopMerchantNpc || owner is GiftInteraction || owner is ConstructionShopNpc)
            {
                npcTitle = BeautifyObjectName(owner.gameObject.name);
                return !string.IsNullOrWhiteSpace(npcTitle);
            }

            if (owner is TrashCanInteract)
            {
                npcTitle = "Trash Can";
                return true;
            }

            if (owner is LoanSharkApeCityInteractable)
            {
                npcTitle = "Ape";
                return true;
            }

            string objectName = owner.gameObject.name;
            if (!string.IsNullOrWhiteSpace(objectName)
                && objectName.IndexOf("Npc", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                npcTitle = BeautifyObjectName(objectName);
                return true;
            }

            return false;
        }

        private static string BeautifyObjectName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string text = raw.Trim().Replace('_', ' ');
            if (text.StartsWith("Npc", StringComparison.OrdinalIgnoreCase))
            {
                text = text.Substring(3).Trim();
            }

            // The name ends where the object's label begins: "marisa_npc", "NolandNpc", "Zincrae_NPC_HS11".
            int label = text.IndexOf("Npc", StringComparison.OrdinalIgnoreCase);
            if (label > 0)
            {
                text = text.Substring(0, label).Trim();
            }

            return text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);
        }
    }
}
