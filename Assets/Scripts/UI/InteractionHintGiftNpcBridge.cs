using FantasyMerchant.House;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    /// <summary>World hints for shop/house NPCs that use <see cref="GiftInteraction"/> (F).</summary>
    [DisallowMultipleComponent]
    public sealed class InteractionHintGiftNpcBridge : MonoBehaviour
    {
        private const string HostObjectName = "__InteractionHintGiftNpcBridgeHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || FindFirstObjectByType<InteractionHintGiftNpcBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<InteractionHintGiftNpcBridge>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void LateUpdate()
        {
            if (!InteractionHintGiftNpcBridgeScopeRules.ShouldSyncHints(SceneManager.GetActiveScene()))
            {
                return;
            }

            SyncGiftHints();
            SyncWeddingHints();
            SyncConstructionHints();
        }

        private static void SyncGiftHints()
        {
            GiftInteraction[] gifts = FindObjectsByType<GiftInteraction>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < gifts.Length; i++)
            {
                GiftInteraction gift = gifts[i];
                if (gift == null || !gift.isActiveAndEnabled)
                {
                    continue;
                }

                bool near = InteractionHintGiftNpcProximityRules.IsPlayerNearGift(gift);
                if (near)
                {
                    InteractionHintRegistry.Register(
                        gift,
                        gift.transform,
                        () => InteractionHintGiftNpcProximityRules.IsPlayerNearGift(gift),
                        50,
                        "F",
                        "Give gift");
                }
                else
                {
                    InteractionHintRegistry.Unregister(gift);
                }
            }
        }

        private static void SyncWeddingHints()
        {
            WeddingShopNpc[] npcs = FindObjectsByType<WeddingShopNpc>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < npcs.Length; i++)
            {
                WeddingShopNpc npc = npcs[i];
                if (npc == null || !npc.isActiveAndEnabled)
                {
                    continue;
                }

                bool near = InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(npc.transform);
                if (near)
                {
                    InteractionHintRegistry.Register(
                        npc,
                        npc.transform,
                        () => InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(npc.transform),
                        48,
                        "F",
                        "Open shop");
                }
                else
                {
                    InteractionHintRegistry.Unregister(npc);
                }
            }
        }

        private static void SyncConstructionHints()
        {
            ConstructionShopNpc[] npcs = FindObjectsByType<ConstructionShopNpc>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < npcs.Length; i++)
            {
                ConstructionShopNpc npc = npcs[i];
                if (npc == null || !npc.isActiveAndEnabled)
                {
                    continue;
                }

                bool near = InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(npc.transform);
                if (near)
                {
                    InteractionHintRegistry.Register(
                        npc,
                        npc.transform,
                        () => InteractionHintGiftNpcProximityRules.IsPlayerNearTransform(npc.transform),
                        48,
                        "E",
                        "Open shop");
                }
                else
                {
                    InteractionHintRegistry.Unregister(npc);
                }
            }
        }

    }
}
