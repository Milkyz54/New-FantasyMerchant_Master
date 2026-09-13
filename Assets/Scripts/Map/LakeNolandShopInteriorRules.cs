using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.1 — ภายในร้านอุปกรณ์ตกปลา (ใช้ซีน ShopInterior_Fishing).</summary>
    public static class LakeNolandShopInteriorRules
    {
        /// <summary>Exit object created by <see cref="ShopInteriorNpcSpawner"/>.</summary>
        public const string SpawnedExitObjectName = "Exit_Door";

        public static readonly Vector3 PlayerSpawnPosition = new Vector3(0f, -2f, 0f);
        /// <summary>ใต้ PatrolHalfExtents.y แต่ยังอยู่ในกำแพงใต้ (ชิด Wall_South ด้านใน).</summary>
        public static readonly Vector3 ExitLocalPosition = new Vector3(0f, -2.45f, 0f);
        public static readonly Vector3 NolandNpcPosition = new Vector3(0f, 0.35f, 0f);
        public static readonly Vector3 NolandNpcScale = new Vector3(1.35f, 1.35f, 1f);
        public static readonly Vector3 PatrolHalfExtents = new Vector3(5f, 3f, 0f);
        public static readonly Color NolandNpcColor = new Color(0.25f, 0.55f, 0.85f, 1f);
    }
}
