using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>On Main — warp to CityIndoor commerce hub (E to interact).</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class CommerceHubWarp : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 8;
        [SerializeField] private Vector3 citySpawnPosition = new Vector3(0f, 0f, 0f);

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
                EnterCity,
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

        private void EnterCity()
        {
            if (!playerNearby)
            {
                return;
            }

            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            Vector3 ret = playerGo != null ? playerGo.transform.position : transform.position;
            ret.z = 0f;
            CityNavContext.SetEntering(ret);
            Vector3 spawn = ZoneWarpSpawnPositionResolver.Resolve(ZoneWarpSpawnKind.CityFromMain);
            ZoneWarpSpawnLateApplyBridge.Schedule(CityNavContext.CityIndoorSceneName, ZoneWarpSpawnKind.CityFromMain);
            ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.CityIndoorSceneName, spawn);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
