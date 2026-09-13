#if UNITY_EDITOR
using FantasyMerchant.Core;
using FantasyMerchant.Tools;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>Manual §P1-C — force save/load error UX in Play Mode (Editor only).</summary>
    public static class ErrorUxManualTestEditorMenu
    {
        private const string SaveKey = "FantasyMerchant.SaveFile";

        [MenuItem("FantasyMerchant/Debug/P1-C/Force Next Save To Fail (Play Mode)", false, 2000)]
        private static void ForceNextSaveFail()
        {
            if (!Application.isPlaying)
            {
                EditorUtility.DisplayDialog(
                    "P1-C Save Fail Test",
                    "Enter Play Mode first, then run this menu again.\nThen Esc → Save & Quit.",
                    "OK");
                return;
            }

            SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Force Next Save To Fail (Play Mode)", true)]
        private static bool ForceNextSaveFailValidate()
        {
            return Application.isPlaying;
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Corrupt Save File (Stop Play First)", false, 2001)]
        private static void CorruptSaveFile()
        {
            if (Application.isPlaying)
            {
                EditorUtility.DisplayDialog(
                    "P1-C Load Fail Test",
                    "Stop Play Mode first, then run this menu again.\nThen press Play — expect the Load Failed modal.",
                    "OK");
                return;
            }

            PlayerPrefs.SetString(
                SaveKey,
                "{\"version\":2,\"dataJson\":\"{}\",\"signature\":\"bad\"}");
            PlayerPrefs.Save();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Delete Save File", false, 2002)]
        private static void DeleteSaveFile()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                PlayerPrefs.DeleteKey(SaveKey);
                PlayerPrefs.Save();
            }

            SaveSystemSavePayloadParseRules.DeleteStoredSave();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Add Gold +10,000 (Play Mode)", false, 2100)]
        private static void GrantGold()
        {
            if (!EnsurePlaying("Add Gold"))
            {
                return;
            }

            P1CManualTestGrantBridge.TryGrantGold();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Set Gold Low — 10G (Play Mode)", false, 2101)]
        private static void SetGoldLow()
        {
            if (!EnsurePlaying("Set Gold Low"))
            {
                return;
            }

            P1CManualTestGrantBridge.TrySetLowGold();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Fill Hero Bag (I) (Play Mode)", false, 2102)]
        private static void FillHeroBag()
        {
            if (!EnsurePlaying("Fill Hero Bag"))
            {
                return;
            }

            P1CManualTestGrantBridge.TryFillHeroBag();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Add Food To Hero Bag (I) (Play Mode)", false, 2103)]
        private static void GrantFood()
        {
            if (!EnsurePlaying("Add Food"))
            {
                return;
            }

            P1CManualTestGrantBridge.TryGrantFoodToHeroBag();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Drain Stamina To 0 (Play Mode)", false, 2104)]
        private static void DrainStamina()
        {
            if (!EnsurePlaying("Drain Stamina"))
            {
                return;
            }

            P1CManualTestGrantBridge.TryDrainStaminaForErrorTest();
        }

        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Add Gold +10,000 (Play Mode)", true)]
        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Set Gold Low — 10G (Play Mode)", true)]
        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Fill Hero Bag (I) (Play Mode)", true)]
        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Add Food To Hero Bag (I) (Play Mode)", true)]
        [MenuItem("FantasyMerchant/Debug/P1-C/Grants/Drain Stamina To 0 (Play Mode)", true)]
        private static bool GrantMenusValidate()
        {
            return Application.isPlaying;
        }

        private static bool EnsurePlaying(string actionLabel)
        {
            if (Application.isPlaying)
            {
                return true;
            }

            EditorUtility.DisplayDialog(
                "P1-C " + actionLabel,
                "Enter Play Mode first, then run this menu again.",
                "OK");
            return false;
        }
    }
}
#endif
