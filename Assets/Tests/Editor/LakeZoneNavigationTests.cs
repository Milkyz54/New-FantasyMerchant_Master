using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class LakeZoneNavigationTests
    {
        [TearDown]
        public void TearDown()
        {
            LakeNavContext.Clear();
            GameObject gate = GameObject.Find("LakeZoneGate");
            if (gate != null)
            {
                Object.DestroyImmediate(gate);
            }

            GameObject host = GameObject.Find("ForestZoneExpandedLayoutHost");
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void LakeNavContext_SetEnteringFromForest_StoresReturnPosition()
        {
            LakeNavContext.SetEnteringFromForest(new Vector3(7f, -1.5f, 0f));
            Assert.AreEqual(7f, LakeNavContext.ForestReturnWorldPosition.x, 0.001f);
            Assert.AreEqual(-1.5f, LakeNavContext.ForestReturnWorldPosition.y, 0.001f);
        }

        [Test]
        public void ForestLakeZoneEntryBootstrap_EnsureLakeEntryGate_CreatesGateOnce()
        {
            ForestLakeZoneEntryBootstrap.EnsureLakeEntryGate();
            GameObject first = GameObject.Find("LakeZoneGate");
            Assert.IsNotNull(first);
            Assert.IsNotNull(first.GetComponent<ForestLakeZoneEntryWarp>());
            SpriteRenderer sr = first.GetComponent<SpriteRenderer>();
            Assert.IsNotNull(sr);
            Assert.IsNotNull(sr.sprite, "LakeZoneGate needs a sprite to be visible in play mode");

            ForestLakeZoneEntryBootstrap.EnsureLakeEntryGate();
            ForestLakeZoneEntryWarp[] gates =
                Object.FindObjectsByType<ForestLakeZoneEntryWarp>(FindObjectsSortMode.None);
            Assert.AreEqual(1, gates.Length);

            Object.DestroyImmediate(first);
        }
    }
}
