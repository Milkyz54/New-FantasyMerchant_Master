using FantasyMerchant.Economy;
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

        private ILedgerSystem ledger;
        private IInventorySystem inventory;
        private readonly Dictionary<string, int> pityByBossId = new Dictionary<string, int>();
        private bool firstHeartGranted;

        public void Initialize(ILedgerSystem ledgerSystem, IInventorySystem inventorySystem)
        {
            ledger = ledgerSystem;
            inventory = inventorySystem;
            tableLoader?.Initialize();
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

            int pity = pityByBossId.TryGetValue(bossId, out int pityCount) ? pityCount : 0;
            float finalRate = dropCalculator.ComputeFinalRate(data.BaseDropRate, pity, context);
            bool dropped = (guaranteeFirstHeartDrop && !firstHeartGranted) || dropCalculator.Roll(finalRate);
            if (dropped)
            {
                inventory.AddItem(data.HeartId, 1);
                pityByBossId[bossId] = 0;
                if (!firstHeartGranted)
                {
                    firstHeartGranted = true;
                    UIManager.Instance?.ShowCelebration(
                        "First Boss Heart",
                        $"Power spikes by +{Mathf.Max(0, firstHeartPowerBoostPercent)}%");
                }
                else
                {
                    UIManager.Instance?.ShowGlobalStatus($"Boss Heart acquired: {data.HeartId}");
                }

                return true;
            }

            pityByBossId[bossId] = pity + 1;
            return false;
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
