using System;
using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        /// <summary>Nested triggers of the same <see cref="ZoneType"/> (e.g. CityZone + CraftingStation both City) — exit inner must not clear outer.</summary>
        private readonly List<ZoneType> zoneStack = new List<ZoneType>(8);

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
            zoneStack.Clear();
            CurrentZone = ZoneType.Path;
        }

        public void PlayerEnteredZone(ZoneType zone)
        {
            zoneStack.Add(zone);
            CurrentZone = zone;
            OnPlayerEnterZone?.Invoke(zone);
            if (zone == ZoneType.DungeonEntrance
                && DungeonGateSceneRules.IsDungeonEntryAllowedInScene(SceneManager.GetActiveScene().name))
            {
                UIManager.Instance?.ShowPrompt("Press E to enter Dungeon");
            }
        }

        public void PlayerExitedZone(ZoneType zone)
        {
            for (int i = zoneStack.Count - 1; i >= 0; i--)
            {
                if (zoneStack[i] == zone)
                {
                    zoneStack.RemoveAt(i);
                    break;
                }
            }

            CurrentZone = zoneStack.Count > 0 ? zoneStack[zoneStack.Count - 1] : ZoneType.Path;
            OnPlayerExitZone?.Invoke(zone);
        }
    }
}
