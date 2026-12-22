using System.Collections.Generic;
using System.Text;
using FantasyMerchant.Equipment;
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>What the two rings of the active hero add up to (see <see cref="HeroStatsAndRingsRules.RingsNow"/>).</summary>
    public struct HeroRingTotals
    {
        public int Hp, Attack, AttackPercent, DamageTakenPercent, DropPercent, ShopDiscountPercent;
        public int FoodHealPercent, HeroExpPercent, FarmExpPercent, FishExpPercent, RareFishPercent;
    }

    /// <summary>
    /// Each hero's own HP and attack (Hero_System_Design_v1_7 "สถิติฐานฮีโร่", ATK(lv) = BaseATK × (1 + Scaling × (lv − 1)))
    /// and what a worn ring gives (WeaponCraft_ByHero_v1_2). Nothing read either: seven heroes fought alike and rings
    /// did nothing. Owner 2026-12-21: the Merchant stays at 130 HP / 10 ATK and the others differ from him as the plan
    /// says; ring effects the game has no mechanism for are turned into the same average gain (WeaponCraftByHeroData).
    /// </summary>
    public static class HeroStatsAndRingsRules
    {
        public const string BaselineHeroId = HeroProgressionRules.MerchantHeroId;

        public static int HpExtra(HeroRosterEntryJson hero, HeroRosterEntryJson baseline) =>
            hero == null || baseline == null ? 0 : hero.baseHP - baseline.baseHP;

        public static int AttackExtra(HeroRosterEntryJson hero, HeroRosterEntryJson baseline, int level)
        {
            if (hero == null || baseline == null)
            {
                return 0;
            }

            float atLevel = hero.baseATK * (1f + hero.atkScaling * (Mathf.Max(1, level) - 1));
            return Mathf.RoundToInt(atLevel) - baseline.baseATK;
        }

        public static HeroRingTotals Sum(IEnumerable<WeaponCraftByHeroItemJson> rings)
        {
            var t = new HeroRingTotals();
            if (rings == null)
            {
                return t;
            }

            foreach (WeaponCraftByHeroItemJson r in rings)
            {
                if (r == null)
                {
                    continue;
                }

                t.Hp += r.ringHp;
                t.Attack += r.ringAttack;
                t.AttackPercent += r.ringAttackPercent;
                t.DamageTakenPercent += r.ringDamageTakenPercent;
                t.DropPercent += r.ringDropPercent;
                t.ShopDiscountPercent += r.ringShopDiscountPercent;
                t.FoodHealPercent += r.ringFoodHealPercent;
                t.HeroExpPercent += r.ringHeroExpPercent;
                t.FarmExpPercent += r.ringFarmExpPercent;
                t.FishExpPercent += r.ringFishExpPercent;
                t.RareFishPercent += r.ringRareFishPercent;
            }

            return t;
        }

        /// <summary>The two rings of the active hero; a broken ring gives nothing until it is mended.</summary>
        public static HeroRingTotals RingsNow()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var worn = new List<WeaponCraftByHeroItemJson>(2);
            foreach (EquipmentFiveSlotKind slot in new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight })
            {
                string id = HeroFiveSlotEquipmentStore.GetEquipped(heroId, slot);
                if (!string.IsNullOrWhiteSpace(id) && !EquipmentBrokenGearRules.IsBroken(id)
                    && WeaponCraftByHeroCatalog.TryGetItem(id, out WeaponCraftByHeroItemJson ring))
                {
                    worn.Add(ring);
                }
            }

            return Sum(worn);
        }

        public static int HpExtraNow()
        {
            return HpExtra(Roster(HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId()), Roster(BaselineHeroId));
        }

        public static int AttackExtraNow()
        {
            string heroId = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            int level = HeroProgressionSystem.Instance != null ? HeroProgressionSystem.Instance.GetLevel(heroId) : 1;
            return AttackExtra(Roster(heroId), Roster(BaselineHeroId), level);
        }

        public static int ScaleDamageTaken(int amount)
        {
            int percent = RingsNow().DamageTakenPercent + (ActiveId == "HR001" ? 10 : 0);
            if (amount <= 0 || percent <= 0)
            {
                return amount;
            }

            return Mathf.Max(1, Mathf.RoundToInt(amount * (1f - Mathf.Min(90, percent) / 100f)));
        }

        public static float DropChanceScale() => 1f + Mathf.Max(0, RingsNow().DropPercent) / 100f;

        public static int ApplyShopDiscount(int price)
        {
            return ShopPrice(price, ActiveId, RingsNow().ShopDiscountPercent);
        }

        public static string ActiveId => HeroUnlockStateSystem.Instance != null
            ? HeroUnlockStateSystem.Instance.ActiveHeroId : null;

        public static int ShopPrice(int price, string hero, int ringPercent = 0)
        {
            int percent = Mathf.Clamp(ringPercent + (hero == "HR000" ? 5 : 0), 0, 10);
            return price <= 0 || percent <= 0 ? price : Mathf.Max(1, price - Mathf.FloorToInt(price * percent / 100f));
        }

        public static int ScaleFoodHeal(int hp) => ScaleUp(hp, RingsNow().FoodHealPercent);

        public static int ScaleUp(int amount, int percent) =>
            amount <= 0 || percent <= 0 ? amount : Mathf.RoundToInt(amount * (1f + percent / 100f));

        /// <summary>What a ring row shows in the bag, e.g. "HP +20, damage taken -5%".</summary>
        public static string DescribeRing(string itemId)
        {
            if (!WeaponCraftByHeroCatalog.TryGetItem(itemId, out WeaponCraftByHeroItemJson r) || r == null)
            {
                return null;
            }

            var sb = new StringBuilder();
            Add(sb, r.ringHp, "HP +{0}");
            Add(sb, r.ringAttack, "ATK +{0}");
            Add(sb, r.ringAttackPercent, "ATK +{0}%");
            Add(sb, r.ringDamageTakenPercent, "damage taken -{0}%");
            Add(sb, r.ringDropPercent, "drops +{0}%");
            Add(sb, r.ringShopDiscountPercent, "shop prices -{0}%");
            Add(sb, r.ringFoodHealPercent, "food heals +{0}%");
            Add(sb, r.ringHeroExpPercent, "hero EXP +{0}%");
            Add(sb, r.ringFarmExpPercent, "farming EXP +{0}%");
            Add(sb, r.ringFishExpPercent, "fishing EXP +{0}%");
            Add(sb, r.ringRareFishPercent, "rare fish +{0}%");
            return sb.Length == 0 ? null : sb.ToString();
        }

        private static void Add(StringBuilder sb, int value, string format)
        {
            if (value == 0)
            {
                return;
            }

            if (sb.Length > 0)
            {
                sb.Append(", ");
            }

            sb.AppendFormat(format, value);
        }

        private static HeroRosterEntryJson Roster(string heroId)
        {
            HeroRosterEntryJson[] heroes = HeroProgressionDataCatalog.HeroRoster?.heroes;
            if (heroes == null || string.IsNullOrWhiteSpace(heroId))
            {
                return null;
            }

            foreach (HeroRosterEntryJson h in heroes)
            {
                if (h != null && string.Equals(h.id, heroId.Trim(), System.StringComparison.OrdinalIgnoreCase))
                {
                    return h;
                }
            }

            return null;
        }
    }
}
