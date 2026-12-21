using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;

namespace FantasyMerchant.UI
{
    /// <summary>Repair tab hint copy — gold cost by upgrade tier (§WC-C).</summary>
    public static class NpcCraftWorkstationRepairDetailUxBridge
    {
        public static string BuildRepairHint(
            string itemId,
            int upgradeTier,
            int current,
            int max,
            int damagePct,
            bool canRepair)
        {
            if (!canRepair || damagePct <= 0)
            {
                return "No repair needed — durability full.";
            }

            if (DurabilityRepairV12Rules.UsesSchemaV2())
            {
                int goldCost = DurabilityRepairV12Rules.GetRepairGoldCost(itemId, upgradeTier);
                if (goldCost <= 0)
                {
                    return "No repair needed.";
                }

                bool isTool = EquipmentDurabilityRules.TryGetFarmTool(itemId, out _);
                return "Repair cost: " + goldCost + " G (gold only)\n"
                    + (isTool ? string.Empty : "Item upgrade level: +" + upgradeTier + "\n")
                    + "Wear: " + damagePct + "% · restores " + current + "/" + max
                    + " -> " + max + "/" + max;
            }

            if (EquipmentDurabilityRules.TryGetRepairTier(damagePct, out DurabilityRepairTierJson costTier)
                && costTier != null)
            {
                return "Cost: " + costTier.gold + " G · Iron " + costTier.ironOre
                    + " · Stone " + costTier.stoneOre + "\n"
                    + "Upgrade level: +" + upgradeTier;
            }

            return "Cannot repair this item.";
        }
    }
}
