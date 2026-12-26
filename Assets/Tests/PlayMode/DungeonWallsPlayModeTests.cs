#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Combat;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Owner, 2026-12-26: on every floor of the dungeon neither the hero nor a monster nor a floor boss may walk on a wall or through one,
    /// and nobody strikes through one.
    /// </summary>
    public sealed class DungeonWallsPlayModeTests
    {
        private const BindingFlags Own = BindingFlags.Instance | BindingFlags.NonPublic;
        private readonly List<GameObject> made = new();
        private readonly List<Collider2D> elsewhere = new();
        private Scene scene, before;
        private PlayerStats hero, heroBefore;
        private Rigidbody2D body;

        [UnitySetUp]
        public IEnumerator Open()
        {
            if (OnboardingTitleScreenModal.IsVisible) OnboardingTitleScreenModal.Hide();
            heroBefore = PlayerStats.Instance;
            before = SceneManager.GetActiveScene();
            scene = SceneManager.CreateScene(HeroSwapContextRules.DungeonSceneName);
            SceneManager.SetActiveScene(scene);
            Assert.IsTrue(DungeonWallBesideRules.Here);
            // Townsfolk of the scene the tests start from would stand in the middle of these floors.
            foreach (Collider2D other in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
                if (other.enabled) elsewhere.Add(other);
            foreach (Collider2D other in elsewhere) other.enabled = false;
            var go = new GameObject("__WallTest_Hero") { tag = "Player" };
            made.Add(go);
            body = go.AddComponent<Rigidbody2D>();                        // as in Dungeon.unity
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            go.AddComponent<CapsuleCollider2D>().size = new Vector2(.5f, 1f);
            hero = go.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(hero);
            go.AddComponent<PlayerController>();
            yield return null;
            go.GetComponent<PlayerController>().enabled = false;          // the test walks and strikes for it
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            Time.timeScale = 1f;
            foreach (BossIntroScene shown in Object.FindObjectsByType<BossIntroScene>(FindObjectsSortMode.None)) Object.DestroyImmediate(shown.gameObject);
            foreach (GameObject go in made) if (go) Object.DestroyImmediate(go);
            made.Clear();
            foreach (Collider2D other in elsewhere) if (other) other.enabled = true;
            elsewhere.Clear();
            GameObject root = GameObject.Find(DungeonFloorAsciiLayoutRules.LayoutRootName);
            if (root) Object.DestroyImmediate(root);
            if (heroBefore) PlayerStats.SetRuntimeInstance(heroBefore);
            if (before.IsValid() && before.isLoaded) SceneManager.SetActiveScene(before);
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        private static IEnumerator Build(int floor, bool shut = false)
        {
            DungeonFloorLayoutBootstrap.EnsureFloorLayout(floor);
            if (shut) foreach (DungeonBossDoorGate gate in Object.FindObjectsByType<DungeonBossDoorGate>(FindObjectsSortMode.None)) gate.enabled = false;     // as long as monsters are left
            yield return null;
            yield return null;
            Physics2D.SyncTransforms();
        }

        private SimpleEnemy Monster(string id, DungeonFloorBoss boss, Vector2 at)
        {
            GameObject go = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy"), at, Quaternion.identity);
            made.Add(go);
            var enemy = go.GetComponent<SimpleEnemy>();
            DungeonEnemySpawnPhysicsBridge.EnsureWallCollisionReady(go);           // as the game does it (MonsterSpawner, DungeonSystem)
            if (boss != null) enemy.BecomeFloorBoss(boss);
            else
            {
                enemy.ApplySpawnTableMonsterType(id);
                WorldArtDresser.Dress(go.GetComponent<SpriteRenderer>());
            }
            return enemy;
        }

        private void Put(Vector2 at)
        {
            hero.transform.position = at;
            body.position = at;
            body.linearVelocity = Vector2.zero;
            hero.ApplyRuntimeVitals(500, 500, 100, 100);
            Physics2D.SyncTransforms();
        }

        private static bool Open(string[] rows, int column, int row)
        {
            if (row < 0 || row >= rows.Length || column < 0 || column >= rows[row].Length) return false;
            return DungeonFloorAsciiLayoutRules.ParseCell(rows[row][column]) is not (DungeonFloorLayoutCell.Wall or DungeonFloorLayoutCell.Tree or DungeonFloorLayoutCell.BossDoor or DungeonFloorLayoutCell.Empty);
        }

        private static bool Solid(string[] rows, int column, int row) => row >= 0 && row < rows.Length && column >= 0 && column < rows[row].Length
            && DungeonFloorAsciiLayoutRules.ParseCell(rows[row][column]) is DungeonFloorLayoutCell.Wall or DungeonFloorLayoutCell.Tree or DungeonFloorLayoutCell.BossDoor;

        // Every pair of open cells one of which cannot see the other, near enough for a blow.
        private static List<(Vector2 one, Vector2 other)> Pairs(string[] rows)
        {
            var pairs = new List<(Vector2, Vector2)>();
            for (int row = 0; row < rows.Length; row++)
                for (int column = 0; column < rows[row].Length; column++)
                    foreach (Vector2Int way in new[] { Vector2Int.right, Vector2Int.up })
                        for (int far = 2; far <= 3; far++)
                        {
                            if (!Open(rows, column, row) || !Open(rows, column + way.x * far, row + way.y * far)) continue;
                            bool shut = true;
                            for (int i = 1; i < far; i++) shut &= Solid(rows, column + way.x * i, row + way.y * i);
                            Vector2 one = DungeonFloorAsciiLayoutRules.CellToWorld(rows, column, row), other = DungeonFloorAsciiLayoutRules.CellToWorld(rows, column + way.x * far, row + way.y * far);
                            if (shut && Vector2.Distance(one, other) < 2.35f) pairs.Add((one, other));
                        }
            return pairs;
        }

        private float Blow(SimpleEnemy foe)
        {
            var control = hero.GetComponent<PlayerController>();
            typeof(PlayerController).GetField("nextSwing", Own).SetValue(control, 0f);
            float had = foe.RemainingHp;
            typeof(PlayerController).GetMethod("TryAttack", Own).Invoke(control, null);
            return had - foe.RemainingHp;
        }

        private int Bite(SimpleEnemy foe)
        {
            MethodInfo attack = typeof(SimpleEnemy).GetMethod("ApplyAttack", Own);
            FieldInfo last = typeof(SimpleEnemy).GetField("_lastAttackTime", Own), since = typeof(SimpleEnemy).GetField("inRangeSince", Own);
            Assert.Greater(Time.time, SimpleEnemy.WindUp + .1f);
            typeof(PlayerStats).GetField("nextMonsterHit", Own).SetValue(hero, 0f);
            last.SetValue(foe, -100f);
            since.SetValue(foe, -1f);
            int had = hero.CurrentHp;
            attack.Invoke(foe, new object[] { hero });
            if ((float)since.GetValue(foe) >= 0f) since.SetValue(foe, Time.time - SimpleEnemy.WindUp - .1f);          // it winds up: that takes a moment
            attack.Invoke(foe, new object[] { hero });
            return had - hero.CurrentHp;
        }

        [UnityTest]
        public IEnumerator OnEveryFloor_NobodyStrikesThroughAWall()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                yield return Build(floor, shut: true);
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                List<(Vector2 one, Vector2 other)> pairs = Pairs(rows);
                Assert.Greater(pairs.Count, 0, "no wall to try on floor " + floor);
                SimpleEnemy small = Monster("MS00" + (1 + floor % 7), null, pairs[0].other), boss = Monster(null, DungeonFloorBosses.For(floor), pairs[0].other);
                foreach (SimpleEnemy foe in new[] { small, boss }) foe.GetComponent<EnemyChaseAI>().enabled = foe.enabled = false;
                foreach (SimpleEnemy foe in new[] { small, boss })
                {
                    typeof(SimpleEnemy).GetField("arriving", Own).SetValue(foe, 0f);          // they are there, and stay
                    typeof(SimpleEnemy).GetField("currentHp", Own).SetValue(foe, 1000000f);
                }
                foreach (SimpleEnemy foe in new[] { small, boss })
                {
                    (foe == small ? boss : small).gameObject.SetActive(false);
                    foe.gameObject.SetActive(true);
                    int tried = 0;
                    float cell = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows);
                    for (int i = 0; i < pairs.Count; i += Mathf.Max(1, pairs.Count / 24), tried++)
                        foreach (bool turned in new[] { false, true })
                        {
                            // Both as close to the wall as their bodies come.
                            (Vector2 one, Vector2 other) = turned ? (pairs[i].other, pairs[i].one) : pairs[i];
                            Vector2 way = (other - one).normalized;
                            one += way * Mathf.Max(0f, cell * .52f - (Mathf.Abs(way.x) > .5f ? .27f : .52f));
                            other -= way * Mathf.Max(0f, cell * .52f - .49f);
                            string where = $"floor {floor}, {foe.MonsterTypeId}, hero {one}, foe {other}";
                            foe.transform.position = other;
                            foe.GetComponent<Rigidbody2D>().position = other;
                            Put(one);
                            Assert.Zero(Blow(foe), "struck through a wall: " + where);
                            Assert.Zero(Bite(foe), "bitten through a wall: " + where);
                        }
                    Assert.GreaterOrEqual(tried, Mathf.Min(pairs.Count, 12));

                    // The same with nothing between them.
                    Vector2 off = (pairs[0].other - pairs[0].one).normalized * 1.2f;
                    foe.transform.position = (Vector2)hero.transform.position + new Vector2(300f, 0f);
                    Put((Vector2)foe.transform.position - off);
                    Assert.Greater(Blow(foe), 0f, $"floor {floor}: no blow lands on {foe.MonsterTypeId} in the open either");
                    Assert.Greater(Bite(foe), 0, $"floor {floor}: {foe.MonsterTypeId} does not bite in the open either");
                }
            }
        }

        private static bool InWall(Vector2 at, float radius) => DungeonEnemyWallCollisionRules.OverlapsBlockingTerrain(at, radius);

        // How far a figure of this half width stands over the walls beside it, more than the passage makes it.
        private static float OverWall(Vector2 at, float half)
        {
            float Free(Vector2 way)
            {
                float free = half * 2f;
                foreach (RaycastHit2D hit in Physics2D.BoxCastAll(at, new Vector2(.02f, .86f), 0f, way, free, DungeonEnemyWallCollisionRules.BlockingLayerMask))
                    if (!hit.collider.isTrigger) free = Mathf.Min(free, hit.distance);
                return free;
            }
            float left = Free(Vector2.left), right = Free(Vector2.right);
            return Mathf.Min(half, (left + right) * .5f) - Mathf.Min(left, right);
        }

        [UnityTest]
        public IEnumerator OnEveryFloor_TheHeroPushedAtWalls_NeverStandsOnOne()
        {
            SimulationMode2D mode = Physics2D.simulationMode;
            Physics2D.simulationMode = SimulationMode2D.Script;
            try
            {
                for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
                {
                    yield return Build(floor);
                    Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                    var random = new System.Random(20261226 + floor);
                    var starts = new List<Vector2>();
                    for (int row = 0; row < rows.Length; row++)
                        for (int column = 0; column < rows[row].Length; column++)
                            if (Open(rows, column, row)) starts.Add(DungeonFloorAsciiLayoutRules.CellToWorld(rows, column, row));
                    Vector2[] ways = { Vector2.up, Vector2.down, Vector2.left, Vector2.right, new Vector2(1f, 1f).normalized, new Vector2(-1f, 1f).normalized, new Vector2(1f, -1f).normalized, new Vector2(-1f, -1f).normalized };
                    for (int walk = 0; walk < 24; walk++)
                    {
                        Vector2 start = starts[random.Next(starts.Count)], at = start;
                        int over = 0;
                        Put(start);
                        foreach (int turn in new[] { random.Next(8), random.Next(8), random.Next(8) })
                            for (int i = 0; i < 40; i++)
                            {
                                body.linearVelocity = Vector2.zero;
                                body.MovePosition(PlayerMovementBlockingBridge.ResolvePosition(body, ways[turn] * .08f));
                                Physics2D.Simulate(.02f);
                                Vector2 now = body.position;
                                string where = $"floor {floor}, from {start} going {ways[turn]}, at {now}";
                                Assert.Less(Vector2.Distance(at, now), .2f, "leapt: " + where);
                                Assert.IsFalse(InWall(now, .2f), "in a wall: " + where);
                                Assert.IsFalse(InWall(now + Vector2.down * .40f, .02f), "feet on a wall: " + where);          // two pixels: the body is stopped a step late
                                over = OverWall(now, DungeonWallBesideRules.HeroHalf) > .1f ? over + 1 : 0;
                                Assert.Less(over, 8, "a shoulder stays over a wall: " + where);                                // round a corner it takes a few steps
                                at = now;
                            }
                    }
                }
            }
            finally { Physics2D.simulationMode = mode; }
        }

        private static BoxCollider2D Door() => Object.FindFirstObjectByType<DungeonBossDoorGate>().GetComponent<BoxCollider2D>();

        // The hero runs one way for a while, with real steps of physics. How far up they came.
        private float Run(Vector2 from, Vector2 way, int steps)
        {
            Put(from);
            float highest = from.y;
            for (int i = 0; i < steps; i++)
            {
                body.linearVelocity = Vector2.zero;
                body.MovePosition(PlayerMovementBlockingBridge.ResolvePosition(body, way * .08f));
                Physics2D.Simulate(.02f);
                highest = Mathf.Max(highest, body.position.y);
            }
            return highest;
        }

        [UnityTest]
        public IEnumerator TheBossDoor_ShutsItsWholeDoorway_AndOpensTheWholeOfIt()
        {
            SimulationMode2D mode = Physics2D.simulationMode;
            Physics2D.simulationMode = SimulationMode2D.Script;
            try
            {
                for (int floor = 1; floor < DungeonFloorAscendRules.MaxFloor; floor++)
                {
                    yield return Build(floor, shut: true);
                    Assert.IsTrue(DungeonBossDoorRules.TryGetGap(floor, out Rect gap));
                    BoxCollider2D door = Door();
                    Assert.IsTrue(door.enabled, "floor " + floor);
                    Assert.LessOrEqual(door.bounds.min.x, gap.xMin, $"floor {floor}: a slit on the left");
                    Assert.GreaterOrEqual(door.bounds.max.x, gap.xMax, $"floor {floor}: a slit on the right");
                    foreach (bool open in new[] { false, true })
                    {
                        if (open)
                        {
                            door.GetComponent<DungeonBossDoorGate>().enabled = true;          // no monster is left
                            yield return null;
                            Physics2D.SyncTransforms();
                            Assert.IsFalse(door.enabled, $"floor {floor}: the door stays shut");
                        }
                        for (int i = 0; i <= 8; i++)
                        {
                            var from = new Vector2(Mathf.Lerp(gap.xMin + .3f, gap.xMax - .3f, i / 8f), gap.yMin - .7f);
                            foreach (float aside in open ? new[] { 0f } : new[] { 0f, -1f, 1f })
                            {
                                float up = Run(from, new Vector2(aside, 1f).normalized, open ? 40 : 60);
                                if (open) Assert.Greater(up, gap.yMax + .3f, $"floor {floor}: no way through the open door from {from}");
                                else Assert.Less(up, gap.center.y, $"floor {floor}: past the shut door from {from}, leaning {aside}");
                            }
                        }
                    }
                }
            }
            finally { Physics2D.simulationMode = mode; }
        }

        [UnityTest]
        public IEnumerator TheBossDoor_WaitsForTheLastMonster_ButLocksNobodyInWhoComesBackDownTheStairs()
        {
            var spawner = new GameObject("__WallTest_Spawner").AddComponent<MonsterSpawner>();
            made.Add(spawner.gameObject);
            spawner.transform.position = new Vector3(300f, 0f);
            spawner.SetFallbackSpawnCount(1);
            spawner.SpawnAll();
            foreach (SimpleEnemy one in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) if (one.transform.position.x > 200f) made.Add(one.gameObject);
            Assert.AreEqual(1, spawner.MinionCount);
            Assert.AreSame(spawner, Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include));
            for (int floor = 1; floor < DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Put(new Vector2(0f, -50f));
                yield return Build(floor);
                Assert.IsTrue(DungeonBossDoorRules.TryGetGap(floor, out Rect gap));
                for (int i = 0; i < 4; i++) yield return null;
                Assert.IsTrue(Door().enabled, $"floor {floor}: open although a monster lives");
                Put(gap.center + Vector2.up * 1.5f);
                yield return null;
                yield return null;
                Assert.IsFalse(Door().enabled, $"floor {floor}: the hero is locked in");
                Put(gap.center + Vector2.down * 1.5f);
                yield return null;
                yield return null;
                Assert.IsFalse(Door().enabled, $"floor {floor}: it falls shut behind them");
            }
        }

        [UnityTest]
        public IEnumerator OnEveryFloor_MonstersAndBossesWhoChaseTheHero_NeverStandOnAWall()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                yield return Build(floor);
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                var chasers = new List<SimpleEnemy>();
                Assert.IsTrue(DungeonFloorLayoutBootstrap.TryGetSpawnZonePositions(floor, out IReadOnlyList<Vector3> zones));
                for (int i = 0; i < 7; i++) chasers.Add(Monster("MS00" + (i + 1), null, zones[i % zones.Count]));
                Vector2 den = DungeonFloorAsciiLayoutRules.GetFirstCellWorld(floor, DungeonFloorLayoutCell.BossSpawn, Vector3.zero);
                SimpleEnemy boss = Monster(null, DungeonFloorBosses.For(floor), den);
                Object.Destroy(boss.GetComponent<BossMeeting>());          // it does not wait to be met
                chasers.Add(boss);
                yield return null;
                foreach (SimpleEnemy one in chasers)
                {
                    one.GetComponent<EnemyChaseAI>().SetDetectionRadiusFromSpawner(60f);
                    one.enabled = false;                                   // they only walk
                }

                Time.timeScale = 6f;
                float leapt = 0f, nearest = 1f;
                int longest = 0;
                string leaper = "", nearer = "", stander = "";
                var was = new Vector2[chasers.Count];
                var over = new int[chasers.Count];
                var room = new float[chasers.Count];                       // some come out in a nook narrower than themselves
                for (int i = 0; i < was.Length; i++)
                {
                    was[i] = chasers[i].GetComponent<Rigidbody2D>().position;
                    room[i] = DungeonEnemyWallCollisionRules.Clearance(was[i], .47f, out _);
                }
                foreach (Vector2 corner in new[] { new Vector2(-16f, 9f), new Vector2(16f, -9f), new Vector2(-16f, -9f) })
                {
                    Put(corner);
                    for (float end = Time.time + 5f; Time.time < end;)
                    {
                        yield return new WaitForFixedUpdate();
                        for (int i = 0; i < chasers.Count; i++)
                        {
                            SimpleEnemy one = chasers[i];
                            Vector2 at = one.GetComponent<Rigidbody2D>().position;
                            string where = $"{one.MonsterTypeId} at {at}, was at {was[i]}, hero at {corner}";
                            if (Vector2.Distance(was[i], at) is var step && step > leapt) (leapt, leaper) = (step, where);
                            was[i] = at;
                            float clear = DungeonEnemyWallCollisionRules.Clearance(at, 1f, out _) - room[i];
                            if (clear < nearest) (nearest, nearer) = (clear, where);
                            room[i] = Mathf.Min(.47f, room[i] + Mathf.Max(0f, clear));
                            over[i] = OverWall(at, DungeonWallBesideRules.HalfOf(one.gameObject)) > .3f ? over[i] + 1 : 0;
                            if (over[i] > longest) (longest, stander) = (over[i], where);
                        }
                    }
                }
                Time.timeScale = 1f;
                foreach (SimpleEnemy one in chasers) Object.DestroyImmediate(one.gameObject);
                TestContext.WriteLine($"[WallTest] floor {floor}: longest leap {leapt:0.000} ({leaper}); nearest to a wall {nearest:0.000} more than before ({nearer}); over a side wall for {longest} steps ({stander})");
                Assert.Less(leapt, .2f, $"floor {floor}, leapt: {leaper}");
                Assert.Greater(nearest, -.01f, $"floor {floor}, into a wall: {nearer}");
                Assert.Less(longest, 75, $"floor {floor}, stays over a side wall: {stander}");
            }
        }
    }
}
#endif
