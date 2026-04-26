using UnityEngine;

namespace FantasyMerchant.Map
{
    [RequireComponent(typeof(Collider2D))]
    public class ZoneTrigger : MonoBehaviour
    {
        [SerializeField] private ZoneType zoneType = ZoneType.Path;
        [SerializeField] private MapZoneManager zoneManager;

        private void Awake()
        {
            zoneManager ??= FindAnyObjectByType<MapZoneManager>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            zoneManager?.PlayerEnteredZone(zoneType);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            zoneManager?.PlayerExitedZone(zoneType);
        }
    }
}
