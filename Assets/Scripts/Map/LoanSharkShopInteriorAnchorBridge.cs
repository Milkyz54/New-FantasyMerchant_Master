using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Resolves the dedicated Ape loan shop root on CityIndoor CommercialZone.</summary>
    public static class LoanSharkShopInteriorAnchorBridge
    {
        public static Transform ResolveShopRootAnchor()
        {
            Scene scene = SceneManager.GetSceneByName(CityNavContext.CityIndoorSceneName);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return null;
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, LoanSharkShopLayoutRules.ShopRootName, System.StringComparison.Ordinal))
                    {
                        return all[i];
                    }
                }
            }

            return null;
        }

        public static Transform ResolveCommercialAnchor()
        {
            return ResolveShopRootAnchor();
        }
    }
}
