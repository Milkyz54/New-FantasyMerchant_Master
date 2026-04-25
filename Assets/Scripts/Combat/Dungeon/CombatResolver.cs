namespace FantasyMerchant.Combat.Dungeon
{
    public static class CombatResolver
    {
        public static float ResolveDamage(float attack, float defense)
        {
            float reduced = attack - defense;
            return reduced > 1f ? reduced : 1f;
        }
    }
}
