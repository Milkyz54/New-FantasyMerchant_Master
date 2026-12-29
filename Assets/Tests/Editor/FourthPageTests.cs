using NUnit.Framework;
using FantasyMerchant.Story;
using UnityEngine;
namespace FantasyMerchant.Tests.Editor
{
    public class FourthPageTests
    {
        [TestCase("234")][TestCase("243")][TestCase("324")]
        [TestCase("342")][TestCase("423")][TestCase("432")]
        public void LedgerOrder(string order)
        {
            var b=DebtJournal.Start(1);
            Assert.False(b.Fourth.Archive(b,20,7,"LICH"));
            Assert.True(b.RecordPage(1));
            foreach(char c in order)
            {
                if(c!='4') Assert.True(b.RecordPage(c-'0'));
                else
                {
                    Assert.False(b.Fourth.Archive(b,20,6,"LICH"));
                    Assert.True(b.Fourth.Archive(b,20,7,"LICH"));
                    Assert.False(b.Fourth.Archive(b,20,7,"LICH"));
                    b=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(b)).Copy();
                    Assert.True(b.Fourth.Dawn(21,true,false,99));
                    Assert.False(b.Fourth.Invite(b,21,23));
                    Assert.True(b.Fourth.Invite(b,21,20));
                    Assert.True(b.HasPage(4));
                }
            }
            Assert.True(b.RecordPage(5));
        }
        [Test]
        public void NoEarlyNameAndNoRepeatedLessons()
        {
            var b=DebtJournal.Start(1);
            b.RecordPage(1);
            Assert.False(b.Fourth.Call(b));
            Assert.True(b.Fourth.Archive(b,29,7,"LICH"));
            for(int day=30;day<=36;day++)
            {
                Assert.True(b.Fourth.Dawn(day,true,true,99));
                Assert.True(b.Fourth.Invite(b,day,20));
                Assert.AreEqual(day<36,b.Fourth.Choose(day,3));
                b=b.Copy();
            }
            Assert.AreEqual(12,b.Fourth.Points);
            Assert.True(b.Fourth.Choose(36,2));
            Assert.AreEqual(4,b.Fourth.Bottles);
            Assert.False(b.Fourth.Call(b));
            Assert.True(b.Collect(DebtClue.Clerk,36));
            Assert.AreEqual(DebtAnswer.Solved,b.Answer(6,DebtClue.Signature,DebtClue.Clerk,3,36));
            Assert.False(b.Fourth.Called);
            Assert.True(b.Fourth.Call(b));
            Assert.False(b.Copy().Fourth.Call(b));
            Assert.True(b.Fourth.Ask(b,0));
            Assert.False(b.Fourth.Ask(b,1));
        }

        [Test]
        public void MissedMoonReturnsOnce()
        {
            var b=DebtJournal.Start(1);
            var f=b.Fourth;
            Assert.True(f.Dawn(26,true,true,99));
            Assert.False(f.Dawn(26,true,true,99));
            Assert.True(f.Copy().LetterAtDoor(27));
            f.Dawn(27,true,false,99);
            Assert.True(f.Coming(27));
            f.Dawn(28,false,false,99);
            Assert.False(f.Coming(28));
        }
        [Test]
        public void NightAndDelivery()
        {
            var b=DebtJournal.Start(1);
            var f=b.Fourth;
            for(int i=25;i<39;i++)f.Dawn(i,false,false,99);
            Assert.True(f.Coming(38));
            Assert.True(f.Invite(b,38,21));
            Assert.False(f.Choose(38,2));
            Assert.True(f.Choose(38,1));
            Assert.False(f.Choose(38,3));
            Assert.True(f.Present(38,1));
            Assert.False(f.Present(38,1));
            Assert.False(f.CanClaim(49));Assert.True(f.Copy().CanClaim(50));
            f.Dawn(39,false,false,0);
            Assert.False(f.Coming(39));
            f.Dawn(39,true,true,99);
            Assert.True(f.Invite(b,39,20));
            Assert.False(f.Choose(39,1));
            Assert.True(f.Choose(39,0));
            Assert.True(f.Active(40));Assert.False(f.Active(41));
        }
    }
}
