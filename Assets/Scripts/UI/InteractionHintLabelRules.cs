using System;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Default [E]/[F] labels per interactable type (§P1-B).</summary>
    public static class InteractionHintLabelRules
    {
        public static string ResolveInteractKey(MonoBehaviour owner)
        {
            if (owner == null)
            {
                return "E";
            }

            string name = owner.GetType().Name;
            if (name.IndexOf("Fishing", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "F";
            }

            return "E";
        }

        public static string ResolveLabel(MonoBehaviour owner)
        {
            if (owner == null)
            {
                return "Interact";
            }

            string name = owner.GetType().Name;
            if (name.IndexOf("TrashCan", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Trash Can";
            }

            // A shop's door tells what the key does and nothing about the shop (owner 2026-12-26).
            if (owner is ShopInteriorDoor or LoanSharkShopEntrance or LakeNolandShopEntryDoor)
            {
                return "Enter shop";
            }

            if (owner is ShopInteriorExitPortal or LoanSharkShopExitPortal or LakeNolandShopExitPortal)
            {
                return "Leave shop";
            }

            if (owner is BedInteraction)
            {
                return "Sleep";
            }

            if (name.IndexOf("Shop", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Merchant", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Open shop";
            }

            if (name.IndexOf("TreasureChest", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Open chest";
            }

            if (name.IndexOf("Pickup", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Collect", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Collect";
            }

            if (name.IndexOf("FarmPlot", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("FarmInteraction", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Farm";
            }

            if (name.IndexOf("LivestockBarn", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Enter pen";
            }

            if (name.IndexOf("Warp", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Door", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Portal", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Enter";
            }

            if (name.IndexOf("Dungeon", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Stairs", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Use";
            }

            if (name.IndexOf("Well", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Use well";
            }

            if (name.IndexOf("Wardrobe", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Wardrobe";
            }

            if (name.IndexOf("Fishing", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Cast line";
            }

            if (name.IndexOf("Talk", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Dialog", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Npc", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Talk";
            }

            return "Interact";
        }
    }
}
