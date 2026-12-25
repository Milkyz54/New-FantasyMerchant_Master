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
        /// <summary>Where the boss fell, when that is known. The heart jumps out of there.</summary>
        public UnityEngine.Vector2? FellAt;
        public bool HasRadarItem;
        public FatigueLevel HeroFatigue;

        public HeroGrade EffectiveGrade =>
            Hero != null ? Hero.Grade : (PlayerProxy != null ? PlayerProxy.GradeFromLevel() : HeroGrade.C);
    }
}
