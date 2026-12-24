using System.Collections;
using System.Reflection;
using FantasyMerchant.Combat;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The blessing lasts 180 seconds but was lost on leaving the forest, the only place it can be earned:
    /// the countdown kept running for a hero that no longer existed. Needs a running coroutine, so PlayMode.
    /// </summary>
    public sealed class KappaBlessingSceneChangePlayModeTests
    {
        private const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic;

        private GameObject forestHero;
        private GameObject dungeonHero;
        private float duration;

        [SetUp]
        public void SetUp()
        {
            duration = (float)Duration().GetValue(KappaBuffSystem.Instance);
        }

        [TearDown]
        public void TearDown()
        {
            Duration().SetValue(KappaBuffSystem.Instance, duration);
            PlayerPowerScenePersistBridge.SetPoweredHeroForTests(null);
            Object.DestroyImmediate(forestHero);
            Object.DestroyImmediate(dungeonHero);
        }

        [UnityTest]
        public IEnumerator TheBlessing_FollowsTheHeroOutOfTheForest_AndStillRunsOut()
        {
            forestHero = NewHero("Forest");
            // A loaded save can have a weapon or a Boss Heart. Both scene heroes must start with
            // the same persistent bonuses before we compare the temporary blessing.
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();
            float unblessed = PlayerStats.Instance.Attack;
            Duration().SetValue(KappaBuffSystem.Instance, 0.5f);
            KappaBuffSystem.Instance.ApplyKappaAtkBuff();
            float blessed = PlayerStats.Instance.Attack;
            Assert.Greater(blessed, unblessed, "Test setup failed to give the blessing.");
            Assert.AreEqual(unblessed * 1.5f, blessed, 0.001f, "The blessing must multiply the equipped attack once.");
            yield return null;

            Object.DestroyImmediate(forestHero);
            dungeonHero = NewHero("Dungeon");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();
            Assert.AreEqual(blessed, PlayerStats.Instance.Attack, 0.001f, "The blessing stayed behind in the forest.");

            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(unblessed, PlayerStats.Instance.Attack, 0.001f, "The blessing never runs out.");

            Object.DestroyImmediate(dungeonHero);
            dungeonHero = NewHero("Dungeon2");
            PlayerPowerScenePersistBridge.CarryOverToCurrentHero();
            Assert.AreEqual(unblessed, PlayerStats.Instance.Attack, 0.001f, "A blessing that ran out came back.");
        }

        private static GameObject NewHero(string scene)
        {
            GameObject go = new GameObject("__KappaTest_" + scene);
            go.AddComponent<PlayerStats>();
            return go;
        }

        private static FieldInfo Duration()
        {
            return typeof(KappaBuffSystem).GetField("_buffDurationSeconds", Priv);
        }
    }
}
