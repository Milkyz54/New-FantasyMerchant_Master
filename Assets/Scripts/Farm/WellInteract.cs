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

        [SerializeField] private int interactionPriority = 9;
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
                sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 64f);
                sr.color = new Color(0.2f, 0.6f, 1f, 1f);
                sr.sortingOrder = 2;
            }

            if (well.GetComponent<BoxCollider2D>() == null)
            {
                BoxCollider2D box = well.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(1.2f, 1.2f);
            }

            if (well.GetComponent<WellInteract>() == null)
            {
                well.AddComponent<WellInteract>();
            }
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
                interactionPriority);
            UIManager.Instance?.ShowPrompt("Press E to refill watering can");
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
            InventorySystem inv = InventorySystem.Instance ?? Object.FindFirstObjectByType<InventorySystem>();
            if (inv == null || inv.GetCount(WateringCanItemId) < 1)
            {
                UIManager.Instance?.ShowPrompt("Need a Watering Can");
                return;
            }

            WateringCanChargeRuntime.RefillToMax();
            UIManager.Instance?.ShowPrompt("Watering can refilled! (5/5)");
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
