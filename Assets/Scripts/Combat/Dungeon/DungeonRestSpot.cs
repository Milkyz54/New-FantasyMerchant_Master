using System.Collections;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public class DungeonRestSpot : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private float interactRadius = 1.5f;
        [SerializeField] private float restDurationSeconds = 3f;
        [SerializeField] private float restoreStaminaAmount = 30f;
        [SerializeField] private string restingMessage = "Taking a short rest... recovering stamina. Fire";
        [SerializeField] private string restoredMessage = "Rest complete! Stamina +30 Energy";
        [SerializeField] private string fullMessage = "Your stamina is already full! Power";

        private bool resting;

        private void Update()
        {
            if (resting || !FantasyMerchant.UI.ShortcutKeys.Down(interactKey))
            {
                return;
            }

            PlayerStats stats = PlayerStats.Instance;
            if (stats == null)
            {
                return;
            }

            float dist = Vector2.Distance(transform.position, stats.transform.position);
            if (dist > interactRadius)
            {
                return;
            }

            if (stats.CurrentStamina >= stats.MaxStamina)
            {
                UIManager.Instance?.ShowPrompt(fullMessage);
                return;
            }

            StartCoroutine(RestCoroutine(stats));
        }

        private IEnumerator RestCoroutine(PlayerStats stats)
        {
            resting = true;
            UIManager.Instance?.ShowPrompt(restingMessage);

            PlayerController controller = stats.GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.CanMove = false;
            }

            yield return new WaitForSeconds(restDurationSeconds);
            stats.RestoreStamina(restoreStaminaAmount);

            if (controller != null)
            {
                controller.CanMove = true;
            }

            UIManager.Instance?.ShowPrompt(restoredMessage);
            resting = false;
        }
    }
}
