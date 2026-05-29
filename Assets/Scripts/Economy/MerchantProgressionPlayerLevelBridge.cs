using System.Reflection;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Syncs merchant level into <see cref="PlayerStats"/> without editing frozen stats core.</summary>
    public static class MerchantProgressionPlayerLevelBridge
    {
        private static readonly FieldInfo LevelField = typeof(PlayerStats).GetField(
            "level",
            BindingFlags.Instance | BindingFlags.NonPublic);

        public static void SyncPlayerStatsLevel(int merchantLevel)
        {
            PlayerStats stats = PlayerStats.Instance;
            if (stats == null || LevelField == null)
            {
                return;
            }

            int clamped = Mathf.Clamp(merchantLevel, 1, MerchantProgressionRules.GetMaxLevel());
            LevelField.SetValue(stats, clamped);
        }
    }
}
