using System;

namespace FantasyMerchant.Equipment
{
    /// <summary>
    /// Hero-lock for five-slot gear: class prefix (WP-MC, AR-WR, RG-MC) or explicit catalog/JSON lock.
    /// Global rings (RG-GL*) and items without lock remain all-hero (§WC-B.5).
    /// </summary>
    public static class WeaponCraftByHeroEquipLockRules
    {
        public static string[] ResolveHeroLockList(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return null;
            }

            string id = itemId.Trim();
            string[] explicitLock = ResolveExplicitLock(id);
            if (explicitLock != null)
            {
                return explicitLock;
            }

            if (!TryParseClassCode(id, out string classCode))
            {
                return null;
            }

            if (IsAllHeroClassCode(classCode))
            {
                return null;
            }

            if (TryMapClassCodeToHeroId(classCode, out string heroId))
            {
                return new[] { heroId };
            }

            return null;
        }

        private static string[] ResolveExplicitLock(string itemId)
        {
            if (WeaponCraftByHeroCatalog.TryGetItem(itemId, out WeaponCraftByHeroItemJson wc) && wc != null)
            {
                if (wc.heroLockList != null && wc.heroLockList.Length > 0)
                {
                    return wc.heroLockList;
                }

                if (!string.IsNullOrWhiteSpace(wc.heroLock)
                    && !string.Equals(wc.heroLock, "all", StringComparison.OrdinalIgnoreCase))
                {
                    return new[] { wc.heroLock.Trim() };
                }
            }

            return null;
        }

        private static bool TryParseClassCode(string itemId, out string classCode)
        {
            classCode = null;
            int dash = itemId.IndexOf('-');
            if (dash < 0 || dash >= itemId.Length - 2)
            {
                return false;
            }

            string suffix = itemId.Substring(dash + 1);
            if (suffix.Length < 2)
            {
                return false;
            }

            classCode = suffix.Substring(0, 2).ToUpperInvariant();
            return true;
        }

        private static bool IsAllHeroClassCode(string classCode)
        {
            return string.Equals(classCode, "GL", StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryMapClassCodeToHeroId(string classCode, out string heroId)
        {
            heroId = null;
            if (string.IsNullOrWhiteSpace(classCode))
            {
                return false;
            }

            string code = classCode.Trim().ToUpperInvariant();
            switch (code)
            {
                case "MC":
                    heroId = "HR000";
                    return true;
                case "WR":
                    heroId = "HR001";
                    return true;
                case "AR":
                case "AC":
                    heroId = "HR002";
                    return true;
                case "MG":
                    heroId = "HR003";
                    return true;
                case "PL":
                    heroId = "HR004";
                    return true;
                case "AS":
                    heroId = "HR005";
                    return true;
                case "DK":
                    heroId = "HR006";
                    return true;
                default:
                    return false;
            }
        }
    }
}
