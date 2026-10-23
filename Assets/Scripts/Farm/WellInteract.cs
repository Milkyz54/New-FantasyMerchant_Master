using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    [DisallowMultipleComponent]
    public class WellInteract : MonoBehaviour, IInteractable
    {
        private const string WellObjectName = "Well";
        private const string WateringCanItemId = "WateringCan";

        // InteractionManager picks highest priority first (then distance only for ties).
        // Keep this below FarmInteraction (20), barn entrance (6), and pen animal proxies (5)
        // so overlapping triggers near the default well position still prefer warehouse / AF001.
        [SerializeField] private int interactionPriority = 4;
        [SerializeField] private bool playerNearby;

        private static bool mainWellSceneHookRegistered;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RegisterWellForEachMainLoad()
        {
            if (!mainWellSceneHookRegistered)
            {
                SceneManager.sceneLoaded += OnSceneLoadedEnsureMainWell;
                mainWellSceneHookRegistered = true;
            }

            EnsureWellInMainIfNeeded();
        }

        private static void OnSceneLoadedEnsureMainWell(Scene scene, LoadSceneMode mode)
        {
            EnsureWellInMainIfNeeded();
        }

        private static void EnsureWellInMainIfNeeded()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!string.Equals(scene.name, "Main", System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            GameObject well = GameObject.Find(WellObjectName);
            if (well == null)
            {
                well = new GameObject(WellObjectName);
                well.transform.position = new Vector3(8f, 3f, 0f);
            }

            if (well.GetComponent<SpriteRenderer>() == null)
            {
                SpriteRenderer sr = well.AddComponent<SpriteRenderer>();
                Texture2D t = Texture2D.whiteTexture;

                // Pixels-per-unit is the texture width so the well renders one unit across. At the old
                // fixed 64 it was a 0.06-unit speck sitting inside a 1.2 interact trigger, which read as
                // "the hero cannot reach it" even when the [E] prompt was up.
                sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);
                sr.color = new Color(0.2f, 0.6f, 1f, 1f);
                sr.sortingOrder = 2;
            }

            if (well.GetComponent<BoxCollider2D>() == null)
            {
                BoxCollider2D box = well.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(1.2f, 1.2f);
            }

            Rigidbody2D rb = well.GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = well.AddComponent<Rigidbody2D>();
            }

            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;

            if (well.GetComponent<WellInteract>() == null)
            {
                well.AddComponent<WellInteract>();
            }
        }

        private void OnEnable()
        {
            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            TryRegisterIfPlayerAlreadyInside();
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

            RegisterAsInteractCandidate();
        }

        private void RegisterAsInteractCandidate()
        {
            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactionPriority);
            int charge = WateringCanChargeRuntime.CurrentCharge;
            UIManager.Instance?.ShowPrompt(
                $"Press E to refill watering can ({charge}/{WateringCanChargeRuntime.MaxCharge})");
        }

        private void TryRegisterIfPlayerAlreadyInside()
        {
            Collider2D wellCol = GetComponent<Collider2D>();
            if (wellCol == null)
            {
                return;
            }

            ContactFilter2D filter = new ContactFilter2D();
            filter.useTriggers = true;
            Collider2D[] hits = new Collider2D[8];
            int count = wellCol.Overlap(filter, hits);
            for (int i = 0; i < count; i++)
            {
                if (IsPlayer(hits[i]))
                {
                    RegisterAsInteractCandidate();
                    return;
                }
            }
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
            if (!WateringCanToolRules.HeroBagOwnsAnyWateringCan())
            {
                UIManager.Instance?.ShowPrompt("Need a Watering Can");
                return;
            }

            int added = WateringCanChargeRuntime.RefillMissingToMax();
            int after = WateringCanChargeRuntime.CurrentCharge;
            UIManager.Instance?.ShowPrompt(
                added <= 0
                    ? $"Watering can already full ({after}/{WateringCanChargeRuntime.MaxCharge})"
                    : $"Watering can refilled! (+{added} → {after}/{WateringCanChargeRuntime.MaxCharge})");
        }

        private bool CanInteract()
        {
            return playerNearby;
        }

        private static bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }
    }
}
