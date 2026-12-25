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
            string name = HeroName(heroId);
            return name == null ? string.IsNullOrWhiteSpace(heroId) ? "active hero" : heroId.Trim() : name + " (" + heroId.Trim().ToUpperInvariant() + ")";
        }

        /// <summary>"Warrior" for HR001; null for a hero the bench has no gear for.</summary>
        public static string HeroName(string heroId) => heroId?.Trim().ToUpperInvariant() switch
        {
            "HR000" => "Merchant",
            "HR001" => "Warrior",
            "HR002" => "Archer",
            "HR003" => "Mage",
            "HR004" => "Paladin",
            "HR005" => "Assassin",
            "HR006" => "Dragon Knight",
            _ => null,
        };
    }
}
