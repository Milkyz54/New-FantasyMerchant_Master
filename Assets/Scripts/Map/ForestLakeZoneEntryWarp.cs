using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>ForestZone — E at lake trail gate loads <see cref="LakeNavContext.LakeSceneName"/> (§L8.2).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class ForestLakeZoneEntryWarp : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 9;
        [SerializeField] private Vector3 lakeSpawnPosition = new Vector3(0f, 2f, 0f);

        private bool playerNearby;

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
                EnterLake,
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

        private void EnterLake()
        {
            if (!playerNearby)
            {
                return;
            }

            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            Vector3 ret = playerGo != null ? playerGo.transform.position : transform.position;
            ret.z = 0f;
            LakeNavContext.SetEnteringFromForest(ret);
            ZoneWarpSpawnLateApplyBridge.Schedule(LakeNavContext.LakeSceneName, ZoneWarpSpawnKind.LakeFromForest);
            ZoneSceneTeleport.LoadSceneWithSpawn(
                LakeNavContext.LakeSceneName,
                ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.LakeFromForest));
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
