using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    // One visit, one town. Only the ride home resumes the previous scene.
    public sealed partial class FarlightScene
    {
        private static Vector3 streetReturn;
        private static string originScene;
        private static bool flyIn, headingBack;
        private bool crossing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCrossing()
        {
            originScene = null;
            flyIn = headingBack = false;
        }

        private void Riverside()
        {
            if (crossing || !PlayerStats.Instance || clock.CurrentHour >= 23 || !Visit.AtMarket(world.Day)) return;
            crossing = true;
            originScene = SceneManager.GetActiveScene().name;
            streetReturn = PlayerStats.Instance.transform.position;
            flyIn = flying && elapsed >= 7f;
            ZoneSceneTeleport.LoadSceneWithSpawn(PlumTown.Scene, PlumMap.Landing - WorldBodies.HeroFeet);
        }

        internal static void ConnectRiver(PlumTown town)
        {
            SeaSpot.Put(town.transform, "ToMarket", PlumMap.Wagon, "Return home",
                3f, 32, () => !town.Telling, () => LeaveRiver(town));
            town.StartCoroutine(OpenTown(town));
            town.Boats.May = () => false; // the passing boats are scenery
        }

        internal static void RiverTalk(PlumTown town, TownFolk person)
        {
            int seller = System.Array.FindIndex(PlumFolk.All, p => p.Id == person.Id);
            if (seller >= 0 && seller < People.Length && current && current.town == town) current.Counter(seller);
            else SeaTalk.Caption("", Lines[Mathf.Abs(System.Array.FindIndex(PlumFolk.All, p => p.Id == person.Id)) % Lines.Length], 3.5f);
        }

        internal static void LeaveRiver(PlumTown town)
        {
            if (!town || town.Telling || SceneCurtain.Covers) return;
            headingBack = true;
            if (string.IsNullOrEmpty(originScene)) ZoneSceneTeleport.LoadSceneWithSpawn(CityNavContext.MainSceneName, Vector3.zero);
            else ZoneSceneTeleport.LoadSceneWithSpawn(originScene, streetReturn);
            originScene = null;
        }
    }
}
