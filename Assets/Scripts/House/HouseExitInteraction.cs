using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Walk into exit trigger and press <c>E</c> to leave the procedural house interior.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class HouseExitInteraction : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";

        private bool isPlayerNearby;
        private Transform playerTransform;

        private void Awake()
        {
            Collider2D c = GetComponent<Collider2D>();
            c.isTrigger = true;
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

            isPlayerNearby = true;
            playerTransform = other.transform;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => isPlayerNearby && HouseInteriorManager.Instance != null && HouseInteriorManager.Instance.IsInsideHouse,
                () => FantasyMerchant.Map.SceneCurtain.Drop(() => HouseInteriorManager.Instance?.ExitHouse()),
                priority: 54);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            isPlayerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null && (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
