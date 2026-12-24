using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Boss door — solid until every ordinary monster on the floor is defeated; the boss waits behind it.</summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class DungeonBossDoorGate : MonoBehaviour
    {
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

        private void Update()
        {
            if (opened)
            {
                return;
            }

            MonsterSpawner spawner = Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
            if (spawner == null || spawner.MinionCount <= 0)
            {
                SetOpen();
            }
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
            col.enabled = false;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = openColor;
            }
        }
    }
}
