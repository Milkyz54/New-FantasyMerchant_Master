using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    public class FarmInteraction : MonoBehaviour, IInteractable
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private FarmSystem farmSystem;
        [SerializeField] private FarmPanel farmPanel;
        [SerializeField] private CropData defaultCrop;
        [SerializeField] private FarmTile targetTile;
        [SerializeField, Min(0.25f)] private float interactDistance = 2.5f;
        [SerializeField] private int interactionPriority = 20;

        private Transform playerTransform;
        private bool playerInsideTrigger;

        private void OnEnable()
        {
            RegisterWithInteractionManager();
            Debug.Log("FarmInteraction registered with InteractionManager");
        }

        private void Start()
        {
            RegisterWithInteractionManager();
        }

        private void OnDisable()
        {
            if (InteractionManager.Instance != null)
            {
                InteractionManager.Instance.UnregisterCandidate(this);
            }
        }

        private void Update()
        {
            // InteractionManager is authoritative when available.
            if (InteractionManager.Instance != null)
            {
                return;
            }

            if (!FantasyMerchant.UI.ShortcutKeys.Down(interactKey) || !CanInteract())
            {
                return;
            }

            Interact();
        }

        public void Interact()
        {
            Debug.Log("FarmInteraction.Interact() called!");
            Debug.Log("farmPanel is: " + (farmPanel != null ? "assigned" : "NULL"));
            if (farmPanel == null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                if (canvas != null)
                {
                    farmPanel = canvas.GetComponentInChildren<FarmPanel>(true);
                }
            }

            if (farmPanel != null)
            {
                farmPanel.gameObject.SetActive(true);
                farmPanel.OpenPanel();
                WindowReach.Keep(this, farmPanel.gameObject);
                return;
            }

            FarmTile tile = targetTile;
            if (tile == null || farmSystem == null)
            {
                return;
            }

            if (tile.IsReady)
            {
                farmSystem.Harvest(tile);
                return;
            }

            if (tile.Crop == null)
            {
                if (defaultCrop != null)
                {
                    DailyCycleSystem cycle = UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(
                        UnityEngine.FindObjectsInactive.Include);
                    string display = ItemDatabase.GetItemDisplayName(defaultCrop.CropId);
                    if (SeasonalCropPlantingRules.TryGetDenialMessage(defaultCrop.CropId, cycle, display, out string denial))
                    {
                        UIManager.Instance?.ShowPrompt(denial);
                        return;
                    }

                    farmSystem.PlantCrop(tile, defaultCrop);
                }

                return;
            }

            farmSystem.WaterCrop(tile);
        }

        private bool CanInteract()
        {
            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                return false;
            }

            if (playerInsideTrigger)
            {
                return true;
            }

            return Vector3.Distance(player.position, transform.position) <= interactDistance;
        }

        private void RegisterWithInteractionManager()
        {
            if (InteractionManager.Instance == null)
            {
                return;
            }

            InteractionManager.Instance.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                interactionPriority);
        }

        private Transform ResolvePlayerTransform()
        {
            if (playerTransform != null)
            {
                return playerTransform;
            }

            GameObject player = GameObject.FindWithTag("Player");
            playerTransform = player != null ? player.transform : null;
            return playerTransform;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
            {
                playerInsideTrigger = true;
                FantasyMerchant.UI.UIManager.Instance?.ShowPrompt("Press E to open Warehouse");
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
            {
                playerInsideTrigger = false;
                FantasyMerchant.UI.UIManager.Instance?.ShowPrompt(string.Empty);
            }
        }
    }
}
