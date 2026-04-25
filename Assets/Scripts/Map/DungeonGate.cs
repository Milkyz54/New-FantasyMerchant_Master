using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    public class DungeonGate : MonoBehaviour
    {
        [SerializeField] private string dungeonSceneName = "Dungeon";
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private MapZoneManager zoneManager;

        private void Update()
        {
            if (zoneManager == null)
            {
                return;
            }

            if (zoneManager.CurrentZone == ZoneType.DungeonEntrance && Input.GetKeyDown(interactKey))
            {
                SceneManager.LoadScene(dungeonSceneName);
            }
        }
    }
}
