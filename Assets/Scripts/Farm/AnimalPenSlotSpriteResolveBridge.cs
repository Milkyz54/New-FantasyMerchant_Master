using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Resolve in-world animal sprite by pen guid + slot (barn + overworld pen).</summary>
    public static class AnimalPenSlotSpriteResolveBridge
    {
        public static SpriteRenderer ResolveSprite(string penInstanceGuid, int slotIndex)
        {
            if (string.IsNullOrWhiteSpace(penInstanceGuid))
            {
                return null;
            }

            string penGuid = penInstanceGuid.Trim();

            AnimalNpc[] barnNpcs = Object.FindObjectsByType<AnimalNpc>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < barnNpcs.Length; i++)
            {
                AnimalNpc npc = barnNpcs[i];
                if (npc != null &&
                    string.Equals(npc.PenInstanceGuid, penGuid, System.StringComparison.Ordinal) &&
                    npc.SlotIndex == slotIndex)
                {
                    return npc.GetComponent<SpriteRenderer>();
                }
            }

            LivestockPenWorldAnimalInteract[] proxies = Object.FindObjectsByType<LivestockPenWorldAnimalInteract>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < proxies.Length; i++)
            {
                LivestockPenWorldAnimalInteract proxy = proxies[i];
                if (proxy != null &&
                    string.Equals(proxy.PenInstanceGuid, penGuid, System.StringComparison.Ordinal) &&
                    proxy.SlotIndex == slotIndex)
                {
                    return proxy.GetComponent<SpriteRenderer>();
                }
            }

            return null;
        }
    }
}
