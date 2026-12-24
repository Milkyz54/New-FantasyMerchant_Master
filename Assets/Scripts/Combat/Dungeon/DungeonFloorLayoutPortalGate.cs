using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Exit portal / stair-down markers — disabled until the floor is cleared, its boss included.</summary>
    public class DungeonFloorLayoutPortalGate : MonoBehaviour
    {
        [SerializeField] private bool requireMobClear = true;
        [SerializeField] private Color lockedColor = new Color32(0x44, 0x44, 0x44, 0xAA);
        [SerializeField] private Color activeColor = new Color32(0x44, 0xCC, 0xFF, 0xFF);

        private SpriteRenderer spriteRenderer;
        private Collider2D col;
        private bool unlocked;

        private void Awake()
        {
            if (!TryGetComponent(out spriteRenderer))
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (!TryGetComponent(out col))
            {
                CircleCollider2D circle = gameObject.AddComponent<CircleCollider2D>();
                circle.isTrigger = true;
                circle.radius = 0.55f;
                col = circle;
            }

            col.isTrigger = true;
            ApplyLockedVisual();
        }

        private void Update()
        {
            if (!requireMobClear || unlocked)
            {
                return;
            }

            MonsterSpawner spawner = Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
            if (spawner != null && spawner.ActiveMonsterCount <= 0)
            {
                unlocked = true;
                ApplyActiveVisual();
            }
        }

        private void ApplyLockedVisual()
        {
            unlocked = false;
            if (spriteRenderer != null)
            {
                spriteRenderer.color = lockedColor;
            }

            if (col != null)
            {
                col.enabled = false;
            }
        }

        private void ApplyActiveVisual()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = activeColor;
            }

            if (col != null)
            {
                col.enabled = true;
            }
        }
    }
}
