using FantasyMerchant.Story;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class OldMintTests
    {
        [Test]
        public void TwelfthRainOpensOnceAndClosesAtMidnight()
        {
            var b=DebtJournal.Start(1);
            for(int d=2;d<=12;d++)
            {
                Assert.False(b.Mint.Dawn(d,true,15));
                Assert.False(b.Mint.Dawn(d,true,0));
            }
            Assert.False(b.Mint.Dawn(13,false,0));
            Assert.True(b.Mint.Dawn(14,true,99));
            var m=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(b.Copy())).Mint;
            Assert.False(m.Open(14,5));
            Assert.True(m.Open(14,6));
            Assert.True(m.Open(14,23));
            Assert.False(m.Open(14,24));
            Assert.False(m.Open(15,6));
        }

        [Test]
        public void ThreeStrokesThreeHoursTwoHundredPocketsAndOneVein()
        {
            var m=new OldMint();
            Assert.True(m.Dawn(8,true,14));
            for(int h=6;h<21;h+=3)
                for(int i=0;i<40;i++)
                {
                    for(int tap=0;tap<3;tap++) Assert.True(m.Hit(i,8,h));
                    Assert.False(m.Hit(i,8,h+2));
                }
            Assert.AreEqual(200,m.Cleared);
            Assert.False(m.Hit(1,8,22));
            for(int i=0;i<20;i++) Assert.True(m.Hit(40,8,22));
            Assert.False(m.Hit(40,8,22));
            Assert.False(m.Hit(-1,8,22));
            Assert.False(m.Hit(41,8,22));
        }
    }
}
