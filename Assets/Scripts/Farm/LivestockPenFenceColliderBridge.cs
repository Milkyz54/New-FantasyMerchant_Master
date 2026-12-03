using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// V9 C06-PEN-1 — builds the solid fence rails around a placed AF001 pen.
    ///
    /// Adds child objects only. The pen root's own full-sprite trigger, the enter portal and the
    /// animal proxies are all left exactly as they were, so [E] Enter pen and petting keep working.
    /// </summary>
    public static class LivestockPenFenceColliderBridge
    {
        private const string FenceRootName = "PenFence";
        private const string RailPrefix = "PenFenceRail_";

        public static void EnsureFence(Transform penRoot)
        {
            if (penRoot == null)
            {
                return;
            }

            BoxCollider2D penBox = penRoot.GetComponent<BoxCollider2D>();
            if (penBox == null)
            {
                return;
            }

            LivestockPenFenceRules.Rail[] rails =
                LivestockPenFenceRules.BuildRails(penBox.offset, penBox.size);
            if (rails.Length == 0)
            {
                return;
            }

            Transform fenceRoot = penRoot.Find(FenceRootName);
            if (fenceRoot == null)
            {
                var go = new GameObject(FenceRootName);
                go.transform.SetParent(penRoot, false);
                go.transform.localPosition = Vector3.zero;
                fenceRoot = go.transform;
            }

            for (int i = 0; i < rails.Length; i++)
            {
                ApplyRail(fenceRoot, i, rails[i]);
            }
        }

        /// <summary>True once the pen carries its fence, so the installer can stop re-checking it.</summary>
        public static bool HasFence(Transform penRoot)
        {
            return penRoot != null && penRoot.Find(FenceRootName) != null;
        }

        private static void ApplyRail(Transform fenceRoot, int index, LivestockPenFenceRules.Rail rail)
        {
            string railName = RailPrefix + index;
            Transform existing = fenceRoot.Find(railName);
            GameObject railGo = existing != null ? existing.gameObject : new GameObject(railName);

            railGo.transform.SetParent(fenceRoot, false);
            railGo.transform.localPosition = Vector3.zero;

            // Tag "Solid" + a non-trigger collider is what WorldMovementTagBlockingRules looks for.
            railGo.tag = WorldMovementTagDefinitions.Solid;

            BoxCollider2D box = railGo.GetComponent<BoxCollider2D>();
            if (box == null)
            {
                box = railGo.AddComponent<BoxCollider2D>();
            }

            box.isTrigger = false;
            box.offset = rail.Center;
            box.size = rail.Size;
        }
    }
}
