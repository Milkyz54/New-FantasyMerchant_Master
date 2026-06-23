using FantasyMerchant.House;

using UnityEngine;



namespace FantasyMerchant.UI

{

    /// <summary>Any Robin construction shop panel open — used to hide world interaction hints.</summary>

    public static class DecorationShopPanelVisibilityRules

    {

        public static bool IsAnyOpen => IsRobinShopPanelVisibleRuntime();



        public static bool IsRobinShopPanelVisibleRuntime()

        {

            ConstructionShopNpc[] npcs = Object.FindObjectsByType<ConstructionShopNpc>(

                FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            for (int i = 0; i < npcs.Length; i++)

            {

                ConstructionShopNpc npc = npcs[i];

                if (npc != null && npc.IsShopOpen)

                {

                    return true;

                }

            }



            return false;

        }

    }

}


