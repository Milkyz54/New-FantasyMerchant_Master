using System;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Interior barn animal: wanders in a pen rect; E alternates pet vs management popup.</summary>
    [DisallowMultipleComponent]
    public class AnimalNpc : MonoBehaviour
    {
        [SerializeField] private string penInstanceGuid = string.Empty;
        [SerializeField] private int slotIndex;
        [SerializeField] private string animalDefId = string.Empty;
        [SerializeField] private float wanderSpeed = 1.25f;
        [SerializeField] private float pickTargetIntervalMin = 2f;
        [SerializeField] private float pickTargetIntervalMax = 4.5f;
        [SerializeField] private int interactPriority = 12;

        private Rect walkBounds;
        private Vector2 target;
        private float nextPickTime;
        private bool playerNearby;
        private float stillUntil;
        private SpriteRenderer spriteRenderer;

        /// <summary>When true, next E opens Feed/Collect panel; when false, next E pets (and closes panel if open).</summary>
        private bool nextInteractOpensManagementPanel;

        public string PenInstanceGuid => penInstanceGuid;
        public int SlotIndex => slotIndex;
        public string AnimalDefId => animalDefId;

        public void Configure(string penGuid, int slot, string defId, Rect bounds)
        {
            penInstanceGuid = string.IsNullOrWhiteSpace(penGuid) ? string.Empty : penGuid.Trim();
            slotIndex = slot;
            animalDefId = string.IsNullOrWhiteSpace(defId) ? string.Empty : defId.Trim();
            walkBounds = bounds;
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = ColorForAnimalId(animalDefId);
            }

            nextInteractOpensManagementPanel = false;
            PickNewTarget();
        }

        private void OnEnable()
        {
            AnimalBarnInteractPanel.OnBarnPanelHidden += OnBarnPanelHidden;
        }

        private void OnDisable()
        {
            AnimalBarnInteractPanel.OnBarnPanelHidden -= OnBarnPanelHidden;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnBarnPanelHidden(string pen, int slot)
        {
            if (string.Equals(pen, penInstanceGuid, StringComparison.Ordinal) && slot == slotIndex)
            {
                nextInteractOpensManagementPanel = false;
            }
        }

        private void Update()
        {
            if (Time.time < stillUntil || walkBounds.width <= 0.01f || walkBounds.height <= 0.01f)
            {
                return;
            }

            Vector2 p = transform.position;
            p = Vector2.MoveTowards(p, target, wanderSpeed * Time.deltaTime);
            if (FantasyMerchant.World.WorldBodies.WalksIntoHero(gameObject, transform.position, p))
            {
                PickNewTarget(); // round the hero, not through them
                return;
            }

            transform.position = new Vector3(p.x, p.y, transform.position.z);
            if (Vector2.Distance(p, target) < 0.08f || Time.time >= nextPickTime)
            {
                PickNewTarget();
            }
        }

        /// <summary>Does not wander off while it is stroked or fed.</summary>
        public void StandStill(float seconds) => stillUntil = Time.time + seconds;

        private void PickNewTarget()
        {
            float pad = 0.35f;
            float x = UnityEngine.Random.Range(walkBounds.xMin + pad, walkBounds.xMax - pad);
            float y = UnityEngine.Random.Range(walkBounds.yMin + pad, walkBounds.yMax - pad);
            target = new Vector2(x, y);
            nextPickTime = Time.time + UnityEngine.Random.Range(pickTargetIntervalMin, pickTargetIntervalMax);
        }

        private static Color ColorForAnimalId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new Color(0.6f, 0.6f, 0.6f);
            }

            int h = Animator.StringToHash(id.ToLowerInvariant());
            float hue = (h & 0xFFFF) / 65535f;
            float s = 0.55f + ((h >> 3) & 0xFF) / 255f * 0.35f;
            float v = 0.5f + ((h >> 11) & 0xFF) / 255f * 0.45f;
            return Color.HSVToRGB(Mathf.Repeat(hue, 1f), Mathf.Clamp01(s), Mathf.Clamp01(v));
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") && !other.transform.CompareTag("Player"))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player") && !other.transform.CompareTag("Player"))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanInteract()
        {
            return playerNearby;
        }

        private static void LeaveAnimal() => AnimalBarnInteractPanel.Instance?.Hide();

        private void Interact()
        {
            if (nextInteractOpensManagementPanel)
            {
                if (AnimalFeedAction.TryActiveFeed(penInstanceGuid, slotIndex, animalDefId, out _))
                {
                    nextInteractOpensManagementPanel = false;
                    return;
                }

                AnimalBarnInteractPanel.EnsureWorldInstance();
                AnimalBarnInteractPanel.Instance?.Open(penInstanceGuid, slotIndex, animalDefId);
                WindowReach.Keep(this, () => AnimalBarnInteractPanel.Instance != null && AnimalBarnInteractPanel.Instance.IsBlockingInteraction, LeaveAnimal);
                nextInteractOpensManagementPanel = false;
                return;
            }

            AnimalBarnInteractPanel.Instance?.Hide();
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs != null && afs.TryPetSlot(penInstanceGuid, slotIndex))
            {
                AnimalPetHeartPopupBridge.PlayPetHeart(penInstanceGuid, slotIndex, HeroWork.Stroke(gameObject));
                string name = ItemDatabase.GetAnimalDisplayNameById(animalDefId);
                if (afs.TryGetPen(penInstanceGuid, out AnimalPenState pen) &&
                    slotIndex >= 0 &&
                    slotIndex < pen.slots.Count &&
                    pen.slots[slotIndex] != null)
                {
                    UIManager.Instance?.ShowPrompt(
                        $"You petted {name}! {AnimalAffectionRules.FormatBondLabel(pen.slots[slotIndex].affection)}");
                }
                else
                {
                    UIManager.Instance?.ShowPrompt($"You petted {name}!");
                }
            }

            nextInteractOpensManagementPanel = true;
        }
    }
}
