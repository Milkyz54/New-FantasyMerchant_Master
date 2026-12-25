using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>What the hall of heroes (<see cref="HeroActiveSwapPanel"/>) says about a hero. Only words and sums; the rules are where they were.</summary>
    public static class MusterRules
    {
        public const string Title = "Heroes", Active = "Active", New = "New!", NotMet = "Not met yet";
        public const string Caller = "Zincrae", CallerCard = "Calls heroes";
        public const float OwnAttack = 10f;                                                         // PlayerStats: the attack of the Merchant without gear

        public enum Act { Active, Swap, Wait, Locked }

        public static Act For(bool met, bool active, float wait) => !met ? Act.Locked : active ? Act.Active : wait > 0f ? Act.Wait : Act.Swap;

        public static string Label(Act act, float wait) => act switch
        {
            Act.Active => "Active now", Act.Swap => "Swap", Act.Wait => "Swap in " + HeroSwapCooldownBridge.FormatRemainingMmSs(wait), _ => "How to unlock"
        };

        /// <summary>What only this hero does: HeroStatsAndRingsRules, HeroSwing and PlayerStats.TryPaladinHeal hold the numbers.</summary>
        public static string Gift(string hero) => hero switch
        {
            "HR000" => "Pays 5% less in the shops",
            "HR001" => "Takes 10% less damage",
            "HR002" => "Waits 20% less between shots",
            "HR003" => "Deals 15% more damage",
            "HR004" => "Hits heal 5% HP, every 8 seconds",
            "HR005" => "1 hit in 4 deals 50% more",
            "HR006" => "Burns foes and drinks 5% of the damage",
            _ => string.Empty
        };

        /// <summary>The bar of a hero without rings: what everybody has, and what they have more or less than the Merchant.</summary>
        public static int Hp(float plain, int extra) => Mathf.Max(1, Mathf.RoundToInt(plain + extra));

        /// <summary>Attack without gear and rings, which every hero wears for themself.</summary>
        public static int Attack(int extra) => Mathf.Max(1, Mathf.RoundToInt(OwnAttack + extra));

        public static string Count(int met, int all) => $"{met} of {all} heroes";

        public static string CallerWords(int met, int all, int hearts, bool trusted)
        {
            if (all > 0 && met >= all) return "Everyone has answered. There is nobody left to call.";
            string bag = hearts == 1 ? "You carry 1 Boss Heart." : $"You carry {hearts} Boss Hearts.";
            return (trusted ? "Bring her a Boss Heart at the Night Market, and a hero may answer. " : "Win her trust first: 10 hearts. Then bring her a Boss Heart at the Night Market. ") + bag;
        }
    }
}
