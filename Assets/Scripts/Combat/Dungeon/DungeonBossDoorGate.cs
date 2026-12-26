using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Boss door — solid until every ordinary monster on the floor is defeated; the boss waits behind it.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class DungeonBossDoorGate : MonoBehaviour
    {
        private const float IntoTheWall = .05f;

        [SerializeField] private Color lockedColor = new Color32(0x55, 0x22, 0x22, 0xFF);
        [SerializeField] private Color openColor = new Color32(0x33, 0x66, 0x33, 0x55);

        private BoxCollider2D col;
        private SpriteRenderer spriteRenderer;
        private bool opened;

        private void Awake()
        {
            col = GetComponent<BoxCollider2D>();
            col.isTrigger = false;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(gameObject);
            if (!TryGetComponent(out spriteRenderer))
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            SetLocked();
        }

        /// <summary>Shuts a doorway from wall to wall, not only the middle of it (owner, 2026-12-26).</summary>
        public void Fill(Rect gap)
        {
            Vector3 size = transform.lossyScale;
            var door = GetComponent<BoxCollider2D>();
            door.size = new Vector2((gap.width + IntoTheWall * 2f) / size.x, 1f);
            door.offset = new Vector2((gap.center.x - transform.position.x) / size.x, 0f);
        }

        private void Update()
        {
            if (opened)
            {
                return;
            }

            MonsterSpawner spawner = Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
            if (spawner == null || spawner.MinionCount <= 0 || HeroIsBehindIt())
            {
                SetOpen();
            }
        }

        // The stairs down to this floor end in the boss's room. Whoever comes back that way must not be locked in.
        private bool HeroIsBehindIt()
        {
            PlayerStats hero = PlayerStats.Instance;
            return hero && hero.transform.position.y > transform.position.y;
        }

        private void SetLocked()
        {
            opened = false;
            col.enabled = true;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = lockedColor;
            }
        }

        private void SetOpen()
        {
            opened = true;
            Sounds.SoundHost.Noise("gate");                                    // it is heard on the whole floor: the way to the boss is free
            col.enabled = false;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = openColor;
            }
        }
    }
}
