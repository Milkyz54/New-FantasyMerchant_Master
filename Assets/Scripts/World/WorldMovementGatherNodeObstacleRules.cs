using FantasyMerchant.Farm;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// §NC coverage — world resource nodes (<see cref="FarmGatherNode"/>) are built from a sprite plus a
    /// single interact trigger, so nothing ever stopped the hero: trees and rocks were walk-through.
    /// Trees, rocks and lumps of ore are physical obstacles; grass bushes and clay deposits lie on the ground and must stay
    /// walkable because the farm loop (till / plant / water / harvest) walks over them.
    /// </summary>
    public static class WorldMovementGatherNodeObstacleRules
    {
        /// <summary>Interact trigger radius built by <c>FarmGatherNode.EnsureCollider</c> (local units).</summary>
        public const float InteractTriggerLocalRadius = 0.7f;

        /// <summary>
        /// Kept below the building ratio (0.9) on purpose: a node's interact trigger is a fixed 0.7 local
        /// radius that is never resized, so the solid has to stay well inside it — if blocking stopped the
        /// hero outside the trigger, <c>OnTriggerEnter2D</c> would never fire and [E] could not reach the node.
        /// </summary>
        public const float SolidFitRatio = 0.75f;

        public const float MinSolidLocalSize = 0.3f;

        public static bool ShouldBlockKind(FarmGatherKind kind)
        {
            return kind is FarmGatherKind.Tree or FarmGatherKind.Rock or FarmGatherKind.IronDeposit;
        }

        public static Vector2 ResolveSolidLocalSize(Vector2 spriteLocalSize)
        {
            return new Vector2(
                Mathf.Max(Mathf.Abs(spriteLocalSize.x) * SolidFitRatio, MinSolidLocalSize),
                Mathf.Max(Mathf.Abs(spriteLocalSize.y) * SolidFitRatio, MinSolidLocalSize));
        }

        /// <summary>
        /// A depleted node hides its sprite and disables its interact trigger, so the solid must go quiet
        /// with them — otherwise chopping a tree leaves an invisible wall behind.
        /// </summary>
        public static bool ShouldSolidBlock(bool spriteVisible, bool interactTriggerEnabled)
        {
            return spriteVisible && interactTriggerEnabled;
        }

        /// <summary>Guard for the size above: the solid corner must stay inside the interact trigger.</summary>
        public static bool KeepsInteractReachable(Vector2 solidLocalSize)
        {
            return solidLocalSize.magnitude * 0.5f < InteractTriggerLocalRadius;
        }
    }
}
