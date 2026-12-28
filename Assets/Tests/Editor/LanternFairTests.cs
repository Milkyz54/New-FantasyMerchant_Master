using FantasyMerchant.Story;
using FantasyMerchant.Economy;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LanternFairTests
    {
        [TestCase(1,3)]
        [TestCase(2,4)]
        [TestCase(3,5)]
        public void MorningRosterSurvivesReopeningAndNoOneMissesSixNights(int tier,int stalls)
        {
            var fair=new LanternFair();
            var missed=new int[8];
            int last=0;
            for(int d=1;d<=365;d++)
            {
                fair.Morning(d,tier,false,true);
                int n=0;
                for(int i=0;i<8;i++)
                {
                    if(fair.Here(i)){ n++; missed[i]=0; }
                    else Assert.Less(++missed[i],6);
                }
                Assert.AreEqual(stalls,n);
                var json=JsonUtility.ToJson(fair);
                fair=JsonUtility.FromJson<LanternFair>(json);
                fair.Morning(d,3,false,true);
                Assert.AreEqual(json,JsonUtility.ToJson(fair));
                if(fair.Masked)
                {
                    if(last>0) Assert.GreaterOrEqual(d-last,4);
                    last=d;
                }
                Assert.Less(d-last,last==0?8:11);
            }
        }

        [Test]
        public void ClosedNightsDoNotTriggerAVisit()
        {
            foreach(int h in new[]{19,20,21,23,0,4}) Assert.True(LanternFair.Open(h,1,false));
            foreach(int h in new[]{5,18,24,-1}) Assert.False(LanternFair.Open(h,3,false));
            Assert.False(LanternFair.Open(21,0,false));
            Assert.False(LanternFair.Open(21,3,true));
            var f=new LanternFair();
            for(int d=1;d<=12;d++)
            {
                f.Morning(d,3,true,true);
                Assert.IsFalse(f.Masked);
                Assert.Zero(f.Lineup);
            }
        }

        [Test]
        public void RequestAssetsAndExpiry()
        {
            Assert.AreEqual(40,LanternFair.Requests.Length);
            foreach(var req in LanternFair.Requests)
            {
                Assert.True(ItemDatabase.TryGetItem(req.item,out _),req.item);
                Assert.True(WorldArt.Has("i_"+req.item),req.item);
            }
            var journal=DebtJournal.Start(1);
            var fair=journal.Fair;
            fair.Morning(1,1,false,false);
            int who=System.Array.FindIndex(LanternFair.Names,s=>fair.Here(System.Array.IndexOf(LanternFair.Names,s)));
            int id=fair.Request(who);
            Assert.True(fair.Take(who,1,id));
            for(int i=0;i<8;i++) Assert.False(fair.CanTake(i,1));
            var copy=journal.Copy().Fair;
            copy.Morning(6,1,false,false);
            Assert.True(copy.Complete(who,id));
            Assert.False(copy.Complete(who,id));
            Assert.AreEqual(5,copy.Trust(who));
            Assert.Zero(fair.Trust(who));
            for(int day=7;day<=12;day++)
            {
                fair.Morning(day,3,false,false);
                Assert.False(fair.Complete(who,id));
                Assert.False(fair.CanTake(who,3));
            }
            for(int d=13;d<=18;d++) fair.Morning(d,3,false,false);
            Assert.AreNotEqual(id,fair.Request(who));
        }

        [Test]
        public void EveryFourWitnessSubsetYieldsOneRepairSlip()
        {
            int combinations=0;
            for(int bits=0;bits<64;bits++)
            {
                var book=DebtJournal.Start(1);
                int n=0;
                for(int i=0;i<6;i++)
                {
                    if((bits&(1<<i))==0) continue;
                    Assert.False(book.Fair.Listen(i,1,book,11));
                    Assert.True(book.Fair.Listen(i,2,book,11));
                    Assert.False(book.Fair.Listen(i,2,book,11));
                    Assert.AreEqual(++n>=4,book.Has(DebtClue.Minute));
                }
                if(n!=4) continue;
                combinations++;
                book.Collect(DebtClue.Receipt,11);
                Assert.AreEqual(DebtAnswer.Solved,book.Answer(2,DebtClue.Minute,DebtClue.Receipt,3,11));
            }
            Assert.AreEqual(15,combinations);
        }

        [Test]
        public void ThreeSeparateNightsClosePageTwoOnce()
        {
            var book=DebtJournal.Start(1);
            book.RecordPage(1);
            int step=0;
            for(int day=12;day<48 && step<3;day++)
            {
                book.Fair.Morning(day,2,false,true);
                if(!book.Fair.Masked) continue;
                Assert.True(book.Fair.Offer(step,book));
                Assert.False(book.Fair.Offer((step+1)%3,book));
                Assert.True(book.Has(DebtClue.Note));
                book=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(book)).Copy();
                Assert.AreEqual(++step==3,book.HasPage(2));
            }
            Assert.True(book.Has(DebtClue.DueDate));
        }
    }
}
