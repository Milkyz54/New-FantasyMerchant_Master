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
            zoneManager ??= MapZoneManager.Instance;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            zoneManager ??= MapZoneManager.Instance;
            if (!other.CompareTag("Player"))
            {
                return;
            }

            zoneManager?.PlayerEnteredZone(zoneType);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            zoneManager ??= MapZoneManager.Instance;
            if (!other.CompareTag("Player"))
            {
                return;
            }

            zoneManager?.PlayerExitedZone(zoneType);
        }

        public void Configure(ZoneType type, MapZoneManager manager)
        {
            zoneType = type;
            zoneManager = manager;
        }
    }
}
