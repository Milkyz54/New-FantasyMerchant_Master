using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    public class LoanSharkApeNpc : MonoBehaviour
    {
        [SerializeField] private string npcName = "Ape Loan Broker";
        [SerializeField] private string defaultLoanPlanId = "STARTER_LOAN";
        [SerializeField] private KeyCode interactKey = KeyCode.F;
        [SerializeField] private float interactionRange = 2.2f;
        [SerializeField] private CityFinanceSystem financeSystem;
        [SerializeField] private Transform playerTransform;

        private void Awake()
        {
            ResolveReferences();
        }

        private void Update()
        {
            ResolveReferences();
            if (financeSystem == null || playerTransform == null)
            {
                return;
            }

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            if (distance <= interactionRange)
            {
                UIManager.Instance?.ShowPrompt($"Press {interactKey} to talk with {npcName} (Loan)");
            }

            if (distance <= interactionRange && Input.GetKeyDown(interactKey))
            {
                bool ok = financeSystem.TryTakeLoanFromApeNpc(defaultLoanPlanId);
                UIManager.Instance?.ShowPrompt(ok
                    ? $"{npcName}: Loan approved ({defaultLoanPlanId})."
                    : $"{npcName}: Loan request denied.");
            }
        }

        private void ResolveReferences()
        {
            financeSystem ??= FindAnyObjectByType<CityFinanceSystem>();
            if (playerTransform == null)
            {
                PlayerController player = FindAnyObjectByType<PlayerController>();
                if (player != null)
                {
                    playerTransform = player.transform;
                }
            }
        }
    }
}
