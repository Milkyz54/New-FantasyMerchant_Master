using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Upgrade existing AF001 markers with barn enter portal (runtime / after load).</summary>
    public static class LivestockBarnEntrancePortalRuntimeBridge
    {
        public static void EnsureAllPenPortals()
        {
            LivestockPenWorldSlotsController[] pens =
                Object.FindObjectsByType<LivestockPenWorldSlotsController>(FindObjectsSortMode.None);
            for (int i = 0; i < pens.Length; i++)
            {
                LivestockPenWorldSlotsController pen = pens[i];
                if (pen == null)
                {
                    continue;
                }

                Transform root = pen.transform;
                BoxCollider2D box = root.GetComponent<BoxCollider2D>();
                Vector2 size = box != null ? box.size : new Vector2(1.65f, 1.2f);
                string guid = pen.PenInstanceGuid;
                if (string.IsNullOrWhiteSpace(guid))
                {
                    continue;
                }

                LivestockBarnEntrancePortalBridge.EnsurePortal(root, guid, size);
            }
        }
    }
}
