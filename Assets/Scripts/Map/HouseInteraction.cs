using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    public class HouseInteraction : MonoBehaviour
    {
        [SerializeField] private SleepPanel sleepPanel;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField, Min(0.1f)] private float interactDistance = 1.5f;
        [SerializeField] private bool requireWalkToHouse = true;

        [SerializeField] private Transform playerTransform;

        public void Initialize(SleepPanel panel, Transform player)
        {
            sleepPanel = panel;
            playerTransform = player;
        }

        private void Update()
        {
            if (!Input.GetKeyDown(interactKey) || sleepPanel == null)
            {
                return;
            }

            playerTransform ??= ResolvePlayerTransform();
            if (requireWalkToHouse && !IsPlayerInRange())
            {
                return;
            }

            sleepPanel.Show();
        }

        private bool IsPlayerInRange()
        {
            if (playerTransform == null)
            {
                return false;
            }

            return Vector3.Distance(playerTransform.position, transform.position) <= interactDistance;
        }

        private Transform ResolvePlayerTransform()
        {
            GameObject player = GameObject.FindWithTag(playerTag);
            return player != null ? player.transform : null;
        }
    }
}
