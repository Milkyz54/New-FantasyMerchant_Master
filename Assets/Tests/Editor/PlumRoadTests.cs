using System.Reflection;
using FantasyMerchant.Story;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class PlumRoadTests
    {
        private static DebtJournal Start()
        {
            var b=DebtJournal.Start(1);
            b.RecordPage(1);
            Assert.False(b.Road.Observe(1));
            Assert.True(b.Road.Finish(b,PlumBeat.Tea));
            Assert.False(b.Road.Finish(b,PlumBeat.Tea));
            Assert.True(b.Road.Finish(b,PlumBeat.Loop));
            for(int i=0;i<7;i++) Assert.True(b.Road.Observe(i));
            Assert.False(b.Road.Finish(b,PlumBeat.Lantern));
            return b;
        }

        [TestCase("234")][TestCase("243")][TestCase("324")][TestCase("342")][TestCase("423")][TestCase("432")]
        public void NoHeartsNeeded(string pages)
        {
            var b=Start();
            foreach(char c in pages)
            {
                Assert.True(b.RecordPage(c-'0'));
                if(c=='2')
                {
                    Assert.True(b.Road.Finish(b,PlumBeat.Lantern));
                    Assert.True(b.Road.Finish(b,PlumBeat.Seal));
                    Assert.AreEqual(DebtAnswer.Solved,b.Road.Answer(1,2,1,2,12));
                }
                Assert.AreEqual(b.HasPage(3)&&b.HasPage(2),b.Road.Available(b,PlumBeat.Map));
            }
            var r=b.Road;
            Assert.True(r.Finish(b,PlumBeat.Map));
            Assert.False(r.Finish(b,PlumBeat.Jun));
            Assert.True(r.Finish(b,PlumBeat.Drawer));
            Assert.True(r.Finish(b,PlumBeat.Receipt));
            Assert.AreEqual(DebtAnswer.Solved,r.Answer(2,5,3,0,12));
            Assert.False(r.Finish(b,PlumBeat.AnswerA));
            Assert.AreEqual(DebtAnswer.Solved,r.Answer(3,2,4,1,12));
            Assert.True(r.Finish(b,PlumBeat.AnswerB));
            Assert.False(r.Finish(b,PlumBeat.AnswerA));
            Assert.False(b.Solved(1));
            Assert.Zero(b.Visit.Points(7));
            Assert.True(JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(b)).Copy().Road.Complete);
        }

        [Test]
        public void ThreeWrongDaysAndIndependentCopies()
        {
            var b=Start();
            b.RecordPage(2);
            b.Road.Finish(b,PlumBeat.Seal);
            b.Road.Finish(b,PlumBeat.Lantern);
            var clone=b.Copy();
            for(int day=20;day<=22;day++)
            {
                Assert.AreEqual(DebtAnswer.Incorrect,b.Road.Answer(1,1,2,3,day));
                Assert.AreEqual(DebtAnswer.WaitUntilTomorrow,b.Road.Answer(1,1,2,2,day));
            }
            Assert.Zero(clone.Road.Errors(1));
            Assert.AreEqual(3,b.Road.Errors(1));
            Assert.AreEqual(1,PlumRoad.FirstCard(1));
            Assert.AreEqual(DebtAnswer.Solved,b.Road.Answer(1,1,2,2,23));
        }

        [TestCase(RoadEnding.Town)][TestCase(RoadEnding.Sign)][TestCase(RoadEnding.Pay)]
        public void LateArrival(RoadEnding ending)
        {
            var b=DebtJournal.Start(1);
            Assert.False(b.ApplyRoadEnding(ending,80));
            for(int i=1;i<=5;i++) Assert.True(b.RecordPage(i));
            Assert.True(b.ApplyRoadEnding(ending,80));
            Assert.False(b.ApplyRoadEnding(RoadEnding.Town,81));
            var r=b.Road;
            Assert.True(r.Open(81));
            Assert.AreEqual(ending!=RoadEnding.Sign,r.Open(90));
            Assert.True(r.Open(91));
            if(ending==RoadEnding.Sign) Assert.AreEqual(91,r.NextOpening(90));
            Assert.True(r.Finish(b,PlumBeat.Epilogue));
            Assert.False(r.Finish(b,PlumBeat.Epilogue));
            Assert.False(r.Finish(b,PlumBeat.Loop));
            for(int i=0;i<7;i++) Assert.True(r.Observe(i));
            Assert.True(r.Finish(b,PlumBeat.Lantern));
            foreach(int id in FarlightVisit.Friends) Assert.AreEqual(ending==RoadEnding.Town?10:0,b.Visit.Points(id));
            Assert.AreEqual(ending,b.Copy().Road.Ending);
        }

        [Test]
        public void HeartPathAndArt()
        {
            var b=Start();
            JsonUtility.FromJsonOverwrite("{\"affection\":[0,0,0,0,0,0,0,80]}",b.Visit);
            Assert.True(b.Road.Finish(b,PlumBeat.Jun));
            Assert.True(b.Road.Evidence(4));
            Assert.False(b.Road.Finish(b,PlumBeat.Jun));
            Assert.False(b.Road.Finish(b,PlumBeat.Receipt));
            foreach(string key in new[]{"furn_LAST_01","plumStudy","plumPath0","plumPath1"})
                Assert.NotNull(WorldArt.Get(key),key);
        }

        [Test]
        public void BoardingDoesNotRefillBeforeDayTen()
        {
            var v=new FarlightVisit();
            object Call(string name,params object[] args)=>typeof(FarlightVisit).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(v,args);
            Call("Board",20,0);
            Call("Greet",7);
            Call("BuyBait");
            Call("Back");
            v=JsonUtility.FromJson<FarlightVisit>(JsonUtility.ToJson(v)).Copy();
            Call("Board",29,3);
            Call("Greet",7);
            Assert.AreEqual(2,v.Points(7));
            Assert.AreEqual(19,v.BaitLeft);
            Assert.AreEqual(1500,v.Purse);
            Call("Back");
            Call("Board",30,3);
            Assert.AreEqual(20,v.BaitLeft);
            Assert.AreEqual(6000,v.Purse);
            Assert.AreEqual(1,v.Category);
        }
    }
}
