using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Bootstraps <see cref="DurabilityRepairSystem"/> at runtime (§HS9b).</summary>
    public sealed class DurabilityRepairRuntimeHost : MonoBehaviour
    {
        private const string HostName = "__DurabilityRepairRuntimeHost";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (DurabilityRepairSystem.Instance != null)
            {
                return;
            }

            if (GameObject.Find(HostName) != null)
            {
                return;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            go.AddComponent<DurabilityRepairSystem>();
        }
    }
}
