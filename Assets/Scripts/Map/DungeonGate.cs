using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    public class DungeonGate : MonoBehaviour
    {
        // TEST-ONLY DEBUG: interaction trace logs for gate trigger troubleshooting.
        [SerializeField] private string dungeonSceneName = "Dungeon";
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private bool interactionEnabled = true;
        [SerializeField] private bool enforceRuntimePosition = true;
        [SerializeField] private Vector3 runtimePosition = new Vector3(15f, 0f, 0f);
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private GamePhase minimumPhaseToEnter = GamePhase.Phase1;
        private bool playerNearby;

        private void Awake()
        {
            zoneManager ??= MapZoneManager.Instance;
            if (enforceRuntimePosition)
            {
                transform.position = runtimePosition;
            }
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        public void Configure(MapZoneManager manager, string sceneName, GamePhase minPhase)
        {
            zoneManager = manager;
            if (!string.IsNullOrWhiteSpace(sceneName))
            {
                dungeonSceneName = sceneName;
            }

            minimumPhaseToEnter = minPhase;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!interactionEnabled)
            {
                return;
            }

            if (!IsPlayerCollider(other))
            {
                return;
            }

            Debug.Log("DungeonGate trigger entered");
            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(
                this,
                transform,
                CanInteract,
                Interact,
                priority: 10);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!interactionEnabled)
            {
                return;
            }

            if (!IsPlayerCollider(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        private bool CanInteract()
        {
            if (!interactionEnabled)
            {
                return false;
            }

            zoneManager ??= MapZoneManager.Instance;
            if (zoneManager == null || !playerNearby)
            {
                return false;
            }

            if (zoneManager.CurrentZone != ZoneType.DungeonEntrance)
            {
                return false;
            }

            return GamePhaseManager.Current >= minimumPhaseToEnter;
        }

        private void Interact()
        {
            if (!interactionEnabled)
            {
                return;
            }

            if (!CanInteract())
            {
                return;
            }

            Debug.Log("DungeonGate E pressed");
            string activeScene = SceneManager.GetActiveScene().name;
            Vector3 returnPos = transform.position;
            GameObject playerGo = GameObject.FindGameObjectWithTag(playerTag);
            if (playerGo != null)
            {
                returnPos = playerGo.transform.position;
            }

            returnPos.z = 0f;
            if (string.Equals(activeScene, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                DungeonNavContext.SetReturn(ForestNavContext.ForestSceneName, returnPos);
            }
            else if (string.Equals(activeScene, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                DungeonNavContext.SetReturn(CityNavContext.MainSceneName, returnPos);
            }
            else
            {
                DungeonNavContext.SetReturn(CityNavContext.MainSceneName, returnPos);
            }

            BuildingSystem.Instance?.CacheTransientFarmPlotsNow();
            // V9 FARM-TILE-PERSIST-1: Main is about to unload, which destroys every WorldFarmTile
            // GameObject with it. ZoneSceneTeleport stashes them first; this gate loads the scene
            // itself, so without this line tilled/planted ground is gone for good on the way back.
            WorldFarmTileZoneTransitionBridge.CaptureBeforeSceneLoadIfOnMain();
            // V9 DUN-VIT-1: every other zone portal loads through ZoneSceneTeleport, which snapshots
            // HP/STA first; this gate calls LoadScene directly, so without this line the Dungeon scene
            // starts on a fresh PlayerStats and the bars jump back to full on the way in.
            PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad();
            ZoneTransitionRuntimeGuard.ApplyGuards();
            SceneManager.LoadScene(dungeonSceneName);
        }

        private bool IsPlayerCollider(Collider2D other)
        {
            return other != null && (other.CompareTag(playerTag) || other.transform.CompareTag(playerTag));
        }
    }
}
