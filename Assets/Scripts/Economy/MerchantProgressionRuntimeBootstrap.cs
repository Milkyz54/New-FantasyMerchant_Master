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
                return;
            }

            GameObject existing = GameObject.Find(HostName);
            if (existing != null && existing.GetComponent<MerchantProgressionSystem>() != null)
            {
                return;
            }

            GameObject host = existing != null ? existing : new GameObject(HostName);
            if (existing == null)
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
    }
}
