using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>
    /// V9 §4.1–§4.4 (J2) — single sell-price equation (TARGET numbers):
    /// unit = floor(base × clamp(csvMult × season × event, 0.90–1.10 on days 1–7 only) × demand × global × hero × channel).
    /// demand = clamp(1 + (20 − Q) × 0.015, 0.70, 1.30). Piece i of a batch uses Q + (i − 1) and is floored per piece,
    /// so one bulk sale equals the same pieces sold one by one.
    /// </summary>
    public static class MarketPriceRules
    {
        public const float SoftIntroMin = 0.90f;
        public const float SoftIntroMax = 1.10f;
        public const int SoftIntroLastDay = 7;
        public const float SeasonMin = 0.90f;
        public const float SeasonMax = 1.20f;
        public const double DemandMin = 0.70;
        public const double DemandMax = 1.30;
        public const double QRef = 20.0;
        public const double DemandSlope = 0.015;
        public const double DailyQDecay = 0.70;

        /// <summary>Q at which demand reaches its floor (0.70): beyond it every piece has the same price.</summary>
        public const double QAtDemandFloor = QRef + (1.0 - DemandMin) / DemandSlope; // 40

        private const double FloorEpsilon = 1e-9;

        public static double Demand(double q)
        {
            double d = 1.0 + (QRef - q) * DemandSlope;
            return d < DemandMin ? DemandMin : (d > DemandMax ? DemandMax : d);
        }

        /// <summary>Steps 2–5: csvMult × season × event, clamped to 0.90–1.10 only on days 1–7 (soft intro).</summary>
        public static double MarketFactor(
            float csvTimesSeason,
            float eventMult,
            int dayNumber,
            bool softIntroEnabled = true,
            float softIntroPercent = 1f - SoftIntroMin)
        {
            double p = Mathf.Max(0f, csvTimesSeason) * (double)Mathf.Max(0f, eventMult);
            if (softIntroEnabled && dayNumber >= 1 && dayNumber <= SoftIntroLastDay)
            {
                double pct = Mathf.Clamp01(softIntroPercent);
                double min = 1.0 - pct;
                double max = 1.0 + pct;
                p = p < min ? min : (p > max ? max : p);
            }

            return p;
        }

        public static int QuoteUnit(int basePrice, double marketFactor, double demand, double global, double hero, double channel)
        {
            if (basePrice <= 0)
            {
                return 0;
            }

            double raw = basePrice * marketFactor * demand * global * hero * channel;
            if (raw <= 0.0)
            {
                return 0;
            }

            long unit = (long)System.Math.Floor(raw + FloorEpsilon);
            if (unit < 1)
            {
                unit = 1;
            }

            return unit > int.MaxValue ? int.MaxValue : (int)unit;
        }

        /// <summary>V9 §4.3 — shop-bought items never sell above floor(npcBuyPrice × 0.95) per piece (no buy→sell profit loop).</summary>
        public const double ShopBuyBackCapRatio = 0.95;

        /// <summary>Per-piece cap for an item sold back to the game: floor(npcBuyPrice × 0.95); int.MaxValue when not shop-bought.</summary>
        public static int ResolveShopBuyBackCap(string itemId)
        {
            if (!string.IsNullOrWhiteSpace(itemId)
                && ItemDatabase.TryGetItem(itemId, out ItemDbEntry e)
                && e != null
                && e.npcBuyPrice > 0)
            {
                return System.Math.Min((int)System.Math.Floor(e.npcBuyPrice * ShopBuyBackCapRatio + FloorEpsilon),
                    FantasyMerchant.Hero.HeroStatsAndRingsRules.ShopPrice(e.npcBuyPrice, "HR000", 5));
            }

            return int.MaxValue;
        }

        /// <summary>V9 Q18 — shop-bought item whose buy-back cap floors to 0 (npcBuyPrice 1) cannot be sold back.</summary>
        public static bool IsSellBlockedByZeroCap(string itemId)
        {
            return ResolveShopBuyBackCap(itemId) <= 0;
        }

        /// <summary>Total for <paramref name="amount"/> pieces starting at <paramref name="q"/> (piece i uses Q + i − 1).</summary>
        public static long QuoteTotal(int basePrice, int amount, double q, double marketFactor, double global, double hero, double channel)
        {
            return QuoteTotal(basePrice, amount, q, marketFactor, global, hero, channel, int.MaxValue);
        }

        /// <summary>As above with a per-piece cap (§4.3 shop buy-back cap).</summary>
        public static long QuoteTotal(
            int basePrice,
            int amount,
            double q,
            double marketFactor,
            double global,
            double hero,
            double channel,
            int perPieceCap)
        {
            if (amount <= 0 || basePrice <= 0)
            {
                return 0;
            }

            long total = 0;
            for (int i = 0; i < amount; i++)
            {
                double qi = q + i;
                if (qi >= QAtDemandFloor)
                {
                    // Demand is clamped from here on: remaining pieces all cost the same.
                    long unitAtFloor = System.Math.Min(QuoteUnit(basePrice, marketFactor, DemandMin, global, hero, channel), perPieceCap);
                    total += unitAtFloor * (long)(amount - i);
                    break;
                }

                total += System.Math.Min(QuoteUnit(basePrice, marketFactor, Demand(qi), global, hero, channel), perPieceCap);
            }

            return total;
        }
    }
}
