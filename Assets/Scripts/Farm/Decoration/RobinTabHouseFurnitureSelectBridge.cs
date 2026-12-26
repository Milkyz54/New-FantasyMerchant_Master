using FantasyMerchant.House;
using FantasyMerchant.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Tab panel — house furniture is view-only on Main; placement is inside the house.</summary>
    public static class RobinTabHouseFurnitureSelectBridge
    {
        public static void NotifyHouseOnly(string furnitureId)
        {
            string name = furnitureId ?? string.Empty;
            HouseDecorationSystem sys = HouseDecorationSystem.Instance;
            if (sys != null && sys.TryGetDefinition(furnitureId, out FurnitureDefinition def) && def != null)
            {
                name = def.nameEn ?? furnitureId;
            }

            ErrorToastBridge.Show($"{name} is house furniture. Enter your house and press Tab to place it.");
        }
    }
}
