#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>§P3-A — Editor menu grants for craft manual tests.</summary>
    public static class P3AManualCraftTestEditorMenu
    {
        [MenuItem("FantasyMerchant/Debug/P3-A/Grant Craft Test Kit → Hero Bag [I] (Play Mode)", false, 2200)]
        private static void GrantCraftKit()
        {
            if (!Application.isPlaying)
            {
                EditorUtility.DisplayDialog(
                    "P3-A Craft Kit",
                    "Enter Play Mode first, then run this menu again.\nOr press Shift+C in-game.",
                    "OK");
                return;
            }

            EditorPlayCraftTestKitGrant.TryGrant();
        }

        [MenuItem("FantasyMerchant/Debug/P3-A/Grant Craft Test Kit → Hero Bag [I] (Play Mode)", true)]
        private static bool GrantCraftKitValidate() => Application.isPlaying;
    }
}
#endif
