#if UNITY_EDITOR
using FantasyMerchant.Inventory;
using UnityEngine;

namespace FantasyMerchant.Tools
{
    /// <summary>Editor Play Mode — Shift+M grants all Zincrae test mushrooms to hero bag (§HS10).</summary>
    public static class EditorPlayZincraeMushroomGrant
    {
        public const int DefaultGrantCount = 3;

        private static readonly string[] MushroomIds =
        {
            "CommonMushroom",
            "ForestMushroom",
            "GlowingMushroom",
            "GoldenMushroom",
            "PoisonousMushroom"
        };

        public static bool WasGrantHotkeyPressedThisFrame()
        {
            return Input.GetKeyDown(KeyCode.M)
                && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        }

        public static bool TryGrant(int countPerType = DefaultGrantCount)
        {
            int n = Mathf.Max(1, countPerType);
            int granted = 0;
            for (int i = 0; i < MushroomIds.Length; i++)
            {
                if (HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero(MushroomIds[i], n))
                {
                    granted++;
                }
            }

            if (granted == 0)
            {
                Debug.LogWarning("[EditorPlayZincraeMushroomGrant] Hero bag unavailable — cannot grant mushrooms.");
                return false;
            }

            Debug.Log(
                "[EditorPlayZincraeMushroomGrant] Granted " + n + "x each mushroom to hero bag (I). " +
                "Night Market + Zincrae: Shift+M · hearts data: ZincraeFriendshipData.json");
            return true;
        }
    }
}
#endif
