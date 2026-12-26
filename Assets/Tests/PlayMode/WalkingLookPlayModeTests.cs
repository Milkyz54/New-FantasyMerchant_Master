#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// The owner's playtest of 2026-12-25: W shows the hero's back, the monsters of the dungeon walk smoothly, loot lies there smaller.
    /// </summary>
    public sealed class WalkingLookPlayModeTests
    {
        private static readonly FieldInfo Move = typeof(PlayerController).GetField("moveInput", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo Facing = typeof(PlayerController).GetField("lastDir", BindingFlags.Instance | BindingFlags.NonPublic);
        // Away from every zone, but not further: at 700 and 900 the numbers are so coarse that whoever stands still trembles by .0001, which is a step.
        private static readonly Vector3 Far = new(-200f, 250f);

        private readonly List<GameObject> made = new(), others = new();
        private PlayerStats heroBefore;
        private System.Action putBack;

        /// <summary>Holds the keys down.</summary>
        [DefaultExecutionOrder(1)]
        private sealed class Keys : MonoBehaviour
        {
            public PlayerController hero;
            public Vector2 way;

            private void Update()
            {
                Move.SetValue(hero, way.normalized);
                if (way != Vector2.zero) Facing.SetValue(hero, way.normalized);
            }
        }

        [SetUp]
        public void SetUp()
        {
            heroBefore = PlayerStats.Instance;
            // The test before may have left a zone open, and its hero is the one the monsters would find.
            others.Clear();
            foreach (GameObject other in GameObject.FindGameObjectsWithTag("Player"))
            {
                other.SetActive(false);
                others.Add(other);
            }
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureFramerate = 0;
            putBack?.Invoke();
            putBack = null;
            foreach (GameObject go in made) if (go) Object.DestroyImmediate(go);
            made.Clear();
            foreach (GameObject other in others) if (other) other.SetActive(true);
            if (heroBefore) PlayerStats.SetRuntimeInstance(heroBefore);
        }

        private GameObject Make(string name, Vector3 at)
        {
            var go = new GameObject(name);
            go.transform.position = at;
            made.Add(go);
            return go;
        }

        private GameObject Hero(Vector3 at)
        {
            GameObject hero = Make("__WalkTest_Hero", at);
            hero.tag = "Player";
            var body = hero.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            hero.AddComponent<SpriteRenderer>();
            PlayerStats.SetRuntimeInstance(hero.AddComponent<PlayerStats>());
            return hero;
        }

        private GameObject Monster(Vector3 at, float speed)
        {
            GameObject mob = Make("__WalkTest_Mob", at);
            mob.AddComponent<SpriteRenderer>();
            var body = mob.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            mob.AddComponent<EnemyChaseAI>().SetMoveSpeed(speed);
            mob.GetComponent<EnemyChaseAI>().SetDetectionRadiusFromSpawner(60f);
            DungeonEnemySpawnPhysicsBridge.EnsureWallCollisionReady(mob);
            WorldArt.Stand(mob, "mob_MS002");
            return mob;
        }

        [UnityTest]
        public IEnumerator GoingUp_ShowsTheBack_AndEveryOtherWayTheFace()
        {
            MerchantLook.Wear(MerchantLook.Current);
            HeroUnlockStateSystem roster = HeroUnlockStateSystem.Instance ? HeroUnlockStateSystem.Instance : Make("__WalkTest_Roster", Far).AddComponent<HeroUnlockStateSystem>();
            string[] had = roster.CaptureUnlockedHeroIds();
            string active = roster.ActiveHeroId;
            putBack = () => { if (roster) roster.ApplyUnlockedHeroIds(had, active); };
            foreach (string who in new[] { "HR000", "HR003" })
            {
                roster.ApplyUnlockedHeroIds(new[] { "HR000", "HR003" }, who);
                string id = WorldArtCatalog.Hero(who);
                GameObject body = Hero(Far);
                var hero = body.AddComponent<PlayerController>();
                var keys = body.AddComponent<Keys>();
                keys.hero = hero;
                WorldArtSkin skin = WorldArt.Stand(body, id);
                Time.captureFramerate = 60;
                string Seen() => skin.Picture.sprite.name;
                IEnumerator Go(Vector2 way, int frames)
                {
                    keys.way = way;
                    for (int i = 0; i < frames; i++) yield return null;
                }

                yield return Go(Vector2.zero, 10);
                Assert.IsFalse(skin.Away);
                yield return Go(Vector2.up, 8);
                var steps = new List<string>();
                for (int i = 0; i < 40; i++)
                {
                    yield return null;
                    steps.Add(Seen());
                }

                Assert.IsTrue(steps.All(s => s.StartsWith(id + WorldArtSkin.BackSuffix + "-")), string.Join(" ", steps));
                Assert.AreEqual(8, steps.Distinct().Count(), string.Join(" ", steps));
                Assert.IsFalse(steps.Contains(id + WorldArtSkin.BackSuffix + "-0"), "The hero stops in the middle of a walk");
                yield return Go(Vector2.zero, 15);
                Assert.AreEqual(id + WorldArtSkin.BackSuffix + "-0", Seen(), "The hero turns round as soon as W is let go");
                foreach (Vector2 way in new[] { Vector2.down, Vector2.right, Vector2.left, new Vector2(1f, 1f), new Vector2(-1f, 1f) })
                {
                    yield return Go(Vector2.up, 10);
                    Assert.IsTrue(skin.Away);
                    yield return Go(way, 10);
                    StringAssert.StartsWith(id + WorldArtSkin.WalkSuffix + "-", Seen(), "On the way " + way);
                    if (way.x != 0f) Assert.AreEqual(way.x < 0f, skin.Picture.flipX, "On the way " + way);
                }

                Object.DestroyImmediate(body);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AMonster_IsAsFastAtEveryPictureRate_AndDoesNotTremble()
        {
            const float speed = 2.5f;
            foreach (int rate in new[] { 30, 60, 144 })
            {
                Time.captureFramerate = rate;
                Hero(Far + Vector3.right * 30f);
                Transform mob = Monster(Far, speed).transform;
                WorldArtSkin skin = WorldArtSkin.Of(mob.gameObject);
                for (int i = 0; i < rate / 5; i++) yield return null;
                var steps = new List<string>();
                var places = new List<float> { mob.position.x };
                for (int i = 0; i < rate; i++)
                {
                    yield return null;
                    steps.Add(skin.Picture.sprite.name);
                    places.Add(mob.position.x);
                }

                Assert.AreEqual(speed * EnemyChaseAI.Pace, places[^1] - places[0], .06f, rate + " pictures a second");
                float even = speed * EnemyChaseAI.Pace / rate;
                for (int i = 1; i < places.Count; i++)
                    Assert.AreEqual(even, places[i] - places[i - 1], even * .1f, $"{rate} pictures a second: it jerks at picture {i}");
                Assert.IsTrue(steps.All(s => s.StartsWith("mob_MS002" + WorldArtSkin.WalkSuffix)), string.Join(" ", steps));
                Assert.AreEqual(8, steps.Distinct().Count());
                for (int i = 1; i < steps.Count; i++) Assert.LessOrEqual((steps[i][^1] - steps[i - 1][^1] + 8) % 8, 1, "It skipped a picture: " + string.Join(" ", steps));
                foreach (GameObject go in made) Object.DestroyImmediate(go);
                made.Clear();
            }
        }

        [UnityTest]
        public IEnumerator AMonster_WalksRoundATree_WithoutAJump()
        {
            Time.captureFramerate = 60;
            GameObject hero = Hero(Far + Vector3.right * 6f);
            GameObject tree = Make("__WalkTest_Tree", Far + Vector3.right * 3f);
            tree.AddComponent<BoxCollider2D>().size = Vector2.one;
            DungeonFloorLayoutPhysics.ApplyGroundLayer(tree);
            Transform mob = Monster(Far, 2.5f).transform;
            Vector2 last = mob.position;
            float largest = 0f, furthest = 0f;
            for (int i = 0; i < 420; i++)
            {
                yield return null;
                largest = Mathf.Max(largest, Vector2.Distance(last, mob.position));
                last = mob.position;
                furthest = Mathf.Max(furthest, last.x - Far.x);
            }

            Assert.Less(largest, .07f, "It jumped.");
            Assert.Greater(furthest, 4.4f, "It never got past the tree.");
            Assert.Less(Vector2.Distance(last, hero.transform.position), 1.6f, "It did not reach the hero.");
        }

        [UnityTest]
        public IEnumerator Loot_LiesSmallerThanInTheBag_AndIsPickedUpFromAsFar()
        {
            GameObject drop = Make("__WalkTest_Loot", Far);
            drop.AddComponent<DungeonItemPickup>().Initialize("IronOre", 1, null);
            yield return null;
            WorldArtDresser.Dress(drop.GetComponent<SpriteRenderer>());
            SpriteRenderer picture = WorldArtSkin.Of(drop).Picture;
            Assert.AreEqual(picture.sprite.bounds.size.y * WorldArtDresser.DropSize, picture.bounds.size.y, .01f);
            Assert.AreEqual(1f / WorldArt.PixelsPerUnit * 24f * WorldArtDresser.DropSize, picture.bounds.size.x, .01f);
            var reach = drop.GetComponent<CircleCollider2D>();
            Assert.AreEqual(.45f * .45f, reach.radius * drop.transform.lossyScale.x, .001f);
        }
    }
}
#endif
