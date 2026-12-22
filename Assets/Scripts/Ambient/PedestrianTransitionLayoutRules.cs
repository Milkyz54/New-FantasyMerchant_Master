using UnityEngine;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac4 — entry/exit points for gradual pedestrian transitions (walk home / stroll in).</summary>
    public static class PedestrianTransitionLayoutRules
    {
        public const float StaggerSeconds = 0.5f;
        public const float WalkSpeed = 1.15f;
        public const float FadePerSecond = 1.8f;
        public const float ExitBeyondLaneX = 0.5f;

        // A turning resident reserves the centre until clear of the crossing.
        public static bool HasRoom(Transform actor, Vector3 next)
        {
            Transform parent = actor.parent;
            if (!parent) return true;
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform other = parent.GetChild(i);
                if (other == actor || Mathf.Abs(other.position.x - next.x) >= 1.05f) continue;
                if (other.TryGetComponent<PedestrianWalkInTransition>(out var entry) && !entry.Started) continue;
                float y = other.position.y;
                if (other.TryGetComponent<PedestrianWalkAwayTransition>(out var exit) && exit.Started)
                    y = CityIndoorSidewalkPathLayoutRules.StreetCenter(y);
                if (Mathf.Abs(y - next.y) < 1.05f) return false;
            }
            return true;
        }

        public static Vector3 GetExitWorldPoint(Bounds shopLane, int slotIndex)
        {
            float y = CityIndoorSidewalkPathLayoutRules.GetPatrolSlot(shopLane, slotIndex).center.y;
            return new Vector3(shopLane.min.x - ExitBeyondLaneX, CityIndoorSidewalkPathLayoutRules.StreetCenter(y), 0f);
        }

        public static Vector3 GetEntryWorldPoint(Bounds shopLane, int slotIndex)
        {
            return GetExitWorldPoint(shopLane, slotIndex);
        }
    }
}
