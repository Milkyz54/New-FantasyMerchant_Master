using UnityEngine;

namespace FantasyMerchant.Fishing
{
    /// <summary>Lake special catch — 15% รวม: หอย 10% + ปลาดาว 5% (§L6). เรียกก่อน roll ปลาปกติเมื่อต้องการ "แทนปลา".</summary>
    public static class FishingRandomEvent
    {
        public const string ShellId = "shell";
        public const string StarfishId = "starfish";

        /// <summary>รวมความน่าจะเป็นพิเศษ 15% (0.10 + 0.05).</summary>
        public const float SpecialTotalChance = 0.15f;

        /// <summary>Roll หอย/ปลาดาว — คืน <c>true</c> พร้อม <paramref name="itemId"/> ถ้าเข้า event; ไม่งั้น <c>false</c> ให้ไป roll ปลาปกติ.</summary>
        public static bool TryRollSpecialMaterial(out string itemId)
        {
            float u = Random.value;
            if (u < 0.10f)
            {
                itemId = ShellId;
                return true;
            }

            if (u < 0.15f)
            {
                itemId = StarfishId;
                return true;
            }

            itemId = null;
            return false;
        }
    }
}
