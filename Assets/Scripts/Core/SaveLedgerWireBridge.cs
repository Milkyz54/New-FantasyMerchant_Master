using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Core
{
    /// <summary>
    /// Ensures <see cref="SaveSystem"/> captures gold from the live <see cref="LedgerSystem"/> before Save &amp; Quit.
    /// Does not modify frozen <see cref="SaveSystem"/> / <see cref="LedgerSystem"/> logic.
    /// </summary>
    public static class SaveLedgerWireBridge
    {
        public static void EnsureSaveSystemWired(SaveSystem save)
        {
            if (save == null)
            {
                return;
            }

            LedgerSystem ledger = LedgerSystem.Instance ??
                Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);
            HeroRosterSystem roster =
                Object.FindFirstObjectByType<HeroRosterSystem>(FindObjectsInactive.Include);
            PlayerStats playerStats = Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);

            if (ledger == null)
            {
                Debug.LogWarning("[SaveLedgerWireBridge] LedgerSystem missing — save may write gold=0.");
                return;
            }

            save.Initialize(ledger, roster, playerStats);
        }
    }
}
