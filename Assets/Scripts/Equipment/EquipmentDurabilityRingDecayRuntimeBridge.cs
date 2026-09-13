using UnityEngine;

namespace FantasyMerchant.Equipment
{
    /// <summary>Ring passive durability decay every N seconds (§WC-D).</summary>
    [DisallowMultipleComponent]
    public sealed class EquipmentDurabilityRingDecayRuntimeBridge : MonoBehaviour
    {
        private const string HostObjectName = "__EquipmentDurabilityRingDecayHost";

        private static EquipmentDurabilityRingDecayRuntimeBridge instance;

        private float elapsed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying || instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            instance = host.AddComponent<EquipmentDurabilityRingDecayRuntimeBridge>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void Update()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            elapsed += Time.deltaTime;
            int interval = EquipmentDurabilityCombatWearRules.GetRingDecayIntervalSeconds();
            if (elapsed < interval)
            {
                return;
            }

            elapsed = 0f;
            EquipmentDurabilityCombatWearBridge.ApplyRingPassiveWear();
        }
    }
}
