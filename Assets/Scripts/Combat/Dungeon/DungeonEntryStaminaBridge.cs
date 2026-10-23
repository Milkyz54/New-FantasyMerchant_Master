using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// §A1 — charges the dungeon entry cost at the gate. Single entry point by design: the gate is the
    /// only place in the project that loads the Dungeon scene, so this is the only hook needed.
    /// The cost is read from the existing StaminaCost.csv row and falls back to
    /// <see cref="DungeonEntryStaminaRules.DefaultEntryCost"/> when the table component is missing or has
    /// not been initialised, so the gate never silently turns itself off.
    /// </summary>
    public static class DungeonEntryStaminaBridge
    {
        /// <summary>
        /// Returns false when the hero is too tired, in which case the gate must not load the scene.
        /// Missing PlayerStats returns true: a broken scene should not lock the player out of content.
        /// </summary>
        public static bool TrySpendForEntry()
        {
            PlayerStats stats = PlayerStats.Instance
                ?? Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (stats == null)
            {
                return true;
            }

            float cost = DungeonEntryStaminaRules.ResolveEntryCost(ResolveTableCost());
            if (!DungeonEntryStaminaRules.CanAfford(stats.CurrentStamina, cost))
            {
                UIManager.Instance?.ShowPrompt(
                    $"Too tired to go down ({Mathf.FloorToInt(stats.CurrentStamina)}/{Mathf.CeilToInt(cost)} stamina) — sleep first");
                return false;
            }

            stats.SpendStamina(cost);
            return true;
        }

        private static float ResolveTableCost()
        {
            StaminaCostTable table = Object.FindFirstObjectByType<StaminaCostTable>(FindObjectsInactive.Include);
            return table != null ? table.GetCost(DungeonEntryStaminaRules.DungeonAction) : 0f;
        }
    }
}
