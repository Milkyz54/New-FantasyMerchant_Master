using System;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Merchant total EXP + level (MP1). Syncs <see cref="PlayerStats.Level"/> via bridge.</summary>
    public sealed class MerchantProgressionSystem : MonoBehaviour
    {
        public static MerchantProgressionSystem Instance { get; private set; }

        public event Action<int, int> OnExpChanged;
        public event Action<int> OnMerchantLevelUp;

        private int totalExp;

        private void Awake()
        {
            RegisterInstance();
        }

        private void OnEnable()
        {
            RegisterInstance();
        }

        private void RegisterInstance()
        {
            if (Instance != null && Instance != this)
            {
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public static void ClearInstanceForTests()
        {
            Instance = null;
        }

        /// <summary>EditMode tests (Awake may not run).</summary>
        public void RegisterInstanceForEditModeTests()
        {
            RegisterInstance();
        }

        public void ResetRuntimeForTests()
        {
            totalExp = 0;
        }

        public int GetTotalExp()
        {
            return Mathf.Max(0, totalExp);
        }

        public int GetLevel()
        {
            return MerchantProgressionRules.GetLevelFromTotalExp(GetTotalExp());
        }

        public void SetTotalExp(int value, bool syncPlayerLevel = true)
        {
            int clamped = Mathf.Max(0, value);
            if (clamped == totalExp)
            {
                if (syncPlayerLevel)
                {
                    MerchantProgressionPlayerLevelBridge.SyncPlayerStatsLevel(GetLevel());
                }

                return;
            }

            int oldLevel = GetLevel();
            totalExp = clamped;
            int level = GetLevel();
            if (syncPlayerLevel)
            {
                MerchantProgressionPlayerLevelBridge.SyncPlayerStatsLevel(level);
            }

            OnExpChanged?.Invoke(totalExp, level);
            if (level > oldLevel)
            {
                OnMerchantLevelUp?.Invoke(level);
            }
            MerchantProgressionSaveBridge.CaptureAndSave();
        }

        public void AddExp(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            SetTotalExp(GetTotalExp() + amount);
        }

        public void SeedFromPlayerStatsLevelIfUnset()
        {
            MerchantProgressionSeedBridge.ApplyIfUnset(this);
        }
    }
}
