using FantasyMerchant.Hero;
using FantasyMerchant.Player;

namespace FantasyMerchant.Combat.BossHeart
{
    public enum FatigueLevel
    {
        Fresh,
        Normal,
        Tired,
        Exhausted
    }

    public class DropContext
    {
        public HeroData Hero;
        public PlayerStats PlayerProxy;
        public int DungeonFloor;
        public bool HasRadarItem;
        public FatigueLevel HeroFatigue;

        public HeroGrade EffectiveGrade =>
            Hero != null ? Hero.Grade : (PlayerProxy != null ? PlayerProxy.GradeFromLevel() : HeroGrade.C);
    }
}
