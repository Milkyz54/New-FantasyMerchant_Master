using System;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public static class FarmDecorationVisualRules
    {
        public static Color ResolveTintForItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return new Color(0.55f, 0.55f, 0.55f, 1f);
            }

            if (ItemDatabase.TryGetItem(itemId.Trim(), out ItemDbEntry entry)
                && entry != null
                && !string.IsNullOrWhiteSpace(entry.docId))
            {
                return ResolveTintForDocId(entry.docId);
            }

            string id = itemId.Trim();
            if (id.StartsWith("FarmDecoSp", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.62f, 0.62f, 0.66f, 1f);
            }

            if (id.StartsWith("FarmDecoWp", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.58f, 0.42f, 0.24f, 1f);
            }

            if (id.StartsWith("FarmDecoSf", StringComparison.OrdinalIgnoreCase)
                || id.StartsWith("FarmDecoBw", StringComparison.OrdinalIgnoreCase)
                || id.StartsWith("FarmDecoCw", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.48f, 0.48f, 0.5f, 1f);
            }

            if (id.StartsWith("FarmDecoWf", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.5f, 0.38f, 0.22f, 1f);
            }

            if (id.StartsWith("FarmDecoLt", StringComparison.OrdinalIgnoreCase))
            {
                return new Color(0.95f, 0.85f, 0.35f, 1f);
            }

            return new Color(0.55f, 0.55f, 0.55f, 1f);
        }

        private static Color ResolveTintForDocId(string docId)
        {
            string prefix = docId.Length >= 5 ? docId.Substring(0, 5).ToUpperInvariant() : docId.ToUpperInvariant();
            switch (prefix)
            {
                case "DC-SP":
                    return new Color(0.62f, 0.62f, 0.66f, 1f);
                case "DC-WP":
                    return new Color(0.58f, 0.42f, 0.24f, 1f);
                case "DC-SF":
                case "DC-BW":
                case "DC-CW":
                    return new Color(0.48f, 0.48f, 0.5f, 1f);
                case "DC-WF":
                    return new Color(0.5f, 0.38f, 0.22f, 1f);
                case "DC-LT":
                    return new Color(0.95f, 0.85f, 0.35f, 1f);
                default:
                    return new Color(0.55f, 0.55f, 0.55f, 1f);
            }
        }
    }
}
