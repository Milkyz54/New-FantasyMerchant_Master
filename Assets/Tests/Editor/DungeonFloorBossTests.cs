using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Every floor has the boss the dungeon design names, complete with pictures, loot, words and a scene of its own.</summary>
    public class DungeonFloorBossTests
    {
        private static readonly string[] Raiders = { "BS001", "BS002", "BS003", "BS004", "BS005" };

        [Test]
        public void EveryFloor_HasItsOwnBoss_StrongerThanTheLast()
        {
            float hp = 0f;
            int bite = 0;
            for (int floor = DungeonFloorAscendRules.MinFloor; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                Assert.AreEqual(1, DungeonFloorBosses.All.Count(b => b.Floor == floor), "floor " + floor);
                DungeonFloorBoss boss = DungeonFloorBosses.For(floor);
                Assert.AreSame(boss, DungeonFloorBosses.Find(boss.Id.ToLowerInvariant()));
                Assert.Greater(boss.Hp, hp, boss.Id);
                Assert.Greater(boss.Attack, bite, boss.Id);
                (hp, bite) = (boss.Hp, boss.Attack);
                Assert.AreEqual(1, DungeonFloorAsciiLayoutRules.CountCells(floor, DungeonFloorLayoutCell.BossSpawn), "no place for " + boss.Id);
                Assert.AreEqual(boss.Exp, HeroExpDungeonKillRules.ResolveKillExp(boss.Id, false));
                Assert.Greater(boss.Exp, 0);
                Assert.AreNotEqual(BossVictoryHeroDialogRules.PickLine("nobody"), BossVictoryHeroDialogRules.PickLine(boss.Id), boss.Id + " leaves the hero without words");
                StringAssert.Contains(boss.Name, BossVictoryHeroDialogRules.FormatBossTitle(boss.Id, floor));
            }

            Assert.IsNull(DungeonFloorBosses.For(11));
            Assert.IsNull(DungeonFloorBosses.Find(null));
        }

        [Test]
        public void EveryBoss_LeavesThingsThatExist_ButNoCertainHeart()
        {
            foreach (DungeonFloorBoss boss in DungeonFloorBosses.All)
            {
                Assert.IsNotEmpty(boss.Drops, boss.Id);
                foreach (DungeonFloorBoss.Drop drop in boss.Drops)
                {
                    Assert.IsTrue(ItemDatabase.TryGetItem(drop.ItemId, out _), boss.Id + " drops the unknown " + drop.ItemId);
                    Assert.That(drop.Chance, Is.GreaterThan(0f).And.LessThanOrEqualTo(1f));
                    Assert.AreNotEqual("BossHeart", drop.ItemId, "hearts come from their own roll (Master Plan §8.2)");
                }
            }

            DungeonFloorBoss first = DungeonFloorBosses.For(1);
            Assert.AreEqual(("WoodLog", 5, 1f), (first.Drops[0].ItemId, first.Drops[0].Amount, first.Drops[0].Chance));
            Assert.AreEqual(.2f, first.Drops[1].Chance, .001f);
        }

        [Test]
        public void BrokenRows_CostOnlyThemselves()
        {
            List<DungeonFloorBoss> read = DungeonFloorBosses.Parse("head\n1,A,Aa,ten,1,1,1,1,\n\nx\n2,B,Bb,10,1,1,1,1,WoodLog|Coal 2|Coal x|Coal 1 5%\n");
            Assert.AreEqual(1, read.Count);
            Assert.AreEqual(2, read[0].Drops.Count);
            Assert.IsEmpty(DungeonFloorBosses.Parse(null));
        }

        [Test]
        public void EveryBoss_HasItsPictures_AndASceneOfItsOwn()
        {
            string[] everyone = DungeonFloorBosses.All.Select(b => b.Id).Concat(Raiders).ToArray();
            CollectionAssert.AreEquivalent(everyone, BossLook.Everyone);
            var titles = new HashSet<string>();
            foreach (string id in everyone)
            {
                Assert.AreEqual("boss_" + id, WorldArtCatalog.Monster(id));
                Assert.AreEqual(4, WorldArt.Frames("boss_" + id).Length, id);
                foreach (string pose in new[] { "_hurt", "_down", "_roar", "_ready", "_strike" }) Assert.IsTrue(WorldArt.Has("boss_" + id + pose), id + pose);
                Assert.IsTrue(titles.Add(BossIntroRules.Title(id)) && BossIntroRules.Title(id).Length > 0, id + " has no title of its own");
                (float near, float leave) = BossIntroRules.Radii(id);
                Assert.Less(near + 2f, leave, id);
                Texture2D back = BossLook.Back(id), figure = BossLook.Figure(id);
                Assert.AreEqual(new Vector2Int(IntroStoryRules.StageWidth, IntroStoryRules.StageHeight), new Vector2Int(back.width, back.height), id);
                Assert.AreEqual(FilterMode.Point, back.filterMode, id);
                BossLook.Cell cell = BossLook.CellOf(id);
                Assert.AreEqual(new Vector2Int(cell.Size.x * BossLook.Frames, cell.Size.y), new Vector2Int(figure.width, figure.height), id);
                Assert.Less(cell.Size.y, 226, id + " does not fit under the bar");
                Color32[] all = figure.GetPixels32();
                for (int f = 0; f < BossLook.Frames; f++)
                {
                    int seen = 0;
                    for (int y = 0; y < cell.Size.y; y++) for (int x = 0; x < cell.Size.x; x++) if (all[y * figure.width + f * cell.Size.x + x].a > 200) seen++;
                    Assert.Greater(seen, 6000, id + " frame " + f);
                }

                Object.DestroyImmediate(figure);
                Assert.AreEqual(5, BossIntroRules.Page(id).Layers.Length);
            }

            Assert.IsNull(BossLook.Figure("nobody"));
            Assert.AreEqual("BS003", BossIntroRules.RaidId("BS003"));
            Assert.AreEqual("BS001", BossIntroRules.RaidId("BOSS_T1"));
            Assert.IsTrue(BossLook.Shade && BossLook.Wave);
        }

        [Test]
        public void Scene_RunsSmoothly_AndNeverShowsAnEdge()
        {
            const float tick = 1f / 60f;
            Assert.AreEqual(1f, BossIntroRules.Dark(0f));
            Assert.AreEqual(1f, BossIntroRules.Dark(BossIntroRules.Seconds), .001f);
            var frames = new List<int>();
            for (float t = 0f; t < BossIntroRules.Seconds; t += tick)
            {
                Vector2 shake = BossIntroRules.Shake(t);
                float room = BossIntroRules.Zoom(t) - 1f;
                Assert.Less(Mathf.Abs(shake.x), room * IntroStoryRules.StageWidth * .5f, "the edge shows at " + t);
                Assert.Less(Mathf.Abs(shake.y), room * IntroStoryRules.StageHeight * .5f, "the edge shows at " + t);
                Assert.Less(Mathf.Abs(BossIntroRules.Zoom(t + tick) - BossIntroRules.Zoom(t)), .012f, "the view jumps at " + t);
                Assert.Less(Mathf.Abs(BossIntroRules.Aside(t + tick) - BossIntroRules.Aside(t)), 2f, "the boss jumps at " + t);
                Assert.Less((BossIntroRules.Shape(t + tick) - BossIntroRules.Shape(t)).magnitude, .05f, "the boss jerks at " + t);
                int frame = BossIntroRules.Frame(t);
                if (frames.Count == 0 || frames[^1] != frame) frames.Add(frame);
            }

            int windUp = frames.IndexOf(BossLook.Ready);
            Assert.Greater(windUp, 0);
            Assert.AreEqual(BossLook.Roar, frames[windUp + 1], "it roars right after it has wound up");
            Assert.AreEqual(1, frames.Count(f => f == BossLook.Roar));
            Assert.AreEqual(1f, BossIntroRules.Light(BossIntroRules.WindUpAt), .001f, "it winds up in the dark");
            foreach (DungeonFloorBoss boss in DungeonFloorBosses.All)
                Assert.Less(BossIntroRules.NameAt + boss.Name.Length / BossIntroRules.NameLettersPerSecond + 1f, BossIntroRules.Seconds, "no time to read " + boss.Name);
        }
    }
}
