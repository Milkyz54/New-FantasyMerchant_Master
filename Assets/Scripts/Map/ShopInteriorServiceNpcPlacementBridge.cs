using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Re-applies ShopInterior service NPC layout after Awake world-spawn overrides (§P1-B).</summary>
    public sealed class ShopInteriorServiceNpcPlacementBridge : MonoBehaviour
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ScheduleApply(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ScheduleApply(scene);
        }

        private static void ScheduleApply(Scene scene)
        {
            if (!scene.IsValid() || !ShopInteriorRegistry.IsShopInteriorScene(scene.name))
            {
                return;
            }

            SceneDeferredInvoke.NextFrame(() =>
            {
                Scene active = SceneManager.GetActiveScene();
                if (active.IsValid())
                {
                    ShopInteriorServiceNpcPlacementRules.ApplyForScene(active);
                }
            });
        }
    }
}
