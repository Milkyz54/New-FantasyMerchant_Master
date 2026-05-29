using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Tells the player that ShopInterior_* scenes are not the Ape loan broker.</summary>
    public static class LoanSharkWrongShopInteriorHintBridge
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!scene.IsValid() || !ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                return;
            }

            if (string.Equals(scene.name, "ShopInterior_ApeLoan", System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            UIManager.Instance?.ShowPrompt(
                "This shop does not offer Ape loans. Exit (E at door), return to CityIndoor, " +
                "and enter the orange shop labeled \"APE LOAN (E)\" (not blue shop doors).");
        }
    }
}
