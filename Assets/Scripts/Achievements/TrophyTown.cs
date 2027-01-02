using FantasyMerchant.City;
using FantasyMerchant.NPC;
using FantasyMerchant.Utilities;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public sealed partial class TrophyBook
    {
        private static readonly string[] Residents =
            { "niko", "puri", "marisa", "marin", "namisa", "ayumi", "astra", "rawin", "set", "mawinie" };
        private static readonly string[] UtilitiesIds = { "UT001", "UT002", "UT003", "UT004" };
        private MarriageSystem marriage;
        private BuildingSystem city;
        private bool restored = true;

        internal void Bind()
        {
            if (marriage != MarriageSystem.Instance)
            {
                if (marriage)
                {
                    marriage.OnProposalAccepted -= TownProposal;
                    marriage.OnDailyGiftFromSpouse -= Gift;
                }
                marriage = MarriageSystem.Instance;
                if (marriage)
                {
                    marriage.OnProposalAccepted += TownProposal;
                    marriage.OnDailyGiftFromSpouse += Gift;
                }
            }
            if (city != BuildingSystem.Instance)
            {
                if (city) city.PlacementsChanged -= Buildings;
                city = BuildingSystem.Instance;
                if (city) city.PlacementsChanged += Buildings;
            }
        }

        private static void Gift(string _) => Did(40);
        // Plumhollow can still refund the ring after the proposal event.
        private static void TownProposal(string id)
        {
            if (id is not ("plum_lian" or "plum_jun" or "plum_yushan")) Proposed(id);
        }

        internal static void Proposed(string id)
        {
            if (!Playing || string.IsNullOrEmpty(id)) return;
            Current.Reach(37);
            if (id is "plum_lian" or "plum_jun" or "plum_yushan") Current.Reach(39);
        }

        internal static void Talk(string id)
        {
            if (!Playing || System.Array.IndexOf(Residents, id) < 0) return;
            Current.Reach(33);
            Current.Unique(36, id);
        }

        internal static void Removed(string id)
        {
            if (!Playing) return;
            Current.Reach(24);
            Current.Add(75);
        }

        private void Buildings()
        {
            if (!Playing) return;
            int count = 0;
            if (city)
            {
                foreach (var placed in city.GetPlacedBuildings())
                {
                    if (placed == null || !BuildingDataCatalog.TryGetBuilding(placed.buildingId, out var def) || def == null) continue;
                    count++;
                    Check(2, def.category is "Economic" or "Service");
                    Unique(23, def.id);
                    if (Has(19) || BuildingDataCatalog.Upgrades?.rows is not { } rows) continue;
                    bool upgraded = false, further = false;
                    foreach (var step in rows)
                    {
                        if (step == null) continue;
                        upgraded |= step.toId == def.id;
                        further |= step.fromId == def.id;
                    }
                    Check(19, upgraded && !further);
                }
            }
            foreach (string id in UtilitiesIds)
            {
                if (!UtilityBlueprintRegistry.IsBuilt(id)) continue;
                Unique(23, id);
                count++;
            }
            Check(17, count > 0);
            Reach(18, count);
        }

        internal void Survey()
        {
            if (!Playing) return;
            var owner = SeaSaveBridge.Owner;
            if (!owner) return;
            Stories(DebtSaveBridge.Current(owner), SeaSaveBridge.Of(owner));
            Pens();
            if (!Has(23) || !Has(18) || !Has(19) || !Has(2)) Buildings();
            var scores = CityScoreManager.Instance;
            if (scores)
            {
                Check(20, scores.GetLastSentimentScore() >= 80);
                int carbon = scores.GetLastNetCarbon();
                if (carbon >= 51) slot.polluted = true;
                Check(21, slot.polluted && carbon <= 0);
            }
            var clock = Environment.DailyCycleSystem.Instance;
            if (clock) Reach(79, clock.TotalDaysElapsed);
            var people = NPCRelationshipSystem.Instance;
            if (!people) return;
            if (!Has(35) || !Has(36))
                foreach (var id in Residents)
                {
                    if (!people.TryGetRelationshipState(id, out var state) || state == null) continue;
                    if (state.talkedToday || state.redHearts > 0 || state.pinkHearts > 0) Talk(id);
                    Check(35, state.redHearts >= 10);
                }
            if (restored && marriage)
            {
                restored = false;
                var spouse = marriage.GetMarriedNpcId();
                if (!string.IsNullOrWhiteSpace(spouse))
                {
                    Proposed(spouse);
                    Reach(38);
                    if (people.TryGetRelationshipState(spouse, out var partner) && partner != null)
                        Check(40, partner.spouseGiftDay > 0);
                }
            }
        }
    }
}
