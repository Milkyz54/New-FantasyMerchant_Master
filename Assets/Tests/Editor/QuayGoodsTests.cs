using System.Collections.Generic;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class QuayGoodsTests
    {
        [Test]
        public void BothMarketsKeepTheirSizeAndPivotOnTheNewSheet()
        {
            var atlas=Resources.Load<Texture2D>("PixelArt/QuayGoods");
            Assert.AreEqual(FilterMode.Point,atlas.filterMode);
            var ids=new HashSet<string>();
            foreach(var source in new[]{"Farlight","LanternFair"})
            foreach(var line in Resources.Load<TextAsset>("PixelArt/"+source).text.Split('\n'))
            {
                var a=line.Trim().Split(' ');
                if(a.Length!=7 || source=="LanternFair" && !a[0].StartsWith("furn_FAIR_")) continue;
                Assert.IsTrue(ids.Add(a[0]));
                var s=WorldArt.Get(a[0]);
                Assert.AreSame(atlas,s.texture,a[0]);
                Assert.AreEqual(int.Parse(a[3]),s.rect.width,a[0]);
                Assert.AreEqual(int.Parse(a[4]),s.rect.height,a[0]);
                Assert.AreEqual(int.Parse(a[5]),s.pivot.x,.001f,a[0]);
                Assert.AreEqual(s.rect.height-int.Parse(a[6]),s.pivot.y,.001f,a[0]);
            }
            Assert.AreEqual(68,ids.Count);
        }
    }
}
