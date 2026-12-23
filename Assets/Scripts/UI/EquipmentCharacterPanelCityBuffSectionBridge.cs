using FantasyMerchant.City;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Q panel — city amusement hero buff block (P2).</summary>
    public static class EquipmentCharacterPanelCityBuffSectionBridge
    {
        public static void Refresh(Text cityBuffText)
        {
            if (cityBuffText == null)
            {
                return;
            }

            string block = BuildingCityBuffActiveDisplayRules.BuildHeroSpecialBuffBlock();
            cityBuffText.text = block;
        }
    }
}
