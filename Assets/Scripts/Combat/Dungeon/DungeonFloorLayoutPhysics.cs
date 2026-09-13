using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public static class DungeonFloorLayoutPhysics
    {
        public const string GroundLayerName = "Ground";
        public const string HazardTag = "Hazard";

        public static int GroundLayer
        {
            get
            {
                int layer = LayerMask.NameToLayer(GroundLayerName);
                return layer >= 0 ? layer : 0;
            }
        }

        public static void ApplyGroundLayer(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            go.layer = GroundLayer;
        }

        public static void TrySetTag(GameObject go, string tagName)
        {
            if (go == null || string.IsNullOrEmpty(tagName))
            {
                return;
            }

            try
            {
                go.tag = tagName;
            }
            catch (UnityException)
            {
                // Tag not registered in TagManager — keep Untagged.
            }
        }
    }
}
