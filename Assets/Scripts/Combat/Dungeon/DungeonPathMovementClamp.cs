using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — keeps hero on zigzag walkable tiles only (dungeon scene).</summary>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    public sealed class DungeonPathMovementClamp : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";

        private Rigidbody2D body;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (DungeonSystem.Instance == null || body == null)
            {
                return;
            }

            int floor = DungeonSystem.Instance.CurrentFloor;
            Vector2 pos = body.position;
            if (DungeonFloorPathLayoutRules.IsWalkableWorld(floor, pos))
            {
                return;
            }

            Vector3 clamped = DungeonFloorPathLayoutRules.ClampToNearestWalkable(floor, pos);
            body.MovePosition(clamped);
            transform.position = clamped;
        }
    }
}
