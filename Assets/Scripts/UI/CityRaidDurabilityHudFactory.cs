using FantasyMerchant.City;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Screen-space bottom-left popup for raid building durability (CityIndoor).</summary>
    public static class CityRaidDurabilityHudFactory
    {
        private const string RootName = "CityRaidDurabilityHud";

        private static GameObject s_root;
        private static Canvas s_canvas;
        private static Text s_title;
        private static Text s_body;
        private static Image s_barFill;
        private static Image s_panelBg;
        private static float s_barBaseWidth;
        private const int BarVisualVersion = 2;
        private static int s_barVisualVersion;

        public static void SetVisible(bool visible)
        {
            if (!visible)
            {
                if (s_root != null)
                {
                    s_root.SetActive(false);
                }

                return;
            }

            EnsureHud();
            if (s_canvas != null)
            {
                s_canvas.enabled = true;
                s_canvas.sortingOrder = 4500;
            }

            if (s_root != null)
            {
                s_root.SetActive(true);
                s_root.transform.SetAsLastSibling();
            }
        }

        public static void Refresh(IReadOnlyList<(string buildingId, string label, int current, int max)> rows)
        {
            if (s_root == null || !s_root.activeSelf)
            {
                return;
            }

            if (rows == null || rows.Count == 0)
            {
                if (s_title != null)
                {
                    s_title.text = "Siege durability";
                }

                if (s_body != null)
                {
                    s_body.text = "—";
                }

                RuntimeHudFillVisual.ApplyRatio(s_barFill, ref s_barBaseWidth, 0f);

                return;
            }

            (string buildingId, string label, int current, int max) primary = rows[0];
            if (s_title != null)
            {
                s_title.text = "Siege durability";
            }

            if (s_body != null)
            {
                var lines = new System.Text.StringBuilder();
                for (int i = 0; i < rows.Count; i++)
                {
                    if (i > 0)
                    {
                        lines.AppendLine();
                    }

                    lines.Append(CityRaidDurabilityHudRules.FormatDurabilityLine(rows[i].label, rows[i].current, rows[i].max));
                }

                s_body.text = lines.ToString();
            }

            float ratio = primary.max > 0 ? Mathf.Clamp01((float)primary.current / primary.max) : 0f;
            if (s_barFill != null)
            {
                RuntimeHudFillVisual.ApplyRatio(s_barFill, ref s_barBaseWidth, ratio);
                s_barFill.color = primary.current <= 0
                    ? new Color(0.75f, 0.15f, 0.15f, 1f)
                    : new Color(0.25f, 0.75f, 0.95f, 1f);
            }

            if (s_panelBg != null)
            {
                s_panelBg.color = primary.current <= 0
                    ? new Color(0.12f, 0.04f, 0.04f, 0.88f)
                    : new Color(0.05f, 0.08f, 0.12f, 0.88f);
            }
        }

        private static void EnsureHud()
        {
            if (s_root != null && s_canvas != null && s_barVisualVersion >= BarVisualVersion)
            {
                return;
            }

            if (s_canvas != null)
            {
                Object.Destroy(s_canvas.gameObject);
            }

            s_root = null;
            s_canvas = null;
            s_title = null;
            s_body = null;
            s_barFill = null;
            s_panelBg = null;
            s_barBaseWidth = 0f;
            s_barVisualVersion = BarVisualVersion;

            GameObject canvasGo = new GameObject("CityRaidDurabilityHudCanvas");
            s_canvas = canvasGo.AddComponent<Canvas>();
            s_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            s_canvas.overrideSorting = true;
            s_canvas.sortingOrder = 4500;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Object.DontDestroyOnLoad(canvasGo);

            s_root = new GameObject(RootName, typeof(RectTransform));
            s_root.transform.SetParent(s_canvas.transform, false);
            RectTransform rootRect = s_root.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0f, 0f);
            rootRect.anchorMax = new Vector2(0f, 0f);
            rootRect.pivot = new Vector2(0f, 0f);
            rootRect.anchoredPosition = new Vector2(16f, 16f);
            rootRect.sizeDelta = new Vector2(300f, 96f);

            GameObject panel = new GameObject("Panel", typeof(RectTransform));
            panel.transform.SetParent(s_root.transform, false);
            s_panelBg = panel.AddComponent<Image>();
            s_panelBg.color = new Color(0.05f, 0.08f, 0.12f, 0.88f);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            GameObject titleGo = new GameObject("Title", typeof(RectTransform));
            titleGo.transform.SetParent(panel.transform, false);
            s_title = titleGo.AddComponent<Text>();
            s_title.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            s_title.fontSize = 15;
            s_title.fontStyle = FontStyle.Bold;
            s_title.color = new Color(0.95f, 0.9f, 0.75f, 1f);
            s_title.alignment = TextAnchor.UpperLeft;
            RectTransform titleRect = titleGo.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0f, 1f);
            titleRect.anchoredPosition = new Vector2(10f, -8f);
            titleRect.sizeDelta = new Vector2(-20f, 22f);

            GameObject bodyGo = new GameObject("Body", typeof(RectTransform));
            bodyGo.transform.SetParent(panel.transform, false);
            s_body = bodyGo.AddComponent<Text>();
            s_body.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            s_body.fontSize = 14;
            s_body.color = Color.white;
            s_body.alignment = TextAnchor.UpperLeft;
            RectTransform bodyRect = bodyGo.GetComponent<RectTransform>();
            bodyRect.anchorMin = new Vector2(0f, 0f);
            bodyRect.anchorMax = new Vector2(1f, 1f);
            bodyRect.offsetMin = new Vector2(10f, 28f);
            bodyRect.offsetMax = new Vector2(-10f, -34f);

            s_barFill = CreateBar(panel.transform);
        }

        private static Image CreateBar(Transform parent)
        {
            GameObject row = new GameObject("Bar", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            RectTransform rowRect = row.GetComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0f, 0f);
            rowRect.anchorMax = new Vector2(1f, 0f);
            rowRect.pivot = new Vector2(0.5f, 0f);
            rowRect.anchoredPosition = new Vector2(0f, 8f);
            rowRect.sizeDelta = new Vector2(-20f, 14f);

            GameObject bg = new GameObject("Bg", typeof(RectTransform));
            bg.transform.SetParent(row.transform, false);
            Image bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0f, 0f, 0f, 0.55f);
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(row.transform, false);
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.25f, 0.75f, 0.95f, 1f);
            RuntimeHudFillVisual.ConfigureFillImage(fillImage);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillRect.sizeDelta = new Vector2(Mathf.Max(1f, rowRect.sizeDelta.x), 0f);
            return fillImage;
        }
    }
}
