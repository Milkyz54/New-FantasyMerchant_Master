using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>
    /// V9 §26 H5 — grade reroll weights per Boss Heart tier from <c>Fixed_Hero_Grade_Rolls.csv</c>
    /// (BH001 → T1, BH002 → T2, BH003 → T3; columns CatalystItemID,Grade,Weight). Falls back to the spec values
    /// (T1 55/28/14/3, T2 30/35/25/10, T3 10/25/40/25) when the file or a row is missing. Pure: the caller passes the RNG.
    /// </summary>
    public static class HeroGradeRollTable
    {
        public const string ResourcePath = "Data/Fixed_Hero_Grade_Rolls";

        private static readonly int[][] Fallback =
        {
            new[] { 55, 28, 14, 3 },
            new[] { 30, 35, 25, 10 },
            new[] { 10, 25, 40, 25 }
        };

        private static int[][] s_weights;

        /// <summary>Weights in grade order C, B, A, S for tier 1–3 (out-of-range tiers clamp).</summary>
        public static int[] GetWeights(int heartTier)
        {
            EnsureLoaded();
            return (int[])s_weights[ClampTier(heartTier) - 1].Clone();
        }

        public static HeroGrade Pick(int heartTier, System.Random rng)
        {
            int[] w = GetWeights(heartTier);
            int total = w[0] + w[1] + w[2] + w[3];
            if (total <= 0 || rng == null)
            {
                return HeroGrade.C;
            }

            int roll = rng.Next(0, total);
            if (roll < w[0])
            {
                return HeroGrade.C;
            }

            if (roll < w[0] + w[1])
            {
                return HeroGrade.B;
            }

            return roll < w[0] + w[1] + w[2] ? HeroGrade.A : HeroGrade.S;
        }

        public static void ResetForTests()
        {
            s_weights = null;
        }

        private static int ClampTier(int tier)
        {
            return tier < 1 ? 1 : (tier > 3 ? 3 : tier);
        }

        private static void EnsureLoaded()
        {
            if (s_weights != null)
            {
                return;
            }

            var loaded = new int[3][];
            for (int t = 0; t < 3; t++)
            {
                loaded[t] = (int[])Fallback[t].Clone();
            }

            TextAsset csv = Resources.Load<TextAsset>(ResourcePath);
            if (csv != null)
            {
                string[] lines = csv.text.Split('\n');
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] c = lines[i].Trim().Split(',');
                    if (c.Length < 3)
                    {
                        continue;
                    }

                    int tier = c[0].Trim() switch { "BH001" => 1, "BH002" => 2, "BH003" => 3, _ => 0 };
                    int grade = c[1].Trim() switch { "C" => 0, "B" => 1, "A" => 2, "S" => 3, _ => -1 };
                    if (tier == 0 || grade < 0
                        || !int.TryParse(c[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int weight))
                    {
                        continue;
                    }

                    loaded[tier - 1][grade] = Mathf.Max(0, weight);
                }
            }

            s_weights = loaded;
        }
    }
}
