using FantasyMerchant.Combat;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Keeps the hero's attack and defense when changing scenes.
    /// Every scene holds its own <see cref="PlayerStats"/> that starts at the bare values, while worn gear,
    /// the first Boss Heart and the Kappa blessing were each added once to the hero standing in the scene
    /// where they were earned. <see cref="PlayerVitalsScenePersistBridge"/> does the same job for HP/stamina.
    /// </summary>
    public static class PlayerPowerScenePersistBridge
    {
        private static PlayerStats poweredHero;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            // The first hero of a session is given its gear by the save that loads next.
            poweredHero = PlayerStats.Instance;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            CarryOverToCurrentHero();
        }

        /// <summary>Gives a hero that has just appeared what the previous one had. Does nothing twice.</summary>
        public static void CarryOverToCurrentHero()
        {
            PlayerStats hero = PlayerStats.Instance;
            if (hero == null || ReferenceEquals(hero, poweredHero))
            {
                return;
            }

            poweredHero = hero;

            EquipmentSystem gear = EquipmentSystem.Instance;
            if (gear != null)
            {
                AddBaseBonus(gear, gear.EquippedWeaponId, hero);
                AddBaseBonus(gear, gear.EquippedArmorId, hero);
                EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
            }

            BossHeartManager hearts = Object.FindFirstObjectByType<BossHeartManager>(FindObjectsInactive.Include);
            if (hearts != null && hearts.FirstHeartBoostAppliedPercent > 0)
            {
                hero.ApplyBossHeartPowerBoostPercent(hearts.FirstHeartBoostAppliedPercent);
            }

            if (KappaBuffSystem.Instance != null)
            {
                KappaBuffSystem.Instance.ReapplyWhileRunning();
            }
        }

        private static void AddBaseBonus(EquipmentSystem gear, string itemId, PlayerStats hero)
        {
            if (!string.IsNullOrWhiteSpace(itemId) && gear.TryGetBonuses(itemId, out int attack, out int defense))
            {
                hero.ApplyEquipmentBonus(attack, defense);
            }
        }

        /// <summary>EditMode tests.</summary>
        public static void SetPoweredHeroForTests(PlayerStats hero)
        {
            poweredHero = hero;
        }
    }
}
