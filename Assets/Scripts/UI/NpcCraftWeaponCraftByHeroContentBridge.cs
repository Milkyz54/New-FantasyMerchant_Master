using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Weapon/equipment craft rows from <see cref="WeaponCraftByHeroCatalog"/>.</summary>
    public static class NpcCraftWeaponCraftByHeroContentBridge
    {
        public static void AppendRecipeRows(
            RectTransform listContent,
            Font uiFont,
            Action<string> setStatus,
            Action requestRebuild)
        {
            if (listContent == null)
            {
                return;
            }

            WeaponCraftByHeroCatalog.EnsureLoaded();
            var ids = WeaponCraftByHeroCatalog.GetRecipeIds();
            if (ids.Count == 0)
            {
                return;
            }

            for (int i = 0; i < ids.Count; i++)
            {
                string recipeId = ids[i];
                if (!WeaponCraftByHeroCatalog.TryGetRecipe(recipeId, out WeaponCraftByHeroRecipeJson recipe)
                    || recipe == null)
                {
                    continue;
                }

                bool canCraft = NpcCraftWeaponCraftByHeroCraftBridge.CanCraftRecipe(recipeId);
                CreateRecipeRow(listContent, uiFont, recipeId, recipe, canCraft, setStatus, requestRebuild);
            }
        }

        private static void CreateRecipeRow(
            RectTransform parent,
            Font uiFont,
            string recipeId,
            WeaponCraftByHeroRecipeJson recipe,
            bool canCraft,
            Action<string> setStatus,
            Action requestRebuild)
        {
            string outId = recipe.outputItemId?.Trim() ?? recipeId;
            string title = ItemDatabase.GetItemDisplayName(outId);
            string mats = FormatMaterials(recipe);

            GameObject rowGo = new GameObject("HeroCraftRow_" + recipeId, typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);
            LayoutElement rowLayout = rowGo.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 76f;
            rowLayout.minHeight = 76f;

            Text label = rowGo.AddComponent<Text>();
            label.font = uiFont;
            label.fontSize = 13;
            label.color = canCraft ? Color.white : new Color(0.75f, 0.75f, 0.8f, 1f);
            label.alignment = TextAnchor.MiddleLeft;
            label.supportRichText = false;
            label.text = title + "\n" + mats;

            GameObject btnGo = new GameObject("CraftBtn");
            btnGo.transform.SetParent(rowGo.transform, false);
            RectTransform btnRt = btnGo.AddComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(1f, 0.5f);
            btnRt.anchorMax = new Vector2(1f, 0.5f);
            btnRt.pivot = new Vector2(1f, 0.5f);
            btnRt.sizeDelta = new Vector2(72f, 28f);
            btnRt.anchoredPosition = new Vector2(-8f, 0f);
            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = canCraft ? new Color(0.2f, 0.55f, 0.35f, 1f) : new Color(0.35f, 0.35f, 0.4f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.interactable = canCraft;
            string capturedId = recipeId;
            btn.onClick.AddListener(() =>
            {
                if (NpcCraftWeaponCraftByHeroCraftBridge.TryCraftRecipe(capturedId, out string msg))
                {
                    setStatus?.Invoke(msg);
                }
                else
                {
                    setStatus?.Invoke(string.IsNullOrWhiteSpace(msg) ? "Craft failed." : msg);
                }

                requestRebuild?.Invoke();
            });

            GameObject btnLabelGo = new GameObject("Label");
            btnLabelGo.transform.SetParent(btnGo.transform, false);
            RectTransform blRt = btnLabelGo.AddComponent<RectTransform>();
            blRt.anchorMin = Vector2.zero;
            blRt.anchorMax = Vector2.one;
            blRt.offsetMin = Vector2.zero;
            blRt.offsetMax = Vector2.zero;
            Text btnLabel = btnLabelGo.AddComponent<Text>();
            btnLabel.font = uiFont;
            btnLabel.fontSize = 12;
            btnLabel.alignment = TextAnchor.MiddleCenter;
            btnLabel.color = Color.white;
            btnLabel.text = "Craft";
        }

        private static string FormatMaterials(WeaponCraftByHeroRecipeJson recipe)
        {
            if (recipe?.inputs == null || recipe.inputs.Length == 0)
            {
                return "No materials";
            }

            var parts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                WeaponCraftByHeroInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                parts.Add(ItemDatabase.GetItemDisplayName(row.itemId) + " x" + Mathf.Max(1, row.qty));
            }

            return string.Join(", ", parts);
        }
    }
}
