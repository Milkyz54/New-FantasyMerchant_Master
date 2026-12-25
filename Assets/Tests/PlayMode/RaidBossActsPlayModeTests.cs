#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The raid boss is seen arriving, winding up, striking, hurting and dying in the market.</summary>
    public class RaidBossActsPlayModeTests
    {
        [UnityTest]
        public IEnumerator CommerceWarning_ReusesThePanelWhenItsCanvasWasClosed()
        {
            var instance = typeof(BossRaidCommerceAlertPanel).GetField("s_instance", BindingFlags.NonPublic | BindingFlags.Static);
            var previous = instance.GetValue(null);
            var closed = new GameObject("ClosedOverlay", typeof(RectTransform), typeof(Canvas));
            var open = new GameObject("OpenOverlay", typeof(RectTransform), typeof(Canvas));
            instance.SetValue(null, null);
            try
            {
                BossRaidCommerceAlertPanel.ShowRaidCommerceDefenseAlert();
                var panel = (BossRaidCommerceAlertPanel)instance.GetValue(null);
                Assert.IsNotNull(panel);
                panel.transform.SetParent(closed.transform, false);
                closed.SetActive(false);
                Assert.IsFalse(panel.gameObject.activeInHierarchy);

                BossRaidCommerceAlertPanel.ShowRaidCommerceDefenseAlert();
                Assert.AreSame(panel, instance.GetValue(null));
                Assert.IsTrue(panel.gameObject.activeInHierarchy, "the warning must be visible after closing the old overlay");
                Assert.IsTrue(panel.GetComponentInParent<Canvas>().isActiveAndEnabled);
                Assert.IsFalse(closed.activeSelf, "the old screen must stay closed");
                yield return new WaitForSecondsRealtime(5.2f);
                Assert.IsFalse(panel.gameObject.activeSelf, "the warning still hides after five seconds");
            }
            finally
            {
                var panel = (BossRaidCommerceAlertPanel)instance.GetValue(null);
                if (panel) Object.Destroy(panel.gameObject);
                instance.SetValue(null, previous);
                Object.Destroy(closed);
                Object.Destroy(open);
            }
        }

        /// <summary>The raid lasts its time and then the boss is gone, also for a hero who was somewhere else.</summary>
        [UnityTest]
        public IEnumerator RaidThatRanOut_LeavesNoBossInTheMarket()
        {
            LogAssert.ignoreFailingMessages = true;
            float normal = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 30f;
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
                for (int i = 0; i < 10; i++) yield return null;
                BossRaidManager raid = Object.FindFirstObjectByType<BossRaidManager>();
                raid.AbortRaidStateForPersistence();
                raid.ForceStartRaid();
                for (int i = 0; i < 600 && raid.State != BossRaidManager.RaidState.Active; i++) yield return null;
                Assert.AreEqual(BossRaidManager.RaidState.Active, raid.State);
                Assert.IsTrue(BossRaidCommerceSpawnBridge.HasPendingSpawn(), "the boss waits for the hero in the market");
                typeof(BossRaidManager).GetMethod("TickRaidCountdown", BindingFlags.Instance | BindingFlags.NonPublic)
                    .Invoke(raid, new object[] { BossRaidManager.RaidActiveDurationSeconds });
                Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity", new LoadSceneParameters(LoadSceneMode.Single));
                for (int i = 0; i < 90; i++) yield return null;
                Assert.IsEmpty(Object.FindObjectsByType<RaidBossEnemy>(FindObjectsSortMode.None), "a boss without a raid");
            }
            finally { Time.captureDeltaTime = normal; }
        }

        [UnityTest]
        public IEnumerator RaidBoss_ArrivesRoarsStrikesAndFalls()
        {
            LogAssert.ignoreFailingMessages = true;
            float normal = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 30f;
            try
            {
                // A scheduled raid can outlive the previous Main test, announced or already begun, and bring a second boss here.
                foreach (var raid in Object.FindObjectsByType<BossRaidManager>(FindObjectsSortMode.None))
                    if (raid.State is BossRaidManager.RaidState.Warning or BossRaidManager.RaidState.Active) raid.AbortRaidStateForPersistence();
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/CityIndoor.unity", new LoadSceneParameters(LoadSceneMode.Single));
                for (int i = 0; i < 20; i++) yield return null;

                var prefab = Resources.Load<GameObject>("Prefabs/RaidBoss").GetComponent<RaidBossEnemy>();
                GameObject hero = GameObject.FindWithTag("Player");
                Assert.IsNotNull(hero);
                var from = new Vector3(30f, -8f);
                RaidBossEnemy boss = Object.Instantiate(prefab, from, Quaternion.identity);
                yield return null;
                WorldArtSkin skin = WorldArtSkin.Of(boss.gameObject);
                Assert.IsNotNull(skin);
                Assert.AreEqual("boss_BS001", skin.Id);
                Assert.AreEqual(500f, boss.RemainingHp, "Goblin King (BS001) starts at full HP");
                Assert.AreEqual(30, new UnityEditor.SerializedObject(boss).FindProperty("attackDamage").intValue,
                    "Goblin King base damage before the player's defense");
                Assert.IsTrue(boss.IsArriving);
                Assert.AreEqual(1, Object.FindObjectsByType<WorldEntrance>(FindObjectsSortMode.None).Length, "one boss opens one rift");
                Assert.Less(skin.Emerged, .1f, "it starts in the dark");

                bool roared = false;
                for (int i = 0; i < 90 && boss.IsArriving; i++)
                {
                    roared |= skin.Acting == WorldAct.Roar && skin.Emerged >= 1f;
                    Assert.AreEqual(0f, Vector3.Distance(from, boss.transform.position), .001f, "it waits until it has arrived");
                    yield return null;
                }
                Assert.IsTrue(roared && !boss.IsArriving);
                Assert.AreEqual(1f, skin.Emerged);

                // The hero walks up to it: its scene opens, and the fight goes on where it stood.
                if (OnboardingTitleScreenModal.IsVisible) OnboardingTitleScreenModal.Hide();
                hero.transform.position = boss.transform.position + Vector3.left * 2f;
                for (int i = 0; i < 3 && !BossIntroScene.IsVisible; i++) yield return null;
                Assert.AreEqual("BS001", BossIntroScene.BossId, "no scene for the raid boss");
                Object.FindFirstObjectByType<BossIntroScene>().Skip();
                for (int i = 0; i < 240 && BossIntroScene.IsVisible; i++) yield return null;
                Assert.IsFalse(BossIntroScene.IsVisible);
                Assert.AreEqual(1f, Time.timeScale);

                bool ready = false, struck = false;
                for (int i = 0; i < 240 && !(ready && struck); i++)
                {
                    hero.transform.position = boss.transform.position + Vector3.left * 2f;
                    ready |= skin.Acting == WorldAct.Ready && skin.Picture.sprite.name == "boss_BS001_ready";
                    struck |= skin.Acting == WorldAct.Strike && skin.Picture.sprite.name == "boss_BS001_strike" && skin.Picture.flipX;
                    yield return null;
                }
                Assert.IsTrue(ready, "it winds up");
                Assert.IsTrue(struck, "it strikes towards the hero");

                hero.transform.position = boss.transform.position + Vector3.left * 30f;
                for (int i = 0; i < 20; i++) yield return null;
                boss.TakeHit(5f);
                yield return null;
                Assert.IsTrue(skin.Hurting);
                boss.TakeHit(9999f);
                yield return null;
                Assert.IsTrue(!boss);
                WorldSoul remains = Object.FindObjectsByType<WorldSoul>(FindObjectsSortMode.None).Single();
                for (int i = 0; i < 12; i++) yield return null;
                Assert.AreEqual("boss_BS001_down", remains.Body.sprite.name);
                for (int i = 0; i < 90; i++) yield return null;
                Assert.IsEmpty(Object.FindObjectsByType<WorldEntrance>(FindObjectsSortMode.None), "the rift closes behind it");
            }
            finally { Time.captureDeltaTime = normal; }
        }
    }
}
#endif
