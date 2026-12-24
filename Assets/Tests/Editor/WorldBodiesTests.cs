using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Nobody is walked through, and nobody can hold the hero fast.</summary>
    public class WorldBodiesTests
    {
        private static readonly Vector2 Room = WorldBodies.Room(.5f);

        private static float Depth(Vector2 spot) => new Vector2(spot.x / Room.x, spot.y / Room.y).magnitude;

        [Test]
        public void FromEverySide_TheHeroStopsAtTheBody_OrGoesRoundIt()
        {
            for (int side = 0; side < 48; side++)
            {
                float a = side * Mathf.PI / 24f;
                Vector2 at = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 3f, way = -at.normalized * .08f;
                for (int step = 0; step < 90; step++)
                {
                    Vector2 next = WorldBodies.Round(at, at + way, Vector2.zero, Room);
                    Assert.LessOrEqual((next - at).magnitude, way.magnitude + 1e-4f, "pushed along faster than it walks");
                    at = next;
                    Assert.Greater(Depth(at), .99f, $"side {side}: inside the body at {at}");
                }
            }
        }

        [Test]
        public void BrushingPast_LeadsRoundTheBody()
        {
            Vector2 at = new(-2f, .12f);
            for (int step = 0; step < 120; step++) at = WorldBodies.Round(at, at + Vector2.right * .08f, Vector2.zero, Room);
            Assert.Greater(at.x, 2f, "held up by somebody it only brushes past");
        }

        [Test]
        public void SomebodyWithSomewhereToGo_GetsPastTheHero()
        {
            for (int side = 0; side < 24; side++)
            {
                float a = side * Mathf.PI / 12f;
                Vector2 at = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 2f, to = -at;
                for (int step = 0; step < 160 && (at - to).sqrMagnitude > .004f; step++)
                {
                    Vector2 next = Vector2.MoveTowards(at, to, .05f);
                    if (WorldBodies.Enters(at, next, Vector2.zero, Room)) next = WorldBodies.Past(at, .05f, to, Vector2.zero, Room);
                    Assert.IsFalse(WorldBodies.Enters(at, next, Vector2.zero, Room), $"side {side}: into the hero at {next}");
                    at = next;
                }
                Assert.Less((at - to).magnitude, .07f, $"side {side}: held up at {at}");
            }
        }

        [Test]
        public void SomebodyWhoWalkedOntoTheHero_CanBeLeftOnEverySide()
        {
            for (int side = 0; side < 16; side++)
            {
                float a = side * Mathf.PI / 8f;
                Vector2 way = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * .08f, at = way * .5f;
                for (int step = 0; step < 40; step++) at = WorldBodies.Round(at, at + way, Vector2.zero, Room);
                Assert.Greater(Depth(at), 1f, "held fast");
                Vector2 inside = way * 3f;
                Assert.GreaterOrEqual(Depth(WorldBodies.Round(inside, way * 2f, Vector2.zero, Room)), Depth(inside) - 1e-4f, "only the way out is open");
            }
        }

        [Test]
        public void PeopleAnimalsMonstersAndBosses_AreInTheWay_AndNothingElse()
        {
            foreach (string id in new[] { "npc_tina", "npc_kappa", "person3", "animal_cow", "mob_MS002", "boss_BS001", "boss_LICH", "corgi_stand", "d_chest" })
            {
                float half = WorldBodies.HalfWidth(id, 2f);
                Assert.That(half, Is.InRange(WorldBodies.Narrowest, WorldBodies.Widest), id);
            }
            foreach (string id in new[] { "hero_HR000", "boss_dust", "boss_rift", "wild_rabbit", "campfire", "palm0", "gate_home", null })
                Assert.AreEqual(0f, WorldBodies.HalfWidth(id, 2f), id);
        }

        [Test]
        public void TheWidestBoss_IsStillWithinReachOfABlow()
        {
            // The blow lands half a step ahead of the hero and reaches .8 further (PlayerCombat).
            Assert.Less(WorldBodies.Room(WorldBodies.Widest).x, 1.3f);
            Assert.AreEqual(WorldBodies.Widest, WorldBodies.HalfWidth("boss_ABYSS_LORD", 6.3f));
        }

        [Test]
        public void NoChest_ShutsAPartOfItsFloorOff()
        {
            Vector2 room = WorldBodies.Room(WorldBodies.HalfWidth("d_chest", 1.2f));
            int chests = 0;
            for (int floor = 1; floor <= 10; floor++)
            {
                Assert.IsTrue(DungeonFloorAsciiLayoutRules.TryGetGrid(floor, out string[] rows));
                // Between the chest and the walls of its own square.
                bool past = DungeonFloorAsciiLayoutRules.ResolveCellSize(rows) * .5f - .25f > Mathf.Max(room.x, room.y);
                int parts = DungeonFloorLayoutGridConnectivityFixRules.CountWalkableComponents(rows);
                for (int row = 0; row < rows.Length; row++)
                    for (int col = 0; col < rows[row].Length; col++)
                    {
                        if (DungeonFloorAsciiLayoutRules.ParseCell(rows[row][col]) != DungeonFloorLayoutCell.TreasureChest) continue;
                        chests++;
                        string[] shut = rows.ToArray();
                        shut[row] = rows[row].Remove(col, 1).Insert(col, "#");
                        Assert.IsTrue(past || DungeonFloorLayoutGridConnectivityFixRules.CountWalkableComponents(shut) <= parts, $"floor {floor}: the chest in row {row}, column {col} shuts the way");
                    }
            }
            Assert.Greater(chests, 9);
        }
    }
}
