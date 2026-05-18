using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class ZoneNavContextTests
    {
        [Test]
        public void CityNavContext_StoresReturnPosition()
        {
            CityNavContext.Clear();
            CityNavContext.SetEntering(new Vector3(8f, -2f, 0f));
            Assert.AreEqual(new Vector3(8f, -2f, 0f), CityNavContext.MainReturnWorldPosition);
            CityNavContext.Clear();
            Assert.AreEqual(Vector3.zero, CityNavContext.MainReturnWorldPosition);
        }

        [Test]
        public void ForestNavContext_StoresReturnPosition()
        {
            ForestNavContext.Clear();
            ForestNavContext.SetEntering(new Vector3(-10f, 0f, 0f));
            Assert.AreEqual(new Vector3(-10f, 0f, 0f), ForestNavContext.MainReturnWorldPosition);
        }

        [Test]
        public void DungeonNavContext_ReturnsForestWhenSet()
        {
            DungeonNavContext.Clear();
            DungeonNavContext.SetReturn(ForestNavContext.ForestSceneName, new Vector3(12f, 0f, 0f));
            Assert.IsTrue(DungeonNavContext.HasReturn);
            Assert.AreEqual(ForestNavContext.ForestSceneName,
                DungeonNavContext.GetReturnSceneName(CityNavContext.MainSceneName));
            Assert.AreEqual(new Vector3(12f, 0f, 0f), DungeonNavContext.ReturnWorldPosition);
            DungeonNavContext.Clear();
            Assert.IsFalse(DungeonNavContext.HasReturn);
        }
    }
}
