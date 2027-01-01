using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>ขยาย ForestTrail + จัดวาง portal/gate หลัง <see cref="ForestZoneSceneBootstrap"/> (§L8.2).</summary>
    public static class ForestZoneExpandedLayoutBootstrap
    {
        private static bool s_sceneHooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RegisterSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!string.Equals(scene.name, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            GameObject host = new GameObject("ForestZoneExpandedLayoutHost");
            host.AddComponent<ForestZoneExpandedLayoutSceneHost>();
        }

        public static void ApplyExpandedForestLayout()
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root == null)
            {
                return;
            }

            ApplyTrailScale(root);
            if (!root.GetComponent<ForestScenery>()) root.gameObject.AddComponent<ForestScenery>();
            RepositionChild(root, "ForestExitPortal", ForestZoneExpandedLayoutRules.ForestExitLocalPosition);
            RepositionChild(root, "WaterZone", ForestZoneExpandedLayoutRules.WaterZoneLocalPosition,
                ForestZoneExpandedLayoutRules.WaterZoneScale);
            RepositionChild(root, "DungeonGate", ForestZoneExpandedLayoutRules.DungeonGateLocalPosition);
        }

        private static void ApplyTrailScale(Transform root)
        {
            Transform trail = root.Find("ForestTrail");
            if (trail == null)
            {
                return;
            }

            trail.localPosition = ForestZoneExpandedLayoutRules.ForestTrailLocalPosition;
            trail.localScale = ForestZoneExpandedLayoutRules.ForestTrailScale;
        }

        private static void RepositionChild(Transform root, string childName, Vector3 localPosition, Vector3? scale = null)
        {
            Transform child = root.Find(childName);
            if (child == null)
            {
                child = GameObject.Find(childName)?.transform;
            }

            if (child == null)
            {
                return;
            }

            if (child.parent != root)
            {
                child.SetParent(root, false);
            }

            child.localPosition = localPosition;
            if (scale.HasValue)
            {
                child.localScale = scale.Value;
            }
        }

        private sealed class ForestZoneExpandedLayoutSceneHost : MonoBehaviour
        {
            private void Start()
            {
                ForestZoneExpandedLayoutBootstrap.ApplyExpandedForestLayout();
                World.WorldMovementColliderBootstrap.EnsurePerimeter();
                ForestLakeZoneEntryBootstrap.EnsureLakeEntryGate();
                ForestZoneLakeReturnSpawnFinalizeBridge.ApplyAfterLayoutIfPending();
                Destroy(gameObject);
            }
        }
    }
}
