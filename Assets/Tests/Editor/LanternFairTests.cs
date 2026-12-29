using FantasyMerchant.Story;
using FantasyMerchant.Economy;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LanternFairTests
    {
        [Test]
        public void StockPersistsUntilDawnAndDiscountExcludesOreAndFish()
        {
            var fair=new LanternFair();
            for(int date=1;date<=120;date++)
            {
                fair.Morning(date,3,false,true);
                for(int i=0;i<LanternFair.Stock.Length;i++)
                {
                    var p=LanternFair.Stock[i];
                    if(p.who!=5) Assert.True(ItemDatabase.TryGetItem(p.item,out _),p.item);
                    Assert.True(WorldArt.Has((p.who==5?"furn_":"i_")+p.item),p.item);
                    Assert.AreEqual(p.limit,fair.Left(i));
                    int price=fair.Price(i);
                    Assert.False(fair.Purchase(i,date-1,price));
                    Assert.False(fair.Purchase(i,date,price-1));
                    if(!fair.Here(p.who)){ Assert.False(fair.Purchase(i,date,price)); continue; }
                    if(p.fixedPrice) Assert.AreEqual(p.price,price);
                    for(int n=0;n<p.limit;n++) Assert.True(fair.Purchase(i,date,fair.Price(i)));
                    Assert.False(fair.Purchase(i,date,fair.Price(i)));
                    fair=JsonUtility.FromJson<LanternFair>(JsonUtility.ToJson(fair));
                    fair.Morning(date,3,false,true);
                    Assert.Zero(fair.Left(i));
                }
            }
            Assert.AreEqual(3,fair.Stars(3));
            Assert.AreEqual(124,fair.Price(5));
            Assert.AreEqual(450,fair.Price(6));
        }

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
        public void ParcelReceiptCannotBeReusedAndOvernightStockResets()
        {
            var fair=new LanternFair();
            for(int d=1;d<=24;d++)
            {
                fair.Morning(d,3,false,true);
                Assert.AreEqual(2,fair.ParcelsLeft);
                if(!fair.Here(6)) continue;
                int quote=fair.ParcelPrice;
                Assert.False(fair.BuyParcel(d-1,2,quote));
                Assert.True(fair.BuyParcel(d,2,quote));
                fair=JsonUtility.FromJson<LanternFair>(JsonUtility.ToJson(fair));
                Assert.False(fair.BuyParcel(d,2,quote));
                Assert.True(fair.BuyParcel(d,1,fair.ParcelPrice));
                Assert.False(fair.BuyParcel(d,0,fair.ParcelPrice));
            }
        }

        [Test]
        public void ForecastMatchesTheSeasonBoundaryWithoutChangingWeatherOrRandom()
        {
            var go=new GameObject("Weather QA");
            var before=Random.state;
            try
            {
                var sky=go.AddComponent<FantasyMerchant.Environment.WeatherSystem>();
                var season=go.AddComponent<FantasyMerchant.Environment.SeasonSystem>();
                for(int day=1;day<=121;day++)
                {
                    var old=sky.CurrentWeather;
                    var forecast=sky.Forecast(day,FantasyMerchant.Environment.SeasonSystem.SeasonOn(day));
                    Assert.AreEqual(old,sky.CurrentWeather);
                    season.RefreshSeason(day);
                    sky.RollWeather(day,season.CurrentSeason);
                    Assert.AreEqual(forecast,sky.CurrentWeather);
                }
                Assert.AreEqual(before,Random.state);
            }
            finally { Random.state=before; Object.DestroyImmediate(go); }
        }

        [Test]
        public void RookSellsEachReportOnceAndDoesNotAdvanceTheWagon()
        {
            var book=DebtJournal.Start(1);
            for(int day=1;day<=65;day++)
            {
                book.Fair.Morning(day,3,false,true);
                book.Wagon.ObserveMorning(day,book);
                if(!book.Fair.Here(7)) continue;
                Assert.IsNotNull(book.Fair.SecondTrader());
                var wagon=JsonUtility.ToJson(book.Wagon);
                foreach(bool sky in new[]{true,false})
                {
                    int price=book.Fair.NewsPrice(sky);
                    Assert.False(book.Fair.BuyNews(sky,day,price-1,book));
                    Assert.True(book.Fair.BuyNews(sky,day,price,book));
                    Assert.False(book.Fair.BuyNews(sky,day,price,book));
                }
                Assert.AreEqual(wagon,JsonUtility.ToJson(book.Wagon));
                Assert.Greater(book.Fair.GuestDay,day);
                Assert.AreEqual(day,book.Copy().Fair.ReportDate(true));
            }
            Assert.Greater(book.Fair.ReportDate(true),0);
        }

        [Test]
        public void GiftsRequireSixtyPointsAndSurviveReloadOncePerTrader()
        {
            for(int who=0;who<8;who++)
            {
                var fair=new LanternFair();
                for(int d=1;d<101 && !fair.Received(who);d++)
                {
                    fair.Morning(d,3,false,true);
                    Assert.False(fair.Claim(who));
                    if(!fair.Here(who)) continue;
                    int id=fair.Request(who);
                    Assert.True(fair.Take(who,3,id));
                    Assert.True(fair.Complete(who,id));
                    if(fair.Trust(who)==60) Assert.True(fair.Claim(who));
                }
                fair=JsonUtility.FromJson<LanternFair>(JsonUtility.ToJson(fair)).Copy();
                Assert.True(fair.Received(who));
                Assert.False(fair.Claim(who));
                Assert.True(WorldArt.Has("furn_FAIR_0"+(who+1)));
                var sound=FantasyMerchant.Sounds.SoundTable.Find("keepsake_"+who);
                Assert.NotNull(FantasyMerchant.Sounds.SoundTable.Clip(sound));
            }
        }

        [Test]
        public void SwapsShareTheStoryLimitAndPredictionsDoNotChangeToday()
        {
            var book=DebtJournal.Start(1);
            book.RecordPage(1);
            int swaps=0;
            for(int d=1;d<=60;d++)
            {
                var preview=book.Fair.Copy();
                preview.Morning(d,3,false,true);
                Assert.AreEqual(d-1,book.Fair.Date);
                book.Fair.Morning(d,3,false,true);
                Assert.AreEqual(preview.Lineup,book.Fair.Lineup);
                if(!book.Fair.Masked) continue;
                Assert.True(book.Fair.Swap(3,d,book));
                Assert.False(book.Fair.Offer(0,book));
                Assert.False(book.Fair.Swap(1,d,book));
                book=JsonUtility.FromJson<DebtJournal>(JsonUtility.ToJson(book)).Copy();
                Assert.AreEqual(++swaps*3,book.Fair.Coins);
                Assert.True(book.Has(DebtClue.Note));
                Assert.False(book.HasPage(2));
            }
            Assert.Greater(swaps,3);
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
