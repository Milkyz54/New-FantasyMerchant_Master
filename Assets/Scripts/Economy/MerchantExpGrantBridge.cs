using UnityEngine;

namespace FantasyMerchant.Economy
{
    /// <summary>Applies Merchant EXP to <see cref="MerchantProgressionSystem"/> (MP4).</summary>
    public static class MerchantExpGrantBridge
    {
        public static bool TryGrant(int amount, string sourceTag)
        {
            if (amount <= 0)
            {
                return false;
            }

            MerchantProgressionSystem system = MerchantProgressionSystem.Instance;
            if (system == null)
            {
                return false;
            }

            system.AddExp(amount);
            Debug.Log($"[MerchantExp] +{amount} from {sourceTag} (Lv.{system.GetLevel()}, total={system.GetTotalExp()}).");
            return true;
        }
    }
}
