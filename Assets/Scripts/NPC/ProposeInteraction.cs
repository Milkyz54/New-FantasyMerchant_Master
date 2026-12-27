using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// In-world proposal flow. When the player stands near a dateable NPC that
    /// already passes every <see cref="MarriageSystem.CanProposeTo"/> gate
    /// (max pink hearts, not married, player carries a Wedding Ring, etc.), a
    /// HUD prompt appears at the bottom of the screen: "Press P to propose to
    /// {name}". Pressing <c>P</c> opens a Yes/No confirmation modal — only
    /// "Yes" actually calls <see cref="MarriageSystem.TryPropose"/>, so the
    /// ring is never consumed by accident.
    ///
    /// Self-bootstraps a DontDestroyOnLoad host, locates NPC GameObjects by
    /// matching <c>NPCData.nameEn</c> against the scene hierarchy, and never
    /// modifies any other file (NPC GameObjects, MarriageSystem,
    /// GiftInteraction, etc. are read-only consumers).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProposeInteraction : MonoBehaviour
    {
        private const string HostObjectName = "__ProposeInteractionHost";

        // Discovery list (same one used by RelationshipPanel + MarriageSystem +
        // NPCRelationshipSaveBridge). NPCRelationshipSystem exposes no enumeration
        // API, so we probe these ids and skip any without a scene GameObject.
        private static readonly string[] KnownNpcIds = new[]
        {
            "niko", "puri", "marisa", "marin", "namisa",
            "ayumi", "astra", "rawin", "set", "mawinie"
        };

        [Header("Proposal Settings")]
        [SerializeField] private KeyCode proposeKey = KeyCode.P;
        [SerializeField] private float interactionRange = 2.5f;
        [SerializeField] private float npcResolveIntervalSeconds = 0.5f;
        [SerializeField] private Vector2 panelSize = new Vector2(440f, 240f);

        private Transform playerTransform;
        private readonly Dictionary<string, Transform> npcTransformCache =
            new Dictionary<string, Transform>(System.StringComparer.OrdinalIgnoreCase);
        private float nextNpcResolveTime;

        // HUD prompt (screen-space, shows only when an eligible NPC is in range).
        private Canvas hudCanvas;
        private GameObject hudPromptGo;
        private Text hudPromptText;

        // Confirmation modal (separate canvas to keep sorting clean).
        private Canvas modalCanvas;
        private Text modalTitleText;
        private Text modalBodyText;
        private Text modalResultText;
        private bool modalVisible;
        private string pendingNpcId;

        private Font uiFont;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);
            host.AddComponent<ProposeInteraction>();
        }

        private void Awake()
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null)
            {
                uiFont = Font.CreateDynamicFontFromOSFont("Arial", 18);
            }

            BuildHudPrompt();
            BuildModal();
            SetHudPromptVisible(false);
            SetModalVisible(false);
            TryResolvePlayer();
        }

        private void Update()
        {
            if (playerTransform == null)
            {
                TryResolvePlayer();
            }

            // Modal mode: ignore world scanning, only handle ESC.
            if (modalVisible)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    SetModalVisible(false);
                }
                return;
            }

            // Periodically refresh NPC GameObject lookups (cheap caching).
            if (Time.time >= nextNpcResolveTime)
            {
                nextNpcResolveTime = Time.time + npcResolveIntervalSeconds;
                ResolveMissingNpcs();
            }

            string closestEligible = FindClosestEligibleNpcId();
            if (!string.IsNullOrEmpty(closestEligible))
            {
                UpdateHudPrompt(closestEligible);
                if (FantasyMerchant.UI.ShortcutKeys.Down(proposeKey))
                {
                    OpenModal(closestEligible);
                }
            }
            else
            {
                SetHudPromptVisible(false);
            }
        }

        // ===== Player + NPC resolve =====

        private void TryResolvePlayer()
        {
            if (PlayerStats.Instance != null)
            {
                playerTransform = PlayerStats.Instance.transform;
                return;
            }

            PlayerStats stats = UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
            if (stats != null)
            {
                playerTransform = stats.transform;
            }
        }

        // GiftInteraction.npcId is private/SerializeField — read via reflection so this
        // file does not need to modify GiftInteraction to expose a getter.
        private static readonly FieldInfo GiftInteractionNpcIdField =
            typeof(GiftInteraction).GetField("npcId",
                BindingFlags.NonPublic | BindingFlags.Instance);

        private void ResolveMissingNpcs()
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel == null)
            {
                return;
            }

            // Primary path: scan every ACTIVE GiftInteraction in the scene. Each
            // dateable NPC already carries one for the F-key gift menu, so this
            // is the most reliable way to map npcId -> Transform regardless of
            // how the user named the GameObject in the Hierarchy.
            // Exclude inactive ones — Main keeps a hidden legacy NPC (e.g. "Puri ")
            // that MainSceneContentCleanup disables; including it would surface a
            // bogus propose prompt in Main. This matches InteractionHintGiftNpcBridge.
            GiftInteraction[] gifters = UnityEngine.Object.FindObjectsByType<GiftInteraction>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (gifters != null && GiftInteractionNpcIdField != null)
            {
                for (int g = 0; g < gifters.Length; g++)
                {
                    GiftInteraction gi = gifters[g];
                    if (gi == null)
                    {
                        continue;
                    }

                    string giftNpcId = GiftInteractionNpcIdField.GetValue(gi) as string;
                    if (string.IsNullOrWhiteSpace(giftNpcId))
                    {
                        continue;
                    }

                    npcTransformCache[giftNpcId.Trim()] = gi.transform;
                }
            }

            // Fallback path: any NPC without a GiftInteraction (or whose id we
            // couldn't read) — try GameObject.Find by display name in case the
            // user named the Hierarchy object after the NPC.
            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                if (npcTransformCache.TryGetValue(id, out Transform cached) && cached != null)
                {
                    continue;
                }

                if (!rel.TryGetNPCData(id, out NPCData data) || data == null)
                {
                    continue;
                }

                GameObject found = !string.IsNullOrWhiteSpace(data.nameEn)
                    ? GameObject.Find(data.nameEn)
                    : null;
                npcTransformCache[id] = found != null ? found.transform : null;
            }
        }

        private string FindClosestEligibleNpcId()
        {
            if (playerTransform == null)
            {
                return null;
            }

            MarriageSystem marriage = MarriageSystem.Instance;
            if (marriage == null)
            {
                return null;
            }

            string bestId = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                if (!npcTransformCache.TryGetValue(id, out Transform t) || t == null)
                {
                    continue;
                }

                // Skip NPCs that are hidden/disabled (e.g. the legacy "Puri " in Main
                // hidden by MainSceneContentCleanup) — proposing must require the live NPC.
                if (!t.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float dist = Vector3.Distance(playerTransform.position, t.position);
                if (dist > interactionRange)
                {
                    continue;
                }

                if (!marriage.CanProposeTo(id))
                {
                    continue;
                }

                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestId = id;
                }
            }

            return bestId;
        }

        // ===== HUD prompt (screen-space, bottom-center) =====

        private void BuildHudPrompt()
        {
            EnsureEventSystem();

            GameObject canvasGo = new GameObject("ProposeInteractionHud");
            canvasGo.transform.SetParent(transform, false);
            hudCanvas = canvasGo.AddComponent<Canvas>();
            hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvas.sortingOrder = short.MaxValue - 40;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            hudPromptGo = new GameObject("Prompt");
            hudPromptGo.transform.SetParent(canvasGo.transform, false);
            RectTransform rt = hudPromptGo.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(520f, 48f);
            rt.anchoredPosition = new Vector2(0f, 110f);
            Image bg = hudPromptGo.AddComponent<Image>();
            bg.color = new Color(0.06f, 0.06f, 0.10f, 0.88f);

            GameObject txtGo = new GameObject("Text");
            txtGo.transform.SetParent(hudPromptGo.transform, false);
            RectTransform txtRt = txtGo.AddComponent<RectTransform>();
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = new Vector2(12f, 6f);
            txtRt.offsetMax = new Vector2(-12f, -6f);
            hudPromptText = txtGo.AddComponent<Text>();
            hudPromptText.font = uiFont;
            hudPromptText.fontSize = 18;
            hudPromptText.fontStyle = FontStyle.Bold;
            hudPromptText.alignment = TextAnchor.MiddleCenter;
            hudPromptText.color = new Color(1f, 0.95f, 0.6f, 1f);
            hudPromptText.text = string.Empty;
        }

        private void UpdateHudPrompt(string npcId)
        {
            SetHudPromptVisible(true);
            if (hudPromptText == null)
            {
                return;
            }

            string display = ResolveDisplayName(npcId);
            hudPromptText.text = "Press " + proposeKey + " to propose to " + display;
        }

        private void SetHudPromptVisible(bool v)
        {
            if (hudPromptGo != null)
            {
                hudPromptGo.SetActive(v);
            }
        }

        // ===== Confirmation modal =====

        private void BuildModal()
        {
            EnsureEventSystem();

            GameObject canvasGo = new GameObject("ProposeInteractionModal");
            canvasGo.transform.SetParent(transform, false);
            modalCanvas = canvasGo.AddComponent<Canvas>();
            modalCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            modalCanvas.sortingOrder = short.MaxValue - 35;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject backdrop = new GameObject("Backdrop");
            backdrop.transform.SetParent(canvasGo.transform, false);
            RectTransform backdropRt = backdrop.AddComponent<RectTransform>();
            backdropRt.anchorMin = Vector2.zero;
            backdropRt.anchorMax = Vector2.one;
            backdropRt.offsetMin = Vector2.zero;
            backdropRt.offsetMax = Vector2.zero;
            Image backdropImg = backdrop.AddComponent<Image>();
            backdropImg.color = new Color(0f, 0f, 0f, 0.65f);

            GameObject panelGo = new GameObject("Panel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            RectTransform panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.sizeDelta = panelSize;
            panelRt.anchorMin = panelRt.anchorMax = panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.anchoredPosition = Vector2.zero;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.08f, 0.12f, 0.97f);

            modalTitleText = CreateLabel(panelGo.transform, "Propose",
                new Vector2(0f, panelSize.y / 2f - 28f), 22, FontStyle.Bold,
                new Color(1f, 0.55f, 0.78f, 1f));

            modalBodyText = CreateLabel(panelGo.transform, "Will you marry ?",
                new Vector2(0f, panelSize.y / 2f - 78f), 16, FontStyle.Normal, Color.white);

            modalResultText = CreateLabel(panelGo.transform, string.Empty,
                new Vector2(0f, -panelSize.y / 2f + 70f), 14, FontStyle.Italic,
                new Color(0.9f, 0.95f, 0.8f, 1f));

            CreateButton(panelGo.transform, "Yes — propose",
                new Vector2(-90f, -panelSize.y / 2f + 30f), new Vector2(160f, 38f),
                new Color(0.85f, 0.40f, 0.55f, 1f), Confirm);

            CreateButton(panelGo.transform, "No (ESC)",
                new Vector2(90f, -panelSize.y / 2f + 30f), new Vector2(160f, 38f),
                new Color(0.45f, 0.18f, 0.20f, 1f), () => SetModalVisible(false));

            CreateCloseButton(panelGo.transform);
        }

        private void OpenModal(string npcId)
        {
            pendingNpcId = npcId;
            if (modalTitleText != null)
            {
                modalTitleText.text = "Propose";
            }
            if (modalBodyText != null)
            {
                modalBodyText.text = "Will you marry " + ResolveDisplayName(npcId) + "?";
            }
            if (modalResultText != null)
            {
                modalResultText.text = "(Wedding Ring will be consumed)";
            }
            SetHudPromptVisible(false);
            SetModalVisible(true);

            // Freeze the proposed NPC's wander while the confirmation modal is open
            // (same social-interaction pause used by dialogue / gift menus).
            if (npcTransformCache.TryGetValue(npcId, out Transform npcTransform) && npcTransform != null)
            {
                NpcSocialInteractWanderPauseBridge.OnDialogueOpened(npcTransform);
            }
        }

        private void Confirm()
        {
            if (string.IsNullOrWhiteSpace(pendingNpcId))
            {
                return;
            }

            MarriageSystem marriage = MarriageSystem.Instance;
            if (marriage == null)
            {
                if (modalResultText != null)
                {
                    modalResultText.text = "Marriage system unavailable.";
                }
                return;
            }

            string display = ResolveDisplayName(pendingNpcId);
            bool ok = marriage.TryPropose(pendingNpcId);
            if (ok)
            {
                if (modalResultText != null)
                {
                    modalResultText.text = display + " said YES! (-1 Wedding Ring)";
                }
                Debug.Log("[ProposeInteraction] Proposal accepted by '" + pendingNpcId + "'.");
            }
            else
            {
                if (modalResultText != null)
                {
                    modalResultText.text = "Proposal failed (no longer eligible).";
                }

                NPCRelationshipMilestoneMarriageRejectBridge.TryShowRejected(pendingNpcId);
                Debug.Log("[ProposeInteraction] Proposal failed for '" + pendingNpcId + "'.");
            }
        }

        private void SetModalVisible(bool v)
        {
            modalVisible = v;
            if (modalCanvas != null)
            {
                modalCanvas.gameObject.SetActive(v);
            }

            // Resume the NPC's wander whenever the modal closes (ESC / No / X / after result).
            if (!v)
            {
                NpcSocialInteractWanderPauseBridge.OnDialogueClosed();
            }
        }

        // ===== Helpers =====

        private string ResolveDisplayName(string npcId)
        {
            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            if (rel != null
                && rel.TryGetNPCData(npcId, out NPCData data)
                && data != null
                && !string.IsNullOrWhiteSpace(data.nameEn))
            {
                return data.nameEn;
            }

            return string.IsNullOrWhiteSpace(npcId) ? "?" : npcId;
        }

        private Text CreateLabel(Transform parent, string text, Vector2 anchoredPos, int size, FontStyle style, Color color)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(panelSize.x - 40f, 32f);
            rt.anchoredPosition = anchoredPos;
            Text t = go.AddComponent<Text>();
            t.font = uiFont;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.text = text ?? string.Empty;
            return t;
        }

        private void CreateButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size,
            Color color, UnityEngine.Events.UnityAction onClick)
        {
            GameObject btnGo = new GameObject("Button");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = anchoredPos;
            Image img = btnGo.AddComponent<Image>();
            img.color = color;
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            if (onClick != null)
            {
                btn.onClick.AddListener(onClick);
            }

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(btnGo.transform, false);
            RectTransform lrt = labelGo.AddComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            Text txt = labelGo.AddComponent<Text>();
            txt.font = uiFont;
            txt.fontSize = 16;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.text = label ?? string.Empty;
        }

        private void CreateCloseButton(Transform parent)
        {
            GameObject btnGo = new GameObject("CloseButton");
            btnGo.transform.SetParent(parent, false);
            RectTransform rt = btnGo.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(36f, 36f);
            rt.anchoredPosition = new Vector2(-8f, -8f);
            Image img = btnGo.AddComponent<Image>();
            img.color = new Color(0.60f, 0.12f, 0.18f, 1f);
            Button btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => SetModalVisible(false));

            GameObject xGo = new GameObject("X");
            xGo.transform.SetParent(btnGo.transform, false);
            RectTransform xRt = xGo.AddComponent<RectTransform>();
            xRt.anchorMin = Vector2.zero;
            xRt.anchorMax = Vector2.one;
            xRt.offsetMin = Vector2.zero;
            xRt.offsetMax = Vector2.zero;
            Text xTxt = xGo.AddComponent<Text>();
            xTxt.font = uiFont;
            xTxt.fontSize = 20;
            xTxt.alignment = TextAnchor.MiddleCenter;
            xTxt.color = Color.white;
            xTxt.text = "X";
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // ===== Debug helpers (visible in the component's three-dot menu) =====

        /// <summary>
        /// Logs verbose state for every known NPC so it is obvious why the HUD
        /// prompt is (or is not) appearing — without touching MarriageSystem or
        /// NPCRelationshipSystem source.
        /// </summary>
        [ContextMenu("Diagnose Proposal Status")]
        private void DiagnoseProposalStatus()
        {
            TryResolvePlayer();
            ResolveMissingNpcs();

            NPCRelationshipSystem rel = NPCRelationshipSystem.Instance;
            MarriageSystem marriage = MarriageSystem.Instance;

            Debug.Log("[ProposeInteraction] === Diagnose ===");
            Debug.Log("[ProposeInteraction] player=" + (playerTransform != null
                ? playerTransform.position.ToString("F2")
                : "<null>")
                + ", interactionRange=" + interactionRange
                + ", proposeKey=" + proposeKey
                + ", relSystem=" + (rel != null)
                + ", marriageSystem=" + (marriage != null)
                + ", marriedNpcId=" + (marriage != null ? marriage.GetMarriedNpcId() ?? "<none>" : "<n/a>"));

            for (int i = 0; i < KnownNpcIds.Length; i++)
            {
                string id = KnownNpcIds[i];
                bool dataOk = rel != null && rel.TryGetNPCData(id, out NPCData data) && data != null;
                npcTransformCache.TryGetValue(id, out Transform t);

                string displayName = "<no-data>";
                bool dateable = false;
                if (dataOk)
                {
                    rel.TryGetNPCData(id, out NPCData d);
                    displayName = d.nameEn;
                    dateable = d.dateable;
                }

                int pink = rel != null ? rel.GetPinkHearts(id) : 0;
                int red = rel != null ? rel.GetRedHearts(id) : 0;
                NPCRelationshipStage stage = rel != null ? rel.GetStage(id) : NPCRelationshipStage.Friend;
                bool canPropose = marriage != null && marriage.CanProposeTo(id);
                float dist = (t != null && playerTransform != null)
                    ? Vector3.Distance(playerTransform.position, t.position)
                    : -1f;

                Debug.Log("[ProposeInteraction] " + id
                    + " name=" + displayName
                    + " dateable=" + dateable
                    + " gameObject=" + (t != null ? "FOUND" : "NULL")
                    + " dist=" + (dist >= 0f ? dist.ToString("F2") : "N/A")
                    + " inRange=" + (dist >= 0f && dist <= interactionRange)
                    + " red=" + red + "/10"
                    + " pink=" + pink + "/10"
                    + " stage=" + stage
                    + " canPropose=" + canPropose);
            }
        }

        /// <summary>
        /// Force the HUD prompt to show with a synthetic message for ~5 seconds.
        /// Useful to verify the prompt is rendering correctly even when no NPC
        /// is currently eligible (e.g. everyone is already married).
        /// </summary>
        [ContextMenu("Force Show HUD For 5s (debug)")]
        private void ForceShowHudForFiveSeconds()
        {
            if (hudPromptText != null)
            {
                hudPromptText.text = "[Debug] HUD render test — Press " + proposeKey;
            }
            SetHudPromptVisible(true);
            CancelInvoke(nameof(HideHudPromptDebug));
            Invoke(nameof(HideHudPromptDebug), 5f);
        }

        private void HideHudPromptDebug()
        {
            SetHudPromptVisible(false);
        }
    }
}
