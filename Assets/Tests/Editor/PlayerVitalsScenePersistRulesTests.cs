using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class PlayerVitalsScenePersistRulesTests
    {
        [Test]
        public void Capture_PreservesCurrentAndMax()
        {
            GameObject go = new GameObject("Stats");
            PlayerStats stats = go.AddComponent<PlayerStats>();
            stats.ApplyRuntimeVitals(80f, 25f, 100f, 100f);

            PlayerVitalsPersistSnapshot snap = PlayerVitalsScenePersistRules.Capture(stats);
            Assert.IsTrue(snap.valid);
            Assert.AreEqual(80f, snap.currentHp);
            Assert.AreEqual(25f, snap.currentStamina);
            Assert.AreEqual(100f, snap.maxHp);
            Assert.AreEqual(100f, snap.maxStamina);

            Object.DestroyImmediate(go);
        }
    }
}
