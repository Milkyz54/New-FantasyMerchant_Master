using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Durability rows for all five equipped slots on Panel Q (§WC-B).</summary>
    public static class EquipmentCharacterPanelEquippedDurabilityBridge
    {
        public static void Rebuild(RectTransform host)
        {
            if (host == null)
            {
                return;
            }

            Clear(host);
            EquipmentSystem eq = EquipmentSystem.Instance;
            string heroId = HeroFiveSlotEquipmentStore.ResolveActiveHeroId();
            bool any = false;

            any |= TryAddSlot(host, "Head",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.Head));
            any |= TryAddSlot(host, "Weapon", eq != null ? eq.EquippedWeaponId : null);
            any |= TryAddSlot(host, "Body", eq != null ? eq.EquippedArmorId : null);
            any |= TryAddSlot(host, "Ring L",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingLeft));
            any |= TryAddSlot(host, "Ring R",
                HeroFiveSlotEquipmentStore.GetEquipped(heroId, EquipmentFiveSlotKind.RingRight));

            if (!any)
            {
                AddEmptyRow(host, "Nothing worn yet");
            }
        }

        private static bool TryAddSlot(RectTransform host, string slotLabel, string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            AddEquipmentRow(host, slotLabel, itemId.Trim());
            return true;
        }

        private static void AddEquipmentRow(RectTransform host, string slotLabel, string itemId)
        {
            int max = EquipmentDurabilityRules.GetMaxDurability(itemId);
            int current = EquipmentDurabilityStore.GetCurrent(itemId);
            string itemName = EquipmentCharacterPanelEnglishBridge.FormatItemWithTier(itemId);

            RectTransform row = PixelUi.Node(host, "DurabilityRow_" + slotLabel);
            LayoutElement le = row.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = le.minHeight = 34f;

            bool broken = EquipmentBrokenGearRules.IsBroken(itemId);
            Text title = PixelUi.Label(row, "Title", slotLabel + ": " + itemName, PixelUi.SmallText, broken ? PixelUi.InkRed : PixelUi.Ink);
            Place(title.rectTransform, 0f, .56f, 0f, 0f);
            if (broken)
            {
                title.text += " — BROKEN, repair (H)";
            }

            Image track = PixelUi.Frame(row, "BarBg", PixelUi.Skin.Groove);
            track.raycastTarget = false;
            Place(track.rectTransform, .57f, .84f, 8f, 8f);
            float ratio = max > 0 ? Mathf.Clamp01(current / (float)max) : 1f;
            Image fill = PixelUi.Frame(track.transform, "BarFill", PixelUi.Skin.Fill);
            fill.raycastTarget = false;
            fill.color = PickBarColor(ratio);
            PixelUi.Stretch(fill.rectTransform, 3f, 3f, 3f, 3f);
            fill.rectTransform.anchorMax = new Vector2(ratio, 1f);
            fill.enabled = ratio > .02f;

            Text value = PixelUi.Label(row, "Value", current + "/" + max, PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.MiddleRight);
            Place(value.rectTransform, .84f, 1f, 0f, 0f);
        }

        private static void Place(RectTransform rt, float from, float to, float top, float bottom)
        {
            rt.anchorMin = new Vector2(from, 0f);
            rt.anchorMax = new Vector2(to, 1f);
            rt.offsetMin = new Vector2(0f, bottom);
            rt.offsetMax = new Vector2(0f, -top);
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

        private static void AddEmptyRow(RectTransform host, string text)
        {
            Text t = PixelUi.Label(host, "DurabilityEmpty", text, PixelUi.SmallText, PixelUi.InkSoft, TextAnchor.MiddleCenter);
            t.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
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
