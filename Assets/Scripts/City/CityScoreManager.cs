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
        private int utilityHappiness;
        private bool blockProductionCached;
        private bool blockNewBuildingsCached;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildingDataCatalog.EnsureLoaded();
            RecomputeCache();
        }

        private void OnDestroy()
        {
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
            RecomputeCache();
        }

        private void RecomputeCache()
        {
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

            int score = ToBandScore(lastSentimentScore);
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

        /// <summary>
        /// The bands are whole numbers and the score is an average, so 9.2 and 9.8 fell between Riot (0-9) and
        /// Unhappy (10-49), matched nothing and were paid in full. Rounded the way every screen rounds it, the
        /// number the player reads is the one that counts.
        /// </summary>
        private static int ToBandScore(float score)
        {
            return Mathf.Min(100, Mathf.RoundToInt(score));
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

        public int UtilityHappiness => utilityHappiness;

        public void SetUtilityHappiness(int value)
        {
            utilityHappiness = value;
        }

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
            int counted = list.Count;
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

                // Power, waste, water and transport score 0 because nobody loves or hates them. Averaged in, the
                // four of them pulled a town of six houses down to Riot, and its income to nothing.
                if (string.Equals(def.category, "Utility", StringComparison.OrdinalIgnoreCase))
                {
                    counted--;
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

            if (counted == 0)
            {
                return 50f;
            }

            float average = sum / (float)counted;
            average += BuildingCityBuffSentimentBridge.GetSentimentBonusPoints();
            // Apply the floor after all buildings and bonuses, so negative scores enter Riot at 0%.
            return Mathf.Max(0f, average);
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
                else if (string.Equals(def.category, "RD", StringComparison.OrdinalIgnoreCase)
                    && ResearchBuildingRules.IsActive(def, p.placedDay, ResearchBuildingRules.Today()))
                {
                    // BuildingData §8: RD001 -10, RD002 +1, RD003 -40 ("ลด Carbon โรงงานทั้งหมด"), read nowhere before.
                    production += def.carbonProduction;
                }
            }

            return production - offset - BuildingSynergyRuntimeStore.CarbonOffset;
        }

        private static bool EvaluateBlockProduction(float sentimentScore)
        {
            BuildingRulesRootJson r = BuildingDataCatalog.Rules;
            if (r?.sentimentBands == null)
            {
                return false;
            }

            int score = ToBandScore(sentimentScore);
            for (int i = 0; i < r.sentimentBands.Length; i++)
            {
                SentimentBandJson b = r.sentimentBands[i];
                if (b == null || !b.blockProduction)
                {
                    continue;
                }

                if (score >= b.minInclusive && score <= b.maxInclusive)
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
