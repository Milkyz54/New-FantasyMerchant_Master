using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>Exit trigger inside Barn — E returns to Main and restores player at saved position.</summary>
    [DisallowMultipleComponent]
    public class BarnExitPortal : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 20;

        private static Vector3 s_pendingReturnWorld;
        private static bool s_hasPendingReturn;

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

        private void Interact()
        {
            ExitBarnToMain();
        }

        /// <summary>Leave Barn and return the player to Main (same as walking through the exit door).</summary>
        public static void ExitBarnToMain()
        {
            s_pendingReturnWorld = BarnNavContext.MainReturnWorldPosition;
            s_pendingReturnWorld.z = 0f;
            s_hasPendingReturn = true;
            BarnNavContext.Clear();
            SceneManager.sceneLoaded -= TeleportPlayerOnceInMain;
            SceneManager.sceneLoaded += TeleportPlayerOnceInMain;
            // V9 BARN-VIT-1: snapshot while the Barn's player is still alive, or Main comes up on a
            // fresh PlayerStats and whatever the barn cost the player is given back.
            PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
            FantasyMerchant.Map.SceneCurtain.Drop(() => SceneManager.LoadScene(BarnNavContext.MainSceneName));
        }

        private static void TeleportPlayerOnceInMain(Scene scene, LoadSceneMode mode)
        {
            if (!string.Equals(scene.name, BarnNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            SceneManager.sceneLoaded -= TeleportPlayerOnceInMain;
            if (!s_hasPendingReturn)
            {
                return;
            }

            s_hasPendingReturn = false;
            GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
            if (playerGo == null)
            {
                return;
            }

            Rigidbody2D rb = playerGo.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.position = s_pendingReturnWorld;
            }
            else
            {
                playerGo.transform.position = s_pendingReturnWorld;
            }

            // They stood here when they went in, so nothing that seems to be in the way now sends them elsewhere.
            PlayerPositionMovementClampSafeSyncBridge.Sync(playerGo, s_pendingReturnWorld);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
