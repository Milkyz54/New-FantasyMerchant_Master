using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.4 — หอย/ปลาดาวบนชายหาด Lake (local ใต้ ForestRoot).</summary>
    public static class LakeBeachMaterialLayoutRules
    {
        public const string BeachPickupsRootName = "LakeBeachPickups";

        public static readonly Vector3 BeachPickupsRootLocalPosition = new Vector3(5f, -3.2f, 0f);
        public static readonly Vector3 ShellPickupLocal = new Vector3(-2.5f, 0.15f, 0f);
        public static readonly Vector3 StarfishPickupLocal = new Vector3(1.2f, -0.1f, 0f);
        public static readonly Vector3 ShellPickupSecondLocal = new Vector3(3.8f, 0.05f, 0f);

        public static readonly Vector3 PickupScale = new Vector3(1.1f, 1.1f, 1f);
        public static readonly Color ShellColor = new Color(0.92f, 0.88f, 0.78f, 1f);
        public static readonly Color StarfishColor = new Color(0.95f, 0.55f, 0.25f, 1f);
        public static readonly Vector2 PickupColliderSize = new Vector2(1.4f, 1.4f);
    }
}
