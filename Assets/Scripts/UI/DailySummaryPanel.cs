using System;
using System.Text;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    public class DailySummaryPanel : MonoBehaviour
    {
        [SerializeField] private Text summaryText;
        [SerializeField] private Button closeButton;
        [SerializeField] private string summaryMessage = "Day Complete";
        [SerializeField] private Vector2 panelSize = new Vector2(600f, 480f);
        [SerializeField] private Color panelColor = new Color(0.11764706f, 0.11764706f, 0.23529412f, 0.85f);
        [SerializeField] private Color buttonColor = new Color(0.78431374f, 0.78431374f, 0.78431374f, 1f);
        [SerializeField] private Color textColor = Color.white;
        [SerializeField] private int fontSize = 18;
        [SerializeField] private int buttonFontSize = 16;
        [SerializeField] private Font fallbackFont;

        private Action closeAction;
        private int lastShownDayNumber = -1;
        private string[] lastShownAnimalLines;

        // The summary is built twice for one day (see the note in ShowSummary), and the first build is
        // followed by BossRaidDailyLootTracker.ResetDay(). Reading the live tracker on the second build
        // therefore returned zero and the day's hearts vanished from the report. Remembered per day,
        // the same way the livestock lines already are.
        private int bossSnapshotDayNumber = -1;
        private int bossSnapshotHearts;
        private int bossSnapshotGold;

        private void Awake()
        {
            EnsureUi();
            BindCloseButton();
            SetSummaryText(summaryMessage);
            gameObject.SetActive(false);
        }

        public void ShowSummary(
            int dayNumber,
            int goldEarned,
            int goldSpent,
            int netProfit,
            int itemsCollected,
            int dungeonsCleared,
            Action onClose)
        {
            ShowSummary(dayNumber, goldEarned, goldSpent, netProfit, itemsCollected, dungeonsCleared, null, onClose, -1, -1, -1);
        }

        public void ShowSummary(
            int dayNumber,
            int goldEarned,
            int goldSpent,
            int netProfit,
            int itemsCollected,
            int dungeonsCleared,
            string[] animalFarmLines,
            Action onClose,
            int farmCropLedgerSnapshot = -1,
            int wildMushroomSnapshot = -1,
            int winterForestSnapshot = -1)
        {
            // If summary gets called twice for the same day and the latter call has no animal lines,
            // keep previously captured lines instead of overwriting the livestock section.
            bool hasIncomingAnimalLines = animalFarmLines != null && animalFarmLines.Length > 0;
            if (!hasIncomingAnimalLines &&
                lastShownDayNumber == dayNumber &&
                lastShownAnimalLines != null &&
                lastShownAnimalLines.Length > 0)
            {
                animalFarmLines = lastShownAnimalLines;
            }

            lastShownDayNumber = dayNumber;
            lastShownAnimalLines = hasIncomingAnimalLines ? animalFarmLines : lastShownAnimalLines;
            closeAction = onClose;
            SuppressLegacyClearStatusOverlay();
            string formatted = FormatSummary(
                dayNumber,
                goldEarned,
                goldSpent,
                netProfit,
                itemsCollected,
                dungeonsCleared,
                animalFarmLines,
                farmCropLedgerSnapshot,
                wildMushroomSnapshot,
                winterForestSnapshot);
            SetSummaryText(formatted);
            RectTransform root = transform as RectTransform;
            DailySummaryPanelLayoutBridge.EnsureModalLayout(root, summaryText, closeButton, panelSize);
            if (summaryText != null)
            {
                summaryText.color = new Color(0.22f, 0.16f, 0.1f, 1f);
            }

            DailySummaryPanelVisibilityBridge.SetOpen(true);
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        /// <summary>Second step after sleep when the economic summary was shown before the day rolled (House sleep flow).</summary>
        public void ShowAnimalsSupplement(string[] animalFarmLines, Action onClose)
        {
            if (animalFarmLines == null || animalFarmLines.Length == 0)
            {
                onClose?.Invoke();
                return;
            }

            closeAction = onClose;
            var sb = new StringBuilder();
            sb.AppendLine("Livestock");
            sb.Append(DailySummaryFormatRules.FormatLivestockSection(animalFarmLines));

            SetSummaryText(sb.ToString().TrimEnd());
            RectTransform root = transform as RectTransform;
            DailySummaryPanelLayoutBridge.EnsureModalLayout(root, summaryText, closeButton, panelSize);
            DailySummaryPanelVisibilityBridge.SetOpen(true);
            gameObject.SetActive(true);
        }

        /// <summary>
        /// Shows an already-formatted page in this panel — used by the 30-day month report, which has
        /// its own fields and so cannot go through ShowSummary. Same layout path as the other pages.
        /// </summary>
        public void ShowTextPage(string body, Action onClose)
        {
            if (string.IsNullOrWhiteSpace(body))
            {
                onClose?.Invoke();
                return;
            }

            closeAction = onClose;
            SetSummaryText(body.TrimEnd());
            RectTransform root = transform as RectTransform;
            DailySummaryPanelLayoutBridge.EnsureModalLayout(root, summaryText, closeButton, panelSize);
            DailySummaryPanelVisibilityBridge.SetOpen(true);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            DailySummaryPanelVisibilityBridge.SetOpen(false);
            gameObject.SetActive(false);
            Action callback = closeAction;
            closeAction = null;
            lastShownDayNumber = -1;
            lastShownAnimalLines = null;
            callback?.Invoke();
        }

        private void BindCloseButton()
        {
            if (closeButton == null)
            {
                return;
            }

            closeButton.onClick.RemoveListener(Hide);
            closeButton.onClick.AddListener(Hide);
            Text buttonText = closeButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = "Close";
            }
        }

        private string FormatSummary(
            int dayNumber,
            int goldEarned,
            int goldSpent,
            int netProfit,
            int itemsCollected,
            int dungeonsCleared,
            string[] animalFarmLines,
            int farmCropLedgerSnapshot,
            int wildMushroomSnapshot,
            int winterForestSnapshot)
        {
            // Take the day's boss loot once. The second build for the same day happens after
            // ResetDay(), so reading the tracker again would report zero.
            if (bossSnapshotDayNumber != dayNumber)
            {
                bossSnapshotDayNumber = dayNumber;
                bossSnapshotHearts = BossRaidDailyLootTracker.DailyHeartDrops;
                bossSnapshotGold = BossRaidDailyLootTracker.DailyGoldDrops;
            }

            // LedgerSystem.RecordTodayItemCollected is only called from farm harvesting, so a dungeon
            // run full of loot reported nothing. Fold in what actually reached the hero bag.
            // "Items collected" means what the player picked up - dungeon, world, beach - and
            // nothing else (owner's decision, 2026-11-29). Spouse gifts, boss loot and farm harvest
            // each have their own line below, so folding them in here would report them twice on one
            // screen.
            //
            // The callers' figure is deliberately ignored. Both of them took Mathf.Max over several
            // overlapping estimates - hero bag delta already contains the dungeon, world and mushroom
            // counts, and also counts anything bought - so it could not be right in either direction:
            // it double-described one source and dropped a gift that arrived through another. This
            // tracker counts the pickups themselves, once each.
            itemsCollected = DailyItemPickupTracker.CaptureForDay(dayNumber);

            // The owner sees "Items collected: 1" on days they picked nothing up, and the usual
            // suspects are ruled out (the spouse gift uses InventorySystem.AddItem, which does not
            // record; the mushroom and winter trackers are reset every night). This names which
            // contributor supplied the figure so the next playtest points straight at it.
            // The spouse's daily gift lands in the legacy inventory, whose daily delta SleepPanel folds
            // into "Items collected" — which is why that line read 1 on days nothing was picked up.
            // The figure was right; naming the gift is what was missing.
            string spouseGiftLine = DailySpouseGiftTracker.TryCaptureForDay(
                dayNumber, out string giftId, out int giftCount)
                ? $"\nSpouse gift: {ItemDatabase.GetItemDisplayName(giftId)} x{giftCount}"
                : string.Empty;

            // Always shown, even at zero. Hiding it at zero made "no boss killed today", "killed one
            // but the 10/8/6% roll missed" and "the system is broken" look identical in the report,
            // which cost the owner two playtests to tell apart.
            string bossLootLine = $"\nBoss loot: +{bossSnapshotGold} gold, hearts {bossSnapshotHearts}";

            int farmHarvestItemUnits = farmCropLedgerSnapshot >= 0
                ? farmCropLedgerSnapshot
                : (LedgerSystem.Instance != null ? LedgerSystem.Instance.GetTodaySummary().ItemsCollected : 0);
            string farmHarvestLine = $"\nFarm harvest (crop items): {Mathf.Max(0, farmHarvestItemUnits)}";

            int wildMushroomUnits = wildMushroomSnapshot >= 0
                ? wildMushroomSnapshot
                : WildMushroomDailySummaryTracker.DailyCollectedCount;
            string wildMushroomLine = wildMushroomUnits > 0
                ? $"\nWild mushrooms collected: {wildMushroomUnits}"
                : string.Empty;

            int winterForestUnits = winterForestSnapshot >= 0
                ? winterForestSnapshot
                : WinterForestDailySummaryTracker.DailyCollectedCount;
            string winterForestLine = winterForestUnits > 0
                ? $"\nWinter resources collected: {winterForestUnits}"
                : string.Empty;

            string animalBlock = string.Empty;
            if (animalFarmLines != null && animalFarmLines.Length > 0)
            {
                animalBlock = DailySummaryFormatRules.FormatLivestockSection(animalFarmLines);
            }

            string familyTourismLine = DailySummaryAm009FamilyTourismSleepPanelBridge.TryConsumePendingLine();
            if (string.IsNullOrEmpty(familyTourismLine))
            {
                familyTourismLine = DailySummaryAm009FamilyTourismFormatBridge.TryFormatLine();
            }

            // Feed the 30-day month report from the figures already resolved here, so the two can
            // never disagree. Repeats of the same day are ignored inside the tracker.
            MonthlySummaryTracker.CaptureDay(new MonthlyDayRecord
            {
                DayNumber = Mathf.Max(1, dayNumber),
                GoldEarned = Mathf.Max(0, goldEarned),
                GoldSpent = Mathf.Max(0, goldSpent),
                ItemsCollected = Mathf.Max(0, itemsCollected),
                DungeonsCleared = Mathf.Max(0, dungeonsCleared),
                FarmCropUnits = Mathf.Max(0, farmHarvestItemUnits),
                BossHearts = bossSnapshotHearts,
                BossGold = bossSnapshotGold,
                WildMushrooms = wildMushroomUnits,
                WinterResources = winterForestUnits
            });

            return
                $"Day {Mathf.Max(1, dayNumber)} Conclusion\n" +
                $"────────────────\n" +
                $"Gold earned: +{Mathf.Max(0, goldEarned)}\n" +
                $"Gold spent: -{Mathf.Max(0, goldSpent)}\n" +
                $"Net profit: {netProfit}\n" +
                $"Items collected: {Mathf.Max(0, itemsCollected)}\n" +
                $"Dungeons cleared: {Mathf.Max(0, dungeonsCleared)}" +
                familyTourismLine +
                City.BuildingProduction.LineForDay(dayNumber) +
                City.StormFlood.LineForDay(dayNumber) +
                spouseGiftLine +
                bossLootLine +
                farmHarvestLine +
                wildMushroomLine +
                winterForestLine +
                animalBlock;
        }

        private void SetSummaryText(string value)
        {
            if (summaryText != null)
            {
                DailySummaryFullscreenOverlayBridge.Write(summaryText, string.IsNullOrWhiteSpace(value) ? summaryMessage : value);
            }
        }

        private void EnsureUi()
        {
            RectTransform root = transform as RectTransform;
            if (root == null)
            {
                return;
            }

            root.sizeDelta = panelSize;

            Image background = EnsureImage(root, "Background", true);
            if (background != null)
            {
                background.color = panelColor;
            }

            if (summaryText == null)
            {
                summaryText = EnsureText(root, "SummaryText", new Vector2(0f, 48f), new Vector2(panelSize.x - 40f, panelSize.y - 200f), summaryMessage, fontSize);
            }

            if (closeButton == null)
            {
                closeButton = EnsureButton(root, "CloseButton", new Vector2(0f, -164f), new Vector2(120f, 28f), "Close");
            }

            DailySummaryPanelLayoutBridge.EnsureModalLayout(root, summaryText, closeButton, panelSize);
        }

        private Image EnsureImage(RectTransform parent, string childName, bool stretch)
        {
            RectTransform rect = EnsureRectTransform(parent, childName);
            if (rect == null)
            {
                return null;
            }

            if (stretch)
            {
                Stretch(rect);
            }

            Image image = rect.GetComponent<Image>();
            if (image == null)
            {
                image = rect.gameObject.AddComponent<Image>();
            }

            return image;
        }

        private Button EnsureButton(RectTransform parent, string childName, Vector2 anchoredPosition, Vector2 size, string textValue)
        {
            RectTransform rect = EnsureRectTransform(parent, childName);
            if (rect == null)
            {
                return null;
            }

            Center(rect, anchoredPosition, size);
            Image image = rect.GetComponent<Image>();
            if (image == null)
            {
                image = rect.gameObject.AddComponent<Image>();
            }

            image.color = buttonColor;
            Button button = rect.GetComponent<Button>();
            if (button == null)
            {
                button = rect.gameObject.AddComponent<Button>();
            }

            EnsureText(rect, "Text", Vector2.zero, Vector2.zero, textValue, buttonFontSize);
            return button;
        }

        private Text EnsureText(RectTransform parent, string childName, Vector2 anchoredPosition, Vector2 size, string textValue, int sizePx)
        {
            RectTransform rect = EnsureRectTransform(parent, childName);
            if (rect == null)
            {
                return null;
            }

            if (size == Vector2.zero)
            {
                Stretch(rect);
            }
            else
            {
                Center(rect, anchoredPosition, size);
            }

            Text text = rect.GetComponent<Text>();
            if (text == null)
            {
                text = rect.gameObject.AddComponent<Text>();
            }

            text.font = ResolveFont();
            text.fontSize = Mathf.Max(12, sizePx);
            text.color = textColor;
            text.alignment = TextAnchor.MiddleCenter;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 10;
            text.resizeTextMaxSize = Mathf.Max(12, sizePx);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.text = textValue;
            text.raycastTarget = false;
            return text;
        }

        private Font ResolveFont()
        {
            if (fallbackFont != null)
            {
                return fallbackFont;
            }

            Font dynamicFont = Font.CreateDynamicFontFromOSFont("Arial", Mathf.Max(fontSize, buttonFontSize));
            if (dynamicFont != null)
            {
                return dynamicFont;
            }

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static RectTransform EnsureRectTransform(RectTransform parent, string childName)
        {
            Transform existing = parent.Find(childName);
            if (existing != null)
            {
                return existing as RectTransform;
            }

            GameObject child = new GameObject(childName, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child.GetComponent<RectTransform>();
        }

        // The town scene still carries that button; it stood on the screen until the first evening.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void HideLeftoverFromTheStart()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnAnyScene;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnAnyScene;
        }

        private static void OnAnyScene(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode) => SuppressLegacyClearStatusOverlay();

        /// <summary>Hides obsolete debug/runtime "Clear Status" button that can overlap the daily summary card.</summary>
        private static void SuppressLegacyClearStatusOverlay()
        {
            GameObject byName = GameObject.Find("ClearStatusButton");
            if (byName != null)
            {
                byName.SetActive(false);
            }

            Button[] buttons = UnityEngine.Object.FindObjectsByType<Button>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < buttons.Length; i++)
            {
                Button b = buttons[i];
                if (b == null)
                {
                    continue;
                }

                Text t = b.GetComponentInChildren<Text>(true);
                if (t != null && string.Equals(t.text?.Trim(), "Clear Status", StringComparison.OrdinalIgnoreCase))
                {
                    b.gameObject.SetActive(false);
                }
            }
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        private static void Center(RectTransform rect, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }
    }
}
