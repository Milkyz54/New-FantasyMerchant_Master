using System.Collections;
using UnityEngine;
using FantasyMerchant.Economy;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;

namespace FantasyMerchant.Player
{
    public class PlayerStats : MonoBehaviour
    {
        public static PlayerStats Instance { get; private set; }
        public static event System.Action<float, float> OnStaminaChanged;
        public static event System.Action<float, float> OnHpChanged;
        public event System.Action OnStaminaDepleted;

        [SerializeField] private int level = 1;
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float attack = 10f;
        [SerializeField] private string playerHeroId = "HERO_FALLBACK";
        [SerializeField, Min(1f)] private float bossHeartAttackMultiplier = 1f;
        [SerializeField] private float currentHp = 100f;
        [SerializeField] private float currentStamina = 100f;
        [SerializeField] private KeyCode consumeHealingItemKey = KeyCode.F;
        [SerializeField] private string primaryHealingItemId = "Orange";
        [SerializeField] private string fallbackHealingItemId = "Bread";
        [SerializeField] private int healingItemAmount = 20;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private Vector3 homePosition = new Vector3(-3f, -2f, 0f);
        [SerializeField, Min(0f)] private float autoSleepDelaySeconds = 1f;
        [SerializeField] private Color damageFlashColor = new Color(1f, 0.35f, 0.35f, 1f);
        [SerializeField, Min(0.01f)] private float damageFlashDuration = 0.1f;
        [SerializeField] private Color floatingDamageColor = new Color(1f, 0.2f, 0.2f, 1f);
        [SerializeField, Min(8)] private int floatingDamageFontSize = 24;
        [SerializeField, Min(0.1f)] private float floatingDamageLifetime = 0.6f;
        [SerializeField, Min(0.1f)] private float floatingDamageRiseSpeed = 1.4f;
        [SerializeField] private Vector3 floatingDamageOffset = new Vector3(0f, 0.9f, 0f);
        // Above monsters (8), the hero (10) and their HP bars (200); at 0 it was drawn under the floor and never seen.
        private const int FloatingDamageSortingOrder = 210;
        private const int FloatingDamageSizeScale = 3;
        private Coroutine autoSleepRoutine;
        private Coroutine damageFlashRoutine;
        [SerializeField] private DailyCycleSystem dailyCycleSystem;
        private float _temporaryAttackMultiplier = 1f;
        private int _cityAmusementAtkPercent;
        private int _cityAmusementDefPercent;
        private int _cityAmusementCritPercent;
        private int _cityAmusementAllStatsPercent;
        private int _equipmentDefenseBonus;
        private float _heroAttackExtra;
        private int _heroAttackPercent;

        public int Level => Mathf.Max(1, level);
        public float MaxHp => maxHp;
        /// <summary>With what the town's parks and a massage add to it.</summary>
        public float MaxStamina => staminaScale == 1f ? maxStamina : Mathf.Round(maxStamina * staminaScale);
        /// <summary>The hero's own, without them.</summary>
        public float PlainMaxStamina => maxStamina;
        private float staminaScale = 1f;
        public float Attack =>
            Mathf.Max(0f, attack + _heroAttackExtra - EquipmentBrokenGearRules.GetAttackOfBrokenWornGear()) *
            (1f + _heroAttackPercent / 100f) *
            bossHeartAttackMultiplier *
            _temporaryAttackMultiplier *
            (1f + _cityAmusementAtkPercent / 100f) *
            (1f + _cityAmusementAllStatsPercent / 100f) *
            FoodBuffRuntimeBridge.GetAttackMultiplier();

        public int CityAmusementCritBonusPercent => _cityAmusementCritPercent;

        public int CityAmusementDefenseBonusPercent => _cityAmusementDefPercent;

        public void SetCityAmusementBuffs(int atkPercent, int defPercent, int critPercent, int allStatsPercentLast)
        {
            _cityAmusementAtkPercent = Mathf.Max(0, atkPercent);
            _cityAmusementDefPercent = Mathf.Max(0, defPercent);
            _cityAmusementCritPercent = Mathf.Max(0, critPercent);
            _cityAmusementAllStatsPercent = Mathf.Max(0, allStatsPercentLast);
            StretchStamina();
        }

