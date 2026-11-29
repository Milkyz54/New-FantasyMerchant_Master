using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>ForestZone entrance — E returns to Main at saved position.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class ForestExitPortal : MonoBehaviour
    {
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private int interactPriority = 20;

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
                () =>
                {
                    if (playerNearby)
                    {
                        ExitToMain();
                    }
                },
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

        public static void ExitToMain()
        {
            Vector3 ret = ForestNavContext.MainReturnWorldPosition;
            ForestNavContext.Clear();

            // Hold the player in front of the Main gate for the first frames, the way the outbound
            // trip already does — otherwise a later bridge moves them and the return lands elsewhere.
            ZoneWarpReturnLateApplyBridge.Schedule(
                ForestNavContext.MainSceneName, ZoneReturnAnchorRules.ForestGateName, ret);
            ZoneSceneTeleport.LoadSceneWithReturn(ForestNavContext.MainSceneName, ret);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null &&
                   (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
