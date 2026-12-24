#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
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
        public IEnumerator RaidBoss_ArrivesRoarsStrikesAndFalls()
        {
            LogAssert.ignoreFailingMessages = true;
            float normal = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 30f;
            try
            {
                // A scheduled raid warning can outlive the previous Main test and spawn a second boss here.
                foreach (var raid in Object.FindObjectsByType<BossRaidManager>(FindObjectsSortMode.None))
                    if (raid.State == BossRaidManager.RaidState.Warning) raid.AbortRaidStateForPersistence();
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
