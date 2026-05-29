using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>LakeZone — E กลับ ForestZone หน้า <c>LakeZoneGate</c> (§L8.3).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LakeForestExitWarp : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 10;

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
                TryExitToForest,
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

        public static void ExitToForest()
        {
            LakeNavContext.Clear();
            ZoneWarpSpawnLateApplyBridge.Schedule(ForestNavContext.ForestSceneName, ZoneWarpSpawnKind.ForestFromLake);
            ZoneSceneTeleport.LoadSceneWithSpawn(
                ForestNavContext.ForestSceneName,
                ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.ForestFromLake));
        }

        private void TryExitToForest()
        {
            if (!playerNearby)
            {
                return;
            }

            ExitToForest();
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
