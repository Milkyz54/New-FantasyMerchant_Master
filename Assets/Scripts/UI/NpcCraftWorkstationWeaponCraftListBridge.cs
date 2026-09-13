using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;

namespace FantasyMerchant.UI
{
    /// <summary>Populates Gear tab with WeaponCraft_ByHero recipes (§WC-A).</summary>
    public static class NpcCraftWorkstationWeaponCraftListBridge
    {
        public static int AppendGearRecipeRows(Action<string, string> addListRow)
        {
            if (addListRow == null)
            {
                return 0;
            }

            WeaponCraftByHeroCatalog.EnsureLoaded();
            string heroId = NpcCraftWorkstationGearHeroFilterBridge.ResolveActiveHeroId();
            var ids = WeaponCraftByHeroCatalog.GetRecipeIds();
            int added = 0;
            for (int i = 0; i < ids.Count; i++)
            {
                string recipeId = ids[i];
                if (!WeaponCraftByHeroCatalog.TryGetRecipe(recipeId, out WeaponCraftByHeroRecipeJson recipe)
                    || recipe == null)
                {
                    continue;
                }

                string outId = recipe.outputItemId?.Trim() ?? recipeId;
                if (!NpcCraftWorkstationGearHeroFilterBridge.ShouldShowCraftOutput(outId, heroId))
                {
                    continue;
                }

                string label = ItemDatabase.GetItemDisplayName(outId);
                addListRow(recipeId, label);
                added++;
            }

            return added;
        }
    }
}
