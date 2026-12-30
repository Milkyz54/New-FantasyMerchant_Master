using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    // The high street and the riverside share one admission, stock and clock.
    public sealed partial class FarlightScene
    {
        private static Vector3 streetReturn;
        private static string originScene;
        private static int waitingSeller = -1;
        private bool crossing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCrossing()
        {
            originScene = null;
            waitingSeller = -1;
        }

        private void Riverside()
        {
            if (crossing || !PlayerStats.Instance || clock.CurrentHour >= 23 || !Visit.AtMarket(world.Day)) return;
            crossing = true;
            originScene = SceneManager.GetActiveScene().name;
            streetReturn = PlayerStats.Instance.transform.position;
            waitingSeller = -1;
            ZoneSceneTeleport.LoadSceneWithSpawn(PlumTown.Scene, PlumMap.Landing - WorldBodies.HeroFeet);
        }

        internal static void ConnectRiver(PlumTown town)
        {
            SeaSpot.Put(town.transform, "ToMarket", PlumMap.Wagon, "Plumhollow  /  Farlight Market",
                3f, 32, () => !town.Telling, () => LeaveRiver(town, -1));
            town.Boats.May = () => false; // the passing boats are scenery
        }

        internal static void RiverTalk(PlumTown town, TownFolk person)
        {
            int seller = System.Array.IndexOf(People, PlumWords.Name(person.Id));
            if (seller >= 0) LeaveRiver(town, seller);
            else SeaTalk.Caption("", Lines[Mathf.Abs(System.Array.FindIndex(PlumFolk.All, p => p.Id == person.Id)) % Lines.Length], 3.5f);
        }

        internal static void LeaveRiver(PlumTown town, int seller)
        {
            if (!town || town.Telling || SceneCurtain.Covers) return;
            waitingSeller = seller;
            if (string.IsNullOrEmpty(originScene)) ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.MainSceneName, Vector3.zero);
            else ZoneSceneTeleport.LoadSceneWithSpawn(originScene, streetReturn);
            originScene = null;
        }
    }
}
