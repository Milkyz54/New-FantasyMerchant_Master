using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>BossHeart row on Zincrae gift UI when friendship is full (§HS11).</summary>
    public static class ZincraeGiftUiBossHeartRowBridge
    {
        public static void TryAppendBossHeartRow(
            RectTransform listContent,
            List<GameObject> rows,
            Font font,
            UnityEngine.Events.UnityAction onAfterRoll)
        {
            if (listContent == null || rows == null || font == null)
            {
                return;
            }

            ZincraeFriendshipSystem friendship = ZincraeFriendshipSystem.Instance;
            if (friendship == null || !friendship.ZincraeFriendshipFull)
            {
                return;
            }

            int rollsLeft = ZincraeBossHeartVisitRollBridge.RollsRemainingThisVisit;
            string label = rollsLeft > 0
                ? "Use BossHeart (30% hero, " + rollsLeft + " rolls left)"
                : "Use BossHeart (no rolls left this visit)";

            GameObject row = CreateButton(
                listContent,
                font,
                label,
                Vector2.zero,
                () =>
                {
                    if (!ZincraeBossHeartUseBridge.TryUseBossHeart(out string msg)
                        && !string.IsNullOrWhiteSpace(msg))
                    {
                        ZincraeDialogController.ShowFeedbackLine(msg);
                    }

                    onAfterRoll?.Invoke();
                });
            rows.Add(row);
        }

        private static GameObject CreateButton(
            Transform parent,
            Font font,
            string label,
            Vector2 pos,
            UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(300f, 36f);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.55f, 0.2f, 0.35f, 1f);
            Button btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            Text t = textGo.AddComponent<Text>();
            t.font = font;
            t.fontSize = 14;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = Color.white;
            t.text = label;
            t.raycastTarget = false;

            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = 36f;
            le.preferredHeight = 36f;
            return go;
        }
    }
}
