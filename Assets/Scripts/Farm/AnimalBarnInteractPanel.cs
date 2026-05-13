using System;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Runtime-built popup for Feed / Close against <see cref="AnimalFarmSystem"/>; harvest is world E on <see cref="BarnAnimalProductPickup"/>.</summary>
    [DisallowMultipleComponent]
    public class AnimalBarnInteractPanel : MonoBehaviour
    {
        public static AnimalBarnInteractPanel Instance { get; private set; }

        /// <summary>Fired when the barn animal panel is hidden (pen guid + slot index).</summary>
        public static event Action<string, int> OnBarnPanelHidden;

        public bool IsBlockingInteraction => rootPanel != null && rootPanel.activeSelf;

        private GameObject rootPanel;
        private Text titleText;
        private Text statusText;
        private Button feedButton;
        private Button closeButton;

        private string penGuid = string.Empty;
        private int slotIndex;
        private string animalDefId = string.Empty;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            BuildUi();
            Hide();
        }

        /// <summary>Creates a single overlay panel host (DontDestroyOnLoad) so feeding works on Main, not only inside Barn.unity.</summary>
        public static void EnsureWorldInstance()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject go = new GameObject(nameof(AnimalBarnInteractPanel));
            UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<AnimalBarnInteractPanel>();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Open(string pen, int slot, string animalId)
        {
            // DDOL panel can outlive scene EventSystems; recover one each open.
            EnsureEventSystemForUi();
            EnsureWorldInstance();
            penGuid = pen ?? string.Empty;
            slotIndex = slot;
            animalDefId = animalId ?? string.Empty;
            if (rootPanel != null)
            {
                rootPanel.SetActive(true);
            }

            DisableTextRaycastsUnderPanel();
            RefreshUI();
        }

        public void Hide()
        {
            if (rootPanel != null)
            {
                rootPanel.SetActive(false);
            }

            OnBarnPanelHidden?.Invoke(penGuid, slotIndex);
        }

        private void BuildUi()
        {
            EnsureEventSystemForUi();
            GameObject canvasGo = new GameObject(
                "AnimalBarnCanvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            Canvas c = canvasGo.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 32750;
            CanvasScaler canvasScaler = canvasGo.GetComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(800f, 600f);
            canvasScaler.matchWidthOrHeight = 0.5f;
            GraphicRaycaster raycaster = canvasGo.GetComponent<GraphicRaycaster>();
            raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;

            rootPanel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            rootPanel.transform.SetParent(canvasGo.transform, false);
            RectTransform prt = rootPanel.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.pivot = new Vector2(0.5f, 0.5f);
            prt.anchoredPosition = Vector2.zero;
            prt.sizeDelta = new Vector2(320f, 200f);
            Image panelBg = rootPanel.GetComponent<Image>();
            panelBg.color = new Color(0.12f, 0.14f, 0.18f, 0.96f);
            panelBg.raycastTarget = false;

            titleText = CreateText(rootPanel.transform, "Title", new Vector2(0, 72), new Vector2(280, 28), 16, TextAnchor.UpperCenter);
            statusText = CreateText(rootPanel.transform, "Status", new Vector2(0, 22), new Vector2(280, 64), 13, TextAnchor.MiddleCenter);

            feedButton = CreateButton(rootPanel.transform, "Feed", new Vector2(0f, -58f), new Vector2(120f, 34f));
            closeButton = CreateButton(rootPanel.transform, "Close", new Vector2(0f, -102f), new Vector2(100f, 30f));

            feedButton.onClick.AddListener(OnFeedClicked);
            closeButton.onClick.AddListener(Hide);
            DisableTextRaycastsUnderPanel();
        }

        /// <summary>Ensures text layers never block button clicks.</summary>
        private void DisableTextRaycastsUnderPanel()
        {
            if (rootPanel == null)
            {
                return;
            }

            Text[] uguiTexts = rootPanel.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < uguiTexts.Length; i++)
            {
                if (uguiTexts[i] != null)
                {
                    uguiTexts[i].raycastTarget = false;
                }
            }

            TextMeshProUGUI[] tmps = rootPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
            for (int i = 0; i < tmps.Length; i++)
            {
                if (tmps[i] != null)
                {
                    tmps[i].raycastTarget = false;
                }
            }

            if (feedButton != null && feedButton.targetGraphic is Graphic feedGraphic)
            {
                feedGraphic.raycastTarget = true;
            }

            if (closeButton != null && closeButton.targetGraphic is Graphic closeGraphic)
            {
                closeGraphic.raycastTarget = true;
            }
        }

        private static Text CreateText(
            Transform parent,
            string name,
            Vector2 anchoredPos,
            Vector2 size,
            int fontSize,
            TextAnchor align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Text t = go.GetComponent<Text>();
            t.alignment = align;
            t.color = Color.white;
            t.fontSize = fontSize;
            t.raycastTarget = false;
            Font font = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            t.font = font;
            t.text = string.Empty;
            return t;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(label + "Btn", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image btnImage = go.GetComponent<Image>();
            btnImage.color = new Color(0.25f, 0.32f, 0.4f, 0.95f);
            btnImage.raycastTarget = true;
            Button b = go.GetComponent<Button>();

            GameObject textObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textObj.transform.SetParent(go.transform, false);
            RectTransform trt = textObj.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            Text txt = textObj.GetComponent<Text>();
            txt.text = label;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.fontSize = 15;
            txt.raycastTarget = false;
            Font font = Font.CreateDynamicFontFromOSFont("Arial", 15);
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }

            txt.font = font;
            return b;
        }

        private static void EnsureEventSystemForUi()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystemGo = GameObject.Find("EventSystem");
            EventSystem existing = eventSystemGo != null ? eventSystemGo.GetComponent<EventSystem>() : null;
            if (existing == null)
            {
                GameObject host = eventSystemGo ?? new GameObject("EventSystem");
                host.AddComponent<EventSystem>();
                host.AddComponent<StandaloneInputModule>();
                return;
            }

            if (eventSystemGo != null && eventSystemGo.GetComponent<StandaloneInputModule>() == null)
            {
                eventSystemGo.AddComponent<StandaloneInputModule>();
            }
        }

        private void RefreshUI()
        {
            DisableTextRaycastsUnderPanel();
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null || !afs.TryGetPen(penGuid, out AnimalPenState pen))
            {
                titleText.text = "?";
                statusText.text = "Pen not found.";
                feedButton.interactable = false;
                return;
            }

            if (slotIndex < 0 || slotIndex >= pen.slots.Count)
            {
                return;
            }

            AnimalFarmSlotState s = pen.slots[slotIndex];
            string displayName = ItemDatabase.GetAnimalDisplayNameById(animalDefId);
            titleText.text = displayName + " (#" + slotIndex + ")";
            statusText.text = DescribePhase(s);
            feedButton.interactable = s != null &&
                s.phase != AnimalFarmSlotPhase.Empty &&
                s.phase != AnimalFarmSlotPhase.ReadyToCollect;
        }

        private static string DescribePhase(AnimalFarmSlotState s)
        {
            if (s == null || string.IsNullOrWhiteSpace(s.animalDefId))
            {
                return "Empty";
            }

            string bond = s.affection > 0 ? $" Bond: {s.affection}" : string.Empty;
            switch (s.phase)
            {
                case AnimalFarmSlotPhase.IdleNeedsFeed:
                    return "Needs feed" + bond;
                case AnimalFarmSlotPhase.Producing:
                    return "Producing… (harvest after enough fed days + sleep)" + bond;
                case AnimalFarmSlotPhase.ReadyToCollect:
                    return "Product ready in the pen — walk to the drop and press E." + bond;
                default:
                    return "Idle" + bond;
            }
        }

        private void OnFeedClicked()
        {
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null)
            {
                return;
            }

            if (afs.TryFeedSlot(penGuid, slotIndex))
            {
                RefreshUI();
                UIManager.Instance?.ShowPrompt("Fed.");
                BarnInteriorController.ActiveInstance?.SyncBarnProductPickups();
            }
            else
            {
                string hint = "Cannot feed right now.";
                InventorySystem inv = InventorySystem.Instance;
                if (inv != null &&
                    afs.TryGetPen(penGuid, out AnimalPenState pen) &&
                    slotIndex >= 0 &&
                    slotIndex < pen.slots.Count)
                {
                    AnimalFarmSlotState st = pen.slots[slotIndex];
                    if (st != null &&
                        ItemDatabase.TryGetAnimalDefinition(st.animalDefId, out AnimalFarmDefJson def) &&
                        def != null &&
                        !string.IsNullOrWhiteSpace(def.feedItemId) &&
                        inv.GetCount(def.feedItemId) < 1)
                    {
                        hint = $"Need {ItemDatabase.GetItemDisplayName(def.feedItemId)} (x1) in bag to feed.";
                    }
                }

                UIManager.Instance?.ShowPrompt(hint);
            }
        }
    }
}
