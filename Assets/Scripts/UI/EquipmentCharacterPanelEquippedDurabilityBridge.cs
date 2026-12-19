using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Durability rows for all five equipped slots on Panel Q (§WC-B).</summary>
    public static class EquipmentCharacterPanelEquippedDurabilityBridge
    {
        public static void Rebuild(RectTransform host, Font font)
        {
            if (host == null)
            {
                return;
            }

            Clear(host);
            EquipmentSystem eq = EquipmentSystem.Instance;
            string heroId = HeroFiveSlotEquipmentStore.ResolveActiveHeroId();
            bool any = false;

            any |= TryAddSlot(host, font, "Head",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.Head));
            any |= TryAddSlot(host, font, "Weapon", eq != null ? eq.EquippedWeaponId : null);
            any |= TryAddSlot(host, font, "Body", eq != null ? eq.EquippedArmorId : null);
            any |= TryAddSlot(host, font, "Ring L",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingLeft));
            any |= TryAddSlot(host, font, "Ring R",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingRight));

            if (!any)
            {
                AddEmptyRow(host, font, "Durability — no equipment equipped");
            }
        }

        private static bool TryAddSlot(RectTransform host, Font font, string slotLabel, string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            AddEquipmentRow(host, font, slotLabel, itemId.Trim());
            return true;
        }

        private static void AddEquipmentRow(RectTransform host, Font font, string slotLabel, string itemId)
        {
            int max = EquipmentDurabilityRules.GetMaxDurability(itemId);
            int current = EquipmentDurabilityStore.GetCurrent(itemId);
            string itemName = EquipmentCharacterPanelEnglishBridge.FormatItemWithTier(itemId);

            GameObject row = new GameObject("DurabilityRow_" + slotLabel, typeof(RectTransform));
            row.transform.SetParent(host, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.sizeDelta = new Vector2(0f, 34f);
            LayoutElement le = row.AddComponent<LayoutElement>();
            le.preferredHeight = 34f;
            le.minHeight = 34f;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(row.transform, false);
            RectTransform titleRt = titleGo.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(0f, 14f);
            titleRt.anchoredPosition = Vector2.zero;
            Text title = titleGo.AddComponent<Text>();
            title.font = font;
            title.fontSize = 12;
            title.fontStyle = FontStyle.Bold;
            title.alignment = TextAnchor.MiddleLeft;
            title.color = new Color(0.85f, 0.9f, 0.95f, 1f);
            title.text = slotLabel + ": " + itemName;
            if (EquipmentBrokenGearRules.IsBroken(itemId))
            {
                title.text += " — BROKEN, repair at the Crafting Station (H)";
                title.color = new Color(1f, 0.45f, 0.4f, 1f);
            }

            title.raycastTarget = false;

            GameObject barBgGo = new GameObject("BarBg", typeof(RectTransform));
            barBgGo.transform.SetParent(row.transform, false);
            RectTransform barBgRt = barBgGo.GetComponent<RectTransform>();
            barBgRt.anchorMin = new Vector2(0f, 0f);
            barBgRt.anchorMax = new Vector2(1f, 0f);
            barBgRt.pivot = new Vector2(0.5f, 0f);
            barBgRt.sizeDelta = new Vector2(-72f, 12f);
            barBgRt.anchoredPosition = new Vector2(-36f, 2f);
            Image barBg = barBgGo.AddComponent<Image>();
            barBg.color = new Color(0.2f, 0.22f, 0.28f, 1f);
            barBg.raycastTarget = false;

            GameObject barFillGo = new GameObject("BarFill", typeof(RectTransform));
            barFillGo.transform.SetParent(barBgGo.transform, false);
            RectTransform fillRt = barFillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;
            Image barFill = barFillGo.AddComponent<Image>();
            barFill.type = Image.Type.Filled;
            barFill.fillMethod = Image.FillMethod.Horizontal;
            barFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            float ratio = max > 0 ? Mathf.Clamp01(current / (float)max) : 1f;
            barFill.fillAmount = ratio;
            barFill.color = PickBarColor(ratio);
            barFill.raycastTarget = false;

            GameObject valueGo = new GameObject("Value", typeof(RectTransform));
            valueGo.transform.SetParent(row.transform, false);
            RectTransform valueRt = valueGo.GetComponent<RectTransform>();
            valueRt.anchorMin = new Vector2(1f, 0f);
            valueRt.anchorMax = new Vector2(1f, 0f);
            valueRt.pivot = new Vector2(1f, 0f);
            valueRt.sizeDelta = new Vector2(64f, 14f);
            valueRt.anchoredPosition = new Vector2(-4f, 2f);
            Text value = valueGo.AddComponent<Text>();
            value.font = font;
            value.fontSize = 12;
            value.alignment = TextAnchor.MiddleRight;
            value.color = Color.white;
            value.text = current + "/" + max;
            value.raycastTarget = false;
        }

        private static Color PickBarColor(float ratio)
        {
            if (ratio > 0.6f)
            {
                return new Color(0.25f, 0.72f, 0.38f, 1f);
            }

            if (ratio > 0.3f)
            {
                return new Color(0.85f, 0.72f, 0.2f, 1f);
            }

            return new Color(0.82f, 0.28f, 0.24f, 1f);
        }

        private static void AddEmptyRow(RectTransform host, Font font, string text)
        {
            GameObject row = new GameObject("DurabilityEmpty", typeof(RectTransform));
            row.transform.SetParent(host, false);
            row.AddComponent<LayoutElement>().preferredHeight = 22f;
            Text t = row.AddComponent<Text>();
            t.font = font;
            t.fontSize = 12;
            t.color = new Color(0.7f, 0.75f, 0.8f, 1f);
            t.alignment = TextAnchor.MiddleCenter;
            t.text = text;
            t.raycastTarget = false;
        }

        private static void Clear(RectTransform host)
        {
            for (int i = host.childCount - 1; i >= 0; i--)
            {
                Transform ch = host.GetChild(i);
                if (ch != null)
                {
                    Object.Destroy(ch.gameObject);
                }
            }
        }
    }
}
