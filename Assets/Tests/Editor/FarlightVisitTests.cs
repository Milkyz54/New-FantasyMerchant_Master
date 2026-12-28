using FantasyMerchant.Story;
using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FarlightVisitTests
    {
        private static object Act(FarlightVisit v,string method,params object[] inputs) =>
            typeof(FarlightVisit).GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(v,inputs);

        [TestCase(0,1500)]
        [TestCase(1,2500)]
        [TestCase(2,4000)]
        [TestCase(3,6000)]
        public void ThreeVisits(int tier,int budget)
        {
            var visit = new FarlightVisit();
            int[] prices = {75,90,90,112,150,150,390,480,570,765,67,75,75,90,180};
            for(int group=0;group<3;group++)
            {
                int day=10+group*12;
                Assert.AreEqual(group==0?0:100,visit.Fare);
                Assert.True((bool)Act(visit,"Board",day,tier));
                Assert.AreEqual(group,visit.Category);
                Assert.AreEqual(budget,visit.Purse);
                Assert.False((bool)Act(visit,"Board",day,tier));
                for(int k=0;k<5;k++)
                {
                    int quote=visit.Quote(k,1);
                    Assert.AreEqual(prices[group*5+k],quote);
                    Assert.Zero(visit.Quote(k,11));
                    Assert.Zero(visit.Quote(k,-1));
                    Assert.True(ItemDatabase.TryGetItem(visit.Request(k),out var item));
                    Assert.True(item.npcBuyPrice<=0 || item.npcBuyPrice>=quote);
                    Assert.False((bool)Act(visit,"Sell",k,1,quote+1));
                }
                int paid=0;
                for(int i=0;i<5;i++)
                    while(visit.Quote(i,1)>0)
                    {
                        int amount=visit.Quote(i,1);
                        Assert.True((bool)Act(visit,"Sell",i,1,amount));
                        paid+=amount;
                        Assert.GreaterOrEqual(visit.Left(i),0);
                        Assert.LessOrEqual(paid,budget);
                    }
                Assert.AreEqual(budget-paid,visit.Purse);
                Act(visit,"Back");
                Assert.False(visit.CanBoard(day));
                Assert.Zero(visit.Quote(0,1));
            }
        }

        [Test]
        public void StockAndMeetingsSurviveSave()
        {
            var book=DebtJournal.Start(1);
            var v=book.Visit;
            Act(v,"Board",10,0);
            Act(v,"Greet",4);
            Act(v,"Sell",0,5,375);
            Act(v,"BuyBait");
            var restored=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(book)).Copy().Visit;
            Act(restored,"Greet",4);
            Assert.AreEqual(2,restored.Points(4));
            Assert.AreEqual(19,restored.BaitLeft);
            Assert.AreEqual(5,restored.Left(0));
            Assert.AreEqual(1125,restored.Purse);
            Act(v,"Back");
            Assert.True(restored.AtMarket(10));
            Assert.False(restored.AtMarket(11));
        }
    }
}
