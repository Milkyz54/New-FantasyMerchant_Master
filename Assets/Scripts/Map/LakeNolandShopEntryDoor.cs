using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>LakeZone — E ที่ร้านอุปกรณ์ตกปลา → เข้า interior + เจอ Noland (§L10.1).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LakeNolandShopEntryDoor : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 55;

        private bool playerNearby;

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
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby,
                EnterShopInterior,
                interactPriority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private void EnterShopInterior()
        {
            if (!playerNearby || !ShopHoursBoard.Admits(gameObject))
            {
                return;
            }

            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            Vector3 ret = playerGo != null ? playerGo.transform.position : transform.position;
            ret.z = 0f;
            LakeShopNavContext.SetEnteringFromLake(ret);
            ZoneSceneTeleport.LoadSceneWithSpawn(
                LakeShopNavContext.NolandInteriorSceneName,
                LakeNolandShopInteriorRules.PlayerSpawnPosition);
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
