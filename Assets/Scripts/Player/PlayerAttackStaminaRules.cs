namespace FantasyMerchant.Player
{
    /// <summary>
    /// V9 C01 (§22) — stamina cost of an attack is a code constant, not a serialized field, so the legacy
    /// <c>attackStaminaCost: 5</c> still stored in ~20 scenes has no effect (owner decision: do not edit scenes).
    /// </summary>
    public static class PlayerAttackStaminaRules
    {
        /// <summary>One attack that connects with a monster costs 1 stamina.</summary>
        public const float StaminaCostPerConnectedHit = 1f;

        /// <summary>Stamina required to start an attack (stamina 0 → cannot attack).</summary>
        public const float StaminaRequiredToAttack = StaminaCostPerConnectedHit;

        /// <summary>Cost actually spent: 1 on a hit, 0 on a miss.</summary>
        public static float ResolveCost(bool hitMonster)
        {
            return hitMonster ? StaminaCostPerConnectedHit : 0f;
        }
    }
}
