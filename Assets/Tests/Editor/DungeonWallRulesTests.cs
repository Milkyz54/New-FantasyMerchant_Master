using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Owner, 2026-12-26: in the dungeon nobody walks on a wall, walks through one or strikes through one.</summary>
    public sealed class DungeonWallRulesTests
    {
        private static readonly Vector2 Far = new(700f, 700f);     // away from whatever other tests leave behind
        private readonly List<GameObject> made = new();

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in made) Object.DestroyImmediate(go);
            made.Clear();
        }

        private GameObject Wall(Vector2 middle, Vector2 size, bool trigger = false)
        {
            GameObject go = Somebody("TestWall", middle);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            box.isTrigger = trigger;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(go);
            Physics2D.SyncTransforms();
            return go;
        }

        private GameObject Somebody(string name, Vector2 at)
        {
            var go = new GameObject(name);
            go.transform.position = Far + at;
            made.Add(go);
            Physics2D.SyncTransforms();
            return go;
        }

        // Walks on until nothing changes any more.
        private static Vector2 Walk(Vector2 at, Vector2 way, float half, int steps = 100)
        {
            for (int i = 0; i < steps; i++) at = DungeonWallBesideRules.Keep(Far + at, Far + at + way * .08f, half) - Far;
            return at;
        }

        [Test]
        public void AWallBetweenTwo_IsSeen_AndTheirOwnBodiesAndTriggersAreNot()
        {
            Component hero = Somebody("Hero", Vector2.zero).transform, foe = Somebody("Foe", Vector2.right * 2f).transform;
            foe.gameObject.AddComponent<CircleCollider2D>().radius = .5f;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(foe.gameObject);
            Assert.IsFalse(DungeonWallBetweenRules.Between(hero, foe), "nothing stands between them");
            GameObject wall = Wall(Vector2.right, new Vector2(.7f, 3f), true);
            Assert.IsFalse(DungeonWallBetweenRules.Between(hero, foe), "a pool of lava is no wall");
            wall.GetComponent<BoxCollider2D>().isTrigger = false;
            Assert.IsTrue(DungeonWallBetweenRules.Between(hero, foe));
            Assert.IsTrue(DungeonWallBetweenRules.Between(foe, hero));
            Assert.IsTrue(DungeonWallBetweenRules.Between(Far, Far + Vector2.right * 2f));
        }

        [Test]
        public void TwoCellsOfAWall_LeaveNoSlitToStrikeThrough()
        {
            Component hero = Somebody("Hero", Vector2.zero).transform, foe = Somebody("Foe", Vector2.right * 2f).transform;
            Wall(new Vector2(1f, .5f), new Vector2(.96f, .96f));
            Wall(new Vector2(1f, -.5f), new Vector2(.96f, .96f));
            Assert.IsTrue(DungeonWallBetweenRules.Between(hero, foe));
        }

        [Test]
        public void BesideAWall_TheWholeFigureStaysOffIt([Values(.42f, 1.1f, 1.9f)] float half, [Values(-1, 1)] int side)
        {
            Wall(new Vector2(side * 4f, 0f), new Vector2(2f, 30f));    // begins at 3
            Vector2 at = Walk(Vector2.zero, Vector2.right * side, half);
            Assert.AreEqual(3f - half, at.x * side, .1f);
            at = Walk(new Vector2(side * 2.7f, -4f), Vector2.up, half);
            Assert.AreEqual(3f - half, at.x * side, .05f, "along the wall as well");
            Assert.Greater(at.y, 3.5f, "and they still get on");
        }

        [Test]
        public void InADoorNarrowerThanTheFigure_ItKeepsToTheMiddle_AndGetsThrough()
        {
            Wall(new Vector2(-5.37f, 0f), new Vector2(10f, .7f));
            Wall(new Vector2(5.37f, 0f), new Vector2(10f, .7f));       // an opening of .74
            Vector2 at = Walk(new Vector2(.12f, -1.5f), Vector2.up, .42f, 19);
            Assert.AreEqual(0f, at.x, .03f, "in the door");
            at = Walk(at, Vector2.up, .42f, 30);
            Assert.Greater(at.y, 1.5f);
        }

        [Test]
        public void WhoeverStandsStill_IsNotPushed()
        {
            Wall(new Vector2(1f, 0f), new Vector2(1f, 3f));
            Vector2 at = Far + Vector2.right * .3f;
            Assert.AreEqual(at, DungeonWallBesideRules.Keep(at, at, .42f));
        }

        [Test]
        public void PutBackOutOfAWall_NobodyLandsOnItsFarSide()
        {
            Wall(new Vector2(1f, 0f), new Vector2(.7f, 6f));
            const float body = DungeonEnemyWallCollisionRules.DefaultBodyRadius;
            for (float x = .2f; x < 1.5f; x += .05f)
            {
                Vector2 put = DungeonEnemyWallCollisionRules.ResolveSafePosition(Far + Vector2.right * x, Far, body) - Far;
                Assert.Less(put.x, .7f, $"pushed in as far as {x}");
            }
        }
    }
}
