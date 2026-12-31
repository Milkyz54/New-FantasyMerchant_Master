using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class QuayTalesTests
    {
        [Test]
        public void TwelveMemoriesTwoReflectionsAndEvidenceHaveDistinctFrames()
        {
            var atlas=Resources.Load<Texture2D>("PixelArt/QuayTales");
            Assert.AreEqual(FilterMode.Point,atlas.filterMode);
            var rects=new System.Collections.Generic.List<Rect>();
            void Check(string key)
            {
                var sprite=WorldArt.Get(key);
                Assert.NotNull(sprite,key);
                Assert.AreSame(atlas,sprite.texture,key);
                Assert.IsFalse(rects.Exists(r=>r.Overlaps(sprite.rect)),key);
                rects.Add(sprite.rect);
            }
            for(int n=0;n<12;n++) Check("heartScene"+n);
            foreach(string name in new[]{"thirdTea","teaEcho1","teaEcho2","sealMirror","sealEcho1","sealEcho2",
                "postMinute","postInk","postDue","postTrader","postStamp","postCuff"}) Check(name);
        }
    }
}
