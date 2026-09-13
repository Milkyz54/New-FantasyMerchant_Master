using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC-A — Main scene play rect (no Ground object in scene asset).</summary>
    public static class WorldMovementMainPlayAreaLayoutRules
    {
        /// <summary>Main — ขอบกว้างมาก (มิ้ว) · ไม่มี Ground object ใน scene asset.</summary>
        public static readonly Bounds DefaultPlayBounds =
            new Bounds(Vector3.zero, new Vector3(320f, 200f, 0.1f));
    }
}
