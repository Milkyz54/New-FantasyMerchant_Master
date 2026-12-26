using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Vertical food-craft detail layout — materials then effect (§FC).</summary>
    public static class NpcCraftWorkstationFoodDetailLayoutBridge
    {
        private static float ContentWidth => NpcCraftWorkstationFoodTabLayoutRules.DetailWidth - 20f;
        private const float LeftPad = 10f;
        private const float SectionGap = 6f;

        public static void Show(
            RectTransform root,
            Font font,
            string recipeId,
            FoodCraftRecipeJson recipe,
            bool canCraft,
            System.Action onCraft,
            System.Action<string> setStatus)
        {
            NpcCraftWorkstationDetailBridge.Clear(root);
            if (root == null || recipe == null)
            {
                return;
            }

            string outId = recipe.outputItemId?.Trim();
            int tier = EquipmentUpgradeTierStore.GetTier(outId);
            string title = EquipmentUpgradeRules.FormatDisplayName(ItemDatabase.GetItemDisplayName(outId), tier);
            NpcCraftWorkstationDetailBridge.BuildHeaderPublic(root, font, title, outId);

            float panelH = root.rect.height > 1f ? root.rect.height : NpcCraftWorkstationFoodTabLayoutRules.GetBodySplitHeight();
            float maxContentY = panelH - NpcCraftWorkstationFoodDetailFooterLayoutRules.DetailContentBottomPad;
            float y = NpcCraftWorkstationLayoutRules.DetailCompareTopY;
            string materials = NpcCraftWorkstationDetailBridge.BuildIngredientsLinePublic(recipe);
            y = AddSection(root, font, "Output", title, y, ClampSectionHeight(MeasureBodyHeight(title, 14, 28f), y, maxContentY));
            y += SectionGap;
            y = AddSection(root, font, "Materials", materials, y,
                ClampSectionHeight(MeasureBodyHeight(materials, 13, 52f), y, maxContentY));
            y += SectionGap;
            string effect = NpcCraftFoodCraftRecipeRules.IsFoodRecipeId(recipeId)
                ? NpcCraftFoodCraftEffectUxBridge.BuildEffectSummaryEnglish(recipeId, outId)
                : RecipeBookRules.Find(outId)?.Effect ?? string.Empty;                       // a sword or scissors are not eaten
            effect = effect.Replace(" · ", "\n");
            if (y < maxContentY && effect.Length > 0)
            {
                y = AddSection(root, font, "Effect", effect, y,
                    ClampSectionHeight(MeasureBodyHeight(effect, 13, 36f), y, maxContentY));
            }

            RectTransform panelRoot = root.parent as RectTransform;
            string label = canCraft ? "Craft" : "Need materials";
            System.Action craftClick = () =>
            {
                if (NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe(recipeId, out string message))
                {
                    Sounds.SoundDeeds.Makes(NpcCraftFoodCraftRecipeRules.IsFoodRecipeId(recipeId));
                    CraftStationResultToastNotifyBridge.Notify(true, message);
                    setStatus?.Invoke(message);
                    onCraft?.Invoke();
                }
                else
                {
                    string fail = string.IsNullOrWhiteSpace(message) ? "Could not craft." : message;
                    CraftStationResultToastNotifyBridge.Notify(false, fail);
                    setStatus?.Invoke(fail);
                }
            };
            NpcCraftWorkstationFoodDetailFooterBridge.Show(
                panelRoot,
                font,
                "Craft from hero bag (I) · output to hero bag (I) only.",
                label,
                canCraft,
                craftClick);
        }

        private static float ClampSectionHeight(float height, float topY, float maxContentY)
        {
            float room = maxContentY - topY;
            return room <= 0f ? 0f : Mathf.Min(height, room);
        }

        private static float MeasureBodyHeight(string body, int fontSize, float minHeight)
        {
            int lines = 1;
            if (!string.IsNullOrWhiteSpace(body))
            {
                string[] split = body.Split('\n');
                lines = split.Length;
                for (int i = 0; i < split.Length; i++)
                {
                    if (split[i].Length > 42)
                    {
                        lines += split[i].Length / 42;
                    }
                }
            }

            float lineH = fontSize + 5f;
            return Mathf.Max(minHeight, 22f + lines * lineH);
        }

        private static float AddSection(RectTransform root, Font font, string title, string body, float topY, float height)
        {
            GameObject box = new GameObject("Section_" + title, typeof(RectTransform));
            box.transform.SetParent(root, false);
            RectTransform rt = box.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(ContentWidth, height);
            rt.anchoredPosition = new Vector2(0f, -topY);

            Image bg = box.AddComponent<Image>();
            bg.color = new Color(0.96f, 0.98f, 1f, 1f);
            bg.raycastTarget = false;

            AddLabel(box.transform, font, title, 12, FontStyle.Bold, new Color(0.25f, 0.4f, 0.55f, 1f),
                new Vector2(LeftPad, -6f), new Vector2(ContentWidth - LeftPad * 2f, 18f), TextAnchor.UpperLeft);
            AddLabel(box.transform, font, body, 13, FontStyle.Normal, new Color(0.12f, 0.16f, 0.2f, 1f),
                new Vector2(LeftPad, -24f), new Vector2(ContentWidth - LeftPad * 2f, height - 28f), TextAnchor.UpperLeft);
            return topY + height;
        }

        private static void AddLabel(Transform parent, Font font, string text, int size, FontStyle style, Color color,
            Vector2 pos, Vector2 sizeDelta, TextAnchor align)
        {
            GameObject go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = sizeDelta;
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.text = text ?? string.Empty;
            t.raycastTarget = false;
        }
    }
}
