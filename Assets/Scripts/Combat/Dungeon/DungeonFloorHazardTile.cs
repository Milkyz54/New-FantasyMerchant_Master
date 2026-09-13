using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Hazard ring tiles — drain HP while player stands on trigger collider.</summary>
    [RequireComponent(typeof(Collider2D))]
    public class DungeonFloorHazardTile : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float damagePerSecond = 4f;
        [SerializeField] private string playerTag = "Player";

        private Collider2D col;
        private int playerOverlapCount;

        private void Awake()
        {
            col = GetComponent<Collider2D>();
            col.isTrigger = true;
            DungeonFloorLayoutPhysics.TrySetTag(gameObject, DungeonFloorLayoutPhysics.HazardTag);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                playerOverlapCount++;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                playerOverlapCount = Mathf.Max(0, playerOverlapCount - 1);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!IsPlayer(other) || playerOverlapCount <= 0)
            {
                return;
            }

            PlayerStats stats = other.GetComponent<PlayerStats>() ??
                                other.GetComponentInParent<PlayerStats>();
            if (stats == null)
            {
                return;
            }

            int tick = Mathf.Max(1, Mathf.RoundToInt(damagePerSecond * Time.deltaTime));
            if (tick > 0)
            {
                stats.TakeDamage(tick);
            }
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.root.CompareTag(playerTag));
        }
    }
}
