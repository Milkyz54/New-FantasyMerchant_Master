using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>RO-style detail pane for <see cref="NpcCraftWorkstationPanel"/> (§HS9b).</summary>
    public static class NpcCraftWorkstationDetailBridge
    {
        public static void Clear(RectTransform root)
        {
            if (root == null)
            {
                return;
            }

            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Transform ch = root.GetChild(i);
                if (ch != null)
                {
                    Object.Destroy(ch.gameObject);
                }
            }
        }

        public static void ShowCraftRecipe(
            RectTransform root,
            Font font,
            string recipeId,
            FoodCraftRecipeJson recipe,
            bool canCraft,
            System.Action onCraft,
            System.Action<string> setStatus)
        {
            NpcCraftWorkstationFoodDetailLayoutBridge.Show(
                root, font, recipeId, recipe, canCraft, onCraft, setStatus);
        }

        public static void BuildHeaderPublic(RectTransform root, Font font, string title, string itemId) =>
            BuildHeader(root, font, title, itemId);

        public static string BuildIngredientsLinePublic(FoodCraftRecipeJson recipe) => BuildIngredientsLine(recipe);

        public static void BuildHintPublic(RectTransform root, Font font, string text) => BuildHint(root, font, text);

        public static void BuildActionButtonPublic(
            RectTransform root,
            Font font,
            string label,
            bool enabled,
            System.Action onClick) => BuildActionButton(root, font, label, enabled, onClick);

        public static void ShowHeroCraftRecipe(
            RectTransform root,
            Font font,
            string recipeId,
            string title,
            string materialsLine,
            bool canCraft,
            System.Action onCraft,
            System.Action<string> setStatus)
        {
            Clear(root);
            if (root == null)
            {
                return;
            }

            BuildHeader(root, font, title, title);
            BuildCompareColumns(root, font, "Output", title, "Materials", materialsLine);
            BuildHint(root, font, "NPC craft · mats from hero bag (I) or merchant · output → hero bag (I).");
            BuildActionButton(root, font, canCraft ? "Craft" : "Need materials", canCraft, () =>
            {
                if (NpcCraftWeaponCraftByHeroCraftBridge.TryCraftRecipe(recipeId, out string message))
                {
                    Sounds.SoundDeeds.Makes(food: false);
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
            });
        }

        public static void ShowFarmEquipmentCraftRecipe(
            RectTransform root,
            Font font,
            string recipeId,
            string title,
            string materialsLine,
            bool canCraft,
            System.Action onCraft,
            System.Action<string> setStatus)
        {
            Clear(root);
            if (root == null)
            {
                return;
            }

            BuildHeader(root, font, title, title);
            BuildCompareColumns(root, font, "Output", title, "Materials", materialsLine);
            BuildHint(root, font, "Farm equipment craft · mats from hero bag (I) · output → hero bag (I).");
            BuildActionButton(root, font, canCraft ? "Craft" : "Need materials", canCraft, () =>
            {
                if (NpcCraftFarmEquipmentCraftBridge.TryCraftRecipe(recipeId, out string message))
                {
                    Sounds.SoundDeeds.Makes(food: false);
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
            });
        }

        public static void ShowRefineItem(
            RectTransform root,
            Font font,
            string itemId,
            System.Action onUpgraded,
            System.Action<string> setStatus)
        {
            Clear(root);
            if (root == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            EquipmentStackSelectionKey.TryParse(itemId, out string stackItemId, out int tier);
            string id = stackItemId;
            EquipmentUpgradeSystem upgrade = EquipmentUpgradeSystem.Instance;
            string title = EquipmentUpgradeUiRules.FormatItemLine(id, tier);
            BuildHeader(root, font, title, id);
            string left = "Now +" + tier + "\n" + EquipmentUpgradeUiRules.FormatStatPreview(id, tier);
            string right = EquipmentUpgradeRules.CanUpgrade(tier)
                ? "Next +" + (tier + 1) + "\n" + EquipmentUpgradeUiRules.FormatStatPreview(id, tier + 1)
                : "Max tier";
            BuildCompareColumns(root, font, "Current", left, "Next", right);
            BuildHint(root, font, NpcCraftWorkstationRefineDetailUxBridge.BuildRefineHint(id, tier));
            bool can = EquipmentUpgradeRules.CanUpgrade(tier);
            BuildActionButton(root, font, can ? "Refine (+" + (tier + 1) + ")" : "Max tier", can, () =>
            {
                string message = string.Empty;
                if (upgrade != null && upgrade.TryUpgradeFromStack(id, tier, out message))
                {
                    CraftStationResultToastBridge.ShowFromUpgradeMessage(message);
                    setStatus?.Invoke(message);
                    onUpgraded?.Invoke();
                }
                else
                {
                    string fail = string.IsNullOrWhiteSpace(message) ? "Could not refine." : message;
                    CraftStationResultToastBridge.ShowFailure(fail);
                    setStatus?.Invoke(fail);
                }
            });
        }

        public static void ShowRepairItem(
            RectTransform root,
            Font font,
            string itemId,
            System.Action onRepaired,
            System.Action<string> setStatus)
        {
            Clear(root);
            if (root == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            EquipmentStackSelectionKey.TryParse(itemId, out string stackItemId, out int tier);
            string id = stackItemId;
            DurabilityRepairSystem repair = DurabilityRepairSystem.Instance;
            int max = repair != null ? repair.GetMaxDurability(id) : EquipmentDurabilityRules.DefaultMaxDurability;
            int current = repair != null ? repair.GetCurrentDurability(id) : max;
            int damagePct = EquipmentDurabilityRules.ComputeDamagePercent(current, max);
            string title = EquipmentUpgradeRules.FormatDisplayName(ItemDatabase.GetItemDisplayName(id), tier);
            BuildHeader(root, font, title, id);

            string left = "Durability\n" + current + " / " + max + "\n(" + damagePct + "% wear)";
            string right = "After repair\n" + max + " / " + max + "\n(100%)";
            BuildCompareColumns(root, font, "Current", left, "After", right);

            bool canRepair = damagePct > 0;
            if (canRepair && DurabilityRepairV12Rules.UsesSchemaV2())
            {
                canRepair = DurabilityRepairV12Rules.GetRepairGoldCost(id, tier) > 0;
            }
            else if (canRepair && EquipmentDurabilityRules.TryGetRepairTier(damagePct, out DurabilityRepairTierJson costTier)
                && costTier != null)
            {
                canRepair = costTier.gold > 0 || costTier.ironOre > 0 || costTier.stoneOre > 0;
            }
            else if (canRepair)
            {
                canRepair = false;
            }

            BuildHint(root, font, NpcCraftWorkstationRepairDetailUxBridge.BuildRepairHint(
                id, tier, current, max, damagePct, canRepair));

            BuildActionButton(root, font, canRepair ? "Repair" : "Full durability", canRepair, () =>
            {
                string message = string.Empty;
                if (repair != null && repair.TryRepair(id, out message))
                {
                    CraftStationResultToastNotifyBridge.Notify(true, message);
                    setStatus?.Invoke(message);
                    onRepaired?.Invoke();
                }
                else
                {
                    string fail = string.IsNullOrWhiteSpace(message) ? "Could not repair." : message;
                    CraftStationResultToastNotifyBridge.Notify(false, fail);
                    setStatus?.Invoke(fail);
                }
            });
        }

        private static void BuildHeader(RectTransform root, Font font, string title, string itemId)
        {
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            GameObject iconFrame = new GameObject("IconFrame", typeof(RectTransform));
            iconFrame.transform.SetParent(root, false);
            RectTransform frameRt = iconFrame.GetComponent<RectTransform>();
            frameRt.anchorMin = new Vector2(0.5f, 1f);
            frameRt.anchorMax = new Vector2(0.5f, 1f);
            frameRt.pivot = new Vector2(0.5f, 1f);
            frameRt.sizeDelta = new Vector2(NpcCraftWorkstationLayoutRules.DetailIconSize, NpcCraftWorkstationLayoutRules.DetailIconSize);
            frameRt.anchoredPosition = new Vector2(0f, -NpcCraftWorkstationLayoutRules.DetailIconTopInset);
            Image frameImg = iconFrame.AddComponent<Image>();
            frameImg.color = NpcCraftWorkstationLayoutRules.AccentBlue;
            frameImg.raycastTarget = false;

            GameObject iconGo = new GameObject("Icon", typeof(RectTransform));
            iconGo.transform.SetParent(iconFrame.transform, false);
            Stretch(iconGo.GetComponent<RectTransform>(), 8f);
            Image icon = iconGo.AddComponent<Image>();
            icon.sprite = ShopPlaceholderSprites.GetOrCreate(itemId, 80);
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            GameObject banner = new GameObject("Banner", typeof(RectTransform));
            banner.transform.SetParent(root, false);
            RectTransform bannerRt = banner.GetComponent<RectTransform>();
            bannerRt.anchorMin = new Vector2(0.5f, 1f);
            bannerRt.anchorMax = new Vector2(0.5f, 1f);
            bannerRt.pivot = new Vector2(0.5f, 1f);
            bannerRt.sizeDelta = new Vector2(260f, NpcCraftWorkstationLayoutRules.DetailBannerHeight);
            bannerRt.anchoredPosition = new Vector2(0f, -NpcCraftWorkstationLayoutRules.DetailBannerTopY);
            Image bannerBg = banner.AddComponent<Image>();
            bannerBg.color = NpcCraftWorkstationLayoutRules.AccentBlue;
            bannerBg.raycastTarget = false;

            GameObject bannerLabelGo = new GameObject("BannerLabel", typeof(RectTransform));
            bannerLabelGo.transform.SetParent(banner.transform, false);
            Stretch(bannerLabelGo.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            Text bannerText = bannerLabelGo.AddComponent<Text>();
            bannerText.font = font;
            bannerText.fontSize = 15;
            bannerText.fontStyle = FontStyle.Bold;
            bannerText.alignment = TextAnchor.MiddleCenter;
            bannerText.color = Color.white;
            bannerText.text = title;
            bannerText.raycastTarget = false;
        }

        private static void BuildCompareColumns(
            RectTransform root,
            Font font,
            string leftTitle,
            string leftBody,
            string rightTitle,
            string rightBody)
        {
            GameObject row = new GameObject("Compare", typeof(RectTransform));
            row.transform.SetParent(root, false);
            RectTransform rowRt = row.GetComponent<RectTransform>();
            rowRt.anchorMin = new Vector2(0.5f, 1f);
            rowRt.anchorMax = new Vector2(0.5f, 1f);
            rowRt.pivot = new Vector2(0.5f, 1f);
            float blockHeight = NpcCraftWorkstationCompareLayoutBridge.ComputeBlockHeight(leftBody, rightBody);
            rowRt.sizeDelta = new Vector2(300f, blockHeight);
            rowRt.anchoredPosition = new Vector2(0f, -NpcCraftWorkstationLayoutRules.DetailCompareTopY);

            CreateStatBox(row.transform, font, leftTitle, leftBody, new Vector2(-78f, 0f));
            CreateStatBox(row.transform, font, rightTitle, rightBody, new Vector2(78f, 0f));

            GameObject arrow = new GameObject("Arrow", typeof(RectTransform));
            arrow.transform.SetParent(row.transform, false);
            RectTransform art = arrow.GetComponent<RectTransform>();
            art.sizeDelta = new Vector2(24f, 24f);
            art.anchoredPosition = Vector2.zero;
            Text at = arrow.AddComponent<Text>();
            at.font = font;
            at.fontSize = 20;
            at.alignment = TextAnchor.MiddleCenter;
            at.color = NpcCraftWorkstationLayoutRules.AccentBlue;
            at.text = "→";
            at.raycastTarget = false;
        }

        private static void CreateStatBox(Transform parent, Font font, string title, string body, Vector2 pos)
        {
            GameObject box = new GameObject("StatBox", typeof(RectTransform));
            box.transform.SetParent(parent, false);
            RectTransform rt = box.GetComponent<RectTransform>();
            float boxHeight = parent is RectTransform prt ? prt.sizeDelta.y : 100f;
            rt.sizeDelta = new Vector2(124f, boxHeight);
            rt.anchoredPosition = pos;
            Image bg = box.AddComponent<Image>();
            bg.color = NpcCraftWorkstationLayoutRules.DetailPanelBg;
            bg.raycastTarget = false;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(box.transform, false);
            NpcCraftWorkstationCompareLayoutBridge.ApplyTitleRect(titleGo.GetComponent<RectTransform>());
            Text titleText = titleGo.AddComponent<Text>();
            titleText.font = font;
            titleText.fontSize = 12;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.25f, 0.35f, 0.5f, 1f);
            titleText.alignment = TextAnchor.UpperCenter;
            titleText.text = title;
            titleText.raycastTarget = false;

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(box.transform, false);
            NpcCraftWorkstationCompareLayoutBridge.ApplyBodyRect(bodyGo.GetComponent<RectTransform>());
            Text bodyText = bodyGo.AddComponent<Text>();
            bodyText.font = font;
            bodyText.fontSize = 13;
            bodyText.color = new Color(0.15f, 0.18f, 0.22f, 1f);
            bodyText.alignment = TextAnchor.UpperCenter;
            bodyText.text = body;
            bodyText.raycastTarget = false;
        }

        private static void BuildEffectBlock(RectTransform root, Font font, string title, string body)
        {
            GameObject go = new GameObject("Effect", typeof(RectTransform));
            go.transform.SetParent(root, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(300f, NpcCraftWorkstationLayoutRules.DetailEffectHeight);
            rt.anchoredPosition = new Vector2(0f, NpcCraftWorkstationLayoutRules.DetailEffectBottom);

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(go.transform, false);
            RectTransform titleRt = titleGo.GetComponent<RectTransform>();
            titleRt.anchorMin = new Vector2(0f, 1f);
            titleRt.anchorMax = new Vector2(1f, 1f);
            titleRt.pivot = new Vector2(0.5f, 1f);
            titleRt.sizeDelta = new Vector2(0f, 18f);
            titleRt.anchoredPosition = Vector2.zero;
            Text titleText = titleGo.AddComponent<Text>();
            titleText.font = font;
            titleText.fontSize = 12;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.2f, 0.45f, 0.35f, 1f);
            titleText.alignment = TextAnchor.UpperCenter;
            titleText.text = title;
            titleText.raycastTarget = false;

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(go.transform, false);
            RectTransform bodyRt = bodyGo.GetComponent<RectTransform>();
            bodyRt.anchorMin = Vector2.zero;
            bodyRt.anchorMax = Vector2.one;
            bodyRt.offsetMin = new Vector2(6f, 4f);
            bodyRt.offsetMax = new Vector2(-6f, -20f);
            Text bodyText = bodyGo.AddComponent<Text>();
            bodyText.font = font;
            bodyText.fontSize = 14;
            bodyText.fontStyle = FontStyle.Bold;
            bodyText.color = new Color(0.12f, 0.22f, 0.18f, 1f);
            bodyText.alignment = TextAnchor.UpperCenter;
            bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            bodyText.verticalOverflow = VerticalWrapMode.Overflow;
            bodyText.text = string.IsNullOrWhiteSpace(body) ? "—" : body;
            bodyText.raycastTarget = false;
        }

        private static void BuildHint(RectTransform root, Font font, string text)
        {
            GameObject go = new GameObject("Hint", typeof(RectTransform));
            go.transform.SetParent(root, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(300f, 44f);
            rt.anchoredPosition = new Vector2(0f, NpcCraftWorkstationLayoutRules.DetailHintBottom);
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = 13;
            t.color = new Color(0.3f, 0.45f, 0.6f, 1f);
            t.alignment = TextAnchor.MiddleCenter;
            t.text = text;
            t.raycastTarget = false;
        }

        private static void BuildActionButton(
            RectTransform root,
            Font font,
            string label,
            bool enabled,
            System.Action onClick)
        {
            GameObject go = new GameObject("Action", typeof(RectTransform));
            go.transform.SetParent(root, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(200f, 40f);
            rt.anchoredPosition = new Vector2(0f, NpcCraftWorkstationLayoutRules.DetailActionBottom);
            Image img = go.AddComponent<Image>();
            img.color = enabled ? NpcCraftWorkstationLayoutRules.ActionButton : NpcCraftWorkstationLayoutRules.ActionDisabled;
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            CraftStationCraftButtonInteractRules.Apply(btn, enabled);
            btn.onClick.AddListener(() => onClick?.Invoke());
            GameObject lbl = new GameObject("Label", typeof(RectTransform));
            lbl.transform.SetParent(go.transform, false);
            Stretch(lbl.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
            Text t = lbl.AddComponent<Text>();
            t.font = font;
            t.fontSize = 16;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = label;
            t.raycastTarget = false;
        }

        private static string BuildIngredientsLine(FoodCraftRecipeJson recipe)
        {
            if (recipe?.inputs == null || recipe.inputs.Length == 0)
            {
                return "—";
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < recipe.inputs.Length; i++)
            {
                FoodCraftInputJson row = recipe.inputs[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId))
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.Append('\n');
                }

                sb.Append(ItemDatabase.GetItemDisplayName(row.itemId));
                sb.Append(" ×");
                sb.Append(Mathf.Max(1, row.qty));
            }

            return sb.ToString();
        }

        private static void Stretch(RectTransform rt, float inset)
        {
            Stretch(rt, new Vector2(inset, inset), new Vector2(-inset, -inset));
        }

        private static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = min;
            rt.offsetMax = max;
        }
    }
}
