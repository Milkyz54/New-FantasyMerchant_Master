using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    // The weather roll belongs to the whole save, the light and entry belong only to the forest.
    public sealed class MintFalls : MonoBehaviour
    {
        private static DailyCycleSystem days;
        private TimeSystem clock;
        private SeaSpot door;
        private SpriteRenderer mist;
        private float retry;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded-=Enter;
            SceneManager.sceneLoaded+=Enter;
            Enter(SceneManager.GetActiveScene(),LoadSceneMode.Single);
        }

        private static void Enter(Scene scene,LoadSceneMode mode)
        {
            Listen();
            if(scene.name!="ForestZone") return;
            var root=new GameObject("MintFalls");
            SceneManager.MoveGameObjectToScene(root,scene);
            root.AddComponent<MintFalls>();
        }

        internal static void Listen()
        {
            var current=DailyCycleSystem.Instance;
            if (!current || current==days) return;
            if(days) days.OnDayAdvanced-=Morning;
            days=current;
            days.OnDayAdvanced+=Morning;
        }

        private static void Morning(int elapsed)
        {
            var save=SeaSaveBridge.Owner;
            if(!save) return;
            var book=DebtSaveBridge.Current(save);
            int roll=new System.Random(unchecked(SeaSaveBridge.Of(save).seed+elapsed*15485863)).Next(100);
            book.Mint.Dawn(elapsed+1,FungusWeatherDayTracker.PreviousDayEndWeather==WeatherType.HeavyRain,roll);
        }

        private bool Available()
        {
            var owner=SeaSaveBridge.Owner;
            return owner && clock && !SeaNow.Danger && !MineralRoom.Live &&
                DebtSaveBridge.Current(owner).Mint.Open(SeaSaveBridge.Day,clock.CurrentHour);
        }

        private void Update()
        {
            if(!door || !clock)
            {
                if(Time.unscaledTime<retry) return;
                retry=Time.unscaledTime+1f;
                Listen();
                if(!clock) clock=FindFirstObjectByType<TimeSystem>();
                if(!clock || door) return;
                var pond=GameObject.Find("WaterZone");
                if(!pond || pond.scene!=gameObject.scene) return;
                transform.position=pond.transform.position;
                door=SeaSpot.Put(transform,"BehindTheFalls",Vector2.left*1.4f,"The Old Mint",3f,17,Available,
                    ()=>MineralRoom.Visit(clock),1f);
                mist=gameObject.AddComponent<SpriteRenderer>();
                mist.sprite=MineralRoom.Plate("MintSpray");
                mist.sortingOrder=7;
            }
            mist.enabled=Available();
            mist.color=new Color(.45f,.88f,1f,.65f+.21f*Mathf.Sin(Time.time*3f));
        }
    }
}
