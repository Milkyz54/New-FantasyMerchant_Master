using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — keeps the merchant's picture in step with what was chosen on the New Game screen or loaded from a save.</summary>
    [DefaultExecutionOrder(760)]
    public sealed class OnboardingCharacterHairColorPlayerOverlayBridge : MonoBehaviour
    {
        private const string HostName = "__OnboardingCharacterHairColorPlayerOverlayBridge";
        private static OnboardingCharacterHairColorPlayerOverlayBridge s_instance;

        /// <summary>The look in the save, with the numbers the save has always kept.</summary>
        public static MerchantChoice Saved => new(
            OnboardingCharacterCreateSaveBridge.SkinIndex, OnboardingCharacterCreateSaveBridge.HairIndex, OnboardingCharacterCreateSaveBridge.HairColorIndex,
            OnboardingCharacterCreateSaveBridge.ShirtIndex, OnboardingCharacterCreateSaveBridge.PantsIndex, OnboardingCharacterCreateSaveBridge.AccessoryIndex,
            OnboardingCharacterCreateSaveBridge.GenderIndex == 1);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying || s_instance != null)
            {
                return;
            }

            var host = new GameObject(HostName);
            DontDestroyOnLoad(host);
            s_instance = host.AddComponent<OnboardingCharacterHairColorPlayerOverlayBridge>();
        }

        // While the New Game screen is open its choices are worn. Does nothing when the look is the one already worn.
        private void LateUpdate() => MerchantLook.Wear(OnboardingCharacterCreateModal.Draft ?? Saved);
    }
}
