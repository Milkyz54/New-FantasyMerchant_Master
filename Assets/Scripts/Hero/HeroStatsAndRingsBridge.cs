using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>
    /// Keeps the hero in the scene at the HP and attack of the active hero, its level and its rings
    /// (<see cref="HeroStatsAndRingsRules"/>). It looks four times a second; max HP is only written when the total
    /// changes or another scene's hero takes over, so a test or a menu that sets HP by hand is left alone.
    /// </summary>
    public sealed class HeroStatsAndRingsBridge : MonoBehaviour
    {
        private const float Interval = 0.25f;
        private static HeroStatsAndRingsBridge _instance;
        private PlayerStats appliedTo;
        private int appliedMaxHp = -1;
        private float nextCheck;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (_instance != null)
            {
                return;
            }

            var host = new GameObject(nameof(HeroStatsAndRingsBridge));
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<HeroStatsAndRingsBridge>();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextCheck)
            {
                return;
            }

            nextCheck = Time.unscaledTime + Interval;
            Apply(PlayerStats.Instance);
        }

        public void Apply(PlayerStats stats)
        {
            if (stats == null)
            {
                return;
            }

            HeroRingTotals rings = HeroStatsAndRingsRules.RingsNow();
            int maxHp = Mathf.RoundToInt(HeroVitalsBalanceRules.RecommendedMaxHp) + HeroStatsAndRingsRules.HpExtraNow() + rings.Hp;
            if (!ReferenceEquals(stats, appliedTo) || maxHp != appliedMaxHp)
            {
                stats.ApplyHeroMaxHp(maxHp);
                appliedTo = stats;
                appliedMaxHp = maxHp;
            }

            stats.SetHeroAttackBonuses(HeroStatsAndRingsRules.AttackExtraNow() + rings.Attack, rings.AttackPercent);
        }
    }
}
