using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Story
{
    // Only the three lamp posts under the Amberlake night-market root participate.
    [DefaultExecutionOrder(890)]
    public sealed class LedgerLamp : MonoBehaviour
    {
        private SaveSystem save;
        private GameClock clock;
        private SpriteRenderer[] renderers;
        private Transform selected;
        private Color[] previous;
        private float next;
        private int last=-1;

        public static int Unlit(DebtJournal book,int day,int hour,int count)
        {
            if (book==null || day<1 || count<=0 || !book.HasPage(2) ||
                !NightMarketController.ShouldStreetLampsBeOn(hour) ||
                book.Final.Closed && book.Final.Result!=Settlement.Sign) return -1;
            return (hour<7 ? day-1 : day)%count;
        }

        private void OnDisable()
        {
            if (renderers!=null)
                for(int i=0;i<renderers.Length;i++) if(renderers[i]) renderers[i].color=previous[i];
            renderers=null;
            last=-1;
            selected=null;
            next=0;
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime>=next)
            {
                if(!save) save=FindFirstObjectByType<SaveSystem>();
                if(!clock) clock=FindFirstObjectByType<GameClock>();
                var cycle=DailyCycleSystem.Instance;
                int index=save && clock && cycle ?
                    Unlit(DebtSaveBridge.Current(save),cycle.TotalDaysElapsed+1,clock.Hour,transform.childCount) : -1;
                if(index!=last)
                {
                    OnDisable();
                    last=index;
                    if(index>=0)
                    {
                        selected=transform.GetChild(index);
                        renderers=selected.GetComponentsInChildren<SpriteRenderer>(true);
                        previous=System.Array.ConvertAll(renderers,r=>r.color);
                    }
                }
                next=Time.unscaledTime+.45f;
            }
            if(!selected) return;
            for(int i=0;i<renderers.Length;i++)
            {
                var r=renderers[i];
                if(r) r.color=r.sortingOrder==WorldGlow.Order?Color.clear:previous[i]*new Color(.33f,.38f,.52f,1);
            }
        }
    }
}
