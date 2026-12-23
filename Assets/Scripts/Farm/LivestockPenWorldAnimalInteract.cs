using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// AF001 overworld animal proxy: E alternates pet (prompt only) then immediate feed with no UI panel.
    /// Barn interior continues to use <see cref="AnimalNpc"/> + barn UI.
    /// </summary>
    [DisallowMultipleComponent]
    public class LivestockPenWorldAnimalInteract : MonoBehaviour
    {
        [SerializeField] private string penInstanceGuid = string.Empty;
        [SerializeField] private int slotIndex;
        [SerializeField] private string animalDefId = string.Empty;

        public string AnimalDefId => animalDefId;
        [SerializeField] private int interactPriority = 12;

        public string PenInstanceGuid => penInstanceGuid;
        public int SlotIndex => slotIndex;

        /// <summary>When false, next E performs pet; when true, next E attempts feed.</summary>
        private bool nextInteractIsFeed;

        private bool playerNearby;

        public void Configure(string penGuid, int slot, string defId)
        {
            string pen = string.IsNullOrWhiteSpace(penGuid) ? string.Empty : penGuid.Trim();
            string animal = string.IsNullOrWhiteSpace(defId) ? string.Empty : defId.Trim();
            // The pen comes by several times a second; only another animal starts again with being stroked.
            if (pen != penInstanceGuid || slot != slotIndex || animal != animalDefId)
            {
                nextInteractIsFeed = false;
            }

            penInstanceGuid = pen;
            slotIndex = slot;
            animalDefId = animal;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = ColorForAnimalId(animalDefId);
            }
        }

        private static Color ColorForAnimalId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new Color(0.6f, 0.6f, 0.6f);
            }

            string lower = id.ToLowerInvariant();
            // Canonical ids in this project:
            // Cow=AN-NEW01, Pig=AN-NEW02, Chicken=AN002, Bee=AN001
            if (lower.Contains("cow") || lower.Contains("an-new01"))
            {
                return new Color(0.55f, 0.36f, 0.22f);
            }

            if (lower.Contains("chicken") || lower.Contains("hen") || lower == "an002")
            {
                // Brighter yellow so it won't blend into blue background.
                return new Color(1f, 0.95f, 0.05f);
            }

            if (lower.Contains("pig") || lower.Contains("an-new02"))
            {
                return new Color(0.98f, 0.62f, 0.76f);
            }

            if (lower.Contains("bee") || lower == "an001")
            {
                return new Color(1f, 0.55f, 0.05f);
            }

            int h = Animator.StringToHash(lower);
            float hue = (h & 0xFFFF) / 65535f;
            float s = 0.55f + ((h >> 3) & 0xFF) / 255f * 0.35f;
            float v = 0.5f + ((h >> 11) & 0xFF) / 255f * 0.45f;
            return Color.HSVToRGB(Mathf.Repeat(hue, 1f), Mathf.Clamp01(s), Mathf.Clamp01(v));
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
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
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private static bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }

        private bool CanInteract()
        {
            return playerNearby;
        }

        private void Interact()
        {
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null)
            {
                return;
            }

            if (!nextInteractIsFeed)
            {
                if (afs.TryPetSlot(penInstanceGuid, slotIndex))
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

                nextInteractIsFeed = true;
                return;
            }

            if (AnimalFeedAction.TryActiveFeed(penInstanceGuid, slotIndex, animalDefId, out _))
            {
                nextInteractIsFeed = false;
            }
            else
            {
                nextInteractIsFeed = false;
            }
        }
    }
}
