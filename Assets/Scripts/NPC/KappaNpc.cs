using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.Combat;
using FantasyMerchant.Core;

namespace FantasyMerchant.NPC
{
    [RequireComponent(typeof(Collider2D))]
    public class KappaNpc : MonoBehaviour, FantasyMerchant.UI.IInteractionHintNpcTitleProvider
    {
        /// <summary>On the talk prompt. The object keeps its name, "KappaNpcPlaceholder": other systems find it by that.</summary>
        public string HintNpcTitle => "Kappa";

        // TEST-ONLY DEBUG: temporary interaction tracing logs kept for troubleshooting.
        [Header("Interaction")]
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private bool requireWalkToNpc = true;
        [SerializeField] private Vector2 triggerSize = new Vector2(1.5f, 1.5f);

        [Header("Inventory")]
        [Tooltip("Must match CropData.csv harvest_item_id for Cucumber (Cucumber).")]
        [SerializeField] private string cucumberItemId = "Cucumber";
        [SerializeField, Min(0.1f)] private float dialogDurationSeconds = 3f;

        private bool _playerNearby;
        private bool _consumed;
        private Coroutine _dialogRoutine;
        private GameObject _dialogPanel;
        private const KeyCode FallbackInteractKey = KeyCode.E;
        private const KeyCode SecondaryInteractKey = KeyCode.F;

        private void Awake()
        {
            EnsureTriggerCollider();
        }

        private void OnEnable()
        {
            EnsureTriggerCollider();
            _playerNearby = false;
            _consumed = false;
            _dialogRoutine = null;
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);

            // The canvas may outlive the forest; what Kappa was saying must not.
            if (_dialogPanel != null)
            {
                Destroy(_dialogPanel);
            }
        }

        private void Update()
        {
            if (_consumed || _dialogRoutine != null)
            {
                return;
            }

            Transform playerTransform = ResolvePlayerTransform();
            if (playerTransform == null)
            {
                return;
            }

            float fallbackRadius = Mathf.Max(triggerSize.x, triggerSize.y) * 0.8f;
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            _playerNearby = dist <= Mathf.Max(0.5f, fallbackRadius);

            if (_playerNearby)
            {
                InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, priority: 100);
            }

            bool pressedInteract = FantasyMerchant.UI.ShortcutKeys.Down(FallbackInteractKey) || FantasyMerchant.UI.ShortcutKeys.Down(SecondaryInteractKey);
            if (_playerNearby && pressedInteract)
            {
                Debug.Log("Kappa E key received");
                Interact();
            }
        }

        private Transform ResolvePlayerTransform()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance.transform;
            }

            GameObject taggedPlayer = GameObject.FindWithTag(playerTag);
            return taggedPlayer != null ? taggedPlayer.transform : null;
        }

        private void Interact()
        {
            Debug.Log("Kappa E key received");
            if (!CanInteract())
            {
                return;
            }

            Debug.Log("E pressed near Kappa");
            _consumed = true;
            KappaSpawnSystem.Instance?.MarkMet();
            if (_dialogRoutine == null)
            {
                _dialogRoutine = StartCoroutine(InteractRoutine());
            }
        }

        private IEnumerator InteractRoutine()
        {
            yield return ShowDialog(DialogueCatalog.Instance.GetLine("kappa", DialogueCatalog.Stage.Stranger)
                + " I seek a cucumber.");

            // A harvested cucumber is in the hero's bag; looking only in the old store, Kappa turned away
            // everyone who had grown one.
            if (FantasyMerchant.Inventory.InventoryGateway.TryRemoveAnywhere(cucumberItemId, 1))
            {
                KappaBuffSystem.Instance?.ApplyKappaAtkBuff();
                yield return ShowDialog(DialogueCatalog.Instance.GetLine("kappa", DialogueCatalog.Stage.Friend)
                    + " You have my blessing, merchant.");
            }
            else
            {
                yield return ShowDialog("No cucumber? " + DialogueCatalog.Instance.GetLine("kappa", DialogueCatalog.Stage.CloseFriend));
            }

            // Disappear after interaction (spawn system will re-enable it later).
            gameObject.SetActive(false);
            _dialogRoutine = null;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            Debug.Log("Kappa trigger entered by: " + other.name);
            if (other.CompareTag(playerTag))
            {
                _playerNearby = true;
                Debug.Log("Player entered Kappa trigger");
                InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, priority: 100);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            if (other.CompareTag(playerTag))
            {
                _playerNearby = true;
                InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, priority: 100);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            if (other.CompareTag(playerTag))
            {
                _playerNearby = false;
                InteractionManager.Instance?.UnregisterCandidate(this);
            }
        }

        private bool CanInteract()
        {
            if (_consumed)
            {
                return false;
            }

            if (requireWalkToNpc && !_playerNearby)
            {
                return false;
            }

            return _playerNearby;
        }

        private void EnsureTriggerCollider()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = gameObject.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = triggerSize;
            Debug.Log("Kappa collider ready: " + col.size);
        }

        private IEnumerator ShowDialog(string message)
        {
            Debug.Log("Kappa ShowDialog called: " + message);
            UIManager.Instance?.ShowPrompt(message);

            GameObject canvas = FantasyMerchant.UI.KappaHudCanvasBridge.Resolve();
            GameObject panel = new GameObject("KappaDialogPanel");
            _dialogPanel = panel;
            panel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            // Above the tutorial box, which fills the bottom of the screen until the lessons are done.
            panelRect.anchorMin = new Vector2(0.5f, 0.36f);
            panelRect.anchorMax = new Vector2(0.5f, 0.36f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(620f, 80f);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.75f);
            panelImage.raycastTarget = false;

            GameObject textGo = new GameObject("KappaDialogText");
            textGo.transform.SetParent(panel.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(16f, 10f);
            textRect.offsetMax = new Vector2(-16f, -10f);

            Text text = textGo.AddComponent<Text>();
            text.text = message;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontSize = 24;
            text.raycastTarget = false;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Sounds.SpokenWords.Say(text, "Kappa");

            yield return new WaitForSeconds(dialogDurationSeconds);

            if (panel != null)
            {
                Destroy(panel);
            }
        }
    }
}

