using System;

namespace FantasyMerchant.Hero
{
    public enum HeroSpecialization
    {
        None,
        Berserker,
        Guardian,
        Trader
    }

    [Serializable]
    public class HeroInstanceState
    {
        public string heroId;
        public HeroGrade grade;
        public int level = 1;

        /// <summary>
        /// RETIRED 2026-12-04 — not used by anything, and not a feature waiting to be finished.
        ///
        /// <para>It survives from the multi-hero design: one hero was played and the others could be
        /// assigned elsewhere, city defense among them. The game settled on a single hero who is the
        /// player's own character — it farms, dungeons and fights raids — so there are no benched
        /// heroes to post anywhere.</para>
        ///
        /// <para>The owner's ruling (2026-12-04): "defend the city" means the player goes and fights
        /// the boss. No passive reduction. Master Plan §8.5 describes a three-hero garrison capped at
        /// 20%; that section belongs to the retired design and its own rule excludes the hero under
        /// the player's control, which in a one-hero game leaves nobody to count.</para>
        ///
        /// <para>Unreachable while playing: no button, scene or prefab calls
        /// HeroManagementPanel.SetCityDefense, so only tests ever set it. Pinned by
        /// RetiredCityDefenseFlagV9Tests. Read C11 in
        /// Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md first — this was
        /// mistaken for outstanding work once and the resulting feature had to be withdrawn.</para>
        /// </summary>
        public bool assignedToCityDefense;

        public HeroSpecialization specialization = HeroSpecialization.None;

        public HeroInstanceState(string id, HeroGrade initialGrade)
        {
            heroId = id;
            grade = initialGrade;
        }
    }
}
