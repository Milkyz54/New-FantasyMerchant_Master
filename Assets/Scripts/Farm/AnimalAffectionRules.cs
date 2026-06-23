using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§C-4 affection thresholds, hearts display, decay constants.</summary>
    public static class AnimalAffectionRules
    {
        public const int MaxAffection = 100;
        public const int PetGain = 1;
        public const int UnfedDecayPerDay = 5;
        public const int UnfedDaysBeforeDecay = 3;

        public static int ClampAffection(int value)
        {
            return Mathf.Clamp(value, 0, MaxAffection);
        }

        public static int ResolveLevel(int affection)
        {
            int a = ClampAffection(affection);
            if (a >= 61)
            {
                return 4;
            }

            if (a >= 31)
            {
                return 3;
            }

            if (a >= 11)
            {
                return 2;
            }

            return 1;
        }

        /// <summary>ASCII-safe hearts for legacy UI font (Lv1 ♡♡♡ … Lv4 ♥♥♥).</summary>
        public static string FormatHearts(int affection)
        {
            int level = ResolveLevel(affection);
            switch (level)
            {
                case 4:
                    return "♥♥♥";
                case 3:
                    return "♥♥♡";
                case 2:
                    return "♥♡♡";
                default:
                    return "♡♡♡";
            }
        }

        public static string FormatBondLabel(int affection)
        {
            int a = ClampAffection(affection);
            return $"Bond Lv.{ResolveLevel(a)} {FormatHearts(a)} ({a}/{MaxAffection})";
        }

        public static bool ShouldApplyUnfedDecay(int consecutiveUnfedDays)
        {
            return consecutiveUnfedDays >= UnfedDaysBeforeDecay;
        }

        public static int ApplyUnfedDecay(int affection)
        {
            return ClampAffection(affection - UnfedDecayPerDay);
        }
    }
}
