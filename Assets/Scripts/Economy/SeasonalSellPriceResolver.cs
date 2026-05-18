using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Resolves NPC / UI sell unit prices with volatility + §10 seasonal table.</summary>
    public static class SeasonalSellPriceResolver
    {
        public static int GetUnitSellPrice(string itemId)
        {
            ItemDatabase.EnsureLoaded();
            int basePrice = ItemDatabase.GetSuggestedSellPrice(itemId);
            if (basePrice > 0)
            {
                return Apply(itemId, basePrice);
            }

            int buy = ItemDatabase.GetNpcBuyPrice(itemId);
            if (buy > 0)
            {
                return Apply(itemId, Mathf.Max(1, buy / 2));
            }

            return 1;
        }

        public static int Apply(string itemId, int basePrice)
        {
            if (basePrice <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return 0;
            }

            MarketSystem market = Object.FindFirstObjectByType<MarketSystem>(FindObjectsInactive.Include);
            if (market != null && GamePhaseManager.Current >= GamePhase.Phase3)
            {
                return Mathf.Max(0, Mathf.RoundToInt(market.GetSellPrice(itemId, basePrice)));
            }

            SeasonType season = SeasonalPriceRules.ResolveCurrentSeason();
            return SeasonalPriceRules.ApplyToBasePrice(itemId, basePrice, season);
        }
    }
}
