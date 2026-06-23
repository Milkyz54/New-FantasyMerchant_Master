namespace FantasyMerchant.Farm
{
    /// <summary>§C-5 bond level → bonus extra item % and double-drop % (design §4.2).</summary>
    public static class AnimalAffectionProductionRules
    {
        public const int BaseQuantity = 1;

        public static int GetBonusExtraPercent(int bondLevel)
        {
            switch (bondLevel)
            {
                case 4:
                    return 30;
                case 3:
                    return 20;
                case 2:
                    return 10;
                default:
                    return 0;
            }
        }

        public static int GetDoubleDropPercent(int bondLevel)
        {
            switch (bondLevel)
            {
                case 4:
                    return 10;
                case 3:
                    return 5;
                default:
                    return 0;
            }
        }

        public static int GetBonusExtraPercentForAffection(int affection)
        {
            return GetBonusExtraPercent(AnimalAffectionRules.ResolveLevel(affection));
        }

        public static int GetDoubleDropPercentForAffection(int affection)
        {
            return GetDoubleDropPercent(AnimalAffectionRules.ResolveLevel(affection));
        }

        /// <summary>Rolls are 0–99; success when roll &lt; threshold percent.</summary>
        public static int ResolveCollectQuantity(int affection, int rollBonus0To99, int rollDouble0To99)
        {
            int quantity = BaseQuantity;
            if (rollBonus0To99 < GetBonusExtraPercentForAffection(affection))
            {
                quantity += 1;
            }

            if (rollDouble0To99 < GetDoubleDropPercentForAffection(affection))
            {
                quantity *= 2;
            }

            return quantity;
        }
    }
}
