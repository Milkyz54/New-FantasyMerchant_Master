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

            if (owner is IInteractionHintNpcTitleProvider titleProvider
                && !string.IsNullOrWhiteSpace(titleProvider.HintNpcTitle))
            {
                npcTitle = titleProvider.HintNpcTitle.Trim();
                return true;
            }

            if (owner is NpcShopMerchantNpc || owner is GiftInteraction
                || owner is WeddingShopNpc || owner is ConstructionShopNpc)
            {
                npcTitle = BeautifyObjectName(owner.gameObject.name);
                return !string.IsNullOrWhiteSpace(npcTitle);
            }

            if (owner is MikChangShopInteractable)
            {
                npcTitle = "MikChang";
                return true;
            }

            if (owner is ShopInteriorDoor door)
            {
                string scene = door.TargetSceneName;
                if (ShopInteriorRegistry.TryGetBySceneName(scene, out ShopInteriorDef def)
                    && def.Npcs != null
                    && def.Npcs.Length > 0)
                {
                    string merchant = def.Npcs[0].ObjectName;
                    if (!string.IsNullOrWhiteSpace(merchant))
                    {
                        npcTitle = merchant.Trim();
                        return true;
                    }
                }

                npcTitle = ResolveShopTitleFromScene(scene);
                return !string.IsNullOrWhiteSpace(npcTitle);
            }

            if (owner is TrashCanInteract)
            {
                npcTitle = "Trash Can";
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

        private static string ResolveShopTitleFromScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                return string.Empty;
            }

            string key = sceneName.Trim();
            if (key.StartsWith(ShopInteriorRegistry.SceneNamePrefix, StringComparison.OrdinalIgnoreCase))
            {
                key = key.Substring(ShopInteriorRegistry.SceneNamePrefix.Length);
            }

            return BeautifyObjectName(key);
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

            return text;
        }
    }
}
