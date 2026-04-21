using System.Collections.Generic;

public static class CombatCalculator
{
    public static int CalculateMitigatedDamage(int attackPower, int defenderDefense, float damageScale = 1f,
        float defenseCurve = 80f, float maxReduction = 0.6f)
        => CombatMath.CalculateMitigatedDamage(attackPower, defenderDefense, damageScale, defenseCurve, maxReduction);

    public static int CalculateDungeonHit(DungeonFloorData floorData, HeroInstance defender)
        => CombatMath.CalculateDungeonHit(floorData, defender);

    public static int CalculateBossHit(BossData bossData, HeroInstance defender, float damageScale = 0.5f)
        => CombatMath.CalculateBossHit(bossData, defender, damageScale);

    public static int CalculateRaidDamagePerTick(IEnumerable<HeroInstance> attackers, float teamBonusMultiplier = 0f)
        => CombatMath.CalculateRaidDamagePerTick(attackers, teamBonusMultiplier);
}
