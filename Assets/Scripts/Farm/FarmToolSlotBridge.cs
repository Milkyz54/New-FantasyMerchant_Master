using FantasyMerchant.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    public sealed class FarmToolSlotRefs
    {
        public Image icon;
        public TextMeshProUGUI caption;
        public TextMeshProUGUI statusLine;
        public GameObject durabilityRoot;
        public Image durabilityBarBg;
        public Image durabilityBarFill;
    }

    /// <summary>§A-2: hand/tool slot on hero bag panel [I] — separate from Head/Body/Ring on Panel Q.</summary>
    public static class FarmToolSlotBridge
    {
        public static FarmToolSlotRefs Build(RectTransform panelRoot, TMP_FontAsset font)
        {
            if (panelRoot == null)
            {
                return null;
            }

            var refs = new FarmToolSlotRefs();
            float gridLeftInset = FarmToolSlotLayoutRules.ComputeGridLeftInsetPixels();

            GameObject row = new GameObject("FarmToolSlotRow", typeof(RectTransform));
            row.transform.SetParent(panelRoot, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0f, 1f);
            rowRt.anchorMax = new Vector2(1f, 1f);
            rowRt.pivot = new Vector2(0.5f, 1f);
            rowRt.sizeDelta = new Vector2(0f, FarmToolSlotLayoutRules.RowHeightPixels);
            rowRt.anchoredPosition = new Vector2(0f, -FarmToolSlotLayoutRules.RowOffsetFromTop);

            GameObject slotGo = new GameObject("FarmToolSlot", typeof(RectTransform), typeof(Image), typeof(Button));
            slotGo.transform.SetParent(row.transform, false);
            RectTransform slotRt = slotGo.GetComponent<RectTransform>();
            slotRt.anchorMin = new Vector2(0f, 0.5f);
            slotRt.anchorMax = new Vector2(0f, 0.5f);
            slotRt.pivot = new Vector2(0f, 0.5f);
            slotRt.sizeDelta = new Vector2(FarmToolSlotLayoutRules.SlotSizePixels, FarmToolSlotLayoutRules.SlotSizePixels);
            slotRt.anchoredPosition = new Vector2(gridLeftInset, 0f);
            Image slotBg = slotGo.GetComponent<Image>();
            slotBg.color = new Color(0.22f, 0.3f, 0.24f, 1f);
            slotGo.GetComponent<Button>().onClick.AddListener(OnSlotClicked);

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(slotGo.transform, false);
            RectTransform iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.12f, 0.2f);
            iconRt.anchorMax = new Vector2(0.88f, 0.82f);
            iconRt.offsetMin = Vector2.zero;
            iconRt.offsetMax = Vector2.zero;
            refs.icon = iconGo.GetComponent<Image>();
            refs.icon.preserveAspect = true;
            refs.icon.color = new Color(0.4f, 0.48f, 0.4f, 1f);

            GameObject capGo = new GameObject("Caption", typeof(RectTransform), typeof(TextMeshProUGUI));
            capGo.transform.SetParent(slotGo.transform, false);
            RectTransform capRt = capGo.GetComponent<RectTransform>();
            capRt.anchorMin = Vector2.zero;
            capRt.anchorMax = Vector2.one;
            capRt.offsetMin = new Vector2(2f, 8f);                    // above the dark edge of the button
            capRt.offsetMax = new Vector2(-2f, -2f);
            refs.caption = capGo.GetComponent<TextMeshProUGUI>();
            refs.caption.fontSize = 10f;
            refs.caption.fontStyle = FontStyles.Bold;
            refs.caption.alignment = TextAlignmentOptions.Bottom;
            refs.caption.color = new Color(0.92f, 0.97f, 0.88f, 1f);
            if (font != null)
            {
                refs.caption.font = font;
            }

            GameObject statusGo = new GameObject("Status", typeof(RectTransform), typeof(TextMeshProUGUI));
            statusGo.transform.SetParent(row.transform, false);
            RectTransform statusRt = statusGo.GetComponent<RectTransform>();
            statusRt.anchorMin = new Vector2(0f, 0f);
            statusRt.anchorMax = new Vector2(1f, 1f);
            statusRt.offsetMin = new Vector2(
                gridLeftInset + FarmToolSlotLayoutRules.SlotSizePixels + FarmToolSlotLayoutRules.StatusLineGapPixels,
                4f);
            statusRt.offsetMax = new Vector2(-gridLeftInset, -4f);
            refs.statusLine = statusGo.GetComponent<TextMeshProUGUI>();
            refs.statusLine.fontSize = 13f;
            refs.statusLine.enableWordWrapping = true;
            refs.statusLine.overflowMode = TextOverflowModes.Truncate;
            refs.statusLine.alignment = TextAlignmentOptions.MidlineLeft;
            refs.statusLine.color = new Color(0.28f, 0.34f, 0.26f, 1f);
            if (font != null)
            {
                refs.statusLine.font = font;
            }

            FarmToolDurabilityBridge.BuildUnderSlot(slotRt, refs);

            Refresh(refs);
            return refs;
        }

        public static void Refresh(FarmToolSlotRefs refs)
        {
            if (refs == null)
            {
                return;
            }

            if (refs.statusLine != null)
            {
                refs.statusLine.text = FarmToolSlotRules.FormatStatusLine();
            }

            if (!FarmToolSlotRules.TryResolveActiveSlot(out FarmToolSlotState state))
            {
                if (refs.caption != null)
                {
                    refs.caption.text = FarmToolSlotRules.FormatSlotCaption(false, null);
                }

                if (refs.icon != null)
                {
                    refs.icon.sprite = null;
                    refs.icon.enabled = false;
                    refs.icon.color = new Color(0.4f, 0.48f, 0.4f, 1f);
                }

                FarmToolDurabilityBridge.Refresh(refs);
                return;
            }

            if (refs.caption != null)
            {
                refs.caption.text = FarmToolSlotRules.FormatSlotCaption(state.IsSeed, state.ItemId, state.IsAnimalFeed);
            }

            if (refs.icon != null)
            {
                refs.icon.enabled = true;
                refs.icon.sprite = ShopPlaceholderSprites.GetOrCreate(state.ItemId, 48);
                refs.icon.color = Color.white;
            }

            FarmToolDurabilityBridge.Refresh(refs);
        }

        private static void OnSlotClicked()
        {
            if (ActiveSeedEquipBridge.Unequip() || ActiveAnimalFeedEquipBridge.Unequip() || FarmToolSystem.Unequip())
            {
                HeroActiveInventoryPanel.Instance?.RefreshIfOpen();
            }
        }
    }
}
