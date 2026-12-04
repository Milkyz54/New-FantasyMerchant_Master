using System.Collections.Generic;
using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// V9 §9.2-BAL1 — say out loud when the city is rioting.
    ///
    /// <para>A Riot score sets <c>blockProduction</c>, which zeroes every building's passive income at
    /// once. Nothing on any screen said so: the dashboard showed <c>Income today</c> standing still and
    /// the player had no way to tell that from simply owning nothing profitable. The §9.2 playtest lost
    /// a whole round to exactly that - a single animal pen had dragged the average into Riot, and the
    /// income was reported as a formula bug rather than as the city refusing to work.</para>
    ///
    /// <para>The condition is read from <see cref="CityScoreManager.BlocksProduction"/> rather than
    /// compared against a hardcoded number, so retuning the bands in <c>BuildingRules.json</c> moves
    /// this warning with them.</para>
    /// </summary>
    public static class EconomyDashboardSentimentAlertBridge
    {
        public static void CollectSentimentAlerts(List<string> output)
        {
            if (output == null)
            {
                return;
            }

            CityScoreManager manager = CityScoreManager.Instance;
            if (manager == null || !manager.BlocksProduction())
            {
                return;
            }

            int score = Mathf.RoundToInt(manager.GetLastSentimentScore());
            output.Add(
                "Warning: city in Riot (happiness " + score
                + "%) — ALL building income blocked; raise happiness to restart it");
        }
    }
}
