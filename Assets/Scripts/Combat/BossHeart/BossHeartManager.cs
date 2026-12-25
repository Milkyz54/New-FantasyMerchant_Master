using FantasyMerchant.Economy;
using FantasyMerchant.Core;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.BossHeart
{
    public class BossHeartManager : MonoBehaviour
    {
        [SerializeField] private BossHeartTableLoader tableLoader;
        [SerializeField] private BossHeartDropCalculator dropCalculator;
        [SerializeField] private bool guaranteeFirstHeartDrop = true;
        [SerializeField] private int firstHeartPowerBoostPercent = 30;
        [SerializeField] private ParticleSystem firstHeartBurstVfx;

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly Dictionary<string, int> pityByBossId = new Dictionary<string, int>();
        private bool firstHeartGranted;
        private int firstHeartBoostAppliedPercent;

        public bool FirstHeartGranted => firstHeartGranted;
        public int FirstHeartBoostAppliedPercent => firstHeartBoostAppliedPercent;

        public int GetPity(string bossId)
        {
            return !string.IsNullOrWhiteSpace(bossId) && pityByBossId.TryGetValue(bossId, out int p) ? p : 0;
        }

        /// <summary>V9 §26 H4 — pity per boss, first-heart flag and the applied first-heart boost (for the save file).</summary>
        public void CaptureState(out string[] pityBossIds, out int[] pityCounts, out bool firstGranted, out int boostPercent)
        {
            pityBossIds = new string[pityByBossId.Count];
            pityCounts = new int[pityByBossId.Count];
            int i = 0;
            foreach (KeyValuePair<string, int> kv in pityByBossId)
            {
                pityBossIds[i] = kv.Key;
                pityCounts[i] = kv.Value;
                i++;
            }

            firstGranted = firstHeartGranted;
            boostPercent = firstHeartBoostAppliedPercent;
        }

        /// <summary>
        /// V9 §26 H4 — restore from save. The first-heart guarantee and +30% boost are never granted twice:
        /// the flag comes back, and a boost that was applied is re-applied (idempotent: PlayerStats SETS the multiplier).
        /// </summary>
        public void RestoreState(string[] pityBossIds, int[] pityCounts, bool firstGranted, int boostPercent, PlayerStats player)
        {
            pityByBossId.Clear();
            if (pityBossIds != null && pityCounts != null)
            {
                int n = Mathf.Min(pityBossIds.Length, pityCounts.Length);
                for (int i = 0; i < n; i++)
                {
                    if (!string.IsNullOrWhiteSpace(pityBossIds[i]) && pityCounts[i] > 0)
                    {
                        pityByBossId[pityBossIds[i].Trim()] = pityCounts[i];
                    }
                }
            }

            firstHeartGranted = firstGranted;
            firstHeartBoostAppliedPercent = Mathf.Max(0, boostPercent);
            if (firstHeartBoostAppliedPercent > 0 && player != null)
            {
                player.ApplyBossHeartPowerBoostPercent(firstHeartBoostAppliedPercent);
            }
        }

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            EnsureDropDependencies();
            tableLoader?.Initialize();
        }

        /// <summary>
        /// V9 round 6 (step 0 #6) — GameBootstrapper creates this manager at runtime (EnsureComponent) with no
        /// tableLoader/dropCalculator, which made every TryRollAndGrant return false (no heart could ever drop).
        /// Fallback for missing scene references: add both on this GameObject (defaults = BossHeartDropTable.csv, cap 95%).
        /// Serialized references set in a scene are kept.
        /// </summary>
        private void EnsureDropDependencies()
        {
            if (tableLoader == null)
            {
                tableLoader = GetComponent<BossHeartTableLoader>();
                if (tableLoader == null)
                {
                    tableLoader = gameObject.AddComponent<BossHeartTableLoader>();
                }
            }

            if (dropCalculator == null)
            {
                dropCalculator = GetComponent<BossHeartDropCalculator>();
                if (dropCalculator == null)
                {
                    dropCalculator = gameObject.AddComponent<BossHeartDropCalculator>();
                }
            }
        }

        public bool TryRollAndGrant(string bossId, DropContext context, string sourceTag)
        {
            if (inventory == null || dropCalculator == null || tableLoader == null)
            {
                return false;
            }

            if (!tableLoader.TryGet(bossId, out BossHeartData data))
            {
                return false;
            }

            bool pityEnabled = GamePhaseManager.Current >= GamePhase.Phase2;
            int pity = pityEnabled && pityByBossId.TryGetValue(bossId, out int pityCount) ? pityCount : 0;
            float finalRate = dropCalculator.ComputeFinalRate(data.BaseDropRate, pity, context);
            bool dropped = (guaranteeFirstHeartDrop && !firstHeartGranted) || dropCalculator.Roll(finalRate);
            if (dropped)
            {
                // [I] opens the hero bag; the injected inventory is the legacy one, so granting
                // there left the heart nowhere the player could see it.
                FantasyMerchant.Inventory.BossHeartHeroBagGrantBridge.TryGrantToActiveHeroBag(
                    data.HeartId, 1, inventory);
                pityByBossId[bossId] = 0;
                HeartJoy.Begin(data.HeartId, context?.FellAt);
                if (!firstHeartGranted)
                {
                    firstHeartGranted = true;
                    ApplyFirstHeartPowerBoost(context);
                    if (firstHeartBurstVfx != null)
                    {
                        firstHeartBurstVfx.Play();
                    }

                    UIManager.Instance?.ShowCelebration(
                        "First Boss Heart",
                        $"Power spikes by +{Mathf.Max(0, firstHeartPowerBoostPercent)}% - Legendary burst!");
                }
                else
                {
                    UIManager.Instance?.ShowGlobalStatus($"Boss Heart acquired: {ItemDatabase.GetItemDisplayName(data.HeartId)}");
                }

                return true;
            }

            if (pityEnabled)
            {
                pityByBossId[bossId] = pity + 1;
            }
            return false;
        }

        private void ApplyFirstHeartPowerBoost(DropContext context)
        {
            PlayerStats player = context != null ? context.PlayerProxy : null;
            if (player == null)
            {
                return;
            }

            player.ApplyBossHeartPowerBoostPercent(firstHeartPowerBoostPercent);
            firstHeartBoostAppliedPercent = Mathf.Max(0, firstHeartPowerBoostPercent);
            UIManager.Instance?.ShowGlobalStatus($"Attack boosted to {player.Attack:0.##} after first Boss Heart.");
        }

        public void RecordBossHeartSink(string source, int goldValue)
        {
            if (ledger == null || goldValue <= 0)
            {
                return;
            }
            ledger.RecordIncome(source, goldValue);
        }
    }
}
