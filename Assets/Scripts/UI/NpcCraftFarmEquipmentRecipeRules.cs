using System;

namespace FantasyMerchant.UI
{
    public static class NpcCraftFarmEquipmentRecipeRules
    {
        public static bool IsFarmEquipmentRecipeId(string recipeId)
        {
            if (string.IsNullOrWhiteSpace(recipeId))
            {
                return false;
            }

            return recipeId.Trim().StartsWith("FE-", StringComparison.OrdinalIgnoreCase);
        }
    }
}
