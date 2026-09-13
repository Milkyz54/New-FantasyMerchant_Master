using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>§NC — prefer CircleCollider2D on Player (avoid box corner snag), hosted on the
    /// tagged player root so tag-filtered trigger interactions keep working.</summary>
    [DefaultExecutionOrder(-25)]
    [DisallowMultipleComponent]
    public sealed class WorldMovementPlayerColliderShapeBridge : MonoBehaviour
    {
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
            WorldMovementPlayerBodyColliderHostRules.EnsureBodyColliderOnRoot(gameObject);
        }
    }
}
