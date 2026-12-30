using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class FinalAccountTests
    {
        private static readonly string[] Four={"niko","marisa","set","astra"};
        static DebtJournal Setup(int flags)
        {
            var b=DebtJournal.Start(1);
            for(int i=1;i<=4;i++)Assert.True(b.RecordPage(i));
            JsonUtility.FromJsonOverwrite("{\"solved\":"+((flags&3)<<4)+"}",b);
            for(int i=71;i<=75;i++)b.Final.Observe(i,80);
            Assert.True(b.Final.Mix(b));
            return b;
        }
        [Test]
        public void TwelveEndings([Values(Settlement.Pay,Settlement.Town,Settlement.Sign)] Settlement path,[NUnit.Framework.Range(0,3)]int flags)
        {
            var b=Setup(flags);
            var saved=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(b)).Copy();
            int cost=-FinalAccount.Delta(path);
            if(cost>0)Assert.False(saved.Final.Decide(saved,75,2,0,cost-1,path,Four));
            Assert.False(saved.Final.Decide(saved,75,2,1,25000,path,Four));
            Assert.False(saved.Final.Decide(saved,75,1,0,25000,path,Four));
            Assert.False(saved.Final.Decide(saved,75,2,0,25000,Settlement.Town,new[]{"a","b","c","a"}));
            Assert.True(saved.Final.Ink);
            Assert.True(saved.Final.Decide(saved,75,2,0,25000,path,Four));
            b=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(saved)).Copy();
            Assert.True(b.HasPage(5));Assert.False(b.Final.Ink);
            Assert.AreEqual(path,b.Final.Result);
            Assert.AreEqual(1,b.Final.EndingFrame);
            Assert.AreEqual((flags&1)>0,b.Final.Face);
            Assert.AreEqual((flags&2)>0,b.Final.Name);
            Assert.False(b.Final.Decide(b,75,2,0,25000,path,Four));
            Assert.True(b.Final.Open(76));Assert.True(b.Final.Open(86));
            Assert.AreEqual(path!=Settlement.Sign,b.Final.Open(77));
            Assert.AreEqual(path==Settlement.Town,b.Final.Festival(195));
            Assert.True(b.Final.DawnPending(76));
            b.Final.MarkDawn(76);
            Assert.False(b.Final.DawnPending(80));
            Assert.AreEqual(path!=Settlement.Sign,b.Final.DawnPending(81));
        }
        [Test]
        public void PreviousCompletedSavesHaveNoUnfinishedScene()
        {
            var old=JsonUtility.FromJson<FinalAccount>("{\"result\":1,\"day\":75}");
            Assert.True(old.Closed);
            Assert.Zero(old.Copy().EndingFrame);
        }

        [Test]
        public void SignedTeaReturnsEveryTenDaysAndOneLampStaysDarkUntilDawn()
        {
            var b=Setup(1);
            Assert.True(b.Final.Decide(b,75,2,0,25000,Settlement.Sign,Four));
            for(int day=76;day<=106;day++)
            {
                b.Fair.Morning(day,3,false,true);
                b.Fair.MaskSchedule(b.Final);
                Assert.AreEqual((day-75)%10==0,b.Fair.Masked);
                int lamp=LedgerLamp.Unlit(b,day,22,3);
                Assert.That(lamp,Is.InRange(0,2));
                Assert.AreEqual(lamp,LedgerLamp.Unlit(b,day+1,2,3));
                Assert.AreEqual(-1,LedgerLamp.Unlit(b,day+1,7,3));
            }
        }

        [Test]
        public void ScalesKeepOneQuoteAndQuotaAcrossSaves()
        {
            var b=Setup(1);
            Assert.True(b.Final.Decide(b,75,2,0,25000,Settlement.Pay,Four));
            Assert.IsNull(b.Final.ScaleItem(84));
            Assert.False(b.Final.Weigh(85,"Grape"));
            for(int n=0;n<10;n++) Assert.True(b.Final.Weigh(85,"Crystal"));
            var f=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(b)).Final;
            Assert.False(f.Weigh(85,"Crystal"));
            Assert.False(f.Weigh(86,"Crystal"));
            Assert.AreEqual(10,f.ScaleLeft(95));
            Assert.True(f.Weigh(95,"Grape"));
            Assert.False(f.Weigh(85,"Crystal"));
        }

        [Test]
        public void LastMissNeverDoubles()
        {
            var b=Setup(0);
            var f=b.Final;
            Assert.True(f.Decide(b,75,2,0,0,Settlement.Sign,null));
            int spent=0;
            for(int i=1;i<=11;i++)
            {
                spent-=f.Collect(75+i*10,2000);
                Assert.Zero(f.Collect(75+i*10,2000));
            }
            Assert.Zero(f.Collect(195,1999));
            Assert.AreEqual(205,f.Next);
            f=b.Copy().Final;
            spent-=f.Collect(225,50000);
            Assert.AreEqual(24000,spent);Assert.Zero(f.Next);Assert.Zero(f.Collect(400,50000));
        }
        [Test]
        public void RoadDoesNotBlockGuests()
        {
            var b=Setup(0);
            Assert.True(b.Final.Decide(b,75,2,0,25000,Settlement.Pay,null));
            b.Wagon.ObserveMorning(76,b);
            Assert.True(b.Wagon.Arrives(76));
            Assert.False(b.Wagon.ReservesEvening(76,b));
            Assert.False(b.Wagon.CanOffer(76,b));
            Assert.Zero(b.Visit.Fare);
            for(int d=76;d<=78;d++)b.Third.Dawn(d,true,FantasyMerchant.Environment.WeatherType.Foggy,false,0,0);
            Assert.True(b.Third.Witch(78));
            Assert.True(b.Third.Mermaid(76));
        }
        [Test]
        public void ConsecutiveDays()
        {
            var f=new FinalAccount();
            f.Observe(1,80);f.Observe(1,90);Assert.AreEqual(1,f.Streak);
            f.Observe(2,79);Assert.Zero(f.Streak);
            f.Observe(3,100);f.Observe(5,81);Assert.AreEqual(1,f.Streak);
        }
    }
}
