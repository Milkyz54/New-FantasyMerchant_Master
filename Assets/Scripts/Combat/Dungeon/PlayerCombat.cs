using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.Combat.BossRaid;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackRange = 0.8f;
        [SerializeField] private float attackCooldown = 0.4f;
        [SerializeField] private float attackStaminaCost = 5f;

        /// <summary>Balance hook — the scenes store the legacy cost, so it is replaced after load.</summary>
        public float AttackStaminaCost => attackStaminaCost;

        public void SetAttackStaminaCostForBalance(float cost)
        {
            attackStaminaCost = Mathf.Max(0f, cost);
        }
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private PlayerController controller;
        [SerializeField] private HeroRosterSystem heroRoster;

        private float cooldownTimer;
        private PlayerStats localPlayerStats;

        private void Awake()
        {
            if (controller == null)
            {
                controller = GetComponent<PlayerController>();
            }

            localPlayerStats = GetComponent<PlayerStats>();
        }

        private void Update()
        {
            cooldownTimer -= Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                TryAttack();
            }
        }

        private void TryAttack()
        {
            if (cooldownTimer > 0f || controller == null)
            {
                return;
            }

            if (localPlayerStats == null)
            {
                localPlayerStats = GetComponent<PlayerStats>();
            }
            if (localPlayerStats != null)
            {
                PlayerStats.SetRuntimeInstance(localPlayerStats);
            }

            if (localPlayerStats != null && !localPlayerStats.HasStamina(attackStaminaCost))
            {
                return;
            }

            cooldownTimer = attackCooldown;
            Vector2 origin = (Vector2)transform.position + controller.FacingDir * 0.5f;
            Collider2D[] hits = enemyLayer.value != 0
                ? Physics2D.OverlapCircleAll(origin, attackRange, enemyLayer)
                : Physics2D.OverlapCircleAll(origin, attackRange);
            float heroMultiplier = heroRoster != null ? heroRoster.GetActiveHeroCombatMultiplier() : 1f;
            float baseAttack = localPlayerStats != null ? localPlayerStats.Attack : attackDamage;
            float finalDamage = baseAttack * heroMultiplier;
            bool hitMonster = false;
            foreach (Collider2D hit in hits)
            {
                if (hit == null || hit.CompareTag("Player"))
                {
                    continue;
                }

                if (hit.TryGetComponent(out IHittable target))
                {
                    target.TakeHit(finalDamage);
                    hitMonster = true;
                }
            }

            // Fallback: if physics overlap did not detect targets, scan nearby enemies directly.
            if (!hitMonster)
            {
                SimpleEnemy[] enemies = UnityEngine.Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None);
                for (int i = 0; i < enemies.Length; i++)
                {
                    SimpleEnemy enemy = enemies[i];
                    if (enemy == null || !enemy.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    float dist = Vector2.Distance(origin, enemy.transform.position);
                    if (dist <= attackRange)
                    {
                        enemy.TakeHit(finalDamage);
                        hitMonster = true;
                    }
                }
            }

            if (!hitMonster)
            {
                RaidBossEnemy[] raidBosses = UnityEngine.Object.FindObjectsByType<RaidBossEnemy>(FindObjectsSortMode.None);
                for (int i = 0; i < raidBosses.Length; i++)
                {
                    RaidBossEnemy boss = raidBosses[i];
                    if (boss == null || !boss.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    float dist = Vector2.Distance(origin, boss.transform.position);
                    if (dist <= attackRange)
                    {
                        boss.TakeHit(finalDamage);
                        hitMonster = true;
                    }
                }
            }

            // Spend stamina only when an attack actually connects with a monster.
            if (hitMonster)
            {
                PlayerCombatDurabilityWearBridge.NotifyWeaponAttackConnected();
                if (localPlayerStats != null)
                {
                    localPlayerStats.SpendStamina(attackStaminaCost);
                }
            }
        }
    }
}
