using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Hides legacy world-space yellow prompts when §P1-B InteractionHintUI is active.</summary>
    public static class ShopInteriorLegacyFloatingPromptSuppressRules
    {
        public const string NameLabelChildName = "NameLabel";

        public static bool ShouldHideLegacyFloatingPrompt(Scene scene)
        {
            return scene.IsValid() && ShopInteriorRegistry.IsShopInteriorScene(scene.name);
        }

        public static void HideLegacyNameLabel(Transform npcRoot)
        {
            if (npcRoot == null)
            {
                return;
            }

            Transform label = npcRoot.Find(NameLabelChildName);
            if (label != null && label.gameObject.activeSelf)
            {
                label.gameObject.SetActive(false);
            }
        }
    }
}
