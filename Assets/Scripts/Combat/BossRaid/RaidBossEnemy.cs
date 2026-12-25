using System;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Combat.BossRaid
{
    public class RaidBossEnemy : MonoBehaviour, IHittable
    {
        [SerializeField] private float maxHp = 200f;
        [SerializeField] private float moveSpeed = 1.75f;
        [SerializeField] private float cityReachDistance = 1.75f;
        [SerializeField] private CityBuilding[] targetBuildings;
        [SerializeField] private HPBarUI hpBarUi;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color hitFlashColor = Color.white;
        [SerializeField, Min(0.01f)] private float hitFlashDurationSeconds = 0.1f;
        [SerializeField] private int attackDamage = 25;
        [SerializeField, Min(0.1f)] private float attackCooldown = 3f;
        [SerializeField, Min(0.1f)] private float attackRange = 5f;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private string bossLabel = "BOSS";
        [SerializeField] private Color bossLabelColor = Color.red;
        [SerializeField] private Vector2 bossHpBarSize = new Vector2(120f, 30f);
        [SerializeField, Min(8)] private int bossLabelFontSize = 20;
        [SerializeField] private string bossId = "BOSS_T1";

        public string BossId => bossId;
        [SerializeField] private string bossDropItemId = "BossHeart";
        [SerializeField] private string bossGoldTableResourcePath = "Data/BossHeartDropTable";
        [Tooltip("Legacy flat chance — IGNORED since V9 §26 H2 (raid boss hearts use BossHeartManager's table: 10/8/6%, pity, first drop).")]
        [SerializeField, Range(0f, 1f)] private float bossHeartDropChance = 0.4f;

        public event Action OnDefeated;
        /// <summary>Fired when a city building's durability is reduced to 0 (structure ruined).</summary>
        public event Action<GameObject> OnCityStructureDestroyed;
        [SerializeField, Min(0.25f)] private float cityAttackInterval = 2.25f;
        private float citySiegeTimer;
        private CityDefenseSystem cachedDefense;
        [SerializeField, Min(1)] private int fallbackSiegeDamage = 10;
        private float currentHp;
        public float RemainingHp => Mathf.Max(0, currentHp);
        private Color originalColor = Color.white;
        private Coroutine flashRoutine;
        private float attackTimer;

        /// <summary>How long before a blow the boss is seen winding up, and how long the blow itself is seen.</summary>
        private const float WindUpSeconds = .45f, BlowSeconds = .4f;
        private float arriving;

        /// <summary>Still stepping out of its rift: it can be hit, but does not walk or strike yet.</summary>
        public bool IsArriving => arriving > 0f;

        private void Awake()
        {
            currentHp = Mathf.Max(1f, maxHp);
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }

            if (hpBarUi == null)
            {
                hpBarUi = GetComponentInChildren<HPBarUI>();
            }

            if (hpBarUi == null)
            {
                GameObject hpBarObject = new GameObject("HPBarUI");
                hpBarObject.transform.SetParent(transform, false);
                hpBarUi = hpBarObject.AddComponent<HPBarUI>();
            }

            if (hpBarUi != null)
            {
                hpBarUi.Bind(transform);
                hpBarUi.SetBarSize(bossHpBarSize);
                bool named = !string.IsNullOrWhiteSpace(bossLabel) && bossLabel != "BOSS";
                hpBarUi.SetLabel(named ? bossLabel : WorldArtCatalog.RaidBossName(bossId), named ? bossLabelColor : new Color(1f, .87f, .55f));
                hpBarUi.SetLabelFontSize(bossLabelFontSize);
                hpBarUi.Initialize(maxHp);
                hpBarUi.SetHp(currentHp, maxHp);
            }

            EnsureTargetsPopulated();
            EnsureVisibleBossSprite();

            // Older prefabs used an extremely small reach distance; siege never triggered.
            if (cityReachDistance < 1f)
            {
                cityReachDistance = 1.75f;
            }
        }

        private void Start()
        {
            EnsureTargetsPopulated();
            EnsureVisibleBossSprite();
            if (spriteRenderer) WorldArtDresser.Dress(spriteRenderer);
            arriving = WorldEntrance.Begin(gameObject);
            Combat.BossMeeting.Await(gameObject, BossIntroRules.RaidId(bossId), WorldArtCatalog.RaidBossName(bossId));
        }

        private void EnsureVisibleBossSprite()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (spriteRenderer.sprite == null)
            {
                string key = string.IsNullOrWhiteSpace(bossId) ? "RaidBoss" : bossId.Trim();
                spriteRenderer.sprite = ShopPlaceholderSprites.GetOrCreate(key, 96);
                spriteRenderer.color = new Color(0.92f, 0.28f, 0.22f, 1f);
            }

            if (spriteRenderer.sortingOrder < 11)
            {
                spriteRenderer.sortingOrder = 11;
            }
        }

        private void Update()
        {
            if (arriving > 0f)
            {
                arriving -= Time.deltaTime;
                return;
            }

            EnsureTargetsPopulated();
            CityBuilding target = ResolveNearestTarget();
            if (target != null)
            {
                float distCity = Vector2.Distance(transform.position, target.transform.position);
                bool atCity = distCity <= cityReachDistance;

                if (!atCity)
                {
                    Vector3 next = Vector3.MoveTowards(transform.position, target.transform.position, moveSpeed * Time.deltaTime);
                    transform.position = next;
                    TryAttackPlayer();
                    citySiegeTimer = 0f;
                }
                else
                {
                    citySiegeTimer -= Time.deltaTime;
                    if (citySiegeTimer > 0f && citySiegeTimer <= WindUpSeconds)
                    {
                        WorldArtSkin.Perform(gameObject, WorldAct.Ready, citySiegeTimer + .05f, target.transform.position.x);
                    }

                    if (citySiegeTimer <= 0f)
                    {
                        WorldArtSkin.Perform(gameObject, WorldAct.Strike, BlowSeconds, target.transform.position.x);
                        citySiegeTimer = Mathf.Max(0.1f, cityAttackInterval);
                        TrySiegeCityBuilding(target);
                    }
                }
            }
            else
            {
                TryAttackPlayer();
                citySiegeTimer = 0f;
            }
        }

        private void TrySiegeCityBuilding(CityBuilding target)
        {
            if (target == null)
            {
                return;
            }

            if (cachedDefense == null)
            {
                cachedDefense = FindFirstObjectByType<CityDefenseSystem>();
            }

            bool ruined = false;
            if (cachedDefense != null)
            {
                cachedDefense.DamageBuilding(target.gameObject, out ruined);
            }
            else
            {
                CityBuildingSystem citySystem = FindFirstObjectByType<CityBuildingSystem>();
                if (citySystem == null)
                {
                    return;
                }

                string buildingId = target.BuildingId;
                if (string.IsNullOrWhiteSpace(buildingId))
                {
                    buildingId = target.gameObject.name;
                }

                citySystem.ApplyRaidDamage(buildingId, Mathf.Max(1, fallbackSiegeDamage), out ruined);
                int cur = citySystem.GetRaidDurability(buildingId, out int max);
                Debug.Log($"[RaidBoss] Fallback siege damage {fallbackSiegeDamage} => {buildingId} durability {cur}/{max}");
            }

            if (ruined)
            {
                OnCityStructureDestroyed?.Invoke(target.gameObject);
            }
        }

        private Coroutine burn;
        public void Ignite(float amount)
        {
            if (!isActiveAndEnabled || burn != null) return;
            burn = StartCoroutine(Burn(amount));
        }

        private System.Collections.IEnumerator Burn(float amount)
        {
            for (int i = 0; i < 2; i++)
            {
                yield return new WaitForSeconds(1f);
                if (!isActiveAndEnabled) break;
                TakeHit(amount);
            }
            burn = null;
        }

        public void TakeHit(float damage)
        {
            if (damage <= 0f || currentHp <= 0f)
            {
                return;
            }

            currentHp -= damage;
            hpBarUi?.SetHp(currentHp, maxHp);
            TriggerHitFlash();
            WorldArtSkin.Strike(gameObject);
            if (currentHp <= 0f)
            {
                Defeat();
            }
        }

        public void TakeDamage(float amount)
        {
            TakeHit(amount);
        }

        public void Defeat()
        {
            hpBarUi?.HandleDefeated();
            WorldSoul.Leave(gameObject);
            HandleBossDrops();
            OnDefeated?.Invoke();
            Destroy(gameObject);
        }

        private void TriggerHitFlash()
        {
            if (spriteRenderer == null || !isActiveAndEnabled)
            {
                return;
            }

            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(HitFlashRoutine());
        }

        private System.Collections.IEnumerator HitFlashRoutine()
        {
            spriteRenderer.color = hitFlashColor;
            yield return new WaitForSeconds(hitFlashDurationSeconds);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }

            flashRoutine = null;
        }

        private void TryAttackPlayer()
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer > 0f)
            {
                if (attackTimer <= WindUpSeconds && GameObject.FindWithTag(playerTag) is { } near && near
                    && Vector2.Distance(transform.position, near.transform.position) <= attackRange)
                {
                    WorldArtSkin.Perform(gameObject, WorldAct.Ready, attackTimer + .05f, near.transform.position.x);
                }

                return;
            }

            GameObject playerObj = GameObject.FindWithTag(playerTag);
            if (playerObj == null)
            {
                Debug.Log("Player tag not found!");
                return;
            }

            float dist = Vector2.Distance(transform.position, playerObj.transform.position);
            if (dist > attackRange)
            {
                return;
            }

            attackTimer = Mathf.Max(0.1f, attackCooldown);
            WorldArtSkin.Perform(gameObject, WorldAct.Strike, BlowSeconds, playerObj.transform.position.x);
            PlayerStats targetStats = RaidCombatPlayerStatsAuthority.ResolveAuthoritative();
            if (targetStats != null)
            {
                PlayerStats.SetRuntimeInstance(targetStats);
                targetStats.TakeDamage(Mathf.Max(1, attackDamage));
                Debug.Log("BOSS attacks! Player HP: " + targetStats.CurrentHp);
            }
        }

        private void HandleBossDrops()
        {
            // V9 §26 H2: one table for every heart drop (BossHeartDropTable.csv via BossHeartManager) — no flat 40%.
            bool heartDropped = false;
            FantasyMerchant.Combat.BossHeart.BossHeartManager heartManager =
                UnityEngine.Object.FindFirstObjectByType<FantasyMerchant.Combat.BossHeart.BossHeartManager>(FindObjectsInactive.Include);
            if (heartManager != null)
            {
                heartDropped = heartManager.TryRollAndGrant(
                    string.IsNullOrWhiteSpace(bossId) ? "BOSS_T1" : bossId.Trim(),
                    new FantasyMerchant.Combat.BossHeart.DropContext { PlayerProxy = RaidCombatPlayerStatsAuthority.ResolveAuthoritative(), FellAt = transform.position },
                    "RaidBoss");
            }
            else
            {
                Debug.LogWarning("[RaidBoss] BossHeartManager not found — no heart roll (legacy flat chance is not used).");
            }

            int goldReward = ResolveGoldFromCsv();
            if (goldReward > 0)
            {
                LedgerSystem.Instance?.RecordIncome("BossDrop", goldReward);
            }
            BossRaidDailyLootTracker.RecordDrop(heartDropped, goldReward);

            Debug.Log($"[RaidBoss] Loot: boss={bossId} heart={heartDropped}, gold={goldReward} (legacy chance {bossHeartDropChance} / item '{bossDropItemId}' ignored)");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }

        private void EnsureTargetsPopulated()
        {
            bool hasAny = false;
            if (targetBuildings != null)
            {
                for (int i = 0; i < targetBuildings.Length; i++)
                {
                    if (targetBuildings[i] != null)
                    {
                        hasAny = true;
                        break;
                    }
                }
            }

            if (hasAny)
            {
                return;
            }

            CityBuilding[] found = FindObjectsByType<CityBuilding>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            if (found == null || found.Length == 0)
            {
                return;
            }

            targetBuildings = found;
        }

        private CityBuilding ResolveNearestTarget()
        {
            EnsureTargetsPopulated();
            if (targetBuildings == null || targetBuildings.Length == 0)
            {
                return null;
            }

            CityBuilding best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < targetBuildings.Length; i++)
            {
                CityBuilding candidate = targetBuildings[i];
                if (candidate == null)
                {
                    continue;
                }

                float distance = Vector3.Distance(transform.position, candidate.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

        private int ResolveGoldFromCsv()
        {
            TextAsset csv = Resources.Load<TextAsset>(bossGoldTableResourcePath);
            if (csv == null)
            {
                return 0;
            }

            string[] lines = csv.text.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 4)
                {
                    continue;
                }

                if (!string.Equals(cols[0].Trim(), bossId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (int.TryParse(cols[3].Trim(), out int gold))
                {
                    return Mathf.Max(0, gold);
                }
            }

            return 0;
        }
    }
}
