using FantasyMerchant.House;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Re-applies NC colliders when procedural house interior is built after scene load.</summary>
    [DisallowMultipleComponent]
    internal sealed class WorldMovementHouseInteriorWatchHost : MonoBehaviour
    {
        private bool wasInsideHouse;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Object.FindFirstObjectByType<WorldMovementHouseInteriorWatchHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(WorldMovementHouseInteriorWatchHost));
            Object.DontDestroyOnLoad(host);
            host.AddComponent<WorldMovementHouseInteriorWatchHost>();
        }

        private void Update()
        {
            bool inside = HouseInteriorManager.Instance != null && HouseInteriorManager.Instance.IsInsideHouse;
            if (inside && !wasInsideHouse)
            {
                WorldMovementInteriorSolidWallBridge.EnsureSolidInteriorWalls();
                WorldMovementPhysicsSyncRules.SyncBeforeBlockingQuery();
            }

            wasInsideHouse = inside;
        }
    }
}
