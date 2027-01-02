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
            TrophyBook.Did(74);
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
            Dismiss(activePopups.Find(p => p.BagFull));                  // the newest one says it all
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

            GameObject panelGo = new GameObject("Pickup_" + itemId);
            panelGo.transform.SetParent(stackRoot, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = panelRt.anchorMax = new Vector2(0.5f, 0f);
            panelRt.pivot = new Vector2(0.5f, 0f);
            bool buttons = bagFull || kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.BossHeart;
            Vector2 size = buttons
                ? ItemPickupPopupLayoutRules.ButtonPopupSize
                : kind == ItemPickupPopupUiRules.ItemPickupPresentationKind.MagicFruit
                    ? ItemPickupPopupLayoutRules.SpecialPopupSize
                    : ItemPickupPopupLayoutRules.NormalPopupSize;
            panelRt.sizeDelta = size;
            panelRt.anchoredPosition = new Vector2(0f, ItemPickupPopupUiRules.FreePlace(size.y, duration, activePopups.ConvertAll(
                p => (p.Rect.anchoredPosition.y, p.Rect.sizeDelta.y, p.Duration, p.StartedAt + p.Duration - Time.unscaledTime))));

            Image bg = panelGo.AddComponent<Image>();
            Color border = ItemPickupPopupUiRules.GetBorderColor(rarity);
            bg.color = new Color(border.r * 0.25f, border.g * 0.25f, border.b * 0.25f, 0.92f);
            bg.raycastTarget = bagFull;

            Outline outline = panelGo.AddComponent<Outline>();
            outline.effectColor = border;
            outline.effectDistance = new Vector2(2f, -2f);

            Vector2 head = buttons ? ItemPickupPopupLayoutRules.HeadRow : new Vector2(0.62f, 1f);
            Vector2 words = buttons ? ItemPickupPopupLayoutRules.WordsRow : new Vector2(0.28f, 0.6f);
            Text title = CreateText(panelGo.transform, "Title", head.x, head.y, ItemPickupPopupLayoutRules.TitleFontSize);
            Text subtitle = CreateText(panelGo.transform, "Subtitle", words.x, words.y, ItemPickupPopupLayoutRules.SubtitleFontSize);

            if (bagFull)
            {
                title.text = ItemPickupPopupUiRules.FormatBagFullTitle();
                title.color = new Color(1f, 0.55f, 0.45f, 1f);
                subtitle.text = ItemPickupPopupUiRules.FormatBagFullSubtitle(itemId);
                subtitle.color = Color.white;
                CreateBagFullButtons(panelGo.transform);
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
                BagFull = bagFull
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
            Vector2 endPos = startPos + new Vector2(0f, ItemPickupPopupLayoutRules.Rise);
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
        }

        private void Dismiss(ActivePopup active)
        {
            if (active == null)
            {
                return;
            }

            StopCoroutine(active.HideRoutine);
            activePopups.Remove(active);
            Destroy(active.Root);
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

        private void CreateBagFullButtons(Transform parent)
        {
            void Leave() => Dismiss(activePopups.Find(p => p.Rect == parent));
            CreateActionButton(parent, "OpenBag", "Open bag (I)", 0.05f, 0.49f, () =>
            {
                Leave();                                                 // it would lie on the bag
                ItemPickupNotifyBridge.OpenHeroBagFromPickupUi();
            });
            CreateActionButton(parent, "Leave", "Leave it", 0.51f, 0.95f, Leave);
        }

        private void CreateBossHeartButton(Transform parent)
        {
            CreateActionButton(parent, "Recipe", "View recipe", 0.22f, 0.78f, ItemPickupNotifyBridge.ShowBossHeartRecipeHint);
        }

        private void CreateActionButton(
            Transform parent,
            string name,
            string label,
            float xMin,
            float xMax,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(xMin, ItemPickupPopupLayoutRules.ButtonRow.x);
            rt.anchorMax = new Vector2(xMax, ItemPickupPopupLayoutRules.ButtonRow.y);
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
            textRt.offsetMin = new Vector2(8f, 0f);
            textRt.offsetMax = new Vector2(-8f, 0f);
        }

        private sealed class ActivePopup
        {
            public GameObject Root;
            public RectTransform Rect;
            public float StartedAt;
            public float Duration;
            public bool BagFull;
            public Coroutine HideRoutine;
        }
    }
}
