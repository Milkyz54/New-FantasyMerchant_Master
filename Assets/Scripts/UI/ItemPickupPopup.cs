using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Floating pickup popup — slide up, fade, stack (Design §1 / §P1-A).</summary>
    [DisallowMultipleComponent]
    public sealed class ItemPickupPopup : MonoBehaviour
    {
        private const string HostObjectName = "__ItemPickupPopupHost";

        private static ItemPickupPopup instance;

        private Font uiFont;
        private Canvas rootCanvas;
        private RectTransform stackRoot;
        private readonly List<ActivePopup> activePopups = new List<ActivePopup>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ItemPickupPopup>();
        }

        public static void ShowCollected(string itemId, int amount)
        {
            if (!Application.isPlaying || string.IsNullOrWhiteSpace(itemId) || amount <= 0)
            {
                return;
            }

            EnsureInstance();
            instance?.EnqueueCollected(itemId.Trim(), Mathf.Max(1, amount));
        }

        public static void ShowBagFull(string itemId, int amount)
        {
            if (!Application.isPlaying || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            EnsureInstance();
            instance?.EnqueueBagFull(itemId.Trim(), Mathf.Max(1, amount));
        }

        private static void EnsureInstance()
        {
            if (instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<ItemPickupPopup>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            if (uiFont == null)
            {
                uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            BuildUi();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("ItemPickupCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = ItemPickupPopupLayoutRules.OverlayCanvasSortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject stackGo = new GameObject("StackRoot");
            stackGo.transform.SetParent(canvasGo.transform, false);
            stackRoot = stackGo.AddComponent<RectTransform>();
            stackRoot.anchorMin = stackRoot.anchorMax = new Vector2(0.5f, 0.5f);
            stackRoot.pivot = new Vector2(0.5f, 0f);
            stackRoot.anchoredPosition = ItemPickupPopupLayoutRules.AnchorFromHero;
        }

        private void EnqueueCollected(string itemId, int amount)
        {
            ItemPickupPopupUiRules.ItemPickupPresentationKind kind =
                ItemPickupPopupUiRules.ResolvePresentationKind(itemId, false);
            string rarity = ItemPickupPopupUiRules.NormalizeRarity(itemId);
            float duration = activePopups.Count > 0
                ? ItemPickupPopupUiRules.GetStackDurationSeconds(kind, rarity)
                : ItemPickupPopupUiRules.GetDurationSeconds(kind, rarity);
            SpawnPopup(itemId, amount, kind, rarity, duration, false);
        }

        private void EnqueueBagFull(string itemId, int amount)
        {
            string rarity = ItemPickupPopupUiRules.NormalizeRarity(itemId);
            float duration = ItemPickupPopupUiRules.GetDurationSeconds(
                ItemPickupPopupUiRules.ItemPickupPresentationKind.BagFull,
                rarity);
            SpawnPopup(itemId, amount, ItemPickupPopupUiRules.ItemPickupPresentationKind.BagFull, rarity, duration, true);
        }

        private void SpawnPopup(
            string itemId,
            int amount,
            ItemPickupPopupUiRules.ItemPickupPresentationKind kind,
            string rarity,
            float duration,
            bool bagFull)
        {
            if (stackRoot == null)
            {
                return;
            }

            int stackIndex = activePopups.Count;
            GameObject panelGo = new GameObject("Pickup_" + itemId);
            panelGo.transform.SetParent(stackRoot, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0f);
            panelRt.pivot = new Vector2(0.5f, 0f);
            Vector2 size = kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.BagFull
                ? ItemPickupPopupLayoutRules.BagFullPopupSize
                : kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.BossHeart ||
                  kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.MagicFruit
                    ? ItemPickupPopupLayoutRules.SpecialPopupSize
                    : ItemPickupPopupLayoutRules.NormalPopupSize;
            panelRt.sizeDelta = size;
            float yOffset = ItemPickupPopupUiRules.GetStackYOffset(stackIndex);
            panelRt.anchoredPosition = new Vector2(0f, yOffset);

            Image bg = panelGo.AddComponent<Image>();
            Color border = ItemPickupPopupUiRules.GetBorderColor(rarity);
            bg.color = new Color(border.r * 0.25f, border.g * 0.25f, border.b * 0.25f, 0.92f);
            bg.raycastTarget = bagFull;

            Outline outline = panelGo.AddComponent<Outline>();
            outline.effectColor = border;
            outline.effectDistance = new Vector2(2f, -2f);

            Text title = CreateText(panelGo.transform, "Title", 0.62f, 1f, ItemPickupPopupLayoutRules.TitleFontSize);
            Text subtitle = CreateText(panelGo.transform, "Subtitle", 0.28f, 0.6f, ItemPickupPopupLayoutRules.SubtitleFontSize);

            if (bagFull)
            {
                title.text = ItemPickupPopupUiRules.FormatBagFullTitle();
                title.color = new Color(1f, 0.55f, 0.45f, 1f);
                subtitle.text = ItemPickupPopupUiRules.FormatBagFullSubtitle(itemId);
                subtitle.color = Color.white;
                CreateBagFullButtons(panelGo.transform, itemId);
            }
            else if (kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.BossHeart)
            {
                title.text = "Boss Heart!";
                title.color = new Color(1f, 0.35f, 0.4f, 1f);
                subtitle.text = ItemPickupPopupUiRules.FormatBossHeartSubtitle();
                subtitle.color = Color.white;
                CreateBossHeartButton(panelGo.transform);
            }
            else if (kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.MagicFruit)
            {
                title.text = "Magic Fruit!";
                title.color = ItemPickupPopupUiRules.GetTitleColor("Legendary");
                subtitle.text = ItemPickupPopupUiRules.FormatMagicFruitSubtitle();
                subtitle.color = Color.white;
            }
            else
            {
                title.text = ItemPickupPopupUiRules.FormatTitleLine(itemId, amount);
                title.color = ItemPickupPopupUiRules.GetTitleColor(rarity);
                string sell = ItemPickupPopupUiRules.FormatSellPriceLine(itemId);
                string badge = ItemPickupPopupUiRules.FormatRarityBadge(rarity);
                subtitle.text = string.IsNullOrEmpty(sell) ? badge : badge + " · " + sell;
                subtitle.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            }

            var active = new ActivePopup
            {
                Root = panelGo,
                Rect = panelRt,
                StartedAt = Time.unscaledTime,
                Duration = duration,
                StackIndex = stackIndex
            };
            activePopups.Add(active);
            active.HideRoutine = StartCoroutine(AnimateAndRemove(active));
        }

        private IEnumerator AnimateAndRemove(ActivePopup active)
        {
            if (active?.Rect == null || active.Root == null)
            {
                yield break;
            }

            RectTransform panelRt = active.Rect;
            GameObject panelGo = active.Root;
            float duration = active.Duration;
            float elapsed = 0f;
            Vector2 startPos = panelRt.anchoredPosition;
            Vector2 endPos = startPos + new Vector2(0f, 36f);
            CanvasGroup group = panelGo.AddComponent<CanvasGroup>();
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                panelRt.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                if (t > 0.65f)
                {
                    group.alpha = 1f - ((t - 0.65f) / 0.35f);
                }

                yield return null;
            }

            if (active.Root != null)
            {
                Destroy(active.Root);
            }

            activePopups.Remove(active);
            ReflowStack();
        }

        private void ReflowStack()
        {
            for (int i = 0; i < activePopups.Count; i++)
            {
                ActivePopup entry = activePopups[i];
                if (entry.Rect == null)
                {
                    continue;
                }

                entry.StackIndex = i;
                Vector2 pos = entry.Rect.anchoredPosition;
                pos.y = ItemPickupPopupUiRules.GetStackYOffset(i);
                entry.Rect.anchoredPosition = pos;
            }
        }

        private Text CreateText(Transform parent, string name, float anchorMinY, float anchorMaxY, int fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.05f, anchorMinY);
            rt.anchorMax = new Vector2(0.95f, anchorMaxY);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Text text = go.AddComponent<Text>();
            text.font = uiFont;
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            return text;
        }

        private void CreateBagFullButtons(Transform parent, string itemId)
        {
            CreateActionButton(parent, "OpenBag", "Open bag (I)", 0.08f, 0.24f, ItemPickupNotifyBridge.OpenHeroBagFromPickupUi);
            CreateActionButton(parent, "Leave", "Leave it", 0.26f, 0.42f, null);
        }

        private void CreateBossHeartButton(Transform parent)
        {
            CreateActionButton(parent, "Recipe", "View recipe", 0.08f, 0.22f, ItemPickupNotifyBridge.ShowBossHeartRecipeHint);
        }

        private void CreateActionButton(
            Transform parent,
            string name,
            string label,
            float yMin,
            float yMax,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.12f, yMin);
            rt.anchorMax = new Vector2(0.88f, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.35f, 0.55f, 0.95f);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null)
            {
                btn.onClick.AddListener(onClick);
            }

            Text text = CreateText(go.transform, "Label", 0f, 1f, 12);
            text.text = label;
            text.color = Color.white;
            RectTransform textRt = text.rectTransform;
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
        }

        private sealed class ActivePopup
        {
            public GameObject Root;
            public RectTransform Rect;
            public float StartedAt;
            public float Duration;
            public int StackIndex;
            public Coroutine HideRoutine;
        }
    }
}