        private static float StaminaScale() =>
            (1f + (City.BuildingCityBuffP2RuntimeStore.StaminaPercent + FoodBuffRuntimeBridge.PercentOf(FoodBuffStatKind.Stamina)) / 100f) *
            (1f + City.BuildingCityBuffP2RuntimeStore.AllStatsPercent / 100f);

        /// <summary>The bar grows and shrinks with the town and after a massage. A full bar stays full; otherwise the hero keeps what they have.</summary>
        public void StretchStamina()
        {
            float now = StaminaScale();
            if (Mathf.Approximately(now, staminaScale)) return;
            bool wasFull = currentStamina >= MaxStamina - 0.5f;
            staminaScale = now;
            currentStamina = wasFull ? MaxStamina : Mathf.Min(currentStamina, MaxStamina);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
        }

        public string PlayerHeroId => playerHeroId;
        public int CurrentHp => Mathf.RoundToInt(Mathf.Clamp(currentHp, 0f, maxHp));
        public float CurrentStamina => Mathf.Clamp(currentStamina, 0f, MaxStamina);
        public float CurrentStaminaRaw => currentStamina;

        private void Awake()
        {
            Instance = this;
            if (!string.IsNullOrWhiteSpace(playerTag))
            {
                gameObject.tag = playerTag;
            }

            if (maxHp <= 0f) maxHp = 100f;
            currentHp = maxHp;
            staminaScale = StaminaScale();
            currentStamina = Mathf.Clamp(currentStamina, 0f, MaxStamina);

            OnHpChanged?.Invoke(currentHp, maxHp);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
            UpdateHpBar();
        }

        public static void SetRuntimeInstance(PlayerStats stats)
        {
            if (stats == null)
            {
                return;
            }

            Instance = stats;
        }

        /// <summary>Sets base HP/stamina caps (used by <see cref="PlayerStatsVitalsBoostBridge"/>).</summary>
        public void ApplyBaseVitals(float newMaxHp, float newMaxStamina, bool topUpToNewMax = true)
        {
            maxHp = Mathf.Max(1f, newMaxHp);
            maxStamina = Mathf.Max(1f, newMaxStamina);
            if (topUpToNewMax)
            {
                currentHp = maxHp;
                currentStamina = MaxStamina;
            }
            else
            {
                currentHp = Mathf.Clamp(currentHp, 0f, maxHp);
                currentStamina = Mathf.Clamp(currentStamina, 0f, MaxStamina);
            }

            OnHpChanged?.Invoke(currentHp, maxHp);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
            UpdateHpBar();
        }

        /// <summary>Restore HP/STA after scene transition without topping up (HS4).</summary>
        public void ApplyRuntimeVitals(float newCurrentHp, float newCurrentStamina, float newMaxHp, float newMaxStamina)
        {
            maxHp = Mathf.Max(1f, newMaxHp);
            maxStamina = Mathf.Max(1f, newMaxStamina);
            currentHp = Mathf.Clamp(newCurrentHp, 0f, maxHp);
            currentStamina = Mathf.Clamp(newCurrentStamina, 0f, MaxStamina);
            OnHpChanged?.Invoke(currentHp, maxHp);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
            UpdateHpBar();
        }

        private void Update()
        {
            if (FantasyMerchant.UI.ShortcutKeys.Down(consumeHealingItemKey) && !FantasyMerchant.Fishing.FishingSpot.Offered && !FantasyMerchant.Fishing.FishingLakePlaySession.IsActive      // the F that casts a line does not eat,
                && !FantasyMerchant.UI.InteractionHintRegistry.Offers(consumeHealingItemKey.ToString()))                                                                // nor the one that gives a present
            {
#if UNITY_EDITOR
                if (FantasyMerchant.Tools.EditorPlayShiftHotkeyRules.IsShiftHeld())
                {
                    return;
                }
#endif
                TryConsumeHealingItem();
            }
        }

