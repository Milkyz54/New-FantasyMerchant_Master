using FantasyMerchant.Economy;
using System;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public class HeroGradeExchangeSystem : MonoBehaviour
    {
        [SerializeField] private HeroRosterSystem roster;
        private IInventorySystem inventory;
        private int rerollNonce;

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

            // V9 §26 H6: validate BEFORE taking the heart — a hero already at/above the target grade keeps the heart.
            HeroGrade target = TargetGradeFromHeart(heartId);
            if (roster.TryGetHeroGrade(heroId, out HeroGrade current) && current >= target)
            {
                return false;
            }

            if (!inventory.RemoveItem(heartId, 1))
            {
                return false;
            }

            if (!roster.UpgradeHeroGrade(heroId, target))
            {
                inventory.AddItem(heartId, 1); // H6 rollback
                return false;
            }

            return true;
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

            int seed = BuildRerollSeed(heroId, heartId);
            int tier = FantasyMerchant.Inventory.BossHeartItemRules.ResolveTier(heartId); // V9 §26 H5
            if (!roster.RerollHeroGrade(heroId, seed, tier < 1 ? 1 : tier))
            {
                inventory.AddItem(heartId, 1); // H6 rollback
                return false;
            }

            return true;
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

            if (!roster.SetHeroSpecialization(heroId, specialization))
            {
                inventory.AddItem(heartId, 1); // H6 rollback
                return false;
            }

            return true;
        }

        private void EnsureReferences()
        {
            if (roster == null)
            {
                roster = FindFirstObjectByType<HeroRosterSystem>(FindObjectsInactive.Include);
            }

            if (inventory == null)
            {
                InventorySystem legacy = InventorySystem.Instance;
                if (legacy != null)
                {
                    inventory = legacy;
                }
                else
                {
                    InventorySystem found = FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
                    if (found != null)
                    {
                        inventory = found;
                    }
                }
            }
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

        private int BuildRerollSeed(string heroId, string heartId)
        {
            unchecked
            {
                rerollNonce++;
                int seed = 17;
                seed = (seed * 31) + DateTime.UtcNow.GetHashCode();
                seed = (seed * 31) + Guid.NewGuid().GetHashCode();
                seed = (seed * 31) + rerollNonce;
                seed = (seed * 31) + (heroId?.GetHashCode() ?? 0);
                seed = (seed * 31) + (heartId?.GetHashCode() ?? 0);
                return seed;
            }
        }
    }
}
