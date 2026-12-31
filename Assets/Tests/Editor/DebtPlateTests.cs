using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DebtPlateTests
    {
        [TestCase(0,0,"23:59")]
        [TestCase(22,0,"21:59")]
        [TestCase(7,32,"07:31")]
        public void WatchIsOnlyOneMinuteBehind(int hour,int minute,string shown)
        {
            Assert.AreEqual(shown,FantasyMerchant.UI.DebtJournalPanel.WatchReading(hour,minute));
        }

        [Test]
        public void EveryWhisperResolvesWithoutEnglishFallback()
        {
            string[] lines=Resources.Load<TextAsset>("Data/DebtWhispers").text.Trim().Split('\n');
            Assert.AreEqual(Story.DebtJournal.Rumors,lines.Length);
            foreach(var locale in FantasyMerchant.UI.GameLanguage.All)
            {
                if(locale.Code=="en") continue;
                var table=FantasyMerchant.UI.LanguageBook.Read(locale.Code);
                foreach(string raw in lines)
                {
                    string line=raw.Trim();
                    Assert.AreNotEqual(line,table.Say(line),locale.Code+" "+line);
                }
            }
        }

        [Test]
        public void GuestScenesAndStallsKeepTheNewTownAndLakeArt()
        {
            var clues=Resources.Load<Texture2D>("PixelArt/DebtClues");
            Assert.AreEqual(288,clues.width);
            Assert.AreEqual(44,clues.height);
            Assert.AreEqual(FilterMode.Point,clues.filterMode);
            for(int i=0;i<9;i++) Assert.AreEqual("LanternFair",WorldArt.Get("fairStand"+i).texture.name);
            Assert.AreEqual("ThirdPage",WorldArt.Get("debtWitch0").texture.name);
            Assert.AreEqual("EmptySeal",WorldArt.Get("sealCount").texture.name);
            Assert.AreEqual("LakeSinger",WorldArt.Get("thirdLake").texture.name);
            Assert.AreEqual("LakeSinger",WorldArt.Get("debtSinger0").texture.name);
        }

        [Test]
        public void LedgerSlotsResolveToTheirOwnPaintedFrames()
        {
            var sheet=Resources.Load<Texture2D>("PixelArt/Finale");
            Assert.True(sheet);
            Assert.AreEqual(FilterMode.Point,sheet.filterMode);
            string[] keys={"Lake0","Lake1","Lake2","Lake3","End1","End2","End3","Ink",
                "Curtain","Dawn","Slip","Mask","In","Out","Face0","Face1","Face2","Face3",
                "Clerk1","Clerk2","Clerk3","Vow4","Vow7","Vow3"};
            for(int i=0;i<keys.Length;i++)
            {
                var frame=WorldArt.Get("last"+keys[i]);
                Assert.True(frame,keys[i]);
                Assert.AreSame(sheet,frame.texture,keys[i]);
                Assert.AreEqual(new Rect(i%4*192,600-i/4*120,192,120),frame.rect,keys[i]);
            }
        }
    }
}
