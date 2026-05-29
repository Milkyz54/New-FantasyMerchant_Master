using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>ออกจากร้าน Noland กลับ LakeZone (§L10.1).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LakeNolandShopExitPortal : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 25;

        private bool playerNearby;

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = true;
            }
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

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                () => playerNearby,
                ExitToLake,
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

        public static void ExitToLake()
        {
            if (!LakeShopNavContext.IsFromLake)
            {
                return;
            }

            Vector3 ret = LakeShopNavContext.LakeReturnWorldPosition;
            LakeShopNavContext.Clear();
            ZoneSceneTeleport.LoadSceneWithReturn(LakeNavContext.LakeSceneName, ret);
        }

        private bool IsPlayer(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
