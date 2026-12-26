using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;

public class SimpleEnemy : MonoBehaviour, IHittable
{
    private static readonly Dictionary<string, Sprite> MonsterSpriteCache = new Dictionary<string, Sprite>();

    [SerializeField, Tooltip("Fixed_Monster_Types id for loot + design (e.g. MS001 Slime, MS007 Phantom).")]
    private string monsterTypeId = "GENERIC";
    [SerializeField] private float baseHp = 30f;
    [SerializeField] private int attackDamage = 5;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField, Min(0.05f)] private float attackProximityMax = 0.6f;
    [SerializeField, Min(0.05f)] private float triggerColliderRadius = 0.5f;
    [SerializeField] private float hitFlashDuration = 0.1f;
    [SerializeField] private HPBarUI hpBarUi;
    private Color originalColor;
    private SpriteRenderer spriteRenderer;

    private float _lastAttackTime = 0f;
    private float currentHp;
    private float maxHp;
    private Transform _playerTransform;
    private int _baseAttackDamage;

    public event Action<SimpleEnemy> OnDefeated;
    public static event Action<SimpleEnemy> OnAnyDefeated;
    public float RemainingHp => Mathf.Max(0f, currentHp);
    public string MonsterTypeId => string.IsNullOrWhiteSpace(monsterTypeId) ? "GENERIC" : monsterTypeId;

    /// <summary>What it is when it is the boss of its floor; null for ordinary monsters.</summary>
    public DungeonFloorBoss FloorBoss { get; private set; }

    private const float BossReach = 1.5f;
    private static readonly Vector2 BossBarSize = new Vector2(200f, 22f);
    private float arriving;

    /// <summary>Makes this the boss of a floor: its own picture, strength and name, stepping out of a rift.</summary>
    public void BecomeFloorBoss(DungeonFloorBoss boss)
    {
        FloorBoss = boss;
        monsterTypeId = boss.Id;
        baseHp = maxHp = currentHp = boss.Hp;
        attackDamage = _baseAttackDamage = boss.Attack;
        attackCooldown = boss.Cooldown;
        triggerColliderRadius = BossReach;
        if (TryGetComponent(out CircleCollider2D reach)) reach.radius = BossReach;
        if (hpBarUi != null)
        {
            hpBarUi.SetBarSize(BossBarSize);
            hpBarUi.SetLabelFontSize(30);
            hpBarUi.Initialize(maxHp);
        }

        WorldArtDresser.Dress(spriteRenderer);
        arriving = WorldEntrance.Begin(gameObject);
    }

    /// <summary>Applies <c>monster_type_id</c> from dungeon floor CSV when non-empty (overrides prefab default).</summary>
    public void ApplySpawnTableMonsterType(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return;
        }

        monsterTypeId = id.Trim();
    }

    private void Awake()
    {
        _baseAttackDamage = Mathf.Max(1, attackDamage);
        maxHp = Mathf.Max(1f, baseHp);
        currentHp = maxHp;
        spriteRenderer = GetComponent<SpriteRenderer>();
        EnsureVisibleMonsterSprite();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        var boxCol = GetComponent<BoxCollider2D>();
        if (boxCol != null)
        {
            Destroy(boxCol);
        }
        var circleCol = GetComponent<CircleCollider2D>();
        if (circleCol == null)
        {
            circleCol = gameObject.AddComponent<CircleCollider2D>();
        }
        circleCol.isTrigger = true;
        circleCol.radius = Mathf.Max(1.2f, triggerColliderRadius);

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

        hpBarUi.NameAtFeet = true;
        hpBarUi.SetLabelFontSize(20);
        hpBarUi.Bind(transform);
        hpBarUi.Initialize(maxHp);
        UpdateHPBar();
    }

    private void Start()
    {
        if (PlayerStats.Instance != null)
        {
            _playerTransform = PlayerStats.Instance.transform;
        }
    }

    public const float WindUp = 1.2f;
    public static float ContactDelay(int damage) => damage <= 10 ? .3f : WindUp;
    private float inRangeSince = -1f;

    private void Update()
    {
        if (arriving > 0f)
        {
            arriving -= Time.deltaTime;
            return;
        }

        if (Time.time - _lastAttackTime < attackCooldown)
        {
            return;
        }

        PlayerStats targetStats = ResolvePlayerStats();
        if (targetStats == null)
        {
            return;
        }

        float dist = Vector2.Distance(transform.position, targetStats.transform.position);
        float engageRadius = Mathf.Max(1.4f, Mathf.Max(attackProximityMax, triggerColliderRadius + 0.2f));
        if (dist <= engageRadius)
        {
            ApplyAttack(targetStats);
        }
        else inRangeSince = -1f;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other == null || !other.CompareTag("Player"))
        {
            return;
        }

        if (Time.time - _lastAttackTime < attackCooldown)
        {
            return;
        }

        PlayerStats targetStats = other.GetComponent<PlayerStats>();
        if (targetStats == null)
        {
            targetStats = other.GetComponentInParent<PlayerStats>();
        }

        if (targetStats == null)
        {
            GameObject taggedPlayer = GameObject.FindWithTag("Player");
            if (taggedPlayer != null)
            {
                targetStats = taggedPlayer.GetComponent<PlayerStats>();
            }
        }
        if (targetStats == null)
        {
            targetStats = PlayerStats.Instance;
        }

        ApplyAttack(targetStats);
    }

    private void ApplyAttack(PlayerStats targetStats)
    {
        if (targetStats == null || Time.time - _lastAttackTime < attackCooldown)
        {
            return;
        }

        if (currentHp <= 0f || arriving > 0f) return;
        if (DungeonWallBetweenRules.Between(this, targetStats))
        {
            inRangeSince = -1f;     // it neither strikes nor winds up at somebody behind a wall
            return;
        }

        if (inRangeSince < 0f) inRangeSince = Time.time;
        float left = ContactDelay(attackDamage) - (Time.time - inRangeSince);
        if (left > 0f)
        {
            // Only bosses have pictures of winding up and striking.
            FantasyMerchant.World.WorldArtSkin.Perform(gameObject, FantasyMerchant.World.WorldAct.Ready, left + .05f, targetStats.transform.position.x);
            return;
        }
        _lastAttackTime = Time.time;
        FantasyMerchant.World.WorldArtSkin.Perform(gameObject, FantasyMerchant.World.WorldAct.Strike, .4f, targetStats.transform.position.x);
        PlayerStats.SetRuntimeInstance(targetStats);
        targetStats.TakeMonsterHit(attackDamage);
    }

    private static PlayerStats ResolvePlayerStats()
    {
        GameObject tagged = GameObject.FindWithTag("Player");
        if (tagged != null)
        {
            PlayerStats taggedStats = tagged.GetComponent<PlayerStats>();
            if (taggedStats != null)
            {
                return taggedStats;
            }
        }

        if (PlayerStats.Instance != null)
        {
            return PlayerStats.Instance;
        }

        return UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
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
        currentHp = Mathf.Max(0f, currentHp);
        UpdateHPBar();
        StartCoroutine(HitFlash());
        WorldArtSkin.Strike(gameObject);
        if (currentHp <= 0f)
        {
            WorldSoul.Leave(gameObject);
            hpBarUi?.HandleDefeated();
            OnDefeated?.Invoke(this);
            OnAnyDefeated?.Invoke(this);
            Destroy(gameObject);
        }
    }

    private IEnumerator HitFlash()
    {
        if (spriteRenderer == null) yield break;
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;
    }

    public void TakeDamage(int damage)
    {
        TakeHit(damage);
    }

    public void ApplyHpMultiplier(float multiplier)
    {
        float clamped = Mathf.Max(0.01f, multiplier);
        maxHp = Mathf.Max(1f, baseHp * clamped);
        currentHp = maxHp;
        UpdateHPBar();
    }

    public void ApplyAttackMultiplier(float multiplier)
    {
        float clamped = Mathf.Max(0.01f, multiplier);
        attackDamage = Mathf.Max(1, Mathf.RoundToInt(_baseAttackDamage * clamped));
    }

    private void UpdateHPBar()
    {
        if (hpBarUi != null)
        {
            hpBarUi.SetHp(currentHp, maxHp);
        }
    }

    private void EnsureVisibleMonsterSprite()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        Color bodyColor = ResolveMonsterColor(MonsterTypeId);
        Sprite fallbackSprite = GetOrCreateMonsterSprite(bodyColor);
        if (spriteRenderer.sprite == null)
        {
            spriteRenderer.sprite = fallbackSprite;
        }

        // Keep monster types visually distinct even if prefab already has a sprite.
        spriteRenderer.color = bodyColor;
        if (spriteRenderer.sortingOrder < 8)
        {
            spriteRenderer.sortingOrder = 8;
        }
    }

    private static Sprite GetOrCreateMonsterSprite(Color color)
    {
        string key = ColorUtility.ToHtmlStringRGBA(color);
        if (MonsterSpriteCache.TryGetValue(key, out Sprite cached) && cached != null)
        {
            return cached;
        }

        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
        {
            name = $"Enemy1x1_{key}",
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixel(0, 0, color);
        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, 1f, 1f),
            new Vector2(0.5f, 0.5f),
            1f);
        sprite.name = $"EnemySprite_{key}";
        MonsterSpriteCache[key] = sprite;
        return sprite;
    }

    private static Color ResolveMonsterColor(string monsterTypeId)
    {
        string id = (monsterTypeId ?? string.Empty).Trim().ToUpperInvariant();
        return id switch
        {
            "MS001" => new Color(0.2f, 0.9f, 0.2f, 1f),   // Slime
            "MS002" => new Color(0.5f, 0.32f, 0.18f, 1f), // Goblin
            "MS003" => new Color(0.55f, 0.55f, 0.55f, 1f),// Wolf
            "MS004" => new Color(1f, 1f, 1f, 1f),         // Skeleton
            "MS005" => new Color(0.08f, 0.45f, 0.08f, 1f),// Orc
            "MS006" => new Color(0.2f, 0.75f, 1f, 1f),    // Elemental
            "MS007" => new Color(0.55f, 0.2f, 0.8f, 1f),  // Phantom
            _ => new Color(1f, 0f, 0f, 1f)                // fallback bright red
        };
    }
}
