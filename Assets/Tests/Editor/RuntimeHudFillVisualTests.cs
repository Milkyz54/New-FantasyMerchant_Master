using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class RuntimeHudFillVisualTests
    {
        [Test]
        public void ApplyRatio_SetsFillAmountAndWidth()
        {
            GameObject row = new GameObject("Row", typeof(RectTransform));
            RectTransform rowRect = row.GetComponent<RectTransform>();
            rowRect.sizeDelta = new Vector2(200f, 20f);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(row.transform, false);
            Image fill = fillGo.AddComponent<Image>();
            float baseWidth = 0f;

            RuntimeHudFillVisual.ApplyRatio(fill, ref baseWidth, 0.35f);

            Assert.IsNotNull(fill.sprite);
            Assert.AreEqual(Image.Type.Filled, fill.type);
            Assert.That(fill.fillAmount, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(baseWidth, Is.GreaterThan(1f));
            Assert.That(fill.rectTransform.sizeDelta.x, Is.EqualTo(baseWidth * 0.35f).Within(1f));

            Object.DestroyImmediate(row);
        }
    }
}
