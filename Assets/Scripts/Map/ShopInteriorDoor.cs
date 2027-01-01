using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>On CityIndoor — E enters a shop interior scene and stores return position.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class ShopInteriorDoor : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "ShopInterior_Seed";
        [SerializeField] private Vector3 interiorSpawnPosition = Vector3.zero;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = CityIndoorShopInteractPriorityRules.ShopInteriorDoorPriority;

        private bool playerNearby;

        public string TargetSceneName => targetSceneName;

        public void Configure(string sceneName, Vector3 spawnPosition)
        {
            if (!string.IsNullOrWhiteSpace(sceneName))
            {
                targetSceneName = sceneName.Trim();
            }

            interiorSpawnPosition = spawnPosition;
            interiorSpawnPosition.z = 0f;
        }

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void Start() => ShopHoursBoard.Hang(gameObject);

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

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby,
                EnterShop,
                interactPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void EnterShop()
        {
            if (!playerNearby || string.IsNullOrWhiteSpace(targetSceneName) || !ShopHoursBoard.Admits(gameObject))
            {
                return;
            }

            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            Vector3 ret = playerGo != null ? playerGo.transform.position : transform.position;
            ret.z = 0f;
            LakeShopNavContext.Clear();     // whoever was carried home out of the shop at the lake comes from the street now
            ShopNavContext.SetEntering(ret);
            ZoneSceneTeleport.LoadSceneWithSpawn(targetSceneName, interiorSpawnPosition);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
