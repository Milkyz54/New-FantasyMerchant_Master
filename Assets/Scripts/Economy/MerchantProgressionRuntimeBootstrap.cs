using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Hosts <see cref="MerchantProgressionSystem"/> + save load (MP1).</summary>
    public static class MerchantProgressionRuntimeBootstrap
    {
        private const string HostName = "__MerchantProgressionHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (MerchantProgressionSystem.Instance != null)
            {
                TryHydrateIfEmpty(MerchantProgressionSystem.Instance);
                return;
            }

            GameObject existing = GameObject.Find(HostName);
            if (existing != null)
            {
                MerchantProgressionSystem existingSystem = existing.GetComponent<MerchantProgressionSystem>();
                if (existingSystem != null)
                {
                    TryHydrateIfEmpty(existingSystem);
                    return;
                }
            }

            GameObject host = existing != null ? existing : new GameObject(HostName);
            if (existing == null && Application.isPlaying)
            {
                Object.DontDestroyOnLoad(host);
            }

            MerchantProgressionSystem system = host.GetComponent<MerchantProgressionSystem>();
            if (system == null)
            {
                system = host.AddComponent<MerchantProgressionSystem>();
            }

            if (MerchantProgressionSaveBridge.TryApplySaved())
            {
                return;
            }

            MerchantProgressionSeedBridge.ApplyIfUnset(system);
        }

        public static void EnsureReady()
        {
            EnsureHost();
        }

        private static void TryHydrateIfEmpty(MerchantProgressionSystem system)
        {
            if (system == null || system.GetTotalExp() > 0)
            {
                return;
            }

            if (!MerchantProgressionSaveBridge.TryApplySaved())
            {
                MerchantProgressionSeedBridge.ApplyIfUnset(system);
            }
        }
    }
}
