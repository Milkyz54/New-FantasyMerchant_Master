using System.Text;

namespace FantasyMerchant.UI
{
    /// <summary>ASCII-only sparkline so LiberationSans TMP shows bars (no missing Unicode blocks).</summary>
    public static class EconomyDashboardSparklineAsciiRules
    {
        private static readonly char[] Bars = { '_', '.', ':', '-', '=', '+', '#' };

        public static string BuildFromPnlValues(int[] values, int count)
        {
            if (values == null || count <= 0)
            {
                return string.Empty;
            }

            int min = values[0];
            int max = values[0];
            for (int i = 1; i < count; i++)
            {
                if (values[i] < min)
                {
                    min = values[i];
                }

                if (values[i] > max)
                {
                    max = values[i];
                }
            }

            if (min == max)
            {
                return new string(Bars[3], count);
            }

            var builder = new StringBuilder(count);
            for (int i = 0; i < count; i++)
            {
                float t = (values[i] - min) / (float)(max - min);
                int index = UnityEngine.Mathf.Clamp(UnityEngine.Mathf.RoundToInt(t * (Bars.Length - 1)), 0, Bars.Length - 1);
                builder.Append(Bars[index]);
            }

            return builder.ToString();
        }
    }
}
