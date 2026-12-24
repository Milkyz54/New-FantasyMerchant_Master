#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Whoever goes through a gate stands straight before the gate on the other side, and stays there.</summary>
    public sealed class GateArrivalPlayModeTests
    {
        [UnityTearDown]
        public IEnumerator Leave()
        {
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheJourney"));
            yield return SceneManager.UnloadSceneAsync(last);
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator TheHero_StandsBeforeTheGateTheyCameThrough()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSecondsRealtime(1f);

            yield return Through("CommerceHubGate", typeof(CommerceHubWarp), "EnterCity", "CityIndoor", "CityExitDoor");
            yield return Through("CityExitDoor", typeof(CityExitPortal), "ExitToMain", "Main", "CommerceHubGate");
            yield return Through("ForestZoneGate", typeof(ForestZoneWarp), "EnterForest", "ForestZone", "ForestExitPortal");
            yield return Through("LakeZoneGate", typeof(ForestLakeZoneEntryWarp), "EnterLake", "LakeZone", "LakeForestExitGate");
            yield return Through("LakeForestExitGate", typeof(LakeForestExitWarp), "ExitToForest", "ForestZone", "LakeZoneGate");
            yield return Through("DungeonGate", typeof(DungeonGate), "Interact", "Dungeon", null);
            DungeonSystem dungeon = UnityEngine.Object.FindFirstObjectByType<DungeonSystem>(FindObjectsInactive.Include);
            Assert.IsNotNull(dungeon, "no way out of the dungeon");
            dungeon.RequestExitFromDungeon();
            yield return Arrive("DungeonGate", "ForestZone", "DungeonGate");
            yield return Through("ForestExitPortal", typeof(ForestExitPortal), "ExitToMain", "Main", "ForestZoneGate");
        }

        private static IEnumerator Through(string gate, Type script, string way, string scene, string before)
        {
            GameObject host = GameObject.Find(gate);
            Assert.IsNotNull(host, gate + " is not here");
            Component warp = host.GetComponent(script);
            Assert.IsNotNull(warp, gate + " has no " + script.Name);
            // From the left of the gate, so that standing where one was does not pass for standing before it.
            GameObject hero = Hero();
            ZoneSceneTeleport.ApplyToPlayer(hero, host.transform.position + new Vector3(-.8f, .2f, 0f));
            // A story that opens on the first day holds the world still; whoever walks to a gate has closed it.
            Time.timeScale = 1f;
            for (int i = 0; i < 4; i++) yield return new WaitForFixedUpdate();
            const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            System.Reflection.MethodInfo use = script.GetMethod(way, any, null, Type.EmptyTypes, null);
            Assert.IsNotNull(use, script.Name + " cannot be used");
            use.Invoke(warp, null);
            yield return Arrive(gate, scene, before);
        }

        private static IEnumerator Arrive(string from, string scene, string before)
        {
            for (float t = 0f; t < 20f && SceneManager.GetActiveScene().name != scene; t += Time.unscaledDeltaTime) yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, $"{from} leads nowhere (hero at {Hero().transform.position}, pace {Time.timeScale})");
            yield return new WaitForSecondsRealtime(2f);
            // Counted in frames, so on a busy machine it takes longer than two seconds.
            for (float t = 0f; t < 20f && ZoneWarpReturnLateApplyBridge.HasPending; t += Time.unscaledDeltaTime) yield return null;
            if (before == null) yield break;
            GameObject host = GameObject.Find(before);
            Assert.IsNotNull(host, before);
            Vector2 at = Hero().transform.position, gate = host.transform.position;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name, from + " sent the hero straight back");
            Assert.Less(Mathf.Abs(at.x - gate.x), .15f, $"{from} to {scene}: beside {before} ({at}, gate {gate})");
            Assert.AreEqual(gate.y - ZoneReturnAnchorRules.GateClearance, at.y, .15f, $"{from} to {scene}: not before {before} ({at}, gate {gate})");
            Bounds trigger = host.GetComponents<Collider2D>().First(c => c.isTrigger).bounds;
            Assert.IsFalse(trigger.Intersects(Hero().GetComponent<Collider2D>().bounds), before + " is entered again on arrival");
            Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(at, .3f, Hero().GetComponent<Collider2D>()), "something stands where the hero arrives before " + before);
        }

        private static GameObject Hero() => GameObject.FindGameObjectsWithTag("Player").First(o => o.GetComponent<Rigidbody2D>());
    }
}
#endif