        public void SetPlayerHeroId(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            playerHeroId = heroId.Trim();
        }

        public FantasyMerchant.Hero.HeroGrade GradeFromLevel()
        {
            if (Level >= 40)
            {
                return FantasyMerchant.Hero.HeroGrade.S;
            }

            if (Level >= 25)
            {
                return FantasyMerchant.Hero.HeroGrade.A;
            }

            if (Level >= 10)
            {
                return FantasyMerchant.Hero.HeroGrade.B;
            }

            return FantasyMerchant.Hero.HeroGrade.C;
        }

        public void ApplyBossHeartPowerBoostPercent(int bonusPercent)
        {
            float clamped = Mathf.Max(0f, bonusPercent);
            bossHeartAttackMultiplier = Mathf.Max(1f, 1f + (clamped / 100f));
        }

        /// <summary>The active hero's own attack and level, and the rings (HeroStatsAndRingsBridge).</summary>
        public void SetHeroAttackBonuses(float flatExtra, int percent)
        {
            _heroAttackExtra = flatExtra;
            _heroAttackPercent = Mathf.Max(0, percent);
        }

        /// <summary>
        /// The active hero's own max HP with its rings (HeroStatsAndRingsBridge). A full bar stays full; otherwise the
        /// HP the hero has is kept, as far as the new top allows.
        /// </summary>
        public void ApplyHeroMaxHp(float newMaxHp)
        {
            bool wasFull = currentHp >= maxHp - 0.5f;
            maxHp = Mathf.Max(1f, newMaxHp);
            currentHp = wasFull ? maxHp : Mathf.Min(currentHp, maxHp);
            OnHpChanged?.Invoke(currentHp, maxHp);
            UpdateHpBar();
        }

        public void SetTemporaryAttackMultiplier(float multiplier)
        {
            _temporaryAttackMultiplier = Mathf.Max(0f, multiplier);
        }

        public void ResetTemporaryAttackMultiplier()
        {
            _temporaryAttackMultiplier = 1f;
        }

        public void ApplyEquipmentBonus(int atkBonus, int defBonus)
        {
            int atk = Mathf.Max(0, atkBonus);
            int def = Mathf.Max(0, defBonus);
            attack += atk;
            _equipmentDefenseBonus += def;
        }

        public void RemoveEquipmentBonus(int atkBonus, int defBonus)
        {
            int atk = Mathf.Max(0, atkBonus);
            int def = Mathf.Max(0, defBonus);
            attack = Mathf.Max(0f, attack - atk);
            _equipmentDefenseBonus = Mathf.Max(0, _equipmentDefenseBonus - def);
        }

        public void RestoreHpPercent(float percent)
        {
            float clamped = Mathf.Clamp01(percent);
            currentHp = Mathf.Clamp(currentHp + (maxHp * clamped), 0f, maxHp);
            UpdateHpBar();
        }

        public void RestoreStaminaPercent(float percent)
        {
            float clamped = Mathf.Clamp01(percent);
            currentStamina = Mathf.Clamp(currentStamina + (MaxStamina * clamped), 0f, MaxStamina);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
            // Keep legacy callsites behavior: no UI update method anymore.
        }

        public bool HasStamina(float amount) => currentStamina >= Mathf.Max(0f, amount);

        public void SpendStamina(float amount)
        {
            float safeAmount = Mathf.Max(0f, amount);
            currentStamina = Mathf.Max(0f, currentStamina - safeAmount);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
            if (currentStamina <= 0f)
            {
                OnStaminaDepleted?.Invoke();
            }
        }

        public void RestoreStamina(float amount)
        {
            float safeAmount = Mathf.Max(0f, amount);
            currentStamina = Mathf.Min(MaxStamina, currentStamina + safeAmount);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);
        }

