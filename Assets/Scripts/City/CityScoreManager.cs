using System;
using System.Collections.Generic;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.City
{
    [DisallowMultipleComponent]
    public class CityScoreManager : MonoBehaviour
    {
        public static CityScoreManager Instance { get; private set; }

        private float lastSentimentScore;
        private int lastNetCarbon;
        private bool blockProductionCached;
        private bool blockNewBuildingsCached;
        [NonSerialized] private bool _isDirty = true;
        [NonSerialized] private BuildingSystem _placementsSubscriptionSource;
        [NonSerialized] private int _recomputeCallCount;
        [NonSerialized] private bool _isRecomputingCache;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            _isDirty = true;
            BuildingDataCatalog.EnsureLoaded();
            TickDirtyScoreCache();
        }

        private void OnDestroy()
        {
            if (_placementsSubscriptionSource != null)
            {
                _placementsSubscriptionSource.PlacementsChanged -= OnBuildingPlacementsChanged;
                _placementsSubscriptionSource = null;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (UnityEngine.Object.FindFirstObjectByType<CityScoreManager>() != null)
            {
                return;
            }

            new GameObject(nameof(CityScoreManager)).AddComponent<CityScoreManager>();
        }

        private void LateUpdate()
        {
            TickDirtyScoreCache();
        }

        private void TickDirtyScoreCache()
        {
            TrySubscribePlacementsChanged();
            FlushDirtyCacheIfNeeded();
        }

        private void TrySubscribePlacementsChanged()
        {
            if (_placementsSubscriptionSource != null)
            {
                return;
            }

            BuildingSystem bs = BuildingSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(UnityEngine.FindObjectsInactive.Include);
            if (bs == null)
            {
                return;
            }

            _placementsSubscriptionSource = bs;
            bs.PlacementsChanged += OnBuildingPlacementsChanged;
            _isDirty = true;
        }

        private void OnBuildingPlacementsChanged()
        {
            if (_isRecomputingCache)
            {
                return;
            }

            _isDirty = true;
        }

        private void FlushDirtyCacheIfNeeded()
        {
            if (!_isDirty)
            {
                return;
            }

            _isRecomputingCache = true;
            try
            {
                RecomputeCache();
            }
            finally
            {
                _isRecomputingCache = false;
            }

            _isDirty = false;
        }

        private void RecomputeCache()
        {
            _recomputeCallCount++;
            lastSentimentScore = ComputeAverageSentimentScore();
            lastNetCarbon = ComputeNetCarbon();
            blockProductionCached = EvaluateBlockProduction(lastSentimentScore);
            blockNewBuildingsCached = EvaluateBlockNewBuildings(lastNetCarbon);
        }

        public float GetPassiveIncomeMultiplier()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs == null || bs.GetPlacedBuildings() == null || bs.GetPlacedBuildings().Count == 0)
            {
                return 1f;
            }

            BuildingRulesRootJson r = BuildingDataCatalog.Rules;
            if (r?.sentimentBands == null)
            {
                return 1f;
            }

            float score = lastSentimentScore;
            for (int i = 0; i < r.sentimentBands.Length; i++)
            {
                SentimentBandJson b = r.sentimentBands[i];
                if (b == null)
                {
                    continue;
                }

                if (score >= b.minInclusive && score <= b.maxInclusive)
                {
                    return Mathf.Max(0f, b.passiveIncomeMultiplier);
                }
            }

            return 1f;
        }

        public bool BlocksProduction()
        {
            return blockProductionCached;
        }

        public bool BlocksNewBuildingPurchases()
        {
            return blockNewBuildingsCached;
        }

        public float GetLastSentimentScore()
        {
            return lastSentimentScore;
        }

        public int GetLastNetCarbon()
        {
            return lastNetCarbon;
        }

        /// <summary>EditMode / diagnostics: number of completed <see cref="RecomputeCache"/> runs on this instance.</summary>
        public int EditorDiagnosticsRecomputeCount => _recomputeCallCount;

        /// <summary>EditMode / diagnostics: whether a recompute is pending for the next <see cref="LateUpdate"/> tick.</summary>
        public bool EditorDiagnosticsIsDirty => _isDirty;

        private float ComputeAverageSentimentScore()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            if (bs == null)
            {
                return 50f;
            }

            BuildingRulesRootJson rules = BuildingDataCatalog.Rules;
            int netCarbon = ComputeNetCarbonInternal(bs);
            int ecoBonusPerBuilding = 0;
            if (rules?.carbonBands != null && netCarbon <= 0)
            {
                for (int c = 0; c < rules.carbonBands.Length; c++)
                {
                    CarbonBandJson band = rules.carbonBands[c];
                    if (band == null)
                    {
                        continue;
                    }

                    if (netCarbon <= band.maxInclusive && (band.minInclusive == 0 || netCarbon >= band.minInclusive))
                    {
                        ecoBonusPerBuilding = Mathf.Max(ecoBonusPerBuilding, band.sentimentBonusAllBuildings);
                    }
                }
            }

            IReadOnlyList<BuildingSystem.PlacedBuilding> list = bs.GetPlacedBuildings();
            if (list == null || list.Count == 0)
            {
                return 50f;
            }

            int sum = 0;
            for (int i = 0; i < list.Count; i++)
            {
                BuildingSystem.PlacedBuilding p = list[i];
                if (p == null || string.IsNullOrWhiteSpace(p.buildingId))
                {
                    continue;
                }

                if (!BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def))
                {
                    continue;
                }

                int s = def.sentiment + (netCarbon <= 0 ? ecoBonusPerBuilding : 0);
                if (rules?.carbonBands != null)
                {
                    for (int cb = 0; cb < rules.carbonBands.Length; cb++)
                    {
                        CarbonBandJson band = rules.carbonBands[cb];
                        if (band == null || string.IsNullOrEmpty(band.label))
                        {
                            continue;
                        }

                        if (band.label.IndexOf("Polluted", StringComparison.OrdinalIgnoreCase) >= 0 &&
                            netCarbon >= band.minInclusive && netCarbon <= band.maxInclusive &&
                            string.Equals(def.category, "Residential", StringComparison.OrdinalIgnoreCase))
                        {
                            s -= Mathf.Max(0, band.sentimentPenaltyResidential);
                        }

                        if (band.label.IndexOf("Crisis", StringComparison.OrdinalIgnoreCase) >= 0 &&
                            netCarbon >= band.minInclusive && netCarbon <= band.maxInclusive)
                        {
                            s -= Mathf.Max(0, band.sentimentPenaltyAll);
                        }
                    }
                }

                sum += s;
            }

            return sum / (float)list.Count;
        }

        private int ComputeNetCarbon()
        {
            BuildingSystem bs = BuildingSystem.Instance;
            return bs == null ? 0 : ComputeNetCarbonInternal(bs);
        }

        private static int ComputeNetCarbonInternal(BuildingSystem bs)
        {
            int production = 0;
            int offset = 0;
            IReadOnlyList<BuildingSystem.PlacedBuilding> list = bs.GetPlacedBuildings();
            if (list == null)
            {
                return 0;
            }

            for (int i = 0; i < list.Count; i++)
            {
                BuildingSystem.PlacedBuilding p = list[i];
                if (p == null || !BuildingDataCatalog.TryGetBuilding(p.buildingId, out BuildingEntryJson def))
                {
                    continue;
                }

                if (string.Equals(def.category, "Production", StringComparison.OrdinalIgnoreCase))
                {
                    production += Mathf.Max(0, def.carbonProduction);
                }
                else if (string.Equals(def.category, "Waste", StringComparison.OrdinalIgnoreCase))
                {
                    offset += Mathf.Max(0, def.carbonOffset);
                }
            }

            return production - offset;
        }

        private static bool EvaluateBlockProduction(float sentimentScore)
        {
            BuildingRulesRootJson r = BuildingDataCatalog.Rules;
            if (r?.sentimentBands == null)
            {
                return false;
            }

            for (int i = 0; i < r.sentimentBands.Length; i++)
            {
                SentimentBandJson b = r.sentimentBands[i];
                if (b == null || !b.blockProduction)
                {
                    continue;
                }

                if (sentimentScore >= b.minInclusive && sentimentScore <= b.maxInclusive)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool EvaluateBlockNewBuildings(int netCarbon)
        {
            BuildingRulesRootJson r = BuildingDataCatalog.Rules;
            if (r?.carbonBands == null)
            {
                return false;
            }

            for (int i = 0; i < r.carbonBands.Length; i++)
            {
                CarbonBandJson b = r.carbonBands[i];
                if (b == null || !b.blockNewBuildings)
                {
                    continue;
                }

                if (netCarbon >= b.minInclusive && netCarbon <= b.maxInclusive)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
