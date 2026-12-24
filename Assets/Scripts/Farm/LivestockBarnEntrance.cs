using FantasyMerchant.Core;
using FantasyMerchant.City;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>Trigger on a placed livestock pen (AF001) — press E to enter the Barn interior for that pen.</summary>
    [DisallowMultipleComponent]
    public class LivestockBarnEntrance : MonoBehaviour
    {
        [SerializeField] private string penInstanceGuid = string.Empty;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 6;

        private bool playerNearby;

        public void Configure(string instanceGuid)
        {
            penInstanceGuid = string.IsNullOrWhiteSpace(instanceGuid)
                ? string.Empty
                : instanceGuid.Trim();
        }

        public void SetInteractPriority(int priority)
        {
            interactPriority = priority;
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

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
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

        private bool CanInteract()
        {
            return playerNearby && !string.IsNullOrWhiteSpace(penInstanceGuid);
        }

        private void Interact()
        {
            if (!CanInteract())
            {
                return;
            }

            BuildingSystem.Instance?.CacheTransientFarmPlotsNow();
            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            Vector3 ret = playerGo != null ? playerGo.transform.position : Vector3.zero;
            ret.z = 0f;
            BarnNavContext.SetEntering(penInstanceGuid, ret);
            // V9 FARM-TILE-PERSIST-1: the same gap, one line over. Main unloads next and takes every
            // WorldFarmTile GameObject with it, so the tilled/planted ground has to be stashed here
            // too or walking into the barn silently wipes the whole vegetable patch.
            WorldFarmTileZoneTransitionBridge.CaptureBeforeSceneLoadIfOnMain();
            // V9 BARN-VIT-1: same gap DungeonGate had - this loads the scene itself instead of going
            // through ZoneSceneTeleport, so without the snapshot the Barn starts on a fresh
            // PlayerStats and the bars come back full.
            PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
            FantasyMerchant.Map.SceneCurtain.Drop(() => SceneManager.LoadScene(BarnNavContext.BarnSceneName));
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
