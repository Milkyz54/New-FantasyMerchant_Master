using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.UI;
using static FantasyMerchant.UI.PixelUi;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening
    {
        private GameObject visitorTrace;

        private void HouseTrace(DebtJournal journal)
        {
            if(!Inside || !journal.HasPage(3) || journal.Final.Closed)
            {
                ClearTrace();
                return;
            }
            if(!HouseInteriorManager.Instance.TryGetInteriorSpawnWorldPosition(out var arrival)) return;
            if(!visitorTrace)
            {
                visitorTrace=new GameObject("GuestTeaTrace");
                visitorTrace.transform.SetParent(transform,false);
                var mark=visitorTrace.AddComponent<SpriteRenderer>();
                mark.sprite=MineralRoom.Plate("DebtVisitor");
                mark.sortingOrder=3;
                SoundHost.Noise("paper",.28f,.76f);
            }
            visitorTrace.transform.position=arrival+new Vector3(.15f,.65f,0f);
        }

        private void ClearTrace()
        {
            if(visitorTrace) Destroy(visitorTrace);
            visitorTrace=null;
        }
    }

    public sealed partial class DebtJournalPanel
    {
        // A clue only. Nothing ever writes back to the simulation or the HUD.
        public static string WatchReading(int hour,int minute)
        {
            int shown=(hour*60+minute+1439)%1440;
            return $"{shown/60:00}:{shown%60:00}";
        }

        private void Watch(Transform paper)
        {
            if(!world) return;
            var time=FindFirstObjectByType<GameClock>(FindObjectsInactive.Include);
            int minute=time && time.Hour==world.Hour ? time.Minute : 0;
            At(Icon(paper,"Watch",MineralRoom.Plate("DebtWatch")),887,42,72,72);
            At(Label(paper,"LostMinute",WatchReading(world.Hour,minute),32,Ink,TextAnchor.MiddleCenter),966,46,150,75);
        }
    }
}
