using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// FT-2: a world resource node (tree / rock / grass / clay) gathered with [E] using the matching
    /// farm tool. Reuses the existing interaction + hint + hero-bag + durability systems without
    /// modifying them. Depletes after a limited number of gathers, then regrows after a per-resource
    /// number of in-game days (FT-2b).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FarmGatherNode : MonoBehaviour, IInteractable
    {
        [SerializeField] private FarmGatherKind kind = FarmGatherKind.Tree;
        [SerializeField] private int remainingYield = 3;
        [SerializeField] private int interactionPriority = 10;

        private bool playerNearby;
        private int initialYield = 3;
        private bool depleted;
        private int depletedOnDay;
        private bool subscribedDay;
        private int seenBuilt;
        private float nextLook;

        public FarmGatherKind Kind => kind;
        public int RemainingYield => remainingYield;
        public bool Stands => !depleted;

        public void Configure(FarmGatherKind gatherKind, int yield, Color color, Vector3 localScale)
        {
            kind = gatherKind;
            remainingYield = Mathf.Max(1, yield);
            initialYield = remainingYield;
            SpriteRenderer sr = EnsureSpriteRenderer();
            if (sr != null)
            {
                sr.sprite = GetWhiteSprite();
                sr.color = color;
                sr.sortingOrder = 50;
            }

            transform.localScale = localScale;
        }

        private void Awake()
        {
            EnsureCollider();
            EnsureSpriteRenderer();
        }

        private void OnEnable()
        {
            SubscribeDay();
            TryRegisterIfPlayerInside();
        }

        private void Start()
        {
            RestoreDepletionState();
        }

        // Built or dug over: it goes, and its days only start once the ground is free again.
        private void Update()
        {
            if (Time.unscaledTime < nextLook) return;
            nextLook = Time.unscaledTime + .5f;
            int mark = BuiltGround.Mark();
            if (mark == seenBuilt) return;
            seenBuilt = mark;
            if (!Covered()) return;
            if (!depleted) Deplete();
            else Wait(CurrentDay());
        }

        private bool Covered() =>
            BuiltGround.Covers(BuiltGround.In(gameObject.scene), transform.position, !depleted && kind != FarmGatherKind.GrassBush ? 0f : kind == FarmGatherKind.Tree ? BuiltGround.TreeMargin : BuiltGround.Margin);

        private void Wait(int day)
        {
            depletedOnDay = day;
            FarmGatherDepletionStore.MarkDepleted(gameObject.scene.name, transform.position, day);
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
            UnsubscribeDay();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            FarmGatherSpec spec = FarmGatherRules.GetSpec(kind);
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactionPriority,
                "E",
                spec.ActionVerb);
            UIManager.Instance?.ShowPrompt(BuildApproachPrompt(spec));
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        public void Interact()
        {
            if (depleted || remainingYield <= 0) return;
            FarmGatherSpec spec = FarmGatherRules.GetSpec(kind);
            if (!spec.IsValid)
            {
                return;
            }

            string toolName = ItemDatabase.GetItemDisplayName(spec.RequiredToolId);
            if (!FarmToolSystem.CanDispatchLmbWorldAction())
            {
                UIManager.Instance?.ShowPrompt("Equip a farm tool first (right-click it in bag)");
                return;
            }

            switch (FarmToolSystem.ResolveEquippedGatherOutcome(spec.RequiredToolId))
            {
                case FarmGatherOutcome.NoTool:
                    UIManager.Instance?.ShowPrompt($"Equip {toolName} first (right-click it in bag)");
                    return;
                case FarmGatherOutcome.WrongTool:
                    UIManager.Instance?.ShowPrompt($"Need {toolName} equipped to {VerbLower(spec)}");
                    return;
                case FarmGatherOutcome.ToolBroken:
                    UIManager.Instance?.ShowPrompt($"{toolName} is broken — repair it");
                    return;
            }

            string toolId = FarmToolSystem.ResolveEquippedToolId();
            int quantity = FarmGatherRareDropRules.ResolveQuantity(toolId, spec.OutputQuantity, Random.value);
            if (!FarmPlotHeroBagBridge.AddHarvest(spec.OutputItemId, quantity))
            {
                UIManager.Instance?.ShowPrompt("Bag is full");
                return;
            }

            FarmToolDurabilityWearBridge.ApplyWear(toolId, spec.DurabilityCost);

            string gathered = $"Gathered {quantity} {ItemDatabase.GetItemDisplayName(spec.OutputItemId)}";
            if (FarmGatherRareDropRules.TryRollBonus(toolId, Random.value, out string bonusId) &&
                FarmPlotHeroBagBridge.AddHarvest(bonusId, 1))
            {
                gathered += $" and 1 {ItemDatabase.GetItemDisplayName(bonusId)}";
            }

            UIManager.Instance?.ShowPrompt(gathered);
            float heroX = Player.PlayerStats.Instance ? Player.PlayerStats.Instance.transform.position.x : transform.position.x - 1f;
            float blow = HeroWork.With(toolId, transform.position);
            SceneryGatherEffect.Haul(gameObject, spec.OutputItemId, transform.position, transform.position.x >= heroX ? 1f : -1f, quantity, blow);

            remainingYield--;
            FarmGatherDepletionStore.RecordPartial(gameObject.scene.name, transform.position, remainingYield);
            if (remainingYield <= 0)
            {
                Deplete();
            }
        }

        private bool CanInteract() => playerNearby && !depleted && remainingYield > 0;

        private void Deplete()
        {
            depleted = true;
            depletedOnDay = CurrentDay();
            FarmGatherDepletionStore.MarkDepleted(gameObject.scene.name, transform.position, depletedOnDay);
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
            SetNodeVisible(false);
            SubscribeDay();
        }

        private void Respawn()
        {
            depleted = false;
            remainingYield = Mathf.Max(1, initialYield);
            FarmGatherDepletionStore.ClearDepleted(gameObject.scene.name, transform.position);
            SetNodeVisible(true);
            TryRegisterIfPlayerInside();
        }

        // On (re)spawn, a fresh node restores its depleted state from the store so re-entering a zone
        // does not refill it — it only refills once enough days have passed.
        private void RestoreDepletionState()
        {
            remainingYield = FarmGatherDepletionStore.Remaining(gameObject.scene.name, transform.position, initialYield);
            if (!FarmGatherDepletionStore.TryGetDepletedDay(gameObject.scene.name, transform.position, out int day))
            {
                return;
            }

            int respawnDays = Mathf.Max(1, FarmGatherRules.GetSpec(kind).RespawnDays);
            if (CurrentDay() - day >= respawnDays)
            {
                FarmGatherDepletionStore.ClearDepleted(gameObject.scene.name, transform.position);
                return;
            }

            depleted = true;
            depletedOnDay = day;
            remainingYield = 0;
            InteractionManager.Instance?.UnregisterCandidate(this);
            SetNodeVisible(false);
            SubscribeDay();
        }

        private void HandleDayAdvanced(int totalDaysElapsed)
        {
            if (!depleted)
            {
                return;
            }

            if (Covered())
            {
                Wait(totalDaysElapsed);
                return;
            }

            int respawnDays = Mathf.Max(1, FarmGatherRules.GetSpec(kind).RespawnDays);
            if (totalDaysElapsed - depletedOnDay >= respawnDays)
            {
                Respawn();
            }
        }

        private void SetNodeVisible(bool visible)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.enabled = visible;
            }

            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = visible;
            }
        }

        private void SubscribeDay()
        {
            if (subscribedDay)
            {
                return;
            }

            DailyCycleSystem dc = DailyCycleSystem.Instance;
            if (dc == null)
            {
                return;
            }

            dc.OnDayAdvanced += HandleDayAdvanced;
            subscribedDay = true;
        }

        private void UnsubscribeDay()
        {
            if (!subscribedDay)
            {
                return;
            }

            DailyCycleSystem dc = DailyCycleSystem.Instance;
            if (dc != null)
            {
                dc.OnDayAdvanced -= HandleDayAdvanced;
            }

            subscribedDay = false;
        }

        private static int CurrentDay() =>
            DailyCycleSystem.Instance != null ? DailyCycleSystem.Instance.TotalDaysElapsed : 0;

        private string BuildApproachPrompt(FarmGatherSpec spec)
        {
            string toolName = ItemDatabase.GetItemDisplayName(spec.RequiredToolId);
            return $"Press E to {VerbLower(spec)} (needs {toolName})";
        }

        private static string VerbLower(FarmGatherSpec spec) =>
            string.IsNullOrWhiteSpace(spec.ActionVerb) ? "gather" : spec.ActionVerb.ToLowerInvariant();

        private SpriteRenderer EnsureSpriteRenderer()
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            return sr != null ? sr : gameObject.AddComponent<SpriteRenderer>();
        }

        private void EnsureCollider()
        {
            if (GetComponent<Collider2D>() == null)
            {
                CircleCollider2D col = gameObject.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.7f;
            }

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;
        }

        private void TryRegisterIfPlayerInside()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col == null)
            {
                return;
            }

            ContactFilter2D filter = new ContactFilter2D { useTriggers = true };
            Collider2D[] hits = new Collider2D[4];
            int count = col.Overlap(filter, hits);
            for (int i = 0; i < count; i++)
            {
                if (IsPlayer(hits[i]))
                {
                    OnTriggerEnter2D(hits[i]);
                    return;
                }
            }
        }

        private static bool IsPlayer(Collider2D other) =>
            other != null && (other.CompareTag("Player") || other.transform.CompareTag("Player"));

        private static Sprite s_white;

        private static Sprite GetWhiteSprite()
        {
            if (s_white != null)
            {
                return s_white;
            }

            Texture2D t = Texture2D.whiteTexture;
            s_white = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 4f);
            return s_white;
        }
    }
}
