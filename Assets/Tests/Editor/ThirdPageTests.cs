using FantasyMerchant.Story;
using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class ThirdPageTests
    {
        [Test]
        public void FarmStreakPriorityPityAndCooldown()
        {
            var t=new ThirdPage();
            for(int d=6;d<=16;d++)
            {
                Assert.True(t.Dawn(d,d!=7,WeatherType.Foggy,false,99,99));
                Assert.False(t.Dawn(d,true,WeatherType.Foggy,false,0,0));
                Assert.False(t.Witch(d));
            }
            t.Dawn(17,true,WeatherType.Foggy,true,99,0);
            Assert.False(t.Witch(17) || t.Mermaid(17));
            t.Dawn(18,true,WeatherType.Foggy,false,99,99);
            Assert.True(t.Witch(18));
            Assert.True(t.Brew(18));
            Assert.False(t.Brew(18));
            t.Dawn(19,true,WeatherType.Foggy,false,99,99);
            Assert.True(t.Mermaid(19));
            for(int d=20;d<=30;d++)
            {
                t.Dawn(d,true,WeatherType.Rainy,false,0,0);
                Assert.False(t.Witch(d));
                if(d<=23) Assert.False(t.Mermaid(d));
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void LetterAndLanternInEitherOrder(bool lanternFirst)
        {
            var b=DebtJournal.Start(1);
            b.RecordPage(1);
            if(lanternFirst) b.Collect(DebtClue.Lantern,10);
            for(int d=15;d<=25;d+=5)
            {
                b.Third.Dawn(d,false,WeatherType.Foggy,false,99,0);
                Assert.True(b.Third.Offer(d,"shell",2,b));
                Assert.False(b.Third.Offer(d,"starfish",2,b));
                b=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(b)).Copy();
            }
            Assert.True(b.Has(DebtClue.Clerk));
            Assert.False(b.Third.OpenLetter(b,3,25));
            Assert.True(b.Third.OpenLetter(b,4,25));
            Assert.False(b.Third.OpenLetter(b,4,25));
            if(!lanternFirst) b.Collect(DebtClue.Lantern,26);
            b.Collect(DebtClue.Letter,26);
            b.Collect(DebtClue.Note,26);
            Assert.AreEqual(DebtAnswer.Unavailable,b.Answer(5,DebtClue.Letter,DebtClue.Note,2,26));
            Assert.AreEqual(DebtAnswer.Solved,b.Answer(4,DebtClue.Postmark,DebtClue.Lantern,4,26));
            Assert.AreEqual(DebtAnswer.Solved,b.Answer(5,DebtClue.Letter,DebtClue.Note,2,26));
        }

        [Test]
        public void LetterCanPrecedeWagon()
        {
            var book=DebtJournal.Start(1);
            JsonUtility.FromJsonOverwrite("{\"affinity\":6}",book.Third);
            Assert.True(book.Third.OpenLetter(book,4,40));
            Assert.False(book.HasPage(1));
            Assert.True(book.Copy().Has(DebtClue.Postmark));
            Assert.True(book.RecordPage(1));
        }

        [Test]
        public void GiftsParcelsAndAllTwelveScenesPersist()
        {
            var visit=new FarlightVisit();
            JsonUtility.FromJsonOverwrite("{\"away\":true,\"trips\":1,\"lastDay\":30,\"affection\":[0,0,0,70,70,0,70,70]}",visit);
            foreach(int id in FarlightVisit.Friends)
            {
                Assert.True(visit.Gift(id,"Moonflower",30,false));
                Assert.False(visit.Gift(id,"Moonflower",30,false));
                Assert.AreEqual(80,visit.Points(id));
                Assert.False(visit.Remember(id,2));
                for(int stage=0;stage<3;stage++)
                {
                    Assert.IsNotNull(FantasyMerchant.World.WorldArt.Get("heartScene"+(System.Array.IndexOf(FarlightVisit.Friends,id)*3+stage)));
                    Assert.True(visit.Remember(id,stage));
                    visit=JsonUtility.FromJson<FarlightVisit>(JsonUtility.ToJson(visit)).Copy();
                    Assert.False(visit.Remember(id,stage));
                    Assert.True(visit.Seen(id,stage));
                }
                Assert.True(visit.Rewarded(id));
            }
            Assert.Zero(visit.Fare);
            JsonUtility.FromJsonOverwrite("{\"away\":false}",visit);
            Assert.True(visit.Gift(4,"Honey",31,true));
            Assert.False(visit.Copy().Gift(7,"shell",34,true));
            Assert.True(visit.Gift(7,"shell",35,true));
        }

        [Test]
        public void FishingTakesHigherBonusAndNeverStacks()
        {
            var b=DebtJournal.Start(1);
            b.Third.Dawn(15,false,WeatherType.Rainy,false,90,12);
            Assert.False(b.Third.Mermaid(15));
            b.Third.Dawn(16,false,WeatherType.Rainy,false,90,11);
            Assert.True(b.Third.Offer(16,"starfish",0,b));
            Assert.AreEqual(.15f,b.Third.FishingBonus(17,17));
            Assert.AreEqual(.1f,b.Third.FishingBonus(18,18));
            Assert.Zero(b.Third.FishingBonus(19,18));
        }
    }
}
