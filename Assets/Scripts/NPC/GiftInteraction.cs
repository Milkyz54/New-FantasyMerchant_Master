using System;
using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Handles the "Give Gift" interaction near an NPC (press <c>F</c> by design).
    /// Reads inventory snapshot, lets the player pick an item, asks
    /// <see cref="NPCRelationshipSystem"/> to register the gift, and shows
    /// loved / disliked / neutral feedback. Touches only InventorySystem +
    /// NPCRelationshipSystem (per integration scope — no DailyCycle yet).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GiftInteraction : MonoBehaviour
    {
        [SerializeField] private string npcId;
        [SerializeField] private KeyCode interactKey = KeyCode.F;
        [SerializeField] private string playerTag = "Player";

        private bool playerNearby;
        private bool menuOpen;

        // Runtime UI (built lazily on first OpenGiftMenu).
        private GameObject canvasGo;
        private RectTransform listContentRt;
        private Text titleText;
        private Text resultText;
        private readonly List<GameObject> rows = new List<GameObject>();
        private Font cachedFont;

        private void OnEnable()
        {
            StartCoroutine(RefreshPlayerNearbyNextFrame());
        }

        private IEnumerator RefreshPlayerNearbyNextFrame()
        {
            yield return null;
            SyncPlayerNearbyFromPhysics();
        }

        private void SyncPlayerNearbyFromPhysics()
        {
            playerNearby = false;
            if (string.IsNullOrEmpty(playerTag))
            {
                return;
            }

            Collider2D self = GetComponent<Collider2D>();
            if (self == null)
            {
                return;
            }

            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = true;
            Collider2D[] hits = new Collider2D[4];
            int count = self.Overlap(filter, hits);
            for (int i = 0; i < count; i++)
            {
                Collider2D other = hits[i];
                if (other != null && other.CompareTag(playerTag))
                {
                    playerNearby = true;
                    return;
                }
            }
        }

        private void Update()
        {
            if (menuOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    CloseGiftMenu();
                }

                return;
            }

            if (playerNearby && Input.GetKeyDown(interactKey))
            {
                OpenGiftMenu();
            }
        }

        public void Configure(string npcDataId)
        {
            if (string.IsNullOrWhiteSpace(npcDataId))
            {
                return;
            }

            npcId = npcDataId.Trim();
        }

        private void OpenGiftMenu()
        {
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return;
            }

            BuildUiIfNeeded();
            RebuildItemList();

            if (canvasGo != null)
            {
                canvasGo.SetActive(true);
            }

            menuOpen = true;
        }

        private void CloseGiftMenu()
        {
            if (canvasGo != null)
            {
                canvasGo.SetActive(false);
            }

            menuOpen = false;
        }

        public bool TryGiveGift(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId) || string.IsNullOrWhiteSpace(npcId))
            {
                return false;
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null)
            {
                ShowResult("Inventory unavailable.");
                return false;
            }

            if (inv.GetCount(itemId) <= 0)
            {
                ShowResult("You don't have that item.");
                return false;
            }

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                ShowResult("Relationship system unavailable.");
                return false;
            }

            // Pre-check the daily-gift gate so we don't deduct inventory if the gift would be rejected.
            if (rel.TryGetRelationshipState(npcId, out NPCRelationshipState state)
                && state != null
                && state.giftGivenToday)
            {
                ShowResult($"{ResolveDisplayName(rel)} already received a gift today.");
                return false;
            }

            if (!inv.RemoveItem(itemId, 1))
            {
                ShowResult("Failed to remove item from inventory.");
                return false;
            }

            bool registered = rel.RegisterGiftGiven(npcId, itemId);
            if (!registered)
            {
                // Roll back inventory if the system unexpectedly refused.
                inv.AddItem(itemId, 1);
                ShowResult("Gift was not accepted.");
                return false;
            }

            ShowResult(BuildGiftFeedback(rel, itemId));
            CloseGiftMenu();
            return true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null || string.IsNullOrEmpty(playerTag))
            {
                return;
            }

            if (other.CompareTag(playerTag))
            {
                playerNearby = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other == null || string.IsNullOrEmpty(playerTag))
            {
                return;
            }

            if (other.CompareTag(playerTag))
            {
                playerNearby = false;
                if (menuOpen)
                {
                    CloseGiftMenu();
                }
            }
        }

        // ===== Internal helpers =====

        private string ResolveDisplayName(NPCRelationshipSystem rel)
        {
            if (rel != null
                && rel.TryGetNPCData(npcId, out NPCData data)
                && data != null
                && !string.IsNullOrWhiteSpace(data.nameEn))
            {
                return data.nameEn;
            }

            return string.IsNullOrWhiteSpace(npcId) ? "NPC" : npcId;
        }

        private string BuildGiftFeedback(NPCRelationshipSystem rel, string itemId)
        {
            string display = ResolveDisplayName(rel);

            if (!rel.TryGetNPCData(npcId, out NPCData data) || data == null)
            {
                return display + ": Thanks!";
            }

            string trimmed = itemId.Trim();

            if (!string.IsNullOrWhiteSpace(data.lovedGiftId)
                && string.Equals(data.lovedGiftId.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
            {
                return display + ": Loved it! (+heart)";
            }

            if (data.dislikedGiftIds != null)
            {
                for (int i = 0; i < data.dislikedGiftIds.Count; i++)
                {
                    string disliked = data.dislikedGiftIds[i];
                    if (!string.IsNullOrWhiteSpace(disliked)
                        && string.Equals(disliked.Trim(), trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        return display + ": ...thanks. (disliked)";
                    }
                }
            }

            return display + ": Thanks. (neutral)";
        }

        private void ShowResult(string message)
        {
            if (resultText != null)
            {
                resultText.text = message ?? string.Empty;
            }
            else if (!string.IsNullOrEmpty(message))
            {
                Debug.Log("[GiftInteraction] " + message);
            }
        }

        private Font ResolveFont()
        {
            if (cachedFont != null)
            {
                return cachedFont;
            }

            cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return cachedFont;
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private void BuildUiIfNeeded()
        {
            if (canvasGo != null)
            {
                return;
            }

            EnsureEventSystem();

            canvasGo = new GameObject("GiftInteractionCanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 700;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.5f, 0.5f);
            panelRt.anchorMax = new Vector2(0.5f, 0.5f);
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.sizeDelta = new Vector2(520f, 520f);
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.06f, 0.06f, 0.10f, 0.92f);

            titleText = CreateText(panelGo.transform, "Give Gift", 22, FontStyle.Bold,
                new Vector2(0f, 1f), new Vector2(1f, 1f),
                new Vector2(8f, -48f), new Vector2(-48f, -8f),
                TextAnchor.MiddleCenter);
            titleText.color = Color.white;

            CreateCloseButton(panelGo.transform);

            GameObject scrollGo = new GameObject("Scroll");
            scrollGo.transform.SetParent(panelGo.transform, false);
            RectTransform scrollRt = scrollGo.AddComponent<RectTransform>();
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(1f, 1f);
            scrollRt.offsetMin = new Vector2(16f, 56f);
            scrollRt.offsetMax = new Vector2(-16f, -56f);
            ScrollRect scrollRect = scrollGo.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollGo.transform, false);
            RectTransform viewportRt = viewport.AddComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = Vector2.zero;
            viewportRt.offsetMax = Vector2.zero;
            Image viewportImg = viewport.AddComponent<Image>();
            viewportImg.color = new Color(1f, 1f, 1f, 0.04f);
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            scrollRect.viewport = viewportRt;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRt = content.AddComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0f, 1f);
            contentRt.anchorMax = new Vector2(1f, 1f);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.offsetMin = Vector2.zero;
            contentRt.offsetMax = Vector2.zero;
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = contentRt;
            listContentRt = contentRt;

            resultText = CreateText(panelGo.transform, string.Empty, 14, FontStyle.Normal,
                new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(12f, 12f), new Vector2(-12f, 44f),
                TextAnchor.MiddleCenter);
            resultText.color = new Color(0.92f, 0.92f, 0.96f, 1f);
        }

        private void RebuildItemList()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i] != null)
                {
                    Destroy(rows[i]);
                }
            }
            rows.Clear();

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (titleText != null)
            {
                titleText.text = "Give Gift to " + ResolveDisplayName(rel) + "  (ESC = close)";
            }

            InventorySystem inv = InventorySystem.Instance;
            if (inv == null || listContentRt == null)
            {
                CreateRow("(Inventory not available)", null);
                return;
            }

            InventoryItemSnapshot[] snapshots = inv.CaptureInventoryForSave();
            if (snapshots == null || snapshots.Length == 0)
            {
                CreateRow("(Inventory is empty)", null);
                return;
            }

            int added = 0;
            for (int i = 0; i < snapshots.Length; i++)
            {
                InventoryItemSnapshot s = snapshots[i];
                if (s == null || string.IsNullOrWhiteSpace(s.itemId) || s.quantity <= 0)
                {
                    continue;
                }

                string itemId = s.itemId;
                int qty = s.quantity;
                CreateRow(itemId + "  x" + qty, () => TryGiveGift(itemId));
                added++;
            }

            if (added == 0)
            {
                CreateRow("(No giftable items)", null);
            }
        }

        private void CreateRow(string label, UnityEngine.Events.UnityAction onClick)
        {
            if (listContentRt == null)
            {
                return;
            }

            GameObject rowGo = new GameObject("Row");
            rowGo.transform.SetParent(listContentRt, false);
            LayoutElement le = rowGo.AddComponent<LayoutElement>();
            le.minHeight = 36f;
            le.preferredHeight = 36f;

            Image rowImg = rowGo.AddComponent<Image>();
            rowImg.color = new Color(1f, 1f, 1f, 0.08f);

            Button rowBtn = rowGo.AddComponent<Button>();
            rowBtn.targetGraphic = rowImg;
            rowBtn.interactable = onClick != null;
            if (onClick != null)
            {
                rowBtn.onClick.AddListener(onClick);
            }

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(rowGo.transform, false);
            RectTransform labelRt = labelGo.AddComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = new Vector2(12f, 0f);
            labelRt.offsetMax = new Vector2(-12f, 0f);
            Text labelTxt = labelGo.AddComponent<Text>();
            labelTxt.font = ResolveFont();
            labelTxt.fontSize = 16;
            labelTxt.alignment = TextAnchor.MiddleLeft;
            labelTxt.color = Color.white;
            labelTxt.text = label ?? string.Empty;

            rows.Add(rowGo);
        }

        private void CreateCloseButton(Transform parent)
        {
            GameObject btnGo = new GameObject("CloseButton");
            btnGo.transform.SetParent(parent, false);
            RectTransform btnRt = btnGo.AddComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(1f, 1f);
            btnRt.anchorMax = new Vector2(1f, 1f);
            btnRt.pivot = new Vector2(1f, 1f);
            btnRt.sizeDelta = new Vector2(36f, 36f);
            btnRt.anchoredPosition = new Vector2(-8f, -8f);
            Image btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color(0.6f, 0.1f, 0.15f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.onClick.AddListener(CloseGiftMenu);

            GameObject xGo = new GameObject("X");
            xGo.transform.SetParent(btnGo.transform, false);
            RectTransform xRt = xGo.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = Vector2.zero;
            xRt.offsetMax = Vector2.zero;
            Text xTxt = xGo.AddComponent<Text>();
            xTxt.font = ResolveFont();
            xTxt.fontSize = 20;
            xTxt.alignment = TextAnchor.MiddleCenter;
            xTxt.color = Color.white;
            xTxt.text = "X";
        }

        private Text CreateText(Transform parent, string text, int fontSize, FontStyle style,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax,
            TextAnchor anchor)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            Text txt = go.AddComponent<Text>();
            txt.font = ResolveFont();
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.alignment = anchor;
            txt.text = text ?? string.Empty;
            return txt;
        }
    }
}
