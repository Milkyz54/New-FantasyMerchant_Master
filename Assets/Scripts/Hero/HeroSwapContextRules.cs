using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Hero
{
    /// <summary>Scene/combat gates for active-hero swap (HS3).</summary>
    public static class HeroSwapContextRules
    {
        public const string DungeonSceneName = "Dungeon";

        /// <summary>EditMode tests can override dungeon/combat detection.</summary>
        public static System.Func<bool> OverrideIsInDungeonForTests;
        public static System.Func<bool> OverrideIsInCombatForTests;

        private const float CombatProximityRadius = 2.5f;

        public static bool IsInDungeonScene()
        {
            if (OverrideIsInDungeonForTests != null)
            {
                return OverrideIsInDungeonForTests();
            }

            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                && string.Equals(active.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>On Nightpaw's wagon nobody changes places (owner, 1 January 2027).</summary>
        public static bool IsRiding() => FantasyMerchant.UI.FarlightScene.Riding;

        public static bool IsInCombat()
        {
            if (OverrideIsInCombatForTests != null)
            {
                return OverrideIsInCombatForTests();
            }

            PlayerStats player = PlayerStats.Instance;
            if (player == null)
            {
                return false;
            }

            Vector3 playerPos = player.transform.position;
            SimpleEnemy[] enemies = Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None);
            for (int i = 0; i < enemies.Length; i++)
            {
                SimpleEnemy enemy = enemies[i];
                if (enemy == null || enemy.RemainingHp <= 0f)
                {
                    continue;
                }

                float dist = Vector3.Distance(playerPos, enemy.transform.position);
                if (dist <= CombatProximityRadius)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
