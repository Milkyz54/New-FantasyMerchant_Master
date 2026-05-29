using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — prefer CircleCollider2D on Player (avoid box corner snag).</summary>
    [DefaultExecutionOrder(-25)]
    [DisallowMultipleComponent]
    public sealed class WorldMovementPlayerColliderShapeBridge : MonoBehaviour
    {
        private const string CircleChildName = "MovementBodyCircle";

        public static void EnsureOnPlayer(GameObject player)
        {
            if (player == null || player.GetComponent<WorldMovementPlayerColliderShapeBridge>() != null)
            {
                return;
            }

            player.AddComponent<WorldMovementPlayerColliderShapeBridge>();
        }

        private void Awake()
        {
            ConfigureColliderShape();
        }

        private void ConfigureColliderShape()
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            if (box != null)
            {
                box.enabled = false;
            }

            Transform existing = transform.Find(CircleChildName);
            GameObject circleGo = existing != null ? existing.gameObject : null;
            if (circleGo == null)
            {
                circleGo = new GameObject(CircleChildName);
                circleGo.transform.SetParent(transform, false);
                circleGo.transform.localPosition = Vector3.zero;
            }

            CircleCollider2D circle = circleGo.GetComponent<CircleCollider2D>();
            if (circle == null)
            {
                circle = circleGo.AddComponent<CircleCollider2D>();
            }

            circle.isTrigger = false;
            circle.radius = 0.4f;
        }
    }
}
