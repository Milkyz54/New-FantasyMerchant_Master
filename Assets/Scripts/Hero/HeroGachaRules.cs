using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Weighted gacha over locked heroes (HS2) — does not modify frozen <see cref="HeroRosterSystem"/>.</summary>
    public static class HeroGachaRules
    {
        public static string RollLockedHeroId(System.Random rng, IReadOnlyList<HeroRosterEntryJson> roster, HashSet<string> unlockedIds)
        {
            if (rng == null || roster == null || roster.Count == 0)
            {
                return null;
            }

            int totalWeight = 0;
            var candidates = new List<HeroRosterEntryJson>();
            for (int i = 0; i < roster.Count; i++)
            {
                HeroRosterEntryJson entry = roster[i];
                if (entry == null || entry.gacha_weight <= 0 || string.IsNullOrWhiteSpace(entry.id))
                {
                    continue;
                }

                if (unlockedIds != null && unlockedIds.Contains(entry.id))
                {
                    continue;
                }

                totalWeight += entry.gacha_weight;
                candidates.Add(entry);
            }

            if (totalWeight <= 0 || candidates.Count == 0)
            {
                return null;
            }

            int roll = rng.Next(0, totalWeight);
            int cumulative = 0;
            for (int i = 0; i < candidates.Count; i++)
            {
                cumulative += candidates[i].gacha_weight;
                if (roll < cumulative)
                {
                    return candidates[i].id;
                }
            }

            return candidates[candidates.Count - 1].id;
        }

        public static string GradeForHeroId(string heroId, IReadOnlyList<HeroRosterEntryJson> roster)
        {
            if (string.IsNullOrWhiteSpace(heroId) || roster == null)
            {
                return string.Empty;
            }

            for (int i = 0; i < roster.Count; i++)
            {
                HeroRosterEntryJson entry = roster[i];
                if (entry != null && entry.id == heroId)
                {
                    return entry.grade ?? string.Empty;
                }
            }

            return string.Empty;
        }
    }
}
