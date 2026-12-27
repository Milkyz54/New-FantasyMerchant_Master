using UnityEngine;

namespace FantasyMerchant.Player
{
    /// <summary>Snapshot for carrying HP/STA across scene loads (HS4).</summary>
    public struct PlayerVitalsPersistSnapshot
    {
        public bool valid;
        public float currentHp;
        public float currentStamina;
        public float maxHp;
        public float maxStamina;
    }

    public static class PlayerVitalsScenePersistRules
    {
        public static PlayerVitalsPersistSnapshot Capture(PlayerStats stats)
        {
            if (stats == null)
            {
                return default;
            }

            return new PlayerVitalsPersistSnapshot
            {
                valid = true,
                currentHp = stats.CurrentHp,
                currentStamina = stats.CurrentStamina,
                maxHp = stats.MaxHp,
                maxStamina = stats.PlainMaxStamina
            };
        }

        public static bool HasRestorableSnapshot(PlayerVitalsPersistSnapshot snapshot)
        {
            return snapshot.valid && snapshot.maxHp > 0f && snapshot.maxStamina > 0f;
        }
    }
}
