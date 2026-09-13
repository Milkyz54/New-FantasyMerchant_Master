using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>AF001 barn entry portal — small gate trigger so E enter beats in-pen animal proxies.</summary>
    public static class LivestockBarnEntrancePortalBridge
    {
        private const string PortalChildName = "BarnEnterPortal";
        public const int PortalInteractPriority = 14;

        public static void EnsurePortal(Transform penRoot, string penInstanceGuid, Vector2 penLocalSize)
        {
            if (penRoot == null || string.IsNullOrWhiteSpace(penInstanceGuid))
            {
                return;
            }

            Transform existingPortal = penRoot.Find(PortalChildName);
            GameObject portalGo = existingPortal != null
                ? existingPortal.gameObject
                : new GameObject(PortalChildName);

            portalGo.transform.SetParent(penRoot, false);
            portalGo.transform.localPosition = new Vector3(0f, -Mathf.Abs(penLocalSize.y) * 0.38f, 0f);

            BoxCollider2D portalBox = portalGo.GetComponent<BoxCollider2D>();
            if (portalBox == null)
            {
                portalBox = portalGo.AddComponent<BoxCollider2D>();
            }

            portalBox.isTrigger = true;
            float w = Mathf.Clamp(Mathf.Abs(penLocalSize.x) * 0.55f, 1.1f, 2.2f);
            float h = Mathf.Clamp(Mathf.Abs(penLocalSize.y) * 0.35f, 0.85f, 1.4f);
            portalBox.size = new Vector2(w, h);
            portalBox.offset = Vector2.zero;

            LivestockBarnEntrance rootEnt = penRoot.GetComponent<LivestockBarnEntrance>();
            if (rootEnt != null)
            {
                Object.Destroy(rootEnt);
            }

            LivestockBarnEntrance portalEnt = portalGo.GetComponent<LivestockBarnEntrance>();
            if (portalEnt == null)
            {
                portalEnt = portalGo.AddComponent<LivestockBarnEntrance>();
            }

            portalEnt.Configure(penInstanceGuid);
            portalEnt.SetInteractPriority(PortalInteractPriority);
        }
    }
}
