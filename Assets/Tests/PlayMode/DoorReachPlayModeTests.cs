#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// A door is solid, yet the hero gets close enough to use it (owner 2026-12-24). The hero walks as far as anybody can from where they stand,
    /// goes up to every door, gate, well and keeper there is, and E must then mean that one.
    /// </summary>
    public sealed class DoorReachPlayModeTests
    {
        private const float Step = .25f;

        // Whatever is used with E and stays where it is. What grows, drops or walks about has tests of its own.
        private static readonly HashSet<string> Used = new()
        {
            "BarnExitPortal", "LivestockBarnEntrance", "WellInteract", "FarmInteraction", "NolandLakeMerchantNpc", "MikChangShopInteractable",
            "UtilityBuildingInteractable", "HouseInteraction", "CityExitPortal", "TrashCanInteract", "LoanSharkShopEntrance", "LakeForestExitWarp",
            "LoanSharkApeCityInteractable", "ForestLakeZoneEntryWarp", "LakeNolandShopEntryDoor", "ShopInteriorDoor", "ForestExitPortal", "DungeonGate",
            "CommerceHubWarp", "ForestZoneWarp", "ZincraeNightMarketInteractable", "ZincraeNotePropInteractable", "NpcShopMerchantNpc", "KappaNpc",
            "DungeonFloorEscapeExitInteractable", "DungeonFloorExitPortalInteractable", "DungeonFloorStairsInteractable", "DungeonFloorDescendWarpInteractable",
            "DungeonTreasureChest",
        };

        private static readonly string[] Lots = { "RS001", "EC001", "SV001", "AM001", "PR001", "WT001", "UT001", "AF001", "FP001" };

        private PlacedBuildingSnapshot[] before;

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (before != null && BuildingSystem.Instance) BuildingSystem.Instance.RestorePlacementsFromSave(before);
            before = null;
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheDoors"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        [Timeout(170000)]
        public IEnumerator EveryDoor_IsReached_AndAnswersToE([Values("Main", "CityIndoor", "ForestZone", "LakeZone", "Dungeon", "Barn")] string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSecondsRealtime(1.5f);
            if (Object.FindFirstObjectByType<FantasyMerchant.Environment.GameClock>() is { } clock) clock.SetTime(11, 0);
            // Load restoration runs for 90 rendered frames. A wall-clock delay is insufficient on a busy QA machine.
            if (scene == "Main")
            {
                for (int frame=0; frame<120 && PlayerPositionMainLateApplyBridge.HasPendingRestore; frame++)
                    yield return null;
                Assert.False(PlayerPositionMainLateApplyBridge.HasPendingRestore, "Saved position never settled");
            }
            if (scene == "Main" && BuildingSystem.Instance)
            {
                before = BuildingSystem.Instance.CapturePlacementsForSave();
                BuildingSystem.Instance.RestorePlacementsFromSave(Lots.Select((id, i) => new PlacedBuildingSnapshot
                    { instanceGuid = $"door{i}-aaaa-bbbb", buildingId = id, worldX = -40f + i * 7f, worldY = -20f, placementSceneName = "Main", placedDay = 1 }).ToArray());
            }
            yield return new WaitForSecondsRealtime(1f);

            Rigidbody2D hero = GameObject.FindGameObjectsWithTag("Player").Select(o => o.GetComponent<Rigidbody2D>()).First(b => b && b.gameObject.activeInHierarchy);
            Collider2D own = hero.GetComponentInChildren<Collider2D>();
            Physics2D.SyncTransforms();
            float radius = WorldMovementBlockingRules.ResolveBodyRadius(hero, own);
            HashSet<Vector2Int> open = Walk(hero.position, own, radius);

            var shut = new List<string>();
            var seen = new List<string>();
            foreach (MonoBehaviour door in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (!Used.Contains(door.GetType().Name) || !door.isActiveAndEnabled) continue;
                Collider2D zone = door.GetComponents<Collider2D>().FirstOrDefault(c => c.isTrigger && c.enabled);
                if (!zone) continue;
                string name = $"{door.GetType().Name} {door.name} {(Vector2)door.transform.position}";
                Vector2 at = Vector2.positiveInfinity;
                float best = float.MaxValue;
                int room = 0;
                Bounds round = zone.bounds;
                for (int x = Mathf.FloorToInt((round.min.x - 1f) / Step); x <= Mathf.CeilToInt((round.max.x + 1f) / Step); x++)
                    for (int y = Mathf.FloorToInt((round.min.y - 1f) / Step); y <= Mathf.CeilToInt((round.max.y + 1f) / Step); y++)
                    {
                        if (!open.Contains(new Vector2Int(x, y))) continue;
                        Vector2 spot = new Vector2(x, y) * Step;
                        if ((zone.ClosestPoint(spot + own.offset) - spot - own.offset).magnitude > radius * .6f) continue;
                        room++;
                        float far = (spot - (Vector2)door.transform.position).sqrMagnitude;
                        if (far < best) (best, at) = (far, spot);
                    }
                if (best == float.MaxValue)
                {
                    var things = Physics2D.OverlapAreaAll((Vector2)round.min + Vector2.down, round.max).Where(c => !c.isTrigger).Select(c => $"{(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name} {c.bounds.min:0.0}..{c.bounds.max:0.0}");
                    shut.Add($"{name} cannot be reached, {round.min:0.0}..{round.max:0.0}: " + string.Join(", ", things));
                    continue;
                }
                if (room < 8) shut.Add($"{name} can only be used from {room} spots");
                foreach (WorldBody passer in WorldBodies.All.Where(b => b && b.transform.parent && b.transform.parent.name.StartsWith("Pedestrian_") && Vector2.Distance(b.Feet, at + WorldBodies.HeroFeet) < 1.5f).ToList())
                    passer.transform.parent.gameObject.SetActive(false); // the hero is set down here, not walked, and must not land on somebody
                foreach (SimpleEnemy monster in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None).Where(m => Vector2.Distance(m.transform.position, at) < 3f))
                    monster.gameObject.SetActive(false); // nor beside a monster, whose solid body would press against them
                ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, at);
                PlayerPositionMovementClampSafeSyncBridge.Sync(hero.gameObject, at); // or whoever brushes past sends the hero back to where they last stood
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                yield return null;
                Assert.Less(Vector2.Distance(hero.position, at), .3f, $"{scene}: the hero does not stay before {name}, but goes from {at} to {hero.position}; by them "
                    + string.Join(", ", WorldBodies.All.Where(b => Vector2.Distance(b.Feet, at) < 2.5f).Select(b => $"{b.transform.parent?.name}/{b.name} {b.Feet}"))
                    + "; " + string.Join(", ", Physics2D.OverlapCircleAll(at, 1f).Where(c => !c.isTrigger).Select(c => $"{c.name} {c.bounds.min:0.0}..{c.bounds.max:0.0}")));
                MonoBehaviour answers = Answers(hero.position);
                seen.Add($"{name}: {Mathf.Sqrt(best):0.00} away, {room} spots, E means {(answers ? answers.GetType().Name + " " + answers.name : "nothing")}");
                if (answers != door && !(answers && Vector2.Distance(answers.transform.position, door.transform.position) < 2.5f && Used.Contains(answers.GetType().Name))) shut.Add(seen[^1]);
            }
            Debug.Log($"[Doors] {scene}\n" + string.Join("\n", seen));
            Assert.IsNotEmpty(seen, scene);
            Assert.IsEmpty(shut, $"{scene}: " + string.Join("; ", shut));
        }

        /// <summary>The way down lies in the forest only. The old one of the home scene must be gone each time the hero comes home.</summary>
        [UnityTest]
        [Timeout(60000)]
        public IEnumerator Home_HasNoLeftoverDungeonGate_HoweverOftenTheHeroComesHome()
        {
            LogAssert.ignoreFailingMessages = true;
            foreach (string scene in new[] { "Main", "ForestZone", "Main", "CityIndoor", "Main" })
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return new WaitForSecondsRealtime(.4f);
                int gates = Object.FindObjectsByType<DungeonGate>(FindObjectsSortMode.None).Count(g => g.isActiveAndEnabled);
                Assert.AreEqual(scene == "ForestZone" ? 1 : 0, gates, scene);
            }
        }

        // Every spot the hero gets to on foot, a quarter of a step apart.
        private static HashSet<Vector2Int> Walk(Vector2 from, Collider2D own, float radius)
        {
            Vector2Int start = Vector2Int.RoundToInt(from / Step);
            var open = new HashSet<Vector2Int> { start };
            var next = new Queue<Vector2Int>();
            next.Enqueue(start);
            var been = new HashSet<Vector2Int>(open);
            List<WorldBody> folk = WorldBodies.All.Where(b => b && b.Stands).ToList();
            Vector2 feet = WorldBodies.HeroFeet;
            while (next.Count > 0 && open.Count < 260000)
            {
                Vector2Int at = next.Dequeue();
                foreach (Vector2Int way in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    Vector2Int to = at + way;
                    if (!been.Add(to)) continue;
                    Vector2 spot = (Vector2)to * Step;
                    if (WorldMovementBlockingRules.WouldBlockPosition(spot, radius, 0, own)) continue;
                    if (folk.Any(b => WorldBodies.Enters(spot + feet + Vector2.one * 9f, spot + feet, b.Feet, b.Room))) continue;
                    open.Add(to);
                    next.Enqueue(to);
                }
            }
            return open;
        }

        // The one the E key would go to from here.
        private static MonoBehaviour Answers(Vector2 at)
        {
            const BindingFlags any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
            object chosen = typeof(InteractionManager).GetMethod("PickClosest", any).Invoke(InteractionManager.Instance, new object[] { (Vector3)at });
            return chosen?.GetType().GetField("owner", any).GetValue(chosen) as MonoBehaviour;
        }
    }
}
#endif
