using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    public class DungeonGate : MonoBehaviour
    {
        [SerializeField] private string dungeonSceneName = "Dungeon";
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private MapZoneManager zoneManager;
        [SerializeField] private GamePhase minimumPhaseToEnter = GamePhase.Phase1;

        private void Awake()
        {
            zoneManager ??= MapZoneManager.Instance;
        }

        private void Update()
        {
            zoneManager ??= MapZoneManager.Instance;
            if (zoneManager == null)
            {
                return;
            }

            if (zoneManager.CurrentZone == ZoneType.DungeonEntrance && Input.GetKeyDown(interactKey))
            {
                if (GamePhaseManager.Current < minimumPhaseToEnter)
                {
                    return;
                }

                SceneManager.LoadScene(dungeonSceneName);
            }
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
    }
}
