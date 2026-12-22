using FantasyMerchant.Core;
using FantasyMerchant.House;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>World-space [E]/[F] hint for the nearest interactable (§P1-B).</summary>
    [DisallowMultipleComponent]
    public sealed class InteractionHintUI : MonoBehaviour
    {
        private const string HostObjectName = "__InteractionHintUIHost";

        private static InteractionHintUI instance;

        private Canvas rootCanvas;
        private EconomyDashboard dashboard;
        private RectTransform panelRt;
        private Text hintText;
        private Font uiFont;
        private float bobTimer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<InteractionHintUI>();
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
            Hide();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void LateUpdate()
        {
            if (InteractionHintSuppressRules.ShouldSuppressHintsRuntime())
            {
                Hide();
                return;
            }

            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                Hide();
                return;
            }

            if (!InteractionHintRegistry.TryGetBest(
                    player.position,
                    InteractionHintUiRules.DefaultMaxDistance,
                    out InteractionHintRegistry.HintSnapshot snapshot) ||
                snapshot.Point == null)
            {
                Hide();
                return;
            }

            if (dashboard == null)
            {
                dashboard = Object.FindFirstObjectByType<EconomyDashboard>(FindObjectsInactive.Include);
            }

            if ((dashboard != null && dashboard.IsPanelOpen)
                || !InteractionHintUiRules.ShouldShowHint(true, true, false))
            {
                Hide();
                return;
            }

            bobTimer += Time.unscaledDeltaTime * InteractionHintLayoutRules.BobSpeed;
            float phase = bobTimer - Mathf.Floor(bobTimer);
            Vector3 world = InteractionHintUiRules.GetWorldAnchor(snapshot.Point.position, phase);
            Camera cam = Camera.main;
            if (cam == null)
            {
                Hide();
                return;
            }

            Vector3 screen = cam.WorldToScreenPoint(world);
            if (screen.z < 0f)
            {
                Hide();
                return;
            }

            InputKeyLabelBridge.InteractionInputDevice device = InputKeyLabelBridge.ResolveDeviceFromJoysticks();
            hintText.fontSize = InteractionHintLayoutRules.LabelFontSize;
            hintText.text = InteractionHintUiRules.FormatHintLine(
                snapshot.InteractKey,
                snapshot.Label,
                device,
                snapshot.NpcTitle);
            PositionAtScreen(screen);
            panelRt.gameObject.SetActive(true);
            if (rootCanvas != null)
            {
                rootCanvas.enabled = true;
            }
        }

        private Transform ResolvePlayerTransform()
        {
            // Prefer the playable hero (has PlayerController) over a stale PlayerStats.Instance
            // that may point at the systems-holder "PlayerStats" object sitting at (0,0,0).
            PlayerStats stats = HouseInteriorActivePlayerResolver.Resolve();
            if (stats != null)
            {
                return stats.transform;
            }

            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                return player.transform;
            }

            return null;
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("HintCanvas");
            canvasGo.transform.SetParent(transform, false);
            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = InteractionHintLayoutRules.OverlayCanvasSortingOrder;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panelGo = new GameObject("HintPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.AddComponent<RectTransform>();
            panelRt.sizeDelta = InteractionHintLayoutRules.PanelSize;
            Image bg = panelGo.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.1f, 0.14f, 0.88f);
            bg.raycastTarget = false;

            Outline outline = panelGo.AddComponent<Outline>();
            outline.effectColor = new Color(0.45f, 0.75f, 1f, 0.9f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            GameObject textGo = new GameObject("HintText");
            textGo.transform.SetParent(panelGo.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(8f, 4f);
            textRt.offsetMax = new Vector2(-8f, -4f);
            hintText = textGo.AddComponent<Text>();
            hintText.font = uiFont;
            hintText.fontSize = InteractionHintLayoutRules.LabelFontSize;
            hintText.alignment = TextAnchor.MiddleCenter;
            hintText.color = Color.white;
            hintText.raycastTarget = false;
        }

        private void PositionAtScreen(Vector3 screenPos)
        {
            RectTransform canvasRt = rootCanvas.transform as RectTransform;
            if (canvasRt == null)
            {
                panelRt.position = screenPos;
                return;
            }

            Camera cam = rootCanvas.worldCamera;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRt, screenPos, cam, out Vector2 local))
            {
                panelRt.anchoredPosition = local;
            }
            else
            {
                panelRt.position = screenPos;
            }
        }

        private void Hide()
        {
            if (panelRt != null)
            {
                panelRt.gameObject.SetActive(false);
            }

            if (rootCanvas != null)
            {
                rootCanvas.enabled = false;
            }
        }
    }
}
