using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Always-on trigger for ExitPortal E interact (portal gate may disable its own collider while locked).</summary>
    public static class DungeonFloorExitPortalInteractBootstrap
    {
        private const string InteractChildName = "ExitPortalInteractTrigger";

        public static void EnsureOnPortal(GameObject portalRoot)
        {
            if (portalRoot == null)
            {
                return;
            }

            Transform child = portalRoot.transform.Find(InteractChildName);
            GameObject triggerGo;
            if (child != null)
            {
                triggerGo = child.gameObject;
            }
            else
            {
                triggerGo = new GameObject(InteractChildName);
                triggerGo.transform.SetParent(portalRoot.transform, false);
                triggerGo.transform.localPosition = Vector3.zero;
            }

            if (!triggerGo.TryGetComponent(out CircleCollider2D col))
            {
                col = triggerGo.AddComponent<CircleCollider2D>();
            }

            col.isTrigger = true;
            col.radius = 1.15f;
            col.enabled = true;

            if (triggerGo.TryGetComponent(out DungeonFloorExitPortalInteractable legacy))
            {
                Object.Destroy(legacy);
            }

            if (!triggerGo.TryGetComponent(out DungeonFloorEscapeExitInteractable interact))
            {
                triggerGo.AddComponent<DungeonFloorEscapeExitInteractable>();
            }
        }
    }
}
