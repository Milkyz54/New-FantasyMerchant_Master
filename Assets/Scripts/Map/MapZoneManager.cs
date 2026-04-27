using System;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    public enum ZoneType
    {
        Farm,
        City,
        DungeonEntrance,
        Path
    }

    public class MapZoneManager : MonoBehaviour
    {
        public static MapZoneManager Instance { get; private set; }

        public ZoneType CurrentZone { get; private set; } = ZoneType.Path;
        public event Action<ZoneType> OnPlayerEnterZone;
        public event Action<ZoneType> OnPlayerExitZone;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Initialize()
        {
            CurrentZone = ZoneType.Path;
        }

        public void PlayerEnteredZone(ZoneType zone)
        {
            CurrentZone = zone;
            OnPlayerEnterZone?.Invoke(zone);
            if (zone == ZoneType.DungeonEntrance)
            {
                UIManager.Instance?.ShowPrompt("Press E to enter Dungeon");
            }
        }

        public void PlayerExitedZone(ZoneType zone)
        {
            if (CurrentZone == zone)
            {
                CurrentZone = ZoneType.Path;
            }

            OnPlayerExitZone?.Invoke(zone);
        }
    }
}
