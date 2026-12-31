using System.Collections;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using FantasyMerchant.Environment;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening
    {
        internal static DebtOpening AtQuay(PlumTown town)
        {
            // Supply the existing journal and transaction context without the home HUD.
            var host=town.gameObject.AddComponent<DebtOpening>();
            host.enabled=false;
            host.save=FindFirstObjectByType<SaveSystem>();
            host.cycle=DailyCycleSystem.Instance;
            host.clock=FindFirstObjectByType<TimeSystem>();
            return host;
        }
    }

    public sealed partial class FarlightScene
    {
        private PlumTown town;

        private static IEnumerator OpenTown(PlumTown town)
        {
            while(!DailyCycleSystem.Instance || !FindFirstObjectByType<TimeSystem>() ||
                !FindFirstObjectByType<SaveSystem>() || SceneCurtain.Covers) yield return null;
            var host=DebtOpening.AtQuay(town);
            if(host.Book.Visit.AtMarket(host.Day)) StartVisit(host,false);
        }

        private void BeginTown()
        {
            transform.Find("Night").gameObject.SetActive(false);
            foreach(Transform child in stage) child.gameObject.SetActive(false);
            BridgeMeeting();
            SeaSpot.Put(town.transform,"Records",new Vector2(18.8f,23f),"Records",2.3f,30,
                ()=>!town.Telling,()=>Counter(Study));
            SeaSpot.Put(town.transform,"LastLamp",PlumMap.Last,"Last lantern",3f,32,
                ()=>!town.Telling && Road.Available(book,PlumBeat.Lantern),()=>InspectRoad(PlumBeat.Lantern));
            int home=0;
            foreach(var house in PlumMap.Houses)
            {
                if(!house.Art.StartsWith("h_home") && !house.Art.StartsWith("h_river") && house.Art!="h_mansion") continue;
                int id=HomeId(home++);
                SeaSpot.Put(town.transform,house.Art+"Door",house.At+Vector2.down+(house.Art=="h_mansion"?Vector2.right*2.5f:Vector2.zero),"Residence",2f,30,
                    ()=>!town.Telling,()=>Counter(id));
            }
            if(flyIn) { flyIn=false; Launch(false); }
            else Land();
        }

        private void Counter(int id)
        {
            if(held) return;
            Sounds.SoundHost.Noise(Cues[id<7?id:7],.48f);
            if(id!=7)
            {
                room=id;
                inside=new Vector2(240,209);
                Explore();
            }
            if(id<=7) Talk(id);
        }

        private void Outside()
        {
            room=-1;
            ClearView();
            ResetPage();
            RoadActions();
            held=false;
            MenuPause.Release();
        }

        internal static void AcrossTown(PlumTown place)
        {
            if(!current || current.town!=place || current.Road.Open(current.world.Day)) return;
            if(current.Road.Available(current.book,PlumBeat.Tea)) current.Tea();
            else current.StartCoroutine(current.ThreeSteps());
        }
    }
}
