using FantasyMerchant.Combat.Dungeon;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Player
{
    /// <summary>
    /// Applies <see cref="HeroAttackStaminaBalanceRules.RecommendedAttackStaminaCost"/> to the hero after
    /// every scene load. Re-applied per scene rather than once at startup because the player is rebuilt
    /// by the bootstrap when scenes change, and each scene carries the legacy cost in its own file.
    /// Mirrors <see cref="PlayerStatsVitalsRuntimeBootstrap"/>, which does the same for legacy vitals.
    /// </summary>
    public static class PlayerAttackStaminaBalanceBridge
    {
        private static bool hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!hooked)
            {
                SceneManager.sceneLoaded += (_, __) => ApplyRecommendedIfLegacy();
                hooked = true;
            }

            ApplyRecommendedIfLegacy();
        }

        public static void ApplyRecommendedIfLegacy()
        {
            float recommended = HeroAttackStaminaBalanceRules.RecommendedAttackStaminaCost;

            PlayerCombat combat = Object.FindFirstObjectByType<PlayerCombat>(FindObjectsInactive.Include);
            if (combat != null
                && HeroAttackStaminaBalanceRules.ShouldApplyRecommended(combat.AttackStaminaCost))
            {
                combat.SetAttackStaminaCostForBalance(recommended);
            }

            PlayerController controller = Object.FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (controller != null
                && HeroAttackStaminaBalanceRules.ShouldApplyRecommended(controller.AttackStaminaCost))
            {
                controller.SetAttackStaminaCostForBalance(recommended);
            }
        }
    }
}
