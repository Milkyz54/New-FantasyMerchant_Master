using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Runtime-only charge state for the player's watering can.</summary>
    public static class WateringCanChargeRuntime
    {
        public const int MaxCharge = 5;
        private static int currentCharge = MaxCharge;

        public static int CurrentCharge => Mathf.Clamp(currentCharge, 0, MaxCharge);

        public static void RefillToMax()
        {
            currentCharge = MaxCharge;
        }

        public static void SetCharge(int charge)
        {
            currentCharge = Mathf.Clamp(charge, 0, MaxCharge);
        }

        public static bool TryConsumeOne(out int remainingCharge)
        {
            if (CurrentCharge <= 0)
            {
                remainingCharge = 0;
                return false;
            }

            currentCharge = Mathf.Max(0, currentCharge - 1);
            remainingCharge = currentCharge;
            return true;
        }
    }
}
