using System.Collections.Generic;
using UnityEngine;

public static class CombatMath
{
    public static int CalculateMitigatedDamage(int attackPower, int defenderDefense, float damageScale = 1f,
        float defenseCurve = 80f, float maxReduction = 0.6f)
    {
        float scaledAttack = Mathf.Max(1f, attackPower * damageScale);
        float reduction = defenderDefense <= 0
            ? 0f
            : Mathf.Min(defenderDefense / (defenderDefense + defenseCurve), maxReduction);

        return Mathf.Max(1, Mathf.RoundToInt(scaledAttack * (1f - reduction)));
    }

    public static int CalculateDungeonHit(DungeonFloorData floorData, HeroInstance defender)
    {
        if (floorData == null || defender == null) return 0;
        int attackPower = Mathf.Max(1, Mathf.RoundToInt(floorData.enemyHP * 0.03f));
        return CalculateMitigatedDamage(attackPower, defender.EffectiveDEF);
    }

    public static int CalculateBossHit(BossData bossData, HeroInstance defender, float damageScale = 0.5f)
    {
        if (bossData == null || defender == null) return 0;
        return CalculateMitigatedDamage(bossData.atk, defender.EffectiveDEF, damageScale, 100f);
    }

    public static int CalculateRaidDamagePerTick(IEnumerable<HeroInstance> attackers, float teamBonusMultiplier = 0f)
    {
        if (attackers == null) return 0;

        int total = 0;
        foreach (var hero in attackers)
        {
            if (hero == null || !hero.IsAlive) continue;
            total += hero.EffectiveATK;
        }

        return Mathf.Max(0, Mathf.RoundToInt(total * (1f + teamBonusMultiplier)));
    }
}
