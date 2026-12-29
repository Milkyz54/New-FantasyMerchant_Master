using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening
    {
        private SpriteRenderer visitor,bat;
        private InteractionManager nightManager;
        private NightEventSystem moon;
        private int knocked,checkedDay;
        private bool moonChecked;
        private DebtJournal observedBook;
        internal bool AtDoor=>!InTown && !Danger && (AtSign || Inside);
        private void HideCount()
        {
            if(nightManager && visitor) nightManager.UnregisterCandidate(visitor.GetComponent<ValerianDoorMarker>());
            nightManager=null;
            if(visitor) visitor.gameObject.SetActive(false);
            if(bat) bat.gameObject.SetActive(false);
        }

        private void CountHours(DebtJournal journal)
        {
            bool away=!door || InTown || Danger || journal.Visit.AtMarket(Day);
            if(observedBook!=journal || checkedDay!=Day)
            {
                observedBook=journal;checkedDay=Day;moonChecked=false;knocked=0;
            }
            if(!moonChecked && Hour>=20) {moon=FindFirstObjectByType<NightEventSystem>();moonChecked=true;}
            var f=journal.Fourth;
            bool red=Hour>=20 && Hour<23 && moon && moon.IsBloodMoonActive;
            if(red && !f.SawMoon(Day) || !away && f.Date<Day)
            {
                var old=f.Copy();
                bool busy=journal.Third.Witch(Day)||journal.Third.Mermaid(Day)||journal.Wagon.ReservesEvening(Day,journal);
                if(f.Dawn(Day,busy,red,new System.Random(unchecked(104729*Day+83*journal.FirstWagonDay)).Next(100)) &&
                   f.Coming(Day) && !Save())
                {
                    JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(old),f);
                    return;
                }
            }
            if(away){HideCount();return;}
            bool night=f.Coming(Day)&&Hour>=20&&Hour<23;
            if(night && knocked!=Day){SoundHost.Noise("seal_knock");knocked=Day;}
            if(Inside || !(f.Coming(Day)&&Hour<23 || f.CanClaim(Day))){HideCount();return;}
            if(!visitor)
            {
                visitor=new GameObject("RedEnvelope").AddComponent<SpriteRenderer>();
                visitor.gameObject.AddComponent<ValerianDoorMarker>();
                visitor.transform.SetParent(transform);
                visitor.sortingOrder=WorldArt.Standing;
                bat=new GameObject("RibbonBat").AddComponent<SpriteRenderer>();
                bat.transform.SetParent(transform);
                bat.sortingOrder=WorldArt.Standing+1;
            }
            visitor.gameObject.SetActive(true);
            visitor.transform.position=door.transform.position+new Vector3(-1.6f,-.42f,0);
            visitor.sprite=WorldArt.Get(night?"sealCount":f.CanClaim(Day)?"sealDelivery":"sealMail");
            bat.gameObject.SetActive(night);
            if(night)
            {
                bat.sprite=WorldArt.Get("sealBat"+((int)(Time.time*5)%2));
                bat.transform.position=door.transform.position+new Vector3(2.7f*Mathf.Sin(Time.time),2.5f+.43f*Mathf.Cos(Time.time*2),0);
            }
            if(!nightManager && InteractionManager.Instance)
            {
                nightManager=InteractionManager.Instance;
                nightManager.RegisterCandidate(visitor.GetComponent<ValerianDoorMarker>(),visitor.transform,()=>Ready&&AtDoor&&visitor.gameObject.activeSelf,
                    ()=>{if(Ready&&AtDoor) DebtJournalPanel.Open(Book,null,this)?.CountMenu();},75,"E","Valerian");
            }
        }
    }
}
