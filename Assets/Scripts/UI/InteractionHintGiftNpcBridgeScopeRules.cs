using FantasyMerchant.Map;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>Limits gift/service NPC hint sync to scenes that use interior merchants (§P1-B).</summary>
    public static class InteractionHintGiftNpcBridgeScopeRules
    {
        public static bool ShouldSyncHints(Scene scene)
        {
            return scene.IsValid() && ShopInteriorRegistry.IsShopInteriorScene(scene.name);
        }
    }
}
