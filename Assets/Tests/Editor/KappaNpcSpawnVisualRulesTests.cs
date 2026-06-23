using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class KappaNpcSpawnVisualRulesTests
    {
        [Test]
        public void EnsureSpawnVisual_AddsSpriteRendererWithSprite()
        {
            var go = new GameObject("KappaTestVisual");
            try
            {
                Assert.IsNull(go.GetComponent<SpriteRenderer>());

                KappaNpcSpawnVisualRules.EnsureSpawnVisual(go);

                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                Assert.IsNotNull(sr);
                Assert.IsNotNull(sr.sprite);
                Assert.AreEqual(KappaNpcSpawnVisualRules.SortingOrderAboveWater, sr.sortingOrder);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
