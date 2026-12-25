using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Refreshes J swap panel when a hero unlocks (§HS11 BossHeart gacha).</summary>
    [DisallowMultipleComponent]
    public sealed class HeroActiveSwapPanelUnlockRefreshBridge : MonoBehaviour
    {
        private const string HostObjectName = "__HeroActiveSwapPanelUnlockRefreshBridgeHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying
                || Object.FindFirstObjectByType<HeroActiveSwapPanelUnlockRefreshBridge>() != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            DontDestroyOnLoad(host);                                                                // or it hears nothing any more after the first change of scene
            host.AddComponent<HeroActiveSwapPanelUnlockRefreshBridge>();
        }

        private void OnEnable()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnHeroUnlocked += HandleHeroUnlocked;
            }
        }

        private void OnDisable()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnHeroUnlocked -= HandleHeroUnlocked;
            }
        }

        private void Start()
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock != null)
            {
                unlock.OnHeroUnlocked -= HandleHeroUnlocked;
                unlock.OnHeroUnlocked += HandleHeroUnlocked;
            }
        }

        private static void HandleHeroUnlocked(string heroId)
        {
            HeroActiveSwapPanel.Instance?.RefreshIfOpen();
        }
    }
}
