using FantasyMerchant.House;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Disables legacy yellow floating prompts on service NPCs inside ShopInterior scenes.</summary>
    public sealed class ShopInteriorLegacyFloatingPromptSuppressBridge : MonoBehaviour
    {
        private const string HostObjectName = "__ShopInteriorLegacyFloatingPromptSuppressBridgeHost";
        private static ShopInteriorLegacyFloatingPromptSuppressBridge s_instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (s_instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            s_instance = host.AddComponent<ShopInteriorLegacyFloatingPromptSuppressBridge>();
        }

        private void Awake()
        {
            s_instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                s_instance = null;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyForActiveScene();
        }

        private void LateUpdate()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            ApplyForActiveScene();
        }

        private static void ApplyForActiveScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!ShopInteriorLegacyFloatingPromptSuppressRules.ShouldHideLegacyFloatingPrompt(scene))
            {
                return;
            }

            WeddingShopNpc[] weddingNpcs = Object.FindObjectsByType<WeddingShopNpc>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < weddingNpcs.Length; i++)
            {
                WeddingShopNpc npc = weddingNpcs[i];
                if (npc != null && npc.gameObject.scene == scene)
                {
                    ShopInteriorLegacyFloatingPromptSuppressRules.HideLegacyNameLabel(npc.transform);
                }
            }

            ConstructionShopNpc[] constructionNpcs = Object.FindObjectsByType<ConstructionShopNpc>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < constructionNpcs.Length; i++)
            {
                ConstructionShopNpc npc = constructionNpcs[i];
                if (npc != null && npc.gameObject.scene == scene)
                {
                    ShopInteriorLegacyFloatingPromptSuppressRules.HideLegacyNameLabel(npc.transform);
                }
            }
        }
    }
}
