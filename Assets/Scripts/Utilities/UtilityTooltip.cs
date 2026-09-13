using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Utilities
{
    public sealed class UtilityTooltip : MonoBehaviour
    {
        private static UtilityTooltip instance;

        private GameObject root;
        private TextMeshProUGUI bodyText;
        private Coroutine showRoutine;
        private string pendingCode = string.Empty;

        public static UtilityTooltip EnsureInstance()
        {
            if (instance != null)
            {
                return instance;
            }

            GameObject host = new GameObject(nameof(UtilityTooltip));
            instance = host.AddComponent<UtilityTooltip>();
            instance.BuildUi();
            return instance;
        }

        public void RequestShow(string buildingCode)
        {
            if (string.IsNullOrWhiteSpace(buildingCode) || !UtilityPopupManager.CanShowTooltip)
            {
                return;
            }

            pendingCode = buildingCode.Trim();
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
            }

            showRoutine = StartCoroutine(ShowAfterDelay());
        }

        public void HideImmediate()
        {
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
                showRoutine = null;
            }

            pendingCode = string.Empty;
            if (root != null)
            {
                root.SetActive(false);
            }

            UtilityPopupManager.NotifyTooltipClosed();
        }

        private IEnumerator ShowAfterDelay()
        {
            yield return new WaitForSeconds(UtilityBlueprintInfoCatalog.TooltipShowDelaySeconds);
            if (!UtilityPopupManager.CanShowTooltip || string.IsNullOrWhiteSpace(pendingCode))
            {
                showRoutine = null;
                yield break;
            }

            UtilityPopupManager.NotifyTooltipOpening();
            if (bodyText != null)
            {
                bodyText.text = UtilityBlueprintInfoCatalog.BuildTooltipText(pendingCode);
            }

            if (root != null)
            {
                root.SetActive(true);
                PositionNearCursor();
            }

            showRoutine = null;
        }

        private void Update()
        {
            if (root != null && root.activeSelf)
            {
                PositionNearCursor();
            }
        }

        private void PositionNearCursor()
        {
            if (root == null)
            {
                return;
            }

            RectTransform rt = root.GetComponent<RectTransform>();
            Vector2 pos = Input.mousePosition;
            pos.x += 16f;
            pos.y -= 16f;
            rt.position = pos;
        }

        private void BuildUi()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 12;
            gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            gameObject.AddComponent<GraphicRaycaster>();

            root = new GameObject("TooltipRoot");
            root.transform.SetParent(transform, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(240f, 140f);
            Image bg = root.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.07f, 0.12f, 0.94f);
            Outline outline = root.AddComponent<Outline>();
            outline.effectColor = new Color(0.35f, 0.55f, 0.75f, 1f);
            outline.effectDistance = new Vector2(2f, -2f);

            GameObject textGo = new GameObject("Body");
            textGo.transform.SetParent(root.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(10f, 8f);
            textRt.offsetMax = new Vector2(-10f, -8f);
            bodyText = textGo.AddComponent<TextMeshProUGUI>();
            bodyText.fontSize = 13f;
            bodyText.color = Color.white;
            bodyText.alignment = TextAlignmentOptions.TopLeft;
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            root.SetActive(false);
        }
    }
}
