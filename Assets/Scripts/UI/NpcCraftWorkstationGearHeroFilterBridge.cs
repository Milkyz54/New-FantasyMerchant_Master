using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    /// <summary>Gear tab craft list filtered by active hero class lock (§WC-C).</summary>
    public static class NpcCraftWorkstationGearHeroFilterBridge
    {
        public static string ResolveActiveHeroId() =>
            HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();

        public static bool ShouldShowCraftOutput(string outputItemId, string heroId)
        {
            if (string.IsNullOrWhiteSpace(outputItemId))
            {
                return false;
            }

            string id = outputItemId.Trim();
            if (!WeaponCraftByHeroRules.TryResolveFiveSlotKind(id, out _))
            {
                return true;
            }

            return WeaponCraftByHeroRules.CanHeroEquip(id, heroId);
        }

        public static string FormatGearTabFilterNote(string heroId)
        {
            return "Craft list: " + FormatHeroLabel(heroId) + " gear only";
        }

        private static string FormatHeroLabel(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return "active hero";
            }

            switch (heroId.Trim().ToUpperInvariant())
            {
                case "HR000":
                    return "Merchant (HR000)";
                case "HR001":
                    return "Warrior (HR001)";
                case "HR002":
                    return "Archer (HR002)";
                case "HR003":
                    return "Mage (HR003)";
                case "HR004":
                    return "Paladin (HR004)";
                case "HR005":
                    return "Assassin (HR005)";
                case "HR006":
                    return "Dragon Knight (HR006)";
                default:
                    return heroId.Trim();
            }
        }
    }
}
