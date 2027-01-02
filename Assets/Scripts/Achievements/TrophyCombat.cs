using FantasyMerchant.Player;

namespace FantasyMerchant.UI
{
    public sealed partial class TrophyBook
    {
        private bool raid, duel;
        private float lastHealth;

        internal static void Enter(int floor, bool entering)
        {
            if (!Playing) return;
            if (entering || !Current.slot.dungeon)
            {
                Current.slot.dungeon = true;
                Current.slot.defeated = false;
            }
            Current.duel = false;
            Current.Reach(25);
            Current.Check(29, floor == 10);
        }

        internal static void BeginBoss(bool cityRaid)
        {
            if (!Playing || !PlayerStats.Instance) return;
            Current.lastHealth = PlayerStats.Instance.CurrentHp;
            if (cityRaid) Current.raid = true;
            else Current.duel = true;
        }

        internal static void Health(float now, float max)
        {
            if (now < Current.lastHealth) Current.raid = Current.duel = false;
            Current.lastHealth = now;
        }

        internal static void Killed(bool boss)
        {
            if (!Playing) return;
            Current.slot.defeated = true;
            Current.Reach(26);
            Current.Add(27);
            if (!boss) return;
            Current.Check(32, Current.duel);
            Current.duel = false;
        }

        internal static void Defended()
        {
            if (!Playing) return;
            Current.Reach(31);
            Current.Check(32, Current.raid);
            Current.raid = false;
        }

        internal static void ExitDungeon(int floor)
        {
            var hero = PlayerStats.Instance;
            if (!Playing || !Current.slot.dungeon || !hero || hero.CurrentHp <= 0) return;
            Current.Check(77, !Current.slot.defeated);
            Current.Check(78, floor == 1 && hero.CurrentHp * 10 < hero.MaxHp);
            Current.slot.dungeon = false;
            Current.duel = false;
        }
    }
}