        /// <param name="isAttack">Armor wears by one for each attack; a burning floor is not one.</param>
        private float nextMonsterHit;
        public const float MonsterHitInterval = 1.25f;
        public void TakeMonsterHit(int damage)
        {
            if (CurrentHp <= 0 || Time.time < nextMonsterHit || damage <= 0) return;
            nextMonsterHit = Time.time + MonsterHitInterval;
            TakeDamage(damage);
        }

        public void TakeDamage(int amount, bool isAttack = true)
        {
            if (DeathPenaltyHandler.IsBodyLeftBehind(this))
            {
                return;
            }

            int safeAmount = Mathf.Max(0, amount);
            safeAmount = FoodBuffRuntimeBridge.ApplyDefReduction(safeAmount);
            safeAmount = EquipmentDefenseDamageBridge.ApplyReduction(safeAmount);
            safeAmount = HeroStatsAndRingsRules.ScaleDamageTaken(safeAmount);
            safeAmount = City.BuildingCityBuffDefenseBridge.Soften(safeAmount, _cityAmusementDefPercent, _cityAmusementAllStatsPercent);
            if (safeAmount <= 0)
            {
                return;
            }

            // Monsters go on hitting a hero who lies dead; that wore a full set of armor out in seconds.
            if (currentHp > 0f && isAttack)
            {
                PlayerStatsDurabilityWearBridge.NotifyPlayerDamaged();
            }

            if (currentHp > 0f) Sounds.SoundDeeds.Hurt(transform.position, currentHp <= safeAmount);
            currentHp -= safeAmount;
            currentHp = Mathf.Max(0f, currentHp);
            OnHpChanged?.Invoke(currentHp, maxHp);
            TriggerDamageFlash();
            if (isAttack) World.WorldArtSkin.Strike(gameObject);
            SpawnFloatingDamageText(safeAmount);
            UpdateHpBar();
            if (currentHp <= 0f)
            {
                DeathPenaltyHandler.NotifyHpDepleted(this);
            }
        }

        private float nextPaladinHeal;
        public void TryPaladinHeal()
        {
            if (Time.time < nextPaladinHeal || CurrentHp <= 0 || CurrentHp >= MaxHp) return;
            nextPaladinHeal = Time.time + 8f;
            Heal(Mathf.Max(1, Mathf.RoundToInt(MaxHp * .05f)));
        }

        public void Heal(int amount)
        {
            int safeAmount = Mathf.Max(0, amount);
            if (safeAmount <= 0)
            {
                return;
            }

            currentHp = Mathf.Min(currentHp + safeAmount, maxHp);
            OnHpChanged?.Invoke(currentHp, maxHp);
            UpdateHpBar();
        }

