using FantasyMerchant.House;
using FantasyMerchant.UI;
using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    public class HouseInteraction : MonoBehaviour
    {
        [SerializeField] private SleepPanel sleepPanel;
        [SerializeField] private string playerTag = "Player";
        [SerializeField, Min(0.1f)] private float interactDistance = 1.5f;
        [SerializeField] private bool requireWalkToHouse = true;

        [SerializeField] private Transform playerTransform;
        private bool isPlayerNearby;

        public void Initialize(SleepPanel panel, Transform player)
        {
            sleepPanel = panel;
            playerTransform = player;
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            isPlayerNearby = true;
            playerTransform = other.transform;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                priority: 50);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            isPlayerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanInteract()
        {
            if (sleepPanel == null)
            {
                return false;
            }

            playerTransform ??= ResolvePlayerTransform();
            bool near = isPlayerNearby || IsPlayerInRange();
            if (requireWalkToHouse && !near)
            {
                return false;
            }

            return near;
        }

        private void Interact()
        {
            if (!CanInteract())
            {
                return;
            }

            if (HouseInteriorManager.Instance == null)
            {
                sleepPanel.Show();
                return;
            }

            SceneCurtain.Drop(() =>
            {
                if (this && (HouseInteriorManager.Instance == null || !HouseInteriorManager.Instance.TryEnterHouseFromDoor(transform.position)))
                {
                    sleepPanel.Show();
                }
            });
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

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null && (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
