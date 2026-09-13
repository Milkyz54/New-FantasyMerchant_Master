using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.1 — Re-apply Lake interior overrides after ShopInteriorSceneBootstrap deferred spawn.</summary>
    internal sealed class LakeNolandShopInteriorLateApplyBridge : MonoBehaviour
    {
        public static void ScheduleAfterShopInteriorBootstrap()
        {
            if (!LakeShopNavContext.IsFromLake)
            {
                return;
            }

            GameObject host = new GameObject(nameof(LakeNolandShopInteriorLateApplyBridge));
            host.AddComponent<LakeNolandShopInteriorLateApplyBridge>();
        }

        private IEnumerator Start()
        {
            yield return null;
            TryApply();
            yield return null;
            TryApply();
            Destroy(gameObject);
        }

        private static void TryApply()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()
                || !LakeShopNavContext.IsFromLake
                || !string.Equals(scene.name, LakeShopNavContext.NolandInteriorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            LakeNolandShopInteriorBootstrap.ApplyFromLakeVisit();
        }
    }
}
