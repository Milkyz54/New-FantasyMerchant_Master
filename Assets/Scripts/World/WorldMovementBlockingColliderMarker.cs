using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Marks NC runtime colliders so bootstrap does not duplicate them.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldMovementBlockingColliderMarker : MonoBehaviour
    {
    }
}
