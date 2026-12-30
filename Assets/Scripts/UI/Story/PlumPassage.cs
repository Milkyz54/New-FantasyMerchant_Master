using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    // The way from the wagon into the town and home again. Rooms and town share one admission, stock and clock.
    public sealed partial class FarlightScene
    {
        private static Vector3 streetReturn;
        private static string originScene;
        private bool crossing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCrossing()
        {
            originScene = null;
            homeward = firstSight = StreetForTests = false;
        }

        private void Riverside()
        {
            if (crossing || !PlayerStats.Instance || clock.CurrentHour >= 23 || !Visit.AtMarket(world.Day)) return;
            crossing = true;
            originScene = SceneManager.GetActiveScene().name;
            streetReturn = PlayerStats.Instance.transform.position;
            ZoneSceneTeleport.LoadSceneWithSpawn(PlumTown.Scene, PlumMap.Landing - WorldBodies.HeroFeet);
        }

        internal static void ConnectRiver(PlumTown town)
        {
            SeaSpot.Put(town.transform, "WagonHome", PlumMap.Wagon, "Return home",
                3f, 32, () => !town.Telling, () => LeaveRiver(town));
            Settle(town);
            town.Boats.May = () => false; // the passing boats are scenery
        }

        internal static void RiverTalk(PlumTown town, TownFolk person)
        {
            int seller = System.Array.IndexOf(People, PlumWords.Name(person.Id));
            if (seller >= 0) CallOn(town, seller);
            else SeaTalk.Caption("", Lines[Mathf.Abs(System.Array.FindIndex(PlumFolk.All, p => p.Id == person.Id)) % Lines.Length], 3.5f);
        }

        internal static void LeaveRiver(PlumTown town)
        {
            if (!town || town.Telling || SceneCurtain.Covers) return;
            homeward = Journal is { } book && book.Visit.AtMarket(SeaSaveBridge.Day);
            if (string.IsNullOrEmpty(originScene)) ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.MainSceneName, HomeDoor);
            else ZoneSceneTeleport.LoadSceneWithSpawn(originScene, streetReturn);
            originScene = null;
        }
    }
}
