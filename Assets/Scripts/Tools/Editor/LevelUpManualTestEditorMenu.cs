#if UNITY_EDITOR
using System;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.Tools.Editor
{
    /// <summary>
    /// Manual §LEVELUP-1226 (Editor, Play Mode only). Shows the light, the tune and the message of the next level; by hand that is a
    /// dozen monsters or days of trade for one look. No level, experience or save is changed.
    /// </summary>
    public static class LevelUpManualTestEditorMenu
    {
        private const string Menu = "FantasyMerchant/Debug/LEVELUP-1/";

        /// <summary>The light hears of levels from the game's own systems. Here it is told straight, so that nothing has to go up.</summary>
        public static MethodInfo Teller => typeof(LevelUpShow).GetMethod("Tell", BindingFlags.Instance | BindingFlags.NonPublic);

        [MenuItem(Menu + "Show A Hero Level (Nothing Changes)", false, 2500)]
        private static void OfTheHero() => Show(LevelKind.Hero);

        [MenuItem(Menu + "Show A Merchant Level (Nothing Changes)", false, 2501)]
        private static void OfTheMerchant() => Show(LevelKind.Merchant);

        [MenuItem(Menu + "Show A Farming Level (Nothing Changes)", false, 2502)]
        private static void OfFarming() => Show(LevelKind.Farming);

        [MenuItem(Menu + "Show A Fishing Level (Nothing Changes)", false, 2503)]
        private static void OfFishing() => Show(LevelKind.Fishing);

        private static void Show(LevelKind kind)
        {
            LevelUpShow light = Application.isPlaying ? UnityEngine.Object.FindFirstObjectByType<LevelUpShow>() : null;
            if (light == null || HeroUnlockStateSystem.Instance == null || HeroProgressionSystem.Instance == null
                || MerchantProgressionSystem.Instance == null || SkillProgressionSystem.Instance == null)
            {
                EditorUtility.DisplayDialog("LEVELUP-1", "Enter Play Mode and start the game first, then run this menu again.", "OK");
                return;
            }

            string who = HeroUnlockStateSystem.Instance.ActiveHeroId;
            (int now, int most) = kind switch
            {
                LevelKind.Hero => (HeroProgressionSystem.Instance.GetLevel(who), HeroProgressionDataCatalog.HeroProgression.maxLevel),
                LevelKind.Merchant => (MerchantProgressionSystem.Instance.GetLevel(), MerchantProgressionRules.GetMaxLevel()),
                LevelKind.Farming => (SkillProgressionSystem.Instance.GetFarmingLevel(who), SkillProgressionRules.GetMaxLevel(SkillTrack.Farming)),
                _ => (SkillProgressionSystem.Instance.GetFishingLevel(who), SkillProgressionRules.GetMaxLevel(SkillTrack.Fishing)),
            };
            int next = Mathf.Min(now + 1, most);
            string name = Array.Find(HeroProgressionDataCatalog.HeroRoster.heroes, hero => hero.id == who)?.name;
            string message = kind switch
            {
                LevelKind.Hero => HeroLevelUpToastUiRules.FormatHeroLevelUp(name, next),
                LevelKind.Merchant => HeroLevelUpToastUiRules.FormatMerchantLevelUp(next),
                LevelKind.Farming => HeroLevelUpToastUiRules.FormatFarmingSkillLevelUp(next),
                _ => HeroLevelUpToastUiRules.FormatFishingSkillLevelUp(next),
            };

            Teller.Invoke(light, new object[] { kind, next, most, who });
            ToastQueueManager.Enqueue(ToastQueuePriority.P2_Medium, message, ToastQueuePlacement.TopCenter, ToastQueueStyle.LevelUp, HeroLevelUpToastUiRules.ToastDurationSeconds);
            Debug.Log("[LEVELUP-1] " + message + " - only shown, the level stays " + now + ".");
        }
    }
}
#endif