        private void TryConsumeHealingItem()
        {
            if (InventorySystem.Instance == null)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(primaryHealingItemId) &&
                TryConsumeFoodWithItemDbBonuses(primaryHealingItemId))
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(fallbackHealingItemId) &&
                TryConsumeFoodWithItemDbBonuses(fallbackHealingItemId))
            {
                return;
            }

            string consumedItemId = null;
            if (!string.IsNullOrWhiteSpace(primaryHealingItemId) &&
                InventorySystem.Instance.RemoveItem(primaryHealingItemId, 1))
            {
                consumedItemId = primaryHealingItemId;
            }
            else if (!string.IsNullOrWhiteSpace(fallbackHealingItemId) &&
                     InventorySystem.Instance.RemoveItem(fallbackHealingItemId, 1))
            {
                consumedItemId = fallbackHealingItemId;
            }

            if (string.IsNullOrWhiteSpace(consumedItemId))
            {
                return;
            }

            Sounds.SoundDeeds.Eats(consumedItemId);
            Instance?.Heal(Mathf.Max(1, healingItemAmount));
        }

        private static bool TryConsumeFoodWithItemDbBonuses(string itemId)
        {
            if (InventorySystem.Instance == null || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            if (!ItemDatabase.TryGetItem(itemId, out ItemDbEntry entry) || entry == null)
            {
                return false;
            }

            int hp = Mathf.Max(0, entry.hpBonus);
            int st = Mathf.Max(0, entry.staminaBonus);
            if (hp <= 0 && st <= 0)
            {
                return false;
            }

            if (!InventorySystem.Instance.RemoveItem(itemId, 1))
            {
                return false;
            }

            Sounds.SoundDeeds.Eats(itemId);
            if (hp > 0)
            {
                Instance?.Heal(hp);
            }

            if (st > 0)
            {
                Instance?.RestoreStamina(st);
            }

            return true;
        }

        private void UpdateHpBar()
        {
            // No-op: stamina UI is event-driven (StaminaHUD).
        }

        // Stamina UI updates happen via OnStaminaChanged.

        private IEnumerator AutoSleepRoutine()
        {
            var rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }
            var col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            var controller = GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;

            yield return new WaitForSeconds(Mathf.Max(0f, autoSleepDelaySeconds));
            transform.position = homePosition;
            if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic;
            if (col != null) col.enabled = true;
            if (controller != null) controller.enabled = true;

            currentStamina = MaxStamina;
            currentHp = Mathf.Max(1f, maxHp);
            OnStaminaChanged?.Invoke(currentStamina, MaxStamina);

            if (dailyCycleSystem == null)
            {
                DailyCycleSystem[] systems = FindObjectsByType<DailyCycleSystem>(FindObjectsSortMode.None);
                if (systems.Length > 0)
                {
                    dailyCycleSystem = systems[0];
                }
            }
            dailyCycleSystem?.AdvanceDay();
            autoSleepRoutine = null;
        }

        private void TriggerDamageFlash()
        {
            if (damageFlashRoutine != null)
            {
                StopCoroutine(damageFlashRoutine);
            }

            damageFlashRoutine = StartCoroutine(DamageFlashRoutine());
        }

        private IEnumerator DamageFlashRoutine()
        {
            SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>(true);
            if (renderers == null || renderers.Length == 0)
            {
                yield break;
            }

            Color[] originalColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    originalColors[i] = renderers[i].color;
                    renderers[i].color = damageFlashColor;
                }
            }

            yield return new WaitForSeconds(damageFlashDuration);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].color = originalColors[i];
                }
            }

            damageFlashRoutine = null;
        }

        private void SpawnFloatingDamageText(int damage)
        {
            if (damage <= 0)
            {
                return;
            }

            GameObject textGo = new GameObject("PlayerDamageText");
            textGo.transform.position = transform.position + floatingDamageOffset;

            TextMesh textMesh = textGo.AddComponent<TextMesh>();
            textMesh.text = "-" + damage;
            textMesh.characterSize = 0.1f;
            textMesh.fontSize = floatingDamageFontSize * FloatingDamageSizeScale;
            textMesh.fontStyle = FontStyle.Bold;
            if (FantasyMerchant.UI.PixelUi.Font is { } font && font)
            {
                textMesh.font = font;
                textMesh.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            }

            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.color = floatingDamageColor;
            textGo.GetComponent<MeshRenderer>().sortingOrder = FloatingDamageSortingOrder;

            StartCoroutine(FloatingDamageRoutine(textGo.transform, textMesh));
        }

        private IEnumerator FloatingDamageRoutine(Transform textTransform, TextMesh textMesh)
        {
            float elapsed = 0f;
            Color startColor = textMesh != null ? textMesh.color : Color.white;
            while (elapsed < floatingDamageLifetime)
            {
                float dt = Time.deltaTime;
                elapsed += dt;

                if (textTransform != null)
                {
                    textTransform.position += Vector3.up * (floatingDamageRiseSpeed * dt);
                }

                if (textMesh != null)
                {
                    float t = Mathf.Clamp01(elapsed / floatingDamageLifetime);
                    Color c = startColor;
                    c.a = 1f - t;
                    textMesh.color = c;
                }

                yield return null;
            }

            if (textTransform != null)
            {
                Destroy(textTransform.gameObject);
            }
        }
    }
}
