using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening
    {
        private GameObject guest;
        private InteractionManager guestManager;
        private int guestDay,guestHour=-1;
        private bool lakeGuest;
        private float chime;
        private int retryDay;
        internal static WorldFarmTile[] Plants()=>FindObjectsByType<WorldFarmTile>(FindObjectsSortMode.None)
            .Where(t=>WorldFarmTileRules.HasCrop(t.State)).OrderByDescending(t=>t.transform.position.y)
            .ThenBy(t=>t.transform.position.x).ToArray();

        private void ThirdMorning(DebtJournal journal)
        {
            if(Day<6 || journal.Third.Day>=Day || retryDay==Day && ErrorModalController.IsVisible) return;
            journal.Wagon.ObserveMorning(Day,journal);
            var plots=Plants();
            bool healthy=plots.Length>=12 && plots.All(t=>!t.BuildSnapshot().isWilted) &&
                plots.Select(t=>t.PlantedCropId).Distinct().Count()>=3;
            DailyCycleEnvironmentSnapshot.GetForDailyCycle(cycle,out _,out var weather);
            var rng=new System.Random(unchecked(15485863*Day+7919*journal.FirstWagonDay));
            string prior=JsonUtility.ToJson(journal.Third);
            if(journal.Third.Dawn(Day,healthy,weather,journal.Wagon.ReservesEvening(Day,journal),rng.Next(100),rng.Next(100)) && !Save())
            {
                JsonUtility.FromJsonOverwrite(prior,journal.Third);
                retryDay=Day;
            }
        }

        private void HideGuest()
        {
            if(guestManager && guest) guestManager.UnregisterCandidate(guest.GetComponent<ThirdVisitor>());
            guestManager=null;
            if(guest){ guest.SetActive(false); Destroy(guest); }
            guest=null;
            guestHour=-1;
        }

        internal bool NearGuest(bool water)
        {
            if(!guest || lakeGuest!=water || Inside || Danger || InTown || guestDay!=Day ||
                (water ? Hour<19 || Hour>=23 || !Book.Third.Mermaid(Day) : Hour<17 || Hour>=20 || !Book.Third.Witch(Day))) return false;
            var hero=HouseInteriorActivePlayerResolver.Resolve();
            return hero && Vector2.Distance(hero.transform.position,guest.transform.position)<2.35f;
        }

        private void GuestHours(DebtJournal journal)
        {
            bool water=journal.Third.Mermaid(Day);
            bool witch=journal.Third.Witch(Day);
            bool crow=witch && Hour<17;
            if(Inside || Danger || InTown || !(witch && Hour<20 || water && Hour>=19 && Hour<23))
            {
                if(guest) HideGuest();
                return;
            }
            if(!guest && water && Time.unscaledTime<chime) return;
            if(guestDay!=Day || guestHour!=Hour || lakeGuest!=water)
            {
                HideGuest();
                guestHour=Hour;
                guestDay=Day;
                lakeGuest=water;
                Vector3 pos;
                if(water)
                {
                    var root=GameObject.Find(LakeZoneContentLayoutRules.BridgeRootName);
                    if(!root) { guestHour=-1; chime=Time.unscaledTime+1; return; }
                    pos=ThirdVisitor.LakePosition(root.transform);
                }
                else
                {
                    var plots=Plants();
                    if(plots.Length==0 && !door) return;
                    pos=(plots.Length>0?plots[0].transform.position:door.transform.position)+Vector3.left*.84f;
                }
                guest=new GameObject(crow?"Crow":water?"LakeSinger":"Isolde");
                guest.transform.SetParent(transform);
                guest.transform.position=pos;
                var view=guest.AddComponent<ThirdVisitor>();
                view.StartArt(crow,water);
            }
            if(!guest || crow) return;
            if(!guestManager && InteractionManager.Instance)
            {
                guestManager=InteractionManager.Instance;
                guestManager.RegisterCandidate(guest.GetComponent<ThirdVisitor>(),guest.transform,
                    ()=>Ready && NearGuest(water),()=>
                    {
                        if(!Ready || !NearGuest(water)) return;
                        var panel=DebtJournalPanel.Open(Book,null,this);
                        if(panel) panel.Guest(water);
                    },76,"E",water?(journal.Third.Points>=3?"Nerissa":"???"):"Isolde");
            }
            if(Time.unscaledTime>=chime)
            {
                chime=Time.unscaledTime+5f;
                var hero=HouseInteriorActivePlayerResolver.Resolve();
                if(hero) SoundHost.Noise(water?"debt_water":"debt_pot",
                    .62f*Mathf.Clamp01(1f-Vector2.Distance(hero.transform.position,guest.transform.position)/11f));
            }
        }
    }
}
