using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>§L10 — ใช้เบ็ดจาก Inventory ตอนเริ่มตกปลา (ถ้ามี).</summary>
    public static class FishingBaitUseBridge
    {
        public const string BasicBaitId = "NolandBaitBasic";
        public const string SilverBaitId = "NolandBaitSilver";
        public const string GoldBaitId = "NolandBaitGold";
        private const string MissingBaitMessage =
            "No bait in hero bag — buy at Noland's shop (I), then press F";

        public static bool HeroBagHasAnyBait()
        {
            return FishingBaitHeroBagBridge.CountBait(GoldBaitId) > 0
                || FishingBaitHeroBagBridge.CountBait(SilverBaitId) > 0
                || FishingBaitHeroBagBridge.CountBait(BasicBaitId) > 0;
        }

        public static string BuildPreCastHintMessage()
        {
            return HeroBagHasAnyBait()
                ? "Bait ready in hero bag — press F to cast"
                : MissingBaitMessage;
        }

        public static bool TryConsumeBaitForCast(out string baitIdUsed, out string message)
        {
            baitIdUsed = null;
            message = MissingBaitMessage;

            if (FishingBaitHeroBagBridge.CountBait(GoldBaitId) > 0)
            {
                FishingBaitHeroBagBridge.TryRemoveBait(GoldBaitId);
                baitIdUsed = GoldBaitId;
                message = "Used Gold Bait (+Legendary)";
                return true;
            }

            if (FishingBaitHeroBagBridge.CountBait(SilverBaitId) > 0)
            {
                FishingBaitHeroBagBridge.TryRemoveBait(SilverBaitId);
                baitIdUsed = SilverBaitId;
                message = "Used Silver Bait (+Rare)";
                return true;
            }

            if (FishingBaitHeroBagBridge.CountBait(BasicBaitId) > 0)
            {
                FishingBaitHeroBagBridge.TryRemoveBait(BasicBaitId);
                baitIdUsed = BasicBaitId;
                message = "Used Basic Bait";
                return true;
            }

            return false;
        }
    }
}
