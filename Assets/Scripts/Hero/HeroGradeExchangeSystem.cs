using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class HeroGradeExchangeSystem : MonoBehaviour
    {
        [SerializeField] private HeroRosterSystem roster;
        private IInventorySystem inventory;

        public void Initialize(HeroRosterSystem rosterSystem, IInventorySystem inventorySystem)
        {
            roster = rosterSystem;
            inventory = inventorySystem;
        }

        public bool ExchangeBossHeartForGrade(string heroId, string heartId)
        {
            EnsureReferences();
            if (roster == null || inventory == null || string.IsNullOrWhiteSpace(heartId) || !roster.ContainsHero(heroId))
            {
                return false;
            }

            if (!inventory.RemoveItem(heartId, 1))
            {
                return false;
            }

            return roster.UpgradeHeroGrade(heroId, TargetGradeFromHeart(heartId));
        }

        public bool RerollHeroGradeWithHeart(string heroId, string heartId)
        {
            EnsureReferences();
            if (roster == null || inventory == null || string.IsNullOrWhiteSpace(heartId) || !roster.ContainsHero(heroId))
            {
                return false;
            }

            if (!inventory.RemoveItem(heartId, 1))
            {
                return false;
            }

            return roster.RerollHeroGrade(heroId, heartId.GetHashCode());
        }

        public bool ApplyHeartSpecialization(string heroId, string heartId, HeroSpecialization specialization)
        {
            EnsureReferences();
            if (specialization == HeroSpecialization.None ||
                roster == null ||
                inventory == null ||
                string.IsNullOrWhiteSpace(heartId) ||
                !roster.ContainsHero(heroId))
            {
                return false;
            }

            if (!inventory.RemoveItem(heartId, 1))
            {
                return false;
            }

            return roster.SetHeroSpecialization(heroId, specialization);
        }

        private void EnsureReferences()
        {
            if (roster == null)
            {
                roster = FindAnyObjectByType<HeroRosterSystem>();
            }

            inventory ??= FindAnyObjectByType<InventorySystem>();
        }

        private static HeroGrade TargetGradeFromHeart(string heartId)
        {
            if (heartId.Contains("T3"))
            {
                return HeroGrade.S;
            }

            if (heartId.Contains("T2"))
            {
                return HeroGrade.A;
            }

            return HeroGrade.B;
        }
    }
}
