using System;
using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Overlay picker — choose which hero-bag livestock goes into a pen slot.</summary>
    public static class FarmAnimalsTabLivestockPickerBridge
    {
        private const string OverlayName = "FarmAnimalsLivestockPickerOverlay";

        public static void TryOpen(Transform host, string penGuid, int slotIndex, Action onAssigned)
        {
            if (host == null || string.IsNullOrWhiteSpace(penGuid))
            {
                return;
            }

            CloseExisting(host);

            List<FarmAnimalsTabLivestockCandidateRules.LivestockCandidate> candidates =
                FarmAnimalsTabLivestockCandidateRules.CollectHeroBagLivestockCandidates();
            if (candidates.Count == 0)
            {
                FarmAnimalsTabLivestockCandidateRules.ShowAssignFailure(penGuid);
                return;
            }

            BuildOverlay(host, penGuid, slotIndex, candidates, onAssigned);
        }

        public static void CloseExisting(Transform host)
        {
            if (host == null)
            {
                return;
            }

            Transform existing = host.Find(OverlayName);
            if (existing != null)
            {
                UnityEngine.Object.Destroy(existing.gameObject);
            }
        }

        private static void BuildOverlay(
            Transform host,
            string penGuid,
            int slotIndex,
            List<FarmAnimalsTabLivestockCandidateRules.LivestockCandidate> candidates,
            Action onAssigned)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject overlay = new GameObject(OverlayName, typeof(RectTransform));
            overlay.transform.SetParent(host, false);
            overlay.transform.SetAsLastSibling();
            RectTransform ort = overlay.GetComponent<RectTransform>();
            StretchFull(ort);

            GameObject dim = new GameObject("Dim", typeof(RectTransform));
            dim.transform.SetParent(overlay.transform, false);
            RectTransform drt = dim.GetComponent<RectTransform>();
            StretchFull(drt);
            Image dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.45f);
            Button dimBtn = dim.AddComponent<Button>();
            dimBtn.onClick.AddListener(() => CloseExisting(host));

            GameObject panel = new GameObject("Panel", typeof(RectTransform));
            panel.transform.SetParent(overlay.transform, false);
            RectTransform prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = new Vector2(360f, Mathf.Min(420f, 88f + candidates.Count * 44f));
            prt.anchoredPosition = Vector2.zero;
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0.14f, 0.15f, 0.18f, 0.98f);
            VerticalLayoutGroup panelV = panel.AddComponent<VerticalLayoutGroup>();
            panelV.padding = new RectOffset(12, 12, 10, 10);
            panelV.spacing = 8f;
            panelV.childControlHeight = true;
            panelV.childControlWidth = true;
            panelV.childForceExpandWidth = true;

            AddLine(panel.transform, font, $"Choose animal for slot #{slotIndex + 1}", 15, FontStyle.Bold);
            AddLine(panel.transform, font, "From hero bag [I]", 12, FontStyle.Italic);

            for (int i = 0; i < candidates.Count; i++)
            {
                FarmAnimalsTabLivestockCandidateRules.LivestockCandidate c = candidates[i];
                string captureId = c.AnimalDefId;
                AddPickerButton(panel.transform, font, c.PickerLabel, () =>
                {
                    if (FarmAnimalsTabLivestockCandidateRules.TryAssignToSlot(
                            penGuid,
                            slotIndex,
                            captureId,
                            out string placedName))
                    {
                        UIManager.Instance?.ShowPrompt($"Placed {placedName} in pen.");
                        CloseExisting(host);
                        onAssigned?.Invoke();
                    }
                    else
                    {
                        FarmAnimalsTabLivestockCandidateRules.ShowAssignFailure(penGuid);
                    }
                });
            }

            AddPickerButton(panel.transform, font, "Cancel", () => CloseExisting(host));
        }

        private static void AddLine(Transform parent, Font font, string text, int size, FontStyle style)
        {
            GameObject go = new GameObject("Line", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 22f;
            le.flexibleWidth = 1f;
            Text t = go.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = Color.white;
            t.text = text;
            t.alignment = TextAnchor.MiddleLeft;
        }

        private static void AddPickerButton(Transform parent, Font font, string label, Action onClick)
        {
            GameObject go = new GameObject("Btn", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 36f;
            le.flexibleWidth = 1f;
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.28f, 0.32f, 0.38f, 1f);
            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => onClick?.Invoke());

            GameObject txtGo = new GameObject("Label", typeof(RectTransform));
            txtGo.transform.SetParent(go.transform, false);
            RectTransform trt = txtGo.GetComponent<RectTransform>();
            StretchFull(trt);
            Text t = txtGo.AddComponent<Text>();
            t.font = font;
            t.fontSize = 13;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleCenter;
            t.text = label;
            t.raycastTarget = false;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
