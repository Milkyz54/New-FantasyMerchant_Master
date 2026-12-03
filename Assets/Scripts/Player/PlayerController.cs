using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.City;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private bool eightDirectional;
        [SerializeField] private PlayerAnimator animator;
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackRange = 1.2f;
        // V9 C01: attack stamina cost is PlayerAttackStaminaRules (code constant); the old serialized
        // attackStaminaCost value left in scenes is intentionally ignored.
        [SerializeField] private KeyCode attackKeyPrimary = KeyCode.Space;
        [SerializeField] private KeyCode attackKeySecondary = KeyCode.None;
        [SerializeField] private int attackMouseButton = 0;
        [SerializeField] private string playerTag = "Player";

        private Rigidbody2D rb;
        private PlayerCombat playerCombat;
        private PlayerStats localPlayerStats;
        private Vector2 moveInput;
        private Vector2 lastDir = Vector2.down;

        public Vector2 FacingDir => lastDir;
        public bool CanMove { get; set; } = true;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            playerCombat = GetComponent<PlayerCombat>();
            localPlayerStats = GetComponent<PlayerStats>();
            if (!string.IsNullOrWhiteSpace(playerTag))
            {
                gameObject.tag = playerTag;
            }

            EnsureVisiblePlayerSprite();
        }

        private void Update()
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
#if UNITY_EDITOR
            if (FantasyMerchant.Tools.EditorPlayGrantMovementSuppressBridge.ShouldSuppressMovement
                || FantasyMerchant.Tools.EditorPlayShiftHotkeyRules.IsShiftComboHeld(KeyCode.W))
            {
                moveInput = Vector2.zero;
            }
#endif

            if (!eightDirectional)
            {
                moveInput = SnapToCardinal(moveInput);
            }

            moveInput = moveInput.normalized;
            if (moveInput != Vector2.zero)
            {
                lastDir = moveInput;
            }

            animator?.SetMovement(moveInput, lastDir);
            bool hasCombatModule = playerCombat != null && playerCombat.enabled;
            if (!hasCombatModule &&
                (Input.GetKeyDown(attackKeyPrimary) ||
                (attackKeySecondary != KeyCode.None && Input.GetKeyDown(attackKeySecondary)) ||
                Input.GetMouseButtonDown(attackMouseButton)))
            {
                TryAttack();
            }
        }

        private void FixedUpdate()
        {
            if (!CanMove)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
            Vector2 delta = moveInput * moveSpeed *
                FoodBuffRuntimeBridge.GetSpeedMultiplier() *
                BuildingCityBuffSpeedBridge.GetSpeedMultiplier() *
                WeatherOutdoorEffectBridge.GetSpeedMultiplier() * // V9 C07 §20.6: outdoor only, 1.0 elsewhere
                Time.fixedDeltaTime;
            rb.MovePosition(PlayerMovementBlockingBridge.ResolvePosition(rb, delta));
        }

        private static Vector2 SnapToCardinal(Vector2 value)
        {
            if (value == Vector2.zero)
            {
                return Vector2.zero;
            }

            if (Mathf.Abs(value.x) >= Mathf.Abs(value.y))
            {
                return new Vector2(Mathf.Sign(value.x), 0f);
            }

            return new Vector2(0f, Mathf.Sign(value.y));
        }

        private void TryAttack()
        {
            if (localPlayerStats == null)
            {
                localPlayerStats = GetComponent<PlayerStats>();
            }
            if (localPlayerStats != null)
            {
                PlayerStats.SetRuntimeInstance(localPlayerStats);
            }

            if (localPlayerStats != null && !localPlayerStats.HasStamina(PlayerAttackStaminaRules.StaminaRequiredToAttack))
            {
                return;
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);
            bool hitMonster = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null)
                {
                    continue;
                }

                // Player → Enemy only: never apply attack damage to self / player objects
                if (hit.CompareTag(playerTag))
                {
                    continue;
                }

                IHittable hittable = hit.GetComponent<IHittable>();
                if (hittable != null)
                {
                    float damage = localPlayerStats != null ? localPlayerStats.Attack : attackDamage;
                    hittable.TakeHit(damage);
                    hitMonster = true;

                    float hpRemaining = 0f;
                    if (hit.TryGetComponent(out SimpleEnemy simpleEnemy))
                    {
                        hpRemaining = simpleEnemy.RemainingHp;
                    }
                }
            }

            // Spend stamina only when attack actually lands on a target.
            if (hitMonster)
            {
                PlayerCombatDurabilityWearBridge.NotifyWeaponAttackConnected();
                if (localPlayerStats != null)
                {
                    // The owner counted 2 stamina per hit while this spends 1, and nothing else in
                    // the project spends attack stamina (PlayerCombat is on no scene or prefab, and
                    // is skipped above when present). Printing before and after makes a second
                    // deduction show up as a second line instead of an argument about the bar.
                    float cost = PlayerAttackStaminaRules.ResolveCost(hitMonster);
                    float before = localPlayerStats.CurrentStamina;
                    localPlayerStats.SpendStamina(cost);
                    Debug.Log($"[C01] attack stamina -{cost:0.##} | {before:0.##} -> {localPlayerStats.CurrentStamina:0.##}");
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }

        private void EnsureVisiblePlayerSprite()
        {
            SpriteRenderer renderer = GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (renderer.sprite == null)
            {
                Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
                {
                    name = "Player1x1Blue",
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Clamp
                };
                texture.SetPixel(0, 0, new Color(0f, 0.75f, 1f, 1f));
                texture.Apply();

                renderer.sprite = Sprite.Create(
                    texture,
                    new Rect(0f, 0f, 1f, 1f),
                    new Vector2(0.5f, 0.5f),
                    1f);
            }

            renderer.color = new Color(0f, 0.75f, 1f, 1f);
            if (renderer.sortingOrder < 10)
            {
                renderer.sortingOrder = 10;
            }
        }
    }
}
