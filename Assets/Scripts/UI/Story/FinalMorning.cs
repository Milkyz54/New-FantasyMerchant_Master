using System;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.Story;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.UI
{
    public sealed partial class DebtOpening
    {
        // Same lookup as SaveLedgerWireBridge when the scene wallet was loaded inactive.
        internal LedgerSystem ClosingWallet=>LedgerSystem.Instance ? LedgerSystem.Instance :
            FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);

        internal bool LakeHour=>SceneManager.GetActiveScene().name==LakeNavContext.LakeSceneName && Hour==22 && !Danger;
        internal bool InkHour=>SceneManager.GetActiveScene().name==CityNavContext.MainSceneName && !Inside && !Danger && Hour>=17 && Hour<20;
        internal int ApeBalance
        {
            get
            {
                var finance=LoanSharkFinanceCanonicalResolveBridge.Resolve();
                return finance?finance.OutstandingLoanDebt:-1;
            }
        }

        private Transform lateShade;
        private Vector3 restingShade,trail;
        private float seekShade;

        private void ReleaseShade()
        {
            if(lateShade)lateShade.localPosition=restingShade;
            lateShade=null;
        }

        private void LateUpdate()
        {
            if(!save || Book.Final.Result!=Settlement.Sign)
            {
                if(lateShade)ReleaseShade();
                return;
            }
            if(!lateShade || !lateShade.gameObject.activeInHierarchy)
            {
                if(Time.unscaledTime<seekShade)return;
                seekShade=Time.unscaledTime+.65f;
                ReleaseShade();
                var hero=FantasyMerchant.House.HouseInteriorActivePlayerResolver.Resolve();
                if(!hero)return;
                var skin=hero.GetComponentInChildren<FantasyMerchant.World.WorldArtSkin>();
                if(!skin||!skin.Picture)return;
                lateShade=skin.Picture.transform.Find(FantasyMerchant.World.WorldShade.ChildName);
                if(!lateShade)return;
                restingShade=lateShade.localPosition;
                trail=lateShade.position;
            }
            Vector3 target=lateShade.parent.TransformPoint(restingShade);
            trail=Vector3.Lerp(trail,target,1-Mathf.Exp(-Time.deltaTime*10f));
            lateShade.position=target+Vector3.ClampMagnitude(trail-target,.34f);
        }

        private void FinalMorning(DebtJournal journal)
        {
            var f=journal.Final;
            if(!f.Closed && f.Scored<Day && CityScoreManager.Instance)
                f.Observe(Day,Mathf.FloorToInt(CityScoreManager.Instance.GetLastSentimentScore()));
            if(f.Result==Settlement.Pay || f.Result==Settlement.Town)journal.Third.SecondPot(Day);
            if(f.DawnPending(Day)&&Hour<17&&!Danger&&SceneManager.GetActiveScene().name==CityNavContext.MainSceneName &&
               !FindFirstObjectByType<DebtJournalPanel>())
            {
                var panel=DebtJournalPanel.Open(journal,null,this);
                if(panel)
                {
                    bool first=f.FirstDawn;
                    f.MarkDawn(Day);
                    if(first)panel.MorningScene();else panel.SeasonWindow();
                }
            }
            if(!f.Due(Day)||ErrorModalController.IsVisible)return;
            var wallet=ClosingWallet;
            if(!wallet)return;
            var before=JsonUtility.ToJson(f);
            bool saved=false;
            try
            {
                int due=f.Collect(Day,wallet.Gold);
                saved=due==0?Save():wallet.TrySaveTrade(due,Save);
            }
            finally { if(!saved) JsonUtility.FromJsonOverwrite(before,f); }
        }
    }

    public sealed partial class DebtJournalPanel
    {
        private static readonly System.Reflection.MethodInfo roadEnding=typeof(DebtJournal).GetMethod("ApplyRoadEnding");
        private bool SettleRoad(Settlement result)
        {
            // PlumRoad ships separately. Use its public API in builds with that content.
            if(roadEnding==null)
            {
                if(result==Settlement.Town)book.Visit.FestivalHearts();
                return true;
            }
            var ending=Enum.Parse(roadEnding.GetParameters()[0].ParameterType,result.ToString());
            return (bool)roadEnding.Invoke(book,new object[]{ending,world.Day});
        }
    }
}
