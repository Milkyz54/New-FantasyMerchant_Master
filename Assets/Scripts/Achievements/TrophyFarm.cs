using FantasyMerchant.Economy;
using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    public sealed partial class TrophyBook
    {
        internal static void Plant()
        {
            if (!Playing) return;
            Current.Reach(9);
            Current.slot.planted |= 1 << (int)SeasonalPriceRules.ResolveCurrentSeason();
            Current.Seasons();
        }

        internal static void Harvest(int amount)
        {
            if (!Playing || amount <= 0) return;
            Current.Reach(10);
            Current.Add(11, amount);
            Current.slot.harvested |= 1 << (int)SeasonalPriceRules.ResolveCurrentSeason();
            Current.Seasons();
        }

        private void Seasons()
        {
            int both = slot.planted & slot.harvested;
            Reach(12, (both & 1) + ((both >> 1) & 1) + ((both >> 2) & 1));
        }

        internal static void Animal(string id)
        {
            if (!Playing || string.IsNullOrWhiteSpace(id)) return;
            Current.Reach(13);
            Current.Unique(14, id);
        }

        private void Pens()
        {
            var farm = AnimalFarmSystem.Instance;
            if (!farm || Has(14)) return;
            foreach (var pen in farm.GetPensReadOnly().Values)
                if (pen?.slots != null)
                    foreach (var animal in pen.slots) Animal(animal?.animalDefId);
        }

        internal static void Fish(bool legendary)
        {
            if (!Playing) return;
            Current.Add(15);
            if (legendary) Current.Reach(16);
        }
    }
}
