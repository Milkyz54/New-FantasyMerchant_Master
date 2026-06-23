using System.Collections.Generic;
using System.Text;

namespace FantasyMerchant.UI
{
    /// <summary>Readable grouping for daily summary livestock block.</summary>
    public static class DailySummaryFormatRules
    {
        public static string FormatLivestockSection(string[] rawLines)
        {
            if (rawLines == null || rawLines.Length == 0)
            {
                return string.Empty;
            }

            var needsFeed = new Dictionary<string, int>(8);
            var produced = new Dictionary<string, int>(8);
            var bondLines = new List<string>(4);
            var other = new List<string>(4);

            for (int i = 0; i < rawLines.Length; i++)
            {
                string line = rawLines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (line.IndexOf("bond -", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                    line.IndexOf("unfed ", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    bondLines.Add(line.Trim());
                    continue;
                }

                if (line.IndexOf(" needs feed", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string name = line.Replace(" needs feed", string.Empty).Trim();
                    needsFeed.TryGetValue(name, out int n);
                    needsFeed[name] = n + 1;
                    continue;
                }

                if (line.IndexOf(" produced ", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    produced[line.Trim()] = 1;
                    continue;
                }

                other.Add(line.Trim());
            }

            var sb = new StringBuilder();
            sb.AppendLine();
            sb.AppendLine("--- Livestock ---");

            AppendCountGroup(sb, needsFeed, "needs feed");
            foreach (KeyValuePair<string, int> p in produced)
            {
                sb.Append("  • ");
                sb.AppendLine(p.Key);
            }

            for (int i = 0; i < bondLines.Count; i++)
            {
                sb.Append("  • ");
                sb.AppendLine(bondLines[i]);
            }

            for (int i = 0; i < other.Count; i++)
            {
                sb.Append("  • ");
                sb.AppendLine(other[i]);
            }

            return sb.ToString().TrimEnd();
        }

        private static void AppendCountGroup(StringBuilder sb, Dictionary<string, int> counts, string suffix)
        {
            foreach (KeyValuePair<string, int> pair in counts)
            {
                sb.Append("  • ");
                if (pair.Value > 1)
                {
                    sb.Append(pair.Value);
                    sb.Append("× ");
                }

                sb.Append(pair.Key);
                sb.Append(" — ");
                sb.AppendLine(suffix);
            }
        }
    }
}
