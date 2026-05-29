using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>On Main — warp to ForestZone trail entrance.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class ForestZoneWarp : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 8;
        [SerializeField] private Vector3 forestSpawnPosition = new Vector3(-12f, 0f, 0f);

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
                EnterForest,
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

        private void EnterForest()
        {
            if (!playerNearby)
            {
                return;
            }

            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            Vector3 ret = playerGo != null ? playerGo.transform.position : transform.position;
            ret.z = 0f;
            ForestNavContext.SetEntering(ret);
            Vector3 spawn = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.ForestFromMain);
            ZoneWarpSpawnLateApplyBridge.Schedule(ForestNavContext.ForestSceneName, ZoneWarpSpawnKind.ForestFromMain);
            ZoneSceneTeleport.LoadSceneWithSpawn(ForestNavContext.ForestSceneName, spawn);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
