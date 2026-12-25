using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>
    /// Keeps the hero in the scene at the HP and attack of the active hero, its level and its rings
    /// (<see cref="HeroStatsAndRingsRules"/>). It looks four times a second. Max HP moves only by the change in what
    /// the hero and the rings add, so HP set by hand (a test, the BAL-1 menu) is left alone, and the next scene's hero,
    /// which PlayerVitalsScenePersistBridge brings over with the same max HP, is not given it twice.
    /// </summary>
    public sealed class HeroStatsAndRingsBridge : MonoBehaviour
    {
        private const float Interval = 0.25f;
        private static HeroStatsAndRingsBridge _instance;
        private int appliedHpExtra;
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

        /// <summary>The bar without what the active hero and their rings have added to it so far.</summary>
        public static float PlainMaxHp(PlayerStats stats) => stats.MaxHp - (_instance != null ? _instance.appliedHpExtra : 0);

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
            int hpExtra = HeroStatsAndRingsRules.HpExtraNow() + rings.Hp;
            if (hpExtra != appliedHpExtra)
            {
                stats.ApplyHeroMaxHp(stats.MaxHp + hpExtra - appliedHpExtra);
                appliedHpExtra = hpExtra;
            }

            stats.SetHeroAttackBonuses(HeroStatsAndRingsRules.AttackExtraNow() + rings.Attack, rings.AttackPercent);
        }
    }
}
