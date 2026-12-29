using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Sounds;
using UnityEngine;

namespace FantasyMerchant.UI
{
    internal static class NightSupplies
    {
        internal static string Hint(string item)=>item switch
        {
            "RichLoam"=>"Stand on a planted plot and double-click. Next harvest +1.",
            "BottledRain"=>"Double-click on the farm to water all growing plots.",
            "NightbellSeed"=>"3 d   /   x2",
            "MidnightDumplings"=>"+50 STA",
            "LanternCake"=>"+50 HP",
            "DewTonic"=>"+60 STA",
            "IronskinDraught"=>"DEF +10%   /   10 min",
            "Whetstone"=>"ATK +6%   /   10 min",
            _=>null
        };

        internal static bool TryUse(string hero,string item)
        {
            if(item!="Whetstone" && item!="RichLoam" && item!="BottledRain") return false;
            if(string.IsNullOrEmpty(hero) || hero!=FarmPlotHeroBagBridge.ResolveActiveHeroId()) return false;
            var actor=HouseInteriorActivePlayerResolver.Resolve();
            if(!actor) return false;
            if(item=="Whetstone")
            {
                if(!FoodBuffRuntimeBridge.HasBuffData(item) || !FarmPlotHeroBagBridge.TryRemoveItem(item,1)) return false;
                FoodBuffRuntimeBridge.ApplyFoodBuffs(item);
                SoundHost.Noise("keepsake_5");
                return true;
            }
            var plots=Object.FindObjectsByType<WorldFarmTile>(FindObjectsSortMode.None);
            bool rain=item=="BottledRain",used=false;
            foreach(var plot in plots)
            {
                if(plot.gameObject.scene!=UnityEngine.SceneManagement.SceneManager.GetActiveScene()) continue;
                if(rain ? !plot.NeedsRain : !plot.CanFeed(actor.transform.position)) continue;
                if(!used && !FarmPlotHeroBagBridge.TryRemoveItem(item,1)) return false;
                used=true;
                if(rain) plot.ApplyWatered();
                else { plot.Feed(); break; }
            }
            if(used) SoundHost.Noise(rain?"keepsake_3":"keepsake_0");
            else UIManager.Instance?.ShowPrompt(Hint(item));
            return used;
        }
    }
}

namespace FantasyMerchant.Farm
{
    public sealed partial class WorldFarmTile
    {
        internal bool NeedsRain=>ActiveWateringRules.CanWater(state) && (!wateredForGrowthToday || isWilted);
        internal bool CanFeed(Vector3 position)=>ActiveWateringRules.CanWater(state) &&
            WorldFarmTileRules.CellOf(transform.position)==WorldFarmTileRules.CellOf(position) &&
            CropCatalog.TryGetBySeedItemId(plantedSeedItemId,out var crop) && harvestYieldCount==crop.YieldCount;
        // The existing per-plot snapshot stores this count and resets it at harvest.
        internal void Feed()=>harvestYieldCount++;
    }
}
