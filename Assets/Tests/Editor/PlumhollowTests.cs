using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class PlumhollowTests
    {
        [Test]
        public void MarketAtlasCoversEveryRoomKeeperAndProduct()
        {
            Assert.AreEqual(new Vector2(960,576), WorldArt.Get("plumTown").rect.size);
            Assert.AreEqual(1120,WorldArt.Get("plumStudy").texture.height,"Preserve atlas height during import");
            Assert.GreaterOrEqual(WorldArt.Get("plumStudy").rect.yMin,0f);
            Assert.AreEqual(new Vector2(72,44), WorldArt.Get("plumWagon").rect.size);
            for (int i=0;i<8;i++)
            {
                var grid=WorldArt.Get("hero_HR000").rect.size;
                Assert.AreEqual(grid,WorldArt.Get("plum"+i).rect.size);
                foreach(var frame in WorldArt.Frames("passer"+i)) Assert.AreEqual(grid,frame.rect.size);
                if (i<7) Assert.AreEqual(new Vector2(480,270), WorldArt.Get("plumRoom"+i).rect.size);
            }
            Assert.AreEqual(new Vector2(3840,1704),WorldArt.Get("plumVale").rect.size);
            for(int i=0;i<8;i++) Assert.AreEqual(3,WorldArt.Frames("passer"+i).Length);
            var seen = new HashSet<string>();
            foreach (var offer in FarlightGoods.Catalog)
            {
                Assert.IsTrue(seen.Add(offer.id),offer.id);
                Assert.Greater(offer.price,0);
                Assert.Greater(offer.limit,0);
                Assert.IsTrue(WorldArt.Has((offer.who==4?"furn_":"i_")+offer.id),offer.id);
            }
        }

        [Test]
        public void ParadeBeatsStayOnStoneOrBridgesAndNeverOverlap()
        {
            const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
            var scene=typeof(FarlightScene);
            var route=(System.Func<int,float,Vector2>)scene.GetMethod("Route",flags).CreateDelegate(typeof(System.Func<int,float,Vector2>));
            var road=(System.Func<Vector2,bool>)scene.GetMethod("OnStreet",flags).CreateDelegate(typeof(System.Func<Vector2,bool>));
            var origin=new Vector2(816,564);
            for(int i=0;i<150;i++)
            {
                for(int t=0;t<=110;t++) Assert.True(road(route(i,t)-origin),$"{i} at {t}");
                for(int j=0;j<i;j++)
                {
                    var d=route(i,0)-route(j,0);
                    Assert.True(Mathf.Abs(d.y)>=13 || Mathf.Abs(d.x)>=131);
                }
            }
            foreach(var p in (Vector2[])scene.GetField("Homes",flags).GetValue(null))
                Assert.True(road(p+Vector2.up*8-origin),p.ToString());
            for(int i=0;i<4;i++)
            {
                Assert.AreEqual(new Vector2(480,270),WorldArt.Get("jadeHome"+i).rect.size);
                Assert.True(WorldArt.Has("plumBoat"+i));
                Assert.True(WorldArt.Has("plumRower"+i));
            }
        }

        [Test]
        public void ShopFrontsMatchPaintedStepsAndKeepMerchantIds()
        {
            const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
            var scene=typeof(FarlightScene);
            var doors=(Vector2[])scene.GetField("Doors",flags).GetValue(null);
            var road=(System.Func<Vector2,bool>)scene.GetMethod("OnStreet",flags).CreateDelegate(typeof(System.Func<Vector2,bool>));
            // Steps in plum.py, ordered by visit/save ID rather than street position.
            Vector2[] steps={new(480,174),new(240,174),new(120,414),new(360,414),
                             new(600,414),new(840,414),new(720,174)};
            for(int i=0;i<steps.Length;i++)
            {
                Assert.AreEqual(steps[i]+Vector2.up*16,doors[i]);
                Assert.IsFalse(road(steps[i]));
                for(int dy=0;dy<=30;dy++)
                    Assert.IsTrue(road(doors[i]+Vector2.up*dy),$"Door {i} + {dy}");
            }
        }

        [Test]
        public void WhatGrowsInTheMeadowsStandsOnGrassAndOutOfTheWay()
        {
            var places=PlumMeadow.Places();
            Assert.That(places.Count,Is.InRange(PlumMeadow.Most*3/4,PlumMeadow.Most));
            CollectionAssert.AreEqual(places,PlumMeadow.Places(),"every day the same meadow");
            var kinds=new HashSet<string>();
            foreach(var (art,at) in places)
            {
                kinds.Add(art);
                Assert.True(PlumArt.Get(art),art);
                Assert.True(WorldWeather.Sways(PlumArt.Weathered(art)),art+" does not bend");
                Assert.Greater(PlumMap.WaterAt(at),0f,$"{art} {at}");
                Assert.Greater(PlumMap.StreetAt(at),0f,$"{art} {at}");
                Assert.Greater(PlumMeadow.Outside(at),0f,$"{art} {at}");
                foreach(var one in PlumFolk.All) Assert.Greater(Vector2.Distance(at,one.At),1f,art+" hides "+one.Id);
            }
            Assert.AreEqual(19,kinds.Count,"every grass, reed and bud is used");
            Assert.AreEqual("tree",PlumArt.Weathered("p_plum0"));
            Assert.True(WorldWeather.Sways(PlumArt.Weathered("p_willow")));
        }

        [Test]
        public void TheMeadowIsPaintedInBladesAndNotInOneGreen()
        {
            var file=System.IO.File.ReadAllBytes("Assets/Resources/PixelArt/Ground_Hollow.png");
            var ground=new Texture2D(2,2);
            Assert.True(ground.LoadImage(file));
            try
            {
                Assert.AreEqual(new Vector2Int(2688,1608),new Vector2Int(ground.width,ground.height));
                int seen=0;
                foreach(var (_,at) in PlumMeadow.Places())
                {
                    if(++seen%8!=0 || at.x>40f) continue;
                    int x=(int)((at.x-PlumMap.Painted.xMin)*24f),y=(int)((at.y-PlumMap.Painted.yMin)*24f);
                    var tones=new HashSet<int>();
                    int steps=0;
                    for(int j=-6;j<6;j++) for(int i=-6;i<6;i++)
                    {
                        Color32 one=ground.GetPixel(x+i,y+j),next=ground.GetPixel(x+i+1,y+j);
                        tones.Add(one.r<<16|one.g<<8|one.b);
                        if(Mathf.Abs(one.g-next.g)>12) steps++;
                    }
                    Assert.GreaterOrEqual(tones.Count,5,$"flat at {at}");
                    Assert.GreaterOrEqual(steps,36,$"no blades at {at}");
                }
            }
            finally { Object.DestroyImmediate(ground); }
        }

        [Test]
        public void TheRiverRunsOnceRoundTheMarketInItsOwnBed()
        {
            var way=PlumStream.Ring();
            Assert.AreEqual(way[0],way[way.Count-1]);
            Assert.Greater(PlumMap.DeckAt(way[0]),1f,"the seam lies under the great bridge");
            float turned=0f;
            for(int i=1;i<way.Count;i++)
            {
                for(int k=0;k<8;k++) Assert.Less(PlumMap.River_(Vector2.Lerp(way[i-1],way[i],k/8f)),-1.9f,$"out of its bed at {way[i]}");
                Vector2 a=way[i-1]-PlumMap.River,b=way[i]-PlumMap.River;
                turned+=Vector2.SignedAngle(a,b);
            }
            Assert.AreEqual(-360f,turned,.5f,"once round with the sun");
            for(float t=0f;t<120f;t+=.5f) Assert.That(PlumMeadow.WindAt(t),Is.InRange(PlumMeadow.Breeze,PlumMeadow.Breeze+PlumMeadow.Gust));
        }

        [Test]
        public void ThreeMarketCrossingsStayOpenAndWallsBlockWalking()
        {
            var street=typeof(FarlightScene).GetMethod("OnStreet",BindingFlags.NonPublic|BindingFlags.Static);
            bool Open(int x,int y) => (bool)street.Invoke(null,new object[]{new Vector2(x,y)});
            foreach (int x in new[]{240,480,720})
                for (int y=218;y<=460;y+=2) Assert.IsTrue(Open(x,y),$"{x},{y}");
            foreach (int x in new[]{120,360,600,840})
            {
                Assert.False(Open(x,400));
                Assert.True(Open(x,435));
            }
            Assert.False(Open(405,248));
            Assert.False(Open(525,247));
            foreach(var p in new Vector2[]{new(3060,258),new(3030,695),new(2930,501),new(555,715),new(555,813),new(1960,622),new(1896,520),new(3790,350)})
                Assert.False(Open((int)p.x-816,(int)p.y-564),p.ToString());
            var inside=typeof(FarlightScene).GetMethod("InteriorFree",BindingFlags.NonPublic|BindingFlags.Static);
            Assert.False((bool)inside.Invoke(null,new object[]{0,new Vector2(202,166)}));
            Assert.False((bool)inside.Invoke(null,new object[]{24,new Vector2(176,176)}));
            Assert.False(Open(466,505));
            foreach(int y in new[]{350,786,1026,1370})
                for(int x=150;x<3700;x+=4)
                    Assert.True(Open(x-816,y-564),$"Blocked street {x},{y}");
            Assert.False(Open(550-816,620-564));
            Assert.False(Open(1896-816,590-564));
            foreach(int x in new[]{240,720,2352,2700,3160,3620})
                for(int y=350;y<1370;y+=4) Assert.True(Open(x-816,y-564));
        }
    }
}
