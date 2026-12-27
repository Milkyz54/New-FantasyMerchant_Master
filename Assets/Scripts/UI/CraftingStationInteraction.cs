using FantasyMerchant.Map;
using UnityEngine;

namespace FantasyMerchant.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public class CraftingStationInteraction : MonoBehaviour
    {
        [SerializeField] private KeyCode interactKey = KeyCode.E;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private CraftingSetup craftingSetup;
        [SerializeField] private ZoneType requiredZone = ZoneType.City;

        private bool playerNearby;
        private MapZoneManager zoneManager;

        private void Awake()
        {
            zoneManager = MapZoneManager.Instance;
            if (craftingSetup == null)
            {
                craftingSetup = CraftingSetup.Instance;
            }
        }

        private void Update()
        {
            if (!playerNearby || !ShortcutKeys.Down(interactKey))
            {
                return;
            }

            zoneManager ??= MapZoneManager.Instance;
            if (zoneManager != null && zoneManager.CurrentZone != requiredZone)
            {
                return;
            }

            craftingSetup ??= CraftingSetup.Instance;
            craftingSetup?.ToggleCraftPanel();
            craftingSetup?.KeepNear(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other != null && other.CompareTag(playerTag))
            {
                playerNearby = false;
            }
        }
    }
}
