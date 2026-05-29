using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Combat.BossRaid
{
    /// <summary>Creates lightweight HP/Stamina bars when scene HUD is missing (CityIndoor raid).</summary>
    public static class RaidCombatRuntimeHudFactory
    {
        private const string RootName = "RaidCombatRuntimeHud";

        private static GameObject s_root;
        private static Canvas s_canvas;
        private static Image s_hpFill;
        private static Image s_stFill;
        private static Text s_hpLabel;
        private static Text s_stLabel;
        private static float s_hpBarBaseWidth;
        private static float s_stBarBaseWidth;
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
                s_canvas.sortingOrder = 5000;
            }

            if (s_root != null)
            {
                s_root.SetActive(true);
                s_root.transform.SetAsLastSibling();
            }

            Refresh();
        }

        public static void Refresh()
        {
            if (s_root == null || !s_root.activeSelf)
            {
                return;
            }

            RaidCombatPlayerStatsAuthority.SyncRuntimeInstance();
            PlayerStats player = RaidCombatPlayerStatsAuthority.ResolveAuthoritative();
            if (player == null)
            {
                return;
            }

            float hpRatio = player.MaxHp > 0f ? Mathf.Clamp01(player.CurrentHp / player.MaxHp) : 0f;
            float stRatio = player.MaxStamina > 0f ? Mathf.Clamp01(player.CurrentStamina / player.MaxStamina) : 0f;
            RuntimeHudFillVisual.ApplyRatio(s_hpFill, ref s_hpBarBaseWidth, hpRatio);
            RuntimeHudFillVisual.ApplyRatio(s_stFill, ref s_stBarBaseWidth, stRatio);

            if (s_hpLabel != null)
            {
                s_hpLabel.text = $"HP {Mathf.CeilToInt(player.CurrentHp)}/{Mathf.CeilToInt(player.MaxHp)}";
            }

            if (s_stLabel != null)
            {
                s_stLabel.text = $"STA {Mathf.CeilToInt(player.CurrentStamina)}/{Mathf.CeilToInt(player.MaxStamina)}";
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
            s_hpFill = null;
            s_stFill = null;
            s_hpLabel = null;
            s_stLabel = null;
            s_hpBarBaseWidth = 0f;
            s_stBarBaseWidth = 0f;
            s_barVisualVersion = BarVisualVersion;

            GameObject canvasGo = new GameObject("RaidCombatHudCanvas");
            s_canvas = canvasGo.AddComponent<Canvas>();
            s_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            s_canvas.overrideSorting = true;
            s_canvas.sortingOrder = 5000;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            Object.DontDestroyOnLoad(canvasGo);

            s_root = new GameObject(RootName, typeof(RectTransform));
            s_root.transform.SetParent(s_canvas.transform, false);
            RectTransform rootRect = s_root.GetComponent<RectTransform>();
            rootRect.anchorMin = new Vector2(0f, 1f);
            rootRect.anchorMax = new Vector2(0f, 1f);
            rootRect.pivot = new Vector2(0f, 1f);
            rootRect.anchoredPosition = new Vector2(16f, -80f);
            rootRect.sizeDelta = new Vector2(260f, 80f);

            s_hpFill = CreateBar(s_root.transform, "HpBar", new Vector2(0f, -8f), new Color(0.85f, 0.2f, 0.2f, 1f), out s_hpLabel);
            s_stFill = CreateBar(s_root.transform, "StaBar", new Vector2(0f, -38f), new Color(0.25f, 0.75f, 0.35f, 1f), out s_stLabel);
        }

        private static Image CreateBar(Transform parent, string name, Vector2 pos, Color fillColor, out Text label)
        {
            GameObject row = new GameObject(name, typeof(RectTransform));
            row.transform.SetParent(parent, false);
            RectTransform rowRect = row.GetComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(0f, 1f);
            rowRect.pivot = new Vector2(0f, 1f);
            rowRect.anchoredPosition = pos;
            rowRect.sizeDelta = new Vector2(200f, 22f);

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
            fillImage.color = fillColor;
            RuntimeHudFillVisual.ConfigureFillImage(fillImage);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0f, 1f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            fillRect.sizeDelta = new Vector2(rowRect.sizeDelta.x, 0f);

            GameObject labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(row.transform, false);
            label = labelGo.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 14;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleLeft;
            RectTransform labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(6f, 0f);
            labelRect.offsetMax = Vector2.zero;

            return fillImage;
        }

    }
}
