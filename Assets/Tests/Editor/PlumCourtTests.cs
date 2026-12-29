using System.Linq;
using FantasyMerchant.Story;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class PlumCourtTests
    {
        [TestCase(Settlement.Pay)]
        [TestCase(Settlement.Sign)]
        [TestCase(Settlement.Town)]
        public void RoadAndHearts(Settlement path)
        {
            var b=DebtJournal.Start(1);
            for(int i=1;i<=4;i++)b.RecordPage(i);
            for(int i=1;i<=5;i++)b.Final.Observe(i,80);
            b.Final.Mix(b);
            JsonUtility.FromJsonOverwrite("{\"affection\":[0,0,0,100,100,0,100,100]}",b.Visit);
            Assert.False(PlumCourt.Eligible(b,4,5));
            Assert.True(b.Final.Decide(b,5,2,0,30000,path,new[]{"a","b","c","d"}));
            foreach(int i in new[]{4,7,3})Assert.True(PlumCourt.Eligible(b,i,6));
            Assert.False(PlumCourt.Eligible(b,6,6));
            Assert.False(PlumCourt.Square(b,6,9));
            Assert.True(PlumCourt.Square(b,6,10));
            Assert.False(PlumCourt.Square(b,6,18));
            Assert.AreEqual(path!=Settlement.Sign,PlumCourt.Square(b,7,14));
            Assert.True(PlumCourt.Square(b,16,17));
        }

        [Test]
        public void JunAddsOnlyOne()
        {
            var fair=new LanternFair();
            fair.Morning(71,3,false,true);
            var ids=Enumerable.Range(0,8).Where(i=>fair.Here(i)).ToArray();
            for(int i=0;i<2;i++)Assert.True(fair.Take(ids[i],3,fair.Request(ids[i])));
            Assert.False(fair.CanTake(ids[2],3));
            Assert.True(fair.Take(ids[2],3,fair.Request(ids[2]),true));
            Assert.False(fair.CanTake(ids[3],3,true));
        }
    }
}
