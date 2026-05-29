using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Testable rules for interaction hints (§P1-B).</summary>
    public static class InteractionHintUiRules
    {
        public const float DefaultMaxDistance = 4.5f;

        public static bool ShouldShowHint(bool hasCandidate, bool withinDistance, bool panelBlocksHints)
        {
            return hasCandidate && withinDistance && !panelBlocksHints;
        }

        public static bool IsWithinDistance(Vector3 playerPos, Vector3 targetPos, float maxDistance)
        {
            if (maxDistance <= 0f)
            {
                return true;
            }

            float dist = Vector3.Distance(playerPos, targetPos);
            return dist <= maxDistance;
        }

        public static string FormatHintLine(
            string interactKey,
            string actionLabel,
            InputKeyLabelBridge.InteractionInputDevice device,
            string npcTitle = null)
        {
            string keyLabel = InputKeyLabelBridge.GetInteractKeyLabel(interactKey, device);
            string body = string.IsNullOrWhiteSpace(actionLabel) ? "Interact" : actionLabel.Trim();
            if (!string.IsNullOrWhiteSpace(npcTitle))
            {
                return npcTitle.Trim() + "\n" + keyLabel + "  " + body;
            }

            return keyLabel + "  " + body;
        }

        public static Vector3 GetWorldAnchor(Vector3 targetPos, float bobPhase01)
        {
            float bob = Mathf.Sin(bobPhase01 * Mathf.PI * 2f) * InteractionHintLayoutRules.BobAmplitude;
            return targetPos + InteractionHintLayoutRules.WorldOffset + new Vector3(0f, bob, 0f);
        }
    }
}
