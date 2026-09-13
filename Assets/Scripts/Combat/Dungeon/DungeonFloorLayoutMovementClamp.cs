using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Keeps hero on ASCII layout floor tiles (not legacy zigzag path).</summary>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    public sealed class DungeonFloorLayoutMovementClamp : MonoBehaviour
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
            if (!DungeonFloorLayoutMovementClampPolicyRules.ShouldSnapToWalkable(floor, pos))
            {
                return;
            }

            Vector3 clamped = DungeonFloorLayoutWalkableRules.ClampToNearestWalkable(floor, pos);
            body.MovePosition(clamped);
            transform.position = clamped;
        }
    }
}
