using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Builds category content for <see cref="NpcCraftUnifiedPanel"/> (§HS9).</summary>
    public static class NpcCraftUnifiedPanelContentBridge
    {
        public static void Populate(
            NpcCraftUnifiedPanelCategory category,
            RectTransform listContent,
            Font uiFont,
            Action<string> setStatus,
            Action requestRebuild)
        {
            if (listContent == null)
            {
                return;
            }

            ClearRows(listContent);
            switch (category)
            {
                case NpcCraftUnifiedPanelCategory.Food:
                    PopulateRecipes(listContent, uiFont, foodOnly: true, setStatus, requestRebuild);
                    break;
                case NpcCraftUnifiedPanelCategory.WeaponEquipment:
                    PopulateRecipes(listContent, uiFont, foodOnly: false, setStatus, requestRebuild);
                    break;
                case NpcCraftUnifiedPanelCategory.Upgrade:
                    PopulateUpgrades(listContent, uiFont, setStatus, requestRebuild);
                    break;
            }

            DisableRaycastOnNonButtonImages(listContent);
        }

        private static void PopulateRecipes(
            RectTransform listContent,
            Font uiFont,
            bool foodOnly,
            Action<string> setStatus,
            Action requestRebuild)
        {
            if (FoodCraftRecipeSystem.Instance == null)
            {
                setStatus?.Invoke("Recipe system unavailable.");
                return;
            }

            List<string> ids = FoodCraftRecipeLookupBridge.GetAllRecipeIds()
                .Where(id => foodOnly
                    ? NpcCraftUnifiedPanelRecipeRules.IsFoodRecipeId(id)
                    : NpcCraftUnifiedPanelRecipeRules.IsWeaponEquipmentRecipeId(id))
                .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
                .ToList();

            for (int i = 0; i < ids.Count; i++)
            {
                string recipeId = ids[i];
                if (!FoodCraftRecipeLookupBridge.TryGetRecipe(recipeId, out FoodCraftRecipeJson recipe) || recipe == null)
                {
                    continue;
                }

                bool canCraft = NpcCraftUnifiedPanelCraftBridge.CanCraftRecipe(recipeId);
                CreateRecipeRow(listContent, uiFont, recipeId, recipe, canCraft, setStatus, requestRebuild);
            }

            int heroCraftCount = 0;
            if (!foodOnly)
            {
                WeaponCraftByHeroCatalog.EnsureLoaded();
                NpcCraftWeaponCraftByHeroContentBridge.AppendRecipeRows(
                    listContent, uiFont, setStatus, requestRebuild);
                heroCraftCount = WeaponCraftByHeroCatalog.GetRecipeIds().Count;
            }

            if (ids.Count == 0 && heroCraftCount == 0)
            {
                setStatus?.Invoke(foodOnly ? "No food recipes." : "No weapon/equipment recipes.");
                return;
            }

            setStatus?.Invoke(
                $"{ids.Count + heroCraftCount} recipe(s) — mats from hero bag (I) · hero craft + legacy W* recipes.");
        }

        private static void CreateRecipeRow(
            RectTransform parent,
            Font uiFont,
            string recipeId,
            FoodCraftRecipeJson recipe,
            bool canCraft,
            Action<string> setStatus,
            Action requestRebuild)
        {
            GameObject rowGo = new GameObject("UnifiedRecipeRow_" + recipeId, typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);
            LayoutElement rowLayout = rowGo.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 76f;
            rowLayout.minHeight = 76f;

            Image rowBg = rowGo.AddComponent<Image>();
            rowBg.color = canCraft
                ? new Color(0.1f, 0.38f, 0.16f, 0.88f)
                : new Color(0.28f, 0.29f, 0.31f, 0.88f);
            rowBg.raycastTarget = false;

            HorizontalLayoutGroup rowH = rowGo.AddComponent<HorizontalLayoutGroup>();
            rowH.padding = new RectOffset(12, 12, 8, 8);
            rowH.spacing = 12f;
            rowH.childAlignment = TextAnchor.MiddleCenter;
            rowH.childControlWidth = true;
            rowH.childForceExpandWidth = true;

            GameObject textCol = new GameObject("Text", typeof(RectTransform));
            textCol.transform.SetParent(rowGo.transform, false);
            LayoutElement textLe = textCol.AddComponent<LayoutElement>();
            textLe.flexibleWidth = 1f;
            VerticalLayoutGroup textV = textCol.AddComponent<VerticalLayoutGroup>();
            textV.childControlWidth = true;
            textV.childForceExpandWidth = true;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(textCol.transform, false);
            Text title = titleGo.AddComponent<Text>();
            title.font = uiFont;
            title.fontSize = 16;
            title.fontStyle = FontStyle.Bold;
            title.color = Color.white;
            title.text = BuildRecipeTitle(recipe);
            title.raycastTarget = false;

            GameObject ingGo = new GameObject("Ingredients", typeof(RectTransform));
            ingGo.transform.SetParent(textCol.transform, false);
            Text ing = ingGo.AddComponent<Text>();
            ing.font = uiFont;
            ing.fontSize = 12;
            ing.color = new Color(0.78f, 0.82f, 0.86f, 1f);
            ing.text = BuildIngredientsLine(recipe);
            ing.raycastTarget = false;

            GameObject btnGo = new GameObject("CraftBtn", typeof(RectTransform));
            btnGo.transform.SetParent(rowGo.transform, false);
            LayoutElement btnLe = btnGo.AddComponent<LayoutElement>();
            btnLe.preferredWidth = 88f;
            btnLe.preferredHeight = 34f;
            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = canCraft
                ? new Color(0.18f, 0.62f, 0.26f, 0.98f)
                : new Color(0.4f, 0.41f, 0.44f, 0.85f);
            btnImg.raycastTarget = true;
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.interactable = canCraft;
            string captureId = recipeId;
            btn.onClick.AddListener(() =>
            {
                if (NpcCraftUnifiedPanelCraftBridge.TryCraftRecipe(captureId, out string craftMessage))
                {
                    setStatus?.Invoke(craftMessage);
                }
                else
                {
                    setStatus?.Invoke(string.IsNullOrWhiteSpace(craftMessage)
                        ? "Cannot craft."
                        : craftMessage);
                }

                requestRebuild?.Invoke();
            });

            GameObject lblGo = new GameObject("Label", typeof(RectTransform));
            lblGo.transform.SetParent(btnGo.transform, false);
            Stretch(lblGo.GetComponent<RectTransform>());
            Text lbl = lblGo.AddComponent<Text>();
            lbl.font = uiFont;
            lbl.fontSize = 14;
            lbl.fontStyle = FontStyle.Bold;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = Color.white;
            lbl.text = "Craft";
            lbl.raycastTarget = false;
        }

        private static void PopulateUpgrades(
            RectTransform listContent,
            Font uiFont,
            Action<string> setStatus,
            Action requestRebuild)
        {
            EquipmentUpgradeSystem upgrade = EquipmentUpgradeSystem.Instance;
            if (upgrade == null)
            {
                setStatus?.Invoke("Upgrade system unavailable.");
                return;
            }

            List<(string itemId, int qty)> rows = NpcCraftUnifiedPanelUpgradeListBridge.CollectUpgradeRows();

            rows.Sort((a, b) => string.Compare(a.itemId, b.itemId, StringComparison.OrdinalIgnoreCase));
            if (rows.Count == 0)
            {
                setStatus?.Invoke("No equipment in wardrobe — deposit at home first.");
                return;
            }

            for (int i = 0; i < rows.Count; i++)
            {
                string itemId = rows[i].itemId;
                int tier = upgrade.GetTier(itemId);
                CreateUpgradeRow(listContent, uiFont, itemId, tier, rows[i].qty, setStatus, requestRebuild);
            }

            setStatus?.Invoke("Upgrade uses gold · tier +0 → +5 · item stays in wardrobe.");
        }

        private static void CreateUpgradeRow(
            RectTransform parent,
            Font uiFont,
            string itemId,
            int tier,
            int qty,
            Action<string> setStatus,
            Action requestRebuild)
        {
            GameObject rowGo = new GameObject("UnifiedUpgradeRow_" + itemId, typeof(RectTransform));
            rowGo.transform.SetParent(parent, false);
            LayoutElement rowLayout = rowGo.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = 72f;

            Image rowBg = rowGo.AddComponent<Image>();
            rowBg.color = new Color(0.12f, 0.14f, 0.18f, 0.9f);
            rowBg.raycastTarget = false;

            HorizontalLayoutGroup rowH = rowGo.AddComponent<HorizontalLayoutGroup>();
            rowH.padding = new RectOffset(12, 12, 8, 8);
            rowH.spacing = 12f;
            rowH.childAlignment = TextAnchor.MiddleCenter;
            rowH.childControlWidth = true;
            rowH.childForceExpandWidth = true;

            GameObject textCol = new GameObject("Text", typeof(RectTransform));
            textCol.transform.SetParent(rowGo.transform, false);
            LayoutElement textLe = textCol.AddComponent<LayoutElement>();
            textLe.flexibleWidth = 1f;
            VerticalLayoutGroup textV = textCol.AddComponent<VerticalLayoutGroup>();
            textV.childControlWidth = true;
            textV.childForceExpandWidth = true;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(textCol.transform, false);
            Text titleText = titleGo.AddComponent<Text>();
            titleText.font = uiFont;
            titleText.fontSize = 15;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = Color.white;
            titleText.alignment = TextAnchor.UpperLeft;
            titleText.text = EquipmentUpgradeUiRules.FormatItemLine(itemId, tier) + "  x" + qty;
            titleText.raycastTarget = false;

            string stats = EquipmentUpgradeUiRules.FormatStatPreview(itemId, tier);
            if (EquipmentUpgradeRules.CanUpgrade(tier))
            {
                stats += "  →  " + EquipmentUpgradeUiRules.FormatStatPreview(itemId, tier + 1);
            }

            GameObject statsGo = new GameObject("Stats", typeof(RectTransform));
            statsGo.transform.SetParent(textCol.transform, false);
            Text statsText = statsGo.AddComponent<Text>();
            statsText.font = uiFont;
            statsText.fontSize = 12;
            statsText.color = new Color(0.75f, 0.8f, 0.85f, 1f);
            statsText.alignment = TextAnchor.UpperLeft;
            statsText.text = stats;
            statsText.raycastTarget = false;

            string btnLabel = EquipmentUpgradeUiRules.FormatUpgradeButtonLabel(tier);
            bool canUpgrade = EquipmentUpgradeRules.CanUpgrade(tier);
            int cost = EquipmentUpgradeRules.GetUpgradeCostGold(itemId, tier);
            int balance = LedgerSystem.Instance != null ? LedgerSystem.Instance.Gold : 0;
            bool canAffordGold = cost <= 0 || balance >= cost;
            bool canUpgradeUi = canUpgrade && canAffordGold;
            GameObject btnGo = new GameObject("UpgradeBtn", typeof(RectTransform));
            btnGo.transform.SetParent(rowGo.transform, false);
            LayoutElement btnLe = btnGo.AddComponent<LayoutElement>();
            btnLe.preferredWidth = 170f;
            btnLe.preferredHeight = 34f;
            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = canUpgradeUi
                ? new Color(0.2f, 0.55f, 0.32f, 0.95f)
                : new Color(0.35f, 0.35f, 0.38f, 0.85f);
            btnImg.raycastTarget = true;
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.interactable = canUpgradeUi;
            string captureId = itemId;
            int capturedCost = cost;
            int capturedBalance = balance;
            btn.onClick.AddListener(() =>
            {
                if (capturedCost > 0 && capturedBalance < capturedCost)
                {
                    ErrorToastBridge.ShowInsufficientGold(capturedCost, capturedBalance);
                    return;
                }

                EquipmentUpgradeSystem up = EquipmentUpgradeSystem.Instance;
                if (up == null)
                {
                    return;
                }

                if (up.TryUpgrade(captureId, out string message))
                {
                    setStatus?.Invoke(message);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(message)
                        && message.IndexOf("gold", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        ErrorToastBridge.ShowInsufficientGold(capturedCost, capturedBalance);
                    }

                    setStatus?.Invoke(message);
                }

                requestRebuild?.Invoke();
            });

            if (canUpgrade && !canAffordGold)
            {
                GameObject warnGo = new GameObject("Warn", typeof(RectTransform));
                warnGo.transform.SetParent(rowGo.transform, false);
                LayoutElement warnLe = warnGo.AddComponent<LayoutElement>();
                warnLe.preferredWidth = 170f;
                warnLe.preferredHeight = 18f;
                Text warn = warnGo.AddComponent<Text>();
                warn.font = uiFont;
                warn.fontSize = 11;
                warn.color = new Color(0.95f, 0.45f, 0.45f, 1f);
                warn.alignment = TextAnchor.MiddleCenter;
                warn.text = ErrorInlineFeedbackRules.FormatBuyBlockedInsufficientGold(cost, balance);
                warn.raycastTarget = false;
            }

            GameObject lblGo = new GameObject("Label", typeof(RectTransform));
            lblGo.transform.SetParent(btnGo.transform, false);
            Stretch(lblGo.GetComponent<RectTransform>());
            Text lbl = lblGo.AddComponent<Text>();
            lbl.font = uiFont;
            lbl.fontSize = 11;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.color = Color.white;
            lbl.text = btnLabel;
            lbl.raycastTarget = false;
        }

        private static void ClearRows(RectTransform listContent)
        {
            for (int i = listContent.childCount - 1; i >= 0; i--)
            {
                Transform ch = listContent.GetChild(i);
                if (ch != null)
                {
                    UnityEngine.Object.Destroy(ch.gameObject);
                }
            }
        }

        private static string BuildRecipeTitle(FoodCraftRecipeJson r)
        {
            string outName = ItemDatabase.GetItemDisplayName(r.outputItemId);
            return $"{outName} ×{Mathf.Max(1, r.outputQty)}";
        }

        private static string BuildIngredientsLine(FoodCraftRecipeJson r)
        {
            if (r.inputs == null || r.inputs.Length == 0)
            {
                return string.Empty;
            }

            var parts = new List<string>(r.inputs.Length);
            for (int i = 0; i < r.inputs.Length; i++)
            {
                FoodCraftInputJson row = r.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                parts.Add($"{ItemDatabase.GetItemDisplayName(row.itemId)} ×{Mathf.Max(1, row.qty)}");
            }

            return string.Join(" · ", parts);
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void DisableRaycastOnNonButtonImages(Transform root)
        {
            if (root == null)
            {
                return;
            }

            Image[] images = root.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                Image image = images[i];
                if (image == null)
                {
                    continue;
                }

                image.raycastTarget = image.GetComponent<Button>() != null;
            }
        }
    }
}
