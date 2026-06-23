using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Tab panel rows — icon + name + left-click detail (farm outdoor / house furniture).</summary>
    public static class FarmDecorationPanelRowLayoutBridge
    {
        public const float RowHeight = 44f;
        public const float IconSize = 36f;

        public sealed class RowHost
        {
            public GameObject Row;
            public GameObject IconGo;
            public GameObject LabelGo;
            public Button SelectButton;
        }

        public static RowHost CreateRow(
            Transform parent,
            FarmDecorationPanelCandidateRules.DecorationCandidate candidate,
            System.Action onSelect)
        {
            string entryId = candidate.ItemId;
            bool isHouse = candidate.Kind == RobinTabInventoryCatalogRules.EntryKind.HouseFurniture;

            GameObject row = new GameObject(isHouse ? "HouseRow_" + entryId : "FarmRow_" + entryId);
            row.transform.SetParent(parent, false);
            LayoutElement rowLe = row.AddComponent<LayoutElement>();
            rowLe.preferredHeight = RowHeight;
            rowLe.minHeight = RowHeight;
            Image rowBg = row.AddComponent<Image>();
            rowBg.color = new Color(0.22f, 0.26f, 0.34f, 1f);
            rowBg.raycastTarget = false;

            HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(6, 8, 4, 4);
            h.spacing = 8f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childForceExpandHeight = true;
            h.childForceExpandWidth = false;

            GameObject iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(row.transform, false);
            LayoutElement iconLe = iconGo.AddComponent<LayoutElement>();
            iconLe.preferredWidth = IconSize;
            iconLe.preferredHeight = IconSize;
            Image iconImg = iconGo.AddComponent<Image>();
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;
            iconImg.sprite = FantasyMerchant.UI.ShopPlaceholderSprites.GetOrCreate(entryId, (int)IconSize);

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(row.transform, false);
            LayoutElement labelLe = labelGo.AddComponent<LayoutElement>();
            labelLe.flexibleWidth = 1f;
            TextMeshProUGUI tmp = labelGo.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 15f;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.color = Color.white;
            tmp.text = candidate.RowLabel;

            RobinTabPanelRowDetailClickBridge.BindDetailTargets(
                iconGo, labelGo, entryId, candidate.BagCount, isHouse);

            Button placeBtn = RobinTabPanelRowPlaceButtonBridge.CreatePlaceButton(
                row.transform, isHouse, onSelect);

            return new RowHost
            {
                Row = row,
                IconGo = iconGo,
                LabelGo = labelGo,
                SelectButton = placeBtn
            };
        }
    }
}
