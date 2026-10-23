namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// §3b — every floor ends with a boss. Clearing the mobs opens the boss door (already handled by
    /// <see cref="DungeonBossDoorGate"/>), the boss then spawns at the layout's <c>K</c> cell and comes
    /// after the player, and only once it falls do the stairs down unlock. Before this the boss cell was
    /// a bare marker and the stairs were open from the moment the player arrived, so a floor could be
    /// skipped by walking past everything.
    /// The boss is an ordinary <c>SimpleEnemy</c> wearing bigger numbers, which keeps combat, the health
    /// bar, death and the loot table working without a second combat path. It carries its own monster id
    /// so <c>DungeonItemDropTable.csv</c> can give it drops no ordinary monster has.
    /// </summary>
    public static class DungeonFloorBossRules
    {
        /// <summary>Health relative to a normal monster of the same floor, floor scaling included.</summary>
        public const float HpMultiplier = 8f;

        /// <summary>Damage relative to a normal monster of the same floor.</summary>
        public const float AttackMultiplier = 2f;

        /// <summary>Drawn larger so the boss reads as the thing that just walked in.</summary>
        public const float VisualScale = 1.8f;

        private const string BossIdPrefix = "BOSS_F";

        /// <summary>Distinct per floor so each boss can have its own row in the drop table.</summary>
        public static string ResolveBossMonsterTypeId(int floor)
        {
            return BossIdPrefix + ClampFloor(floor);
        }

        private static int ClampFloor(int floor)
        {
            if (floor < DungeonFloorAscendRules.MinFloor)
            {
                return DungeonFloorAscendRules.MinFloor;
            }

            return floor > DungeonFloorAscendRules.MaxFloor
                ? DungeonFloorAscendRules.MaxFloor
                : floor;
        }

        public static bool IsBossMonsterTypeId(string monsterTypeId)
        {
            return !string.IsNullOrEmpty(monsterTypeId)
                && monsterTypeId.StartsWith(BossIdPrefix, System.StringComparison.Ordinal);
        }

        /// <summary>
        /// The boss waits until the floor is empty. <paramref name="alreadySpawned"/> keeps it to one per
        /// visit, so re-entering a cleared floor does not stack bosses.
        /// </summary>
        public static bool ShouldSpawnBoss(int activeMonsterCount, bool alreadySpawned, bool defeated)
        {
            return activeMonsterCount <= 0 && !alreadySpawned && !defeated;
        }

        /// <summary>Stairs stay shut until the floor's boss is down.</summary>
        public static bool CanUseStairs(bool bossDefeated)
        {
            return bossDefeated;
        }
    }
}
