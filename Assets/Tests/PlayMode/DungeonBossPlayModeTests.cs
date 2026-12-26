using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Combat;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Names under the feet, bars clear of the head, and the boss that waits behind the door until the hero comes.</summary>
    public sealed class DungeonBossPlayModeTests
    {
        private static readonly Vector3 Far = new(900f, 900f, 0f);
        private readonly List<GameObject> made = new();
        private PlayerStats hero, before;

        [SetUp]
        public void SetUp()
        {
            before = PlayerStats.Instance;
            if (OnboardingTitleScreenModal.IsVisible) OnboardingTitleScreenModal.Hide();
            hero = Make("__BossTest_Hero", Far).AddComponent<PlayerStats>();
            hero.gameObject.tag = "Player";
            PlayerStats.SetRuntimeInstance(hero);
            hero.ApplyRuntimeVitals(100, 100, 100, 100);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (BossIntroScene scene in Object.FindObjectsByType<BossIntroScene>(FindObjectsSortMode.None)) Object.DestroyImmediate(scene.gameObject);
            Time.timeScale = 1f;
            foreach (SimpleEnemy enemy in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) if (enemy.transform.position.x > 500f) Object.DestroyImmediate(enemy.gameObject);
            foreach (GameObject go in made) if (go) Object.DestroyImmediate(go);
            made.Clear();
            if (before) PlayerStats.SetRuntimeInstance(before);
        }

        private GameObject Make(string name, Vector3 at)
        {
            var go = new GameObject(name);
            go.transform.position = at;
            made.Add(go);
            return go;
        }

        private MonsterSpawner Spawner(Vector3 at, DungeonFloorBoss boss, int minions = 2)
        {
            var spawner = Make("__BossTest_Spawner", at).AddComponent<MonsterSpawner>();
            spawner.SetFallbackSpawnCount(minions);
            spawner.SetDungeonSpawnEntries(new[] { new DungeonSpawnEntry { Prefab = Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy_Floor1"), Count = minions, MonsterTypeId = "MS001" } });
            spawner.SetFloorBoss(boss, at);
            spawner.SpawnAll();
            return spawner;
        }

        private static void Clear(MonsterSpawner spawner)
        {
            foreach (SimpleEnemy enemy in Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) if (enemy.transform.position.x > 500f && enemy != spawner.FloorBoss) enemy.TakeHit(99999f);
        }

        [UnityTest]
        public IEnumerator EveryMonster_HasItsNameUnderItsFeet_AndItsBarOverItsHead()
        {
            string[] ids = Enumerable.Range(1, 7).Select(n => "MS00" + n).Concat(DungeonFloorBosses.All.Select(b => b.Id)).ToArray();
            var all = new List<SimpleEnemy>();
            foreach (string id in ids)
            {
                var go = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy"), Far + new Vector3(60f + 20f * all.Count, 0f), Quaternion.identity);
                made.Add(go);
                var enemy = go.GetComponent<SimpleEnemy>();
                all.Add(enemy);
                if (DungeonFloorBosses.Find(id) is { } boss) enemy.BecomeFloorBoss(boss);
                else
                {
                    enemy.ApplySpawnTableMonsterType(id);
                    WorldArtDresser.Dress(go.GetComponent<SpriteRenderer>());
                }

                Assert.IsTrue(MonsterNameplateHost.TryLabel(enemy), id);
            }

            yield return new WaitForSeconds(WorldEntrance.Seconds + .9f);
            foreach (WorldAct act in new[] { WorldAct.None, WorldAct.Ready, WorldAct.Strike, WorldAct.Roar })
            {
                if (act != WorldAct.None) foreach (SimpleEnemy boss in all) WorldArtSkin.Perform(boss.gameObject, act, 1.5f);
                yield return new WaitForSeconds(.7f);
                foreach (SimpleEnemy enemy in all) Look(enemy, enemy.MonsterTypeId + " " + act);
            }
        }

        private static void Look(SimpleEnemy enemy, string who)
        {
            WorldArtSkin skin = WorldArtSkin.Of(enemy.gameObject);
            Canvas bar = enemy.GetComponentInChildren<HPBarUI>().GetComponentInChildren<Canvas>();
            Text label = bar.GetComponentsInChildren<Text>().First(t => t.name == "NameLabel");
            Assert.IsTrue(bar.enabled, who);
            Assert.IsNotEmpty(label.text, who);
            Assert.AreEqual(label.text.Length, label.cachedTextGenerator.characterCountVisible, who + ": the name is not drawn");
            if (enemy.FloorBoss != null) Assert.AreEqual(enemy.FloorBoss.Name, label.text);
            var corners = new Vector3[4];
            ((RectTransform)bar.transform).GetWorldCorners(corners);
            float head = skin.Picture.bounds.max.y, feet = skin.Picture.transform.position.y;
            Assert.Greater(corners[0].y, head, who + ": the bar lies over the head");
            Assert.Less(corners[0].y, head + .6f, who + ": the bar floats far off");
            label.rectTransform.GetWorldCorners(corners);
            Assert.Less(corners[1].y, feet, who + ": the name is not under the feet");
            Assert.Greater(corners[1].y, feet - .4f, who + ": the name is far off");
        }

        [UnityTest]
        public IEnumerator Boss_ComesWhenTheLastMonsterFalls_AndTheFloorIsClearedWithIt()
        {
            DungeonFloorBoss plan = DungeonFloorBosses.For(1);
            MonsterSpawner spawner = Spawner(Far + new Vector3(0f, 80f), plan);
            var told = new List<int>();
            spawner.OnMonsterDefeated += _ => told.Add(spawner.ActiveMonsterCount);
            Assert.AreEqual(2, spawner.MinionCount);
            Assert.IsNull(spawner.FloorBoss);
            Clear(spawner);
            yield return null;
            CollectionAssert.AreEqual(new[] { 1, 1 }, told, "with the last monster gone its boss counts at once");
            SimpleEnemy boss = spawner.FloorBoss;
            Assert.IsNotNull(boss);
            Assert.AreEqual((0, 1), (spawner.MinionCount, spawner.ActiveMonsterCount));
            Assert.AreEqual((plan.Id, plan.Hp), (boss.MonsterTypeId, boss.RemainingHp));
            Assert.AreEqual("boss_" + plan.Id, WorldArtSkin.Of(boss.gameObject).Id);
            boss.TakeHit(plan.Hp);
            yield return null;
            Assert.AreEqual(0, spawner.ActiveMonsterCount);
            Assert.AreEqual(0, told[^1]);
            Assert.IsFalse(boss);
            spawner.SpawnAll();
            Assert.IsNull(spawner.FloorBoss);
        }

        [UnityTest]
        public IEnumerator Scene_PlaysOnEveryApproach_AndNeverFromAfar()
        {
            Vector3 room = Far + new Vector3(0f, 160f);
            MonsterSpawner spawner = Spawner(room, DungeonFloorBosses.For(4));
            Clear(spawner);
            SimpleEnemy boss = spawner.FloorBoss;
            (float near, float leave) = BossIntroRules.Radii(boss.MonsterTypeId);
            var meeting = boss.GetComponent<BossMeeting>();
            hero.transform.position = room + Vector3.left * (near + .6f);
            yield return new WaitForSeconds(WorldEntrance.Seconds + .8f);
            Assert.IsFalse(BossIntroScene.IsVisible, "it plays from outside the radius");
            Assert.IsFalse(meeting.Met);
            Assert.Less(Vector2.Distance(boss.transform.position, room), .2f, "it leaves its room before anyone came");

            for (int visit = 0; visit < 2; visit++)
            {
                hero.transform.position = boss.transform.position + Vector3.left * (near - .4f);
                yield return null;
                yield return null;
                Assert.IsTrue(BossIntroScene.IsVisible, "no scene on visit " + visit);
                Assert.AreEqual(boss.MonsterTypeId, BossIntroScene.BossId);
                Assert.AreEqual(0f, Time.timeScale);
                Assert.IsTrue(OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys);
                Object.FindFirstObjectByType<BossIntroScene>().Skip();
                yield return Closed();
                Assert.AreEqual(1f, Time.timeScale);
                yield return new WaitForSeconds(.6f);
                Assert.IsFalse(BossIntroScene.IsVisible, "it plays again in the middle of the fight");
                Assert.IsTrue(meeting.Met);
                hero.transform.position = boss.transform.position + Vector3.left * (leave + 6f);
                yield return new WaitForSeconds(BossMeeting.AwaySeconds + .5f);
                Assert.IsFalse(meeting.Met, "leaving does not count");
            }
        }

        [UnityTest]
        public IEnumerator Scene_ShowsEveryBossInItsRoom_AndTheHeroOfTheMomentFromBehind()
        {
            WorldArt.Stand(hero.gameObject, "hero_HR003");
            Sprite[] walk = WorldArt.Frames("hero_HR003" + WorldArtSkin.BackSuffix);
            foreach (string id in BossLook.Everyone)
            {
                Assert.IsTrue(BossIntroScene.Show(id, "Its Name"), id);
                var scene = Object.FindFirstObjectByType<BossIntroScene>();
                yield return new WaitForSecondsRealtime(.1f);
                Dictionary<string, RawImage> layers = scene.GetComponentsInChildren<RawImage>(true).ToDictionary(r => r.name);
                Assert.AreEqual(BossLook.Back(id), layers["back"].texture, id);
                Assert.AreEqual((Vector2)BossLook.RoomSize, layers["back"].rectTransform.sizeDelta, id);
                Assert.AreEqual((Vector2)BossLook.CellOf(BossLook.OnStage(id)).Size, layers["boss"].rectTransform.sizeDelta, id);
                for (int i = 0; i < BossLook.Lights(id).Count; i++) Assert.IsTrue(layers["light" + i].enabled && layers["light" + i].texture, id + ": light " + i + " is out");
                RawImage figure = layers["hero"];
                Assert.IsTrue(figure.enabled && walk.Any(s => s.texture == figure.texture && Mathf.Approximately(s.rect.x / s.texture.width, figure.uvRect.x) && Mathf.Approximately(s.rect.y / s.texture.height, figure.uvRect.y)), id + ": that is not the hero of the moment");
                Assert.AreEqual(IntroStoryRules.StageHeight, ((RectTransform)scene.GetComponentInChildren<IntroStoryStage>().transform).rect.height, .5f, id + ": the window cuts off head or feet");
                Object.DestroyImmediate(scene.gameObject);
                yield return null;
                Assert.AreEqual(1f, Time.timeScale, id);
            }
        }

        [UnityTest]
        public IEnumerator View_RisesUntilTheBarOfTheTallestBossIsInIt_AndComesBack()
        {
            Vector3 room = Far + new Vector3(0f, 320f);
            MonsterSpawner spawner = Spawner(room, DungeonFloorBosses.For(10));
            Clear(spawner);
            SimpleEnemy boss = spawner.FloorBoss;
            hero.transform.position = room + new Vector3(-1.2f, -1.2f);
            GameObject eye = Make("__BossTest_View", room);
            var view = eye.AddComponent<Camera>();
            view.enabled = false;
            view.orthographic = true;
            view.orthographicSize = 5f;
            var follow = eye.AddComponent<CameraFollow2D>();
            hero.gameObject.AddComponent<PlayerController>().enabled = false;      // the view follows whoever has one
            hero.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            follow.Initialize(hero.transform);
            for (float end = Time.time + WorldEntrance.Seconds + 3f; !BossIntroScene.IsVisible && Time.time < end;) yield return null;
            Assert.IsTrue(BossIntroScene.IsVisible, "no scene");
            Object.FindFirstObjectByType<BossIntroScene>().Skip();
            yield return Closed();
            boss.enabled = false;
            boss.GetComponent<EnemyChaseAI>().enabled = false;
            WorldArtSkin.Perform(boss.gameObject, WorldAct.Ready, 4f);
            yield return new WaitForSeconds(2f);
            var corners = new Vector3[4];
            ((RectTransform)boss.GetComponentInChildren<HPBarUI>().GetComponentInChildren<Canvas>().transform).GetWorldCorners(corners);
            Assert.Less(corners[1].y, eye.transform.position.y + 5f, "the bar is above the view");
            Assert.Greater(hero.transform.position.y, eye.transform.position.y - 3.6f, "the hero is pushed out of the view");
            boss.TakeHit(99999f);
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(hero.transform.position.y, eye.transform.position.y, .05f, "the view stays up when the fight is over");
        }

        [UnityTest]
        public IEnumerator Scene_WaitsForTheDoor_AndRunsToItsEnd()
        {
            Vector3 room = Far + new Vector3(0f, 240f);
            MonsterSpawner spawner = Spawner(room, DungeonFloorBosses.For(9));
            Clear(spawner);
            GameObject wall = Make("__BossTest_Wall", room + Vector3.left * 2.6f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(.5f, 8f);
            DungeonFloorLayoutPhysics.ApplyGroundLayer(wall);
            hero.transform.position = room + Vector3.left * 4f;
            yield return new WaitForSeconds(WorldEntrance.Seconds + .5f);
            Assert.IsFalse(BossIntroScene.IsVisible, "it plays through a wall");
            wall.SetActive(false);
            yield return null;
            yield return null;
            Assert.IsTrue(BossIntroScene.IsVisible);
            Assert.IsFalse(BossIntroScene.Show("BS001", "Goblin King"), "two scenes at once");
            float started = Time.realtimeSinceStartup;
            yield return Closed();
            Assert.Greater(Time.realtimeSinceStartup - started, 2f, "it is cut short");
            Assert.AreEqual(1f, Time.timeScale);
        }

        private static IEnumerator Closed()
        {
            float limit = Time.realtimeSinceStartup + BossIntroRules.Seconds * 3f + 5f;
            while (BossIntroScene.IsVisible && Time.realtimeSinceStartup < limit) yield return null;
            Assert.IsFalse(BossIntroScene.IsVisible, "the scene never ends");
        }
    }
}
