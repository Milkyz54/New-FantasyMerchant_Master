using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>§A-5: durability bar under the Hand tool slot on hero bag [I].</summary>
    public static class FarmToolDurabilityBridge
    {
        private const float BarHeightPixels = 8f;
        private const float BarHorizontalInset = 4f;
        private const float BarBottomInset = 3f;

        public static void BuildUnderSlot(RectTransform slotRoot, FarmToolSlotRefs refs)
        {
            if (slotRoot == null || refs == null)
            {
                return;
            }

            GameObject root = new GameObject("DurabilityBar", typeof(RectTransform));
            root.transform.SetParent(slotRoot, false);
            RectTransform rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = new Vector2(0f, 0f);
            rootRt.anchorMax = new Vector2(1f, 0f);
            rootRt.pivot = new Vector2(0.5f, 0f);
            rootRt.sizeDelta = new Vector2(-BarHorizontalInset * 2f, BarHeightPixels);
            rootRt.anchoredPosition = new Vector2(0f, BarBottomInset);
            refs.durabilityRoot = root;

            GameObject bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(root.transform, false);
            RectTransform bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            refs.durabilityBarBg = bgGo.GetComponent<Image>();
            refs.durabilityBarBg.color = new Color(0.16f, 0.2f, 0.17f, 1f);
            refs.durabilityBarBg.raycastTarget = false;

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(bgGo.transform, false);
            RectTransform fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            refs.durabilityBarFill = fillGo.GetComponent<Image>();
            refs.durabilityBarFill.type = Image.Type.Filled;
            refs.durabilityBarFill.fillMethod = Image.FillMethod.Horizontal;
            refs.durabilityBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            refs.durabilityBarFill.raycastTarget = false;
        }

        public static void Refresh(FarmToolSlotRefs refs)
        {
            if (refs?.durabilityRoot == null)
            {
                return;
            }

            if (!FarmToolSlotRules.TryResolveActiveSlot(out FarmToolSlotState state) || state.IsSeed)
            {
                refs.durabilityRoot.SetActive(false);
                return;
            }

            refs.durabilityRoot.SetActive(true);
            float ratio = FarmToolDurabilityRules.ComputeFillRatio(state.ItemId);
            if (refs.durabilityBarFill != null)
            {
                refs.durabilityBarFill.fillAmount = ratio;
                refs.durabilityBarFill.color = FarmToolDurabilityRules.ResolveBarColor(ratio);
            }
        }
    }
}
