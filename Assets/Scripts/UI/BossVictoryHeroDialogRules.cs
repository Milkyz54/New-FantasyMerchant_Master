namespace FantasyMerchant.UI
{
    /// <summary>§P3-B — hero line after boss defeat (Design §3.3).</summary>
    public static class BossVictoryHeroDialogRules
    {
        public static string PickLine(string bossId)
        {
            if (string.IsNullOrWhiteSpace(bossId))
            {
                return "We did it — onward!";
            }

            string key = bossId.Trim().ToUpperInvariant();
            switch (key)
            {
                case "BOSS_T1":
                case "SLIME_KING":
                    return "That easy? What a mess...";
                case "BOSS_T2":
                case "GOBLIN_CHIEF":
                    return "No discipline at all, goblins.";
                case "BOSS_T3":
                case "ALPHA_WOLF":
                    return "Sorry... but I had to get through.";
                case "SKELETON_LORD":
                    return "Go rest already.";
                case "ORC_WARLORD":
                    return "Strong — but not strong enough!";
                case "ELDER_ELEMENTAL":
                    return "Nature's power... beautiful.";
                case "LICH":
                    return "This soul deserved peace long ago.";
                case "CURSED_ALPHA":
                    return "The curse is gone. Sleep well, old wolf.";
                case "PHANTOM_KNIGHT":
                    return "This is what I've been waiting for!";
                case "ABYSS_LORD":
                case "FINAL_BOSS":
                    return "It's over... the city is safe now.";
                default:
                    return "Victory — let's keep moving.";
            }
        }

        public static string FormatBossTitle(string bossId, int floor)
        {
            if (!string.IsNullOrWhiteSpace(bossId))
            {
                string key = bossId.Trim().ToUpperInvariant();
                if (Combat.Dungeon.DungeonFloorBosses.Find(key) is { } boss)
                {
                    return $"{boss.Name}, Floor {floor}";
                }

                if (key.StartsWith("BOSS_T") && int.TryParse(key.Substring(6), out int tier))
                {
                    return $"Floor {floor} Boss (Tier {tier})";
                }
            }

            return $"Floor {floor} Boss";
        }
    }
}
