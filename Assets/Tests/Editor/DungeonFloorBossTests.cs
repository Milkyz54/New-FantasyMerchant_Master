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
                Texture2D back = BossLook.Back(id), figure = BossLook.Figure(BossLook.OnStage(id));
                Assert.AreEqual(BossLook.RoomSize, new Vector2Int(back.width, back.height), id);
                Assert.AreEqual(FilterMode.Point, back.filterMode, id);
                BossLook.Cell cell = BossLook.CellOf(BossLook.OnStage(id));
                Vector2Int one = cell.Size;
                Assert.AreEqual(new Vector2Int(one.x * BossLook.Columns, one.y * BossLook.Rows), new Vector2Int(figure.width, figure.height), id);
                Color32[] all = figure.GetPixels32();
                for (int f = 0; f < BossLook.Frames; f++)
                {
                    Rect cut = BossLook.Cut(f);
                    int left = Mathf.RoundToInt(cut.x * figure.width), low = Mathf.RoundToInt(cut.y * figure.height), seen = 0, top = 0;
                    for (int y = 0; y < one.y; y++) for (int x = 0; x < one.x; x++) if (all[(low + y) * figure.width + left + x].a > 200) { seen++; top = y; }
                    Assert.Greater(seen, 6000, id + " frame " + f);
                    Assert.AreEqual(0, all[(low + one.y - 1) * figure.width + left].a, id + " stands in a box, not in its place");
                    if (f < BossLook.Breaths) Assert.Less(top - (cell.Size.y - cell.Foot.y), 206, id + " does not fit under the bar");
                }

                Object.DestroyImmediate(figure);
                foreach ((string picture, Vector2 at) in BossLook.Lights(id))
                {
                    Assert.Greater(WorldArt.Frames(picture).Length, 1, id + ": " + picture + " does not burn");
                    Assert.IsTrue(new Rect(-BossLook.Seen, BossLook.RoomSize).Contains(at), id + ": " + picture + " is outside the room");
                }

                Assert.AreEqual(7 + BossLook.Lights(id).Count, BossIntroRules.Page(id).Layers.Length);
            }

            foreach (DungeonFloorBoss boss in DungeonFloorBosses.All) Assert.Greater(BossLook.Lights(boss.Id).Count, 1, boss.Id + " waits in the dark");
            foreach (string id in Raiders)
            {
                Assert.AreNotEqual(id, BossLook.OnStage(id), id + " has no figure of its own for the scene");
                Texture2D portrait = BossLook.Figure(id);
                Assert.AreEqual(BossLook.CellOf(id).Size * new Vector2Int(BossLook.Columns, BossLook.Rows), new Vector2Int(portrait.width, portrait.height), id + " on the raid board");
                Object.DestroyImmediate(portrait);
            }

            Assert.IsNull(BossLook.Figure("nobody"));
            Assert.AreEqual("BS003", BossIntroRules.RaidId("BS003"));
            Assert.AreEqual("BS001", BossIntroRules.RaidId("BOSS_T1"));
            Assert.IsTrue(BossLook.Shade && BossLook.Wave);
        }

        [Test]
        public void Hero_WalksUpToTheBoss_AndIsDrivenBackByTheRoar()
        {
            const float tick = 1f / 60f;
            Vector2 place = new(BossIntroRules.HeroX, BossIntroRules.HeroY);
            for (float t = 0f; t < BossIntroRules.Seconds; t += tick)
            {
                Assert.Less((BossIntroRules.HeroAt(t + tick) - BossIntroRules.HeroAt(t)).magnitude, 1.6f, "the hero jumps at " + t);
                int step = BossIntroRules.HeroStep(t);
                if (t < BossIntroRules.HeroStops) Assert.IsTrue(step >= 1 && step <= BossIntroRules.HeroSteps, "the hero glides at " + t);
                else Assert.AreEqual(0, step, "the hero walks on the spot at " + t);
            }

            Assert.Greater(BossIntroRules.HeroAt(0f).y, IntroStoryRules.StageHeight, "the hero does not come in from below");
            Assert.Less(Vector2.Distance(place, BossIntroRules.HeroAt(BossIntroRules.WindUpAt)), .1f);
            Assert.Greater(BossIntroRules.HeroAt(BossIntroRules.RoarAt + .4f).y, place.y + 4f, "the roar does not move the hero");
            Assert.Less(Vector2.Distance(place, BossIntroRules.HeroAt(BossIntroRules.Seconds - BossIntroRules.Fade)), .1f);
            for (int n = 0; n <= BossIntroRules.HeroSteps; n++)
                foreach (string id in new[] { MerchantLook.Id, "hero_HR001", "hero_HR002", "hero_HR003", "hero_HR004", "hero_HR005", "hero_HR006" }) Assert.IsTrue(WorldArt.Has(id + WorldArtSkin.BackSuffix + "-" + n), id + " has no picture " + n + " from behind");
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
            int[] act = frames.Skip(windUp).ToArray();
            CollectionAssert.AreEqual(new[] { BossLook.Ready, BossLook.Ready + 1, BossLook.Ready + 2, BossLook.Loose, BossLook.Roar, BossLook.Roar + 1 }, act.Take(6), "it roars right after it has wound up");
            int calm = System.Array.FindLastIndex(act, f => f >= BossLook.Ready);
            Assert.AreEqual(BossLook.Loose, act[calm], "it does not sink back");
            Assert.IsTrue(act.Take(calm + 1).All(f => f >= BossLook.Ready) && act.Skip(calm + 1).Any(), "it roars once");
            Assert.AreEqual(1f, BossIntroRules.Light(BossIntroRules.WindUpAt), .001f, "it winds up in the dark");
            foreach (DungeonFloorBoss boss in DungeonFloorBosses.All)
                Assert.Less(BossIntroRules.NameAt + boss.Name.Length / BossIntroRules.NameLettersPerSecond + 1f, BossIntroRules.Seconds, "no time to read " + boss.Name);
        }
    }
}
