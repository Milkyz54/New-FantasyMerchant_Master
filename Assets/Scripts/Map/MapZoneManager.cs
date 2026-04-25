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
        public ZoneType CurrentZone { get; private set; } = ZoneType.Path;
        public event Action<ZoneType> OnPlayerEnterZone;
        public event Action<ZoneType> OnPlayerExitZone;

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
