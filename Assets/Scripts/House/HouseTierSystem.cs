using System;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Current house expansion tier (1–3). Persistence: <see cref="HouseTierSaveBridge"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HouseTierSystem : MonoBehaviour
    {
        public const int MinTier = 1;
        public const int MaxTier = 3;

        private const string HostObjectName = "__HouseTierSystem";

        private static HouseTierSystem _instance;

        public static HouseTierSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindFirstObjectByType<HouseTierSystem>(
                        FindObjectsInactive.Include);
                }

                return _instance;
            }

            private set => _instance = value;
        }

        [SerializeField] private int currentTier = MinTier;

        /// <summary>Fired after tier value changes (including load from save).</summary>
        public event Action OnHouseTierChanged;

        public int CurrentTier => Mathf.Clamp(currentTier, MinTier, MaxTier);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<HouseTierSystem>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                if (Application.isPlaying)
                {
                    Destroy(gameObject);
                }

                return;
            }

            Instance = this;
            currentTier = Mathf.Clamp(currentTier, MinTier, MaxTier);
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Used by save bridge only — clamps and notifies listeners.</summary>
        public void ApplyTierFromSave(int tier)
        {
            int next = Mathf.Clamp(tier, MinTier, MaxTier);
            if (next == currentTier)
            {
                return;
            }

            currentTier = next;
            OnHouseTierChanged?.Invoke();
        }

        /// <summary>Sets tier without notification (bootstrap default before load).</summary>
        public void SetTierSilent(int tier)
        {
            currentTier = Mathf.Clamp(tier, MinTier, MaxTier);
        }

        /// <summary>Increases tier by one if below max. Returns false if already max.</summary>
        public bool TryAdvanceTier()
        {
            if (currentTier >= MaxTier)
            {
                return false;
            }

            currentTier++;
            OnHouseTierChanged?.Invoke();
            return true;
        }

        /// <summary>Editor / tests: force tier in valid range.</summary>
        public void DebugSetTier(int tier)
        {
            int next = Mathf.Clamp(tier, MinTier, MaxTier);
            if (next == currentTier)
            {
                return;
            }

            currentTier = next;
            OnHouseTierChanged?.Invoke();
        }
    }
}
