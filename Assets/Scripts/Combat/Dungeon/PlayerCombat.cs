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
        // V9 C01: attack stamina cost is PlayerAttackStaminaRules (code constant); the old serialized
        // attackStaminaCost value left in scenes is intentionally ignored.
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
            if (Time.timeScale <= 0f || FantasyMerchant.Fishing.FishingLakePlaySession.IsActive) return;      // the key that closes a scene or pulls at a rod is not a blow
            if (FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.Space) || (Input.GetMouseButtonDown(0) && !FantasyMerchant.UI.HudMenuButtons.UnderPointer()))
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

            if (localPlayerStats != null && !localPlayerStats.HasStamina(PlayerAttackStaminaRules.StaminaRequiredToAttack))
            {
                return;
            }

            cooldownTimer = HeroSwing.Interval(HeroStatsAndRingsRules.ActiveId, attackCooldown);
            Vector2 origin = (Vector2)transform.position + controller.FacingDir * 0.5f;
            Collider2D[] hits = enemyLayer.value != 0
                ? Physics2D.OverlapCircleAll(origin, attackRange, enemyLayer)
                : Physics2D.OverlapCircleAll(origin, attackRange);
            float heroMultiplier = heroRoster != null ? heroRoster.GetActiveHeroCombatMultiplier() : 1f;
            float baseAttack = localPlayerStats != null ? localPlayerStats.Attack : attackDamage;
            float finalDamage = baseAttack * heroMultiplier;
            var swing = new HeroSwing(finalDamage);
            bool hitMonster = false;
            foreach (Collider2D hit in hits)
            {
                if (hit == null || hit.CompareTag("Player"))
                {
                    continue;
                }

                if (hit.TryGetComponent(out IHittable target))
                {
                    if (target is SimpleEnemy foe && DungeonWallBetweenRules.Between(this, foe)) continue;
                    swing.Hit(target);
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
                    if (dist <= attackRange && !DungeonWallBetweenRules.Between(this, enemy))
                    {
                        swing.Hit(enemy);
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
                        swing.Hit(boss);
                        hitMonster = true;
                    }
                }
            }

            FantasyMerchant.World.WorldStrike.Show(gameObject, controller.FacingDir, swing.Struck, .5f + attackRange, FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.Space));

            // Spend stamina only when an attack actually connects with a monster.
            if (hitMonster)
            {
                swing.Recover(localPlayerStats);
                PlayerCombatDurabilityWearBridge.NotifyWeaponAttackConnected();
                if (localPlayerStats != null)
                {
                    localPlayerStats.SpendStamina(PlayerAttackStaminaRules.ResolveCost(hitMonster));
                }
            }
        }
    }

    // A swing can overlap several colliders. Roll and heal once, burn each distinct target.
    public sealed class HeroSwing
    {
        private readonly System.Collections.Generic.HashSet<IHittable> targets = new System.Collections.Generic.HashSet<IHittable>();
        private readonly string hero = HeroStatsAndRingsRules.ActiveId;

        /// <summary>Everyone this swing has struck so far.</summary>
        public System.Collections.Generic.IEnumerable<IHittable> Struck => targets;

        private readonly float damage;
        private float dealt;
        private bool recovered;
        public HeroSwing(float attack)
        {
            damage = Damage(hero, attack, Random.value, CriticalChance(hero,
                FantasyMerchant.City.BuildingCityBuffP2RuntimeStore.CritPercent + FoodBuffRuntimeBridge.GetCritPercentBonus(), FantasyMerchant.City.BuildingCityBuffP2RuntimeStore.AllStatsPercent));
        }

        public static float Interval(string id, float seconds) => id == "HR002" ? seconds * .8f : seconds;

        /// <summary>How often a blow is critical and does half as much again: the Assassin's own quarter, what the town and food add, and AM006's tenth on top.</summary>
        public static float CriticalChance(string id, int morePercent = 0, int allPercent = 0) =>
            ((id == "HR005" ? .25f : 0f) + Mathf.Max(0, morePercent) / 100f) * (1f + Mathf.Max(0, allPercent) / 100f);

        public static float Damage(string id, float attack, float roll) => Damage(id, attack, roll, CriticalChance(id));
        public static float Damage(string id, float attack, float roll, float chance) =>
            attack * (id == "HR003" ? 1.15f : 1f) * (roll < chance ? 1.5f : 1f);

        public void Hit(IHittable target)
        {
            if (!targets.Add(target)) return;
            float hp = target is SimpleEnemy foe ? foe.RemainingHp :
                target is RaidBossEnemy raid ? raid.RemainingHp : 0f;
            if (hp > 0f) dealt = Mathf.Max(dealt, Mathf.Min(hp, damage));
            target.TakeHit(damage);
            if (hero == "HR006" && target is SimpleEnemy enemy && enemy.RemainingHp > 0)
                enemy.Ignite(damage * .1f);
            else if (hero == "HR006" && target is RaidBossEnemy boss && boss.isActiveAndEnabled && boss.RemainingHp > 0)
                boss.Ignite(damage * .1f);
        }

        public void Recover(PlayerStats stats)
        {
            if (stats == null || stats.CurrentHp <= 0 || dealt <= 0 || recovered) return;
            recovered = true;
            if (hero == "HR004") stats.TryPaladinHeal();
            if (hero == "HR006") stats.Heal(Mathf.Max(1, Mathf.FloorToInt(dealt * .05f)));
        }
    }
}
