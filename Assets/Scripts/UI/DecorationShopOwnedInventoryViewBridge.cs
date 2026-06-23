using System.Collections.Generic;
using FantasyMerchant.Farm;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Owned-item list inside Robin shop (Tab Inventory button).</summary>
    public static class DecorationShopOwnedInventoryViewBridge
    {
        public static int PopulateOwnedRows(
            Transform listContent,
            Font uiFont,
            RobinTabPanelCategoryRules.Category category,
            List<GameObject> listRows)
        {
            if (listContent == null || uiFont == null || listRows == null)
            {
                return 0;
            }

            List<FarmDecorationPanelCandidateRules.DecorationCandidate> owned =
                RobinTabInventoryCatalogRules.CollectAllOwned();
            int shown = 0;
            for (int i = 0; i < owned.Count; i++)
            {
                FarmDecorationPanelCandidateRules.DecorationCandidate candidate = owned[i];
                if (!RobinTabPanelCategoryRules.MatchesCandidate(candidate, category))
                {
                    continue;
                }

                string itemId = candidate.ItemId;
                DecorationShopItemRowLayoutBridge.RowHost host = DecorationShopItemRowLayoutBridge.BuildRow(
                    listContent,
                    uiFont,
                    "OwnedRow_" + itemId);
                Image iconImg = host.IconGo.GetComponent<Image>();
                if (candidate.Kind == RobinTabInventoryCatalogRules.EntryKind.HouseFurniture)
                {
                    DecorationShopItemRowLayoutBridge.SetIconSprite(iconImg, itemId);
                    DecorationShopItemRowLayoutBridge.BindHouseFurnitureDetailTargets(
                        host.IconGo, host.NameGo, itemId);
                }
                else
                {
                    DecorationShopItemRowLayoutBridge.SetIconSprite(iconImg, itemId);
                    DecorationShopItemRowLayoutBridge.BindFarmDecorationDetailTargets(
                        host.IconGo, host.NameGo, itemId);
                }

                host.NameText.text = candidate.DisplayName;
                host.OwnedText.text = "Owned: " + candidate.BagCount;
                host.OwnedText.color = new Color(0.75f, 0.8f, 0.95f, 1f);
                host.PriceText.text = string.Empty;
                if (host.BuyButton != null)
                {
                    host.BuyButton.gameObject.SetActive(false);
                }

                listRows.Add(host.Row);
                shown++;
            }

            return shown;
        }
    }
}
