using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class LoanSharkApeNpc : MonoBehaviour
    {
        [SerializeField] private string npcName = "Ape Loan Broker";
        [SerializeField] private string defaultLoanPlanId = "STARTER_LOAN";
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private float interactionRange = 6f;
        [SerializeField] private CityFinanceSystem financeSystem;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private bool interactionEnabled = true;
        [SerializeField, Min(0.05f)] private float interactionCooldownSeconds = 0.35f;
        [SerializeField, Min(0.1f)] private float promptIntervalSeconds = 0.5f;
        [SerializeField, Min(0f)] private float farMessageExtraRange = 2f;

        private float nextAllowedInteractTime;
        private float nextPromptTime;

        private void Awake()
        {
            TryResolveReferences();
        }

        private void Update()
        {
            if (!interactionEnabled)
            {
                return;
            }

            if (financeSystem == null || playerTransform == null)
            {
                TryResolveReferences();
            }

            if (financeSystem == null || playerTransform == null)
            {
                return;
            }

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance <= interactionRange)
            {
                if (Time.time >= nextPromptTime)
                {
                    ShowNpcMessage($"Press E or F to talk with {npcName} (Loan)");
                    nextPromptTime = Time.time + promptIntervalSeconds;
                }
            }

            bool pressedInteract =
                FantasyMerchant.UI.ShortcutKeys.Down(interactKey) ||
                FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.E) ||
                FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.F);

            if (!pressedInteract)
            {
                return;
            }

            if (Time.time < nextAllowedInteractTime)
            {
                return;
            }
            nextAllowedInteractTime = Time.time + interactionCooldownSeconds;

            if (distance > interactionRange)
            {
                if (distance <= interactionRange + farMessageExtraRange)
                {
                    ShowNpcMessage($"{npcName}: Too far away. Come closer.");
                }
                return;
            }

            if (UsesDelegatedPanelFlow())
            {
                return;
            }

            if (distance <= interactionRange)
            {
                bool ok = LoanSharkLoanRequestBridge.TryRequestLoan(
                    financeSystem,
                    defaultLoanPlanId,
                    out string result);
                ShowNpcMessage($"{npcName}: {result}");
            }
        }

        private bool UsesDelegatedPanelFlow()
        {
            if (GetComponent<LoanSharkApeCityInteractable>() != null
                || GetComponent<LoanSharkInteriorLoanInputBridge>() != null)
            {
                return true;
            }

            return GetComponentInParent<LoanSharkInteriorLoanInputBridge>(true) != null;
        }

        public void Initialize(CityFinanceSystem finance, Transform player)
        {
            financeSystem = finance;
            playerTransform = player;
        }

        private void TryResolveReferences()
        {
            if (financeSystem == null)
            {
                financeSystem = Object.FindFirstObjectByType<CityFinanceSystem>();
            }

            if (playerTransform == null)
            {
                if (PlayerStats.Instance != null)
                {
                    playerTransform = PlayerStats.Instance.transform;
                }
                else
                {
                    PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>();
                    playerTransform = stats != null ? stats.transform : null;
                }
            }
        }

        private void ShowNpcMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPrompt(message);
            }
        }

        public void SetInteractionEnabled(bool enabled)
        {
            interactionEnabled = enabled;
            if (!enabled)
            {
                UIManager.Instance?.ShowGlobalStatus("Loan system remains locked for this phase.");
            }
        }
    }
}
