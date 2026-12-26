#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Every hero strikes in their own way, with their arms and their weapon, and whoever is hit shows it. The damage stays what it was.</summary>
    public sealed class HeroStrikePlayModeTests
    {
        private static readonly string[] All = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
        private string[] had;
        private string old;
        private float pace = 1f;

        [UnitySetUp]
        public IEnumerator Open()
        {
            LogAssert.ignoreFailingMessages = true;
            pace = Time.timeScale;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 60; i++) yield return null;
            Time.timeScale = 1f;
            Time.captureFramerate = 60;      // a blow is short: every frame counts the same, however busy the machine is
            (had, old) = (HeroUnlockStateSystem.Instance.CaptureUnlockedHeroIds(), HeroUnlockStateSystem.Instance.ActiveHeroId);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Time.timeScale = pace;
            Time.captureFramerate = 0;
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(had, old);
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheStrikes"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static void Strike(GameObject hero)
        {
            Physics2D.SyncTransforms();
            const BindingFlags own = BindingFlags.Instance | BindingFlags.NonPublic;
            MonoBehaviour fighter = hero.GetComponent<PlayerCombat>() is { } combat && combat && combat.enabled ? combat : hero.GetComponent<PlayerController>();
            fighter.GetType().GetMethod("TryAttack", own).Invoke(fighter, null);
        }

        private static int Count(string name) => Object.FindObjectsByType<WorldStrike>(FindObjectsSortMode.None).Count(s => s.name == name);

        [UnityTest]
        [Timeout(120000)]
        public IEnumerator EveryHeroStrikes_AndTheBlowShows()
        {
            var stats = PlayerStats.Instance;
            GameObject hero = stats.gameObject;
            var mob = new GameObject("StrikeTestMob", typeof(SpriteRenderer), typeof(BoxCollider2D));
            var foe = mob.AddComponent<SimpleEnemy>();
            foe.enabled = false;
            typeof(SimpleEnemy).GetField("currentHp", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(foe, 1000000f);
            // It stands within reach of the hero and must not strike back in the middle of a blow.
            typeof(SimpleEnemy).GetField("_lastAttackTime", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(foe, 1000000f);
            foreach (string id in All)
            {
                HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(All, id);
                yield return new WaitForSeconds(.6f);         // in game time: the new look must be on before the blow
                stats.RestoreStaminaPercent(100f);
                float side = id == "HR001" ? -1f : 1f;
                mob.transform.position = hero.transform.position + new Vector3(side, 0f);
                yield return new WaitForFixedUpdate();
                float before = foe.RemainingHp;
                Strike(hero);
                Assert.Less(foe.RemainingHp, before, id + " does not hurt");
                Assert.AreEqual(id == "HR002" ? 2 : 1, Count(WorldStrike.ObjectName), id + " strikes without a picture");
                Assert.AreEqual(1, Count(WorldStrike.HitName), id + "'s foe shows nothing");
                WorldArtSkin figure = WorldArtSkin.Of(hero);
                SpriteRenderer weapon = null;
                bool struck = false;
                for (float end = Time.time + .28f; Time.time < end;)
                {
                    yield return null;
                    weapon = figure.transform.Find(WorldArms.ToolName)?.GetComponent<SpriteRenderer>();
                    if (weapon && weapon.enabled && figure.Picture.sprite.name.Contains(WorldArms.Suffix)) struck = true;
                }
                Assert.IsTrue(struck, $"{id}'s arms do not move: {figure.Picture.sprite.name}, {(weapon ? weapon.enabled + " " + weapon.sprite : "no weapon")}");
                Assert.AreEqual(side < 0f, figure.Picture.flipX, id + " looks away from the foe");
                StringAssert.StartsWith("i_WP-" + WorldStrike.Craft(id), weapon.sprite.name, id + " holds somebody else's weapon");
                yield return new WaitForSeconds(.6f);
                Assert.Zero(Object.FindObjectsByType<WorldStrike>(FindObjectsSortMode.None).Length, id + "'s blow never goes away");
                Assert.IsFalse(weapon.enabled, id + " never puts the weapon away");
            }

            // Against a boss: there, back, and then a great blow with a leap, and the hero is back on the spot afterwards.
            typeof(SimpleEnemy).GetProperty(nameof(SimpleEnemy.FloorBoss)).SetValue(foe, DungeonFloorBosses.For(10));
            foreach (string id in All)
            {
                HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(All, id);
                yield return new WaitForSeconds(.6f);         // in game time: the new look must be on before the blow
                stats.RestoreStaminaPercent(100f);
                mob.transform.position = hero.transform.position + new Vector3(1f, 0f);
                yield return new WaitForFixedUpdate();
                WorldArtSkin figure = WorldArtSkin.Of(hero);
                var whole = figure.GetComponent<UnityEngine.Rendering.SortingGroup>();
                Vector3 stood = figure.transform.position;
                var seen = new System.Collections.Generic.List<string>[3];
                float leapt = 0f, took = 0f;
                for (int blow = 0; blow < 3; blow++)
                {
                    float before = foe.RemainingHp;
                    seen[blow] = new System.Collections.Generic.List<string>();
                    Strike(hero);
                    Assert.Less(foe.RemainingHp, before, $"{id}'s blow {blow} does not hurt");
                    bool great = Object.FindObjectsByType<WorldStrike>(FindObjectsSortMode.None).Any(w => w.GetComponent<SpriteRenderer>().sprite.name.StartsWith("fx_big_" + id));
                    Assert.AreEqual(blow == 2, great, $"{id}'s blow {blow} is of the wrong kind");
                    if (blow == 2) WorldArtSkin.Strike(hero);      // a great blow is seen through, whatever hits the hero
                    for (float end = Time.time + .42f; Time.time < end;)
                    {
                        yield return null;
                        string pose = figure.Picture.sprite.name;
                        if (seen[blow].Count == 0 || seen[blow][^1] != pose) seen[blow].Add(pose);
                        float away = (figure.transform.position - stood).magnitude;
                        if (blow == 2) leapt = Mathf.Max(leapt, away);
                        else took = Mathf.Max(took, away);
                        if (away > .02f) Assert.Greater(whole.sortingOrder, WorldArt.Standing, id + " leaps behind the boss");
                    }
                }
                Assert.IsFalse(seen[0].SequenceEqual(seen[1]) || seen[1].SequenceEqual(seen[2]) || seen[0].SequenceEqual(seen[2]), id + " moves the same way twice");
                Assert.Less(took, .02f, id + " leaves the spot for a plain blow");
                Assert.Greater(leapt, .25f, id + " does not leap at the boss");
                Assert.Less((figure.transform.position - stood).magnitude, .02f, id + " does not come back down");
                Assert.AreEqual(WorldArt.Standing, whole.sortingOrder, id + " stays in front of everybody");
                yield return new WaitForSeconds(.7f);
                Assert.Zero(Object.FindObjectsByType<WorldStrike>(FindObjectsSortMode.None).Length, id + "'s great blow never goes away");
            }

            // The light stands on the ground the foe stands on, the burst is on its body, and both go with it (owner 2026-12-26: the paladin's hung in the air).
            WorldArtSkin body = WorldArt.Stand(mob, "mob_MS001", Vector2.zero);
            typeof(SimpleEnemy).GetProperty(nameof(SimpleEnemy.FloorBoss)).SetValue(foe, null);
            foreach (string id in All)
            {
                HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(All, id);
                yield return new WaitForSeconds(.6f);
                stats.RestoreStaminaPercent(100f);
                mob.transform.position = hero.transform.position + new Vector3(1f, .1f);
                yield return new WaitForFixedUpdate();
                Vector2 feet = body.transform.position;
                Strike(hero);
                yield return new WaitForSeconds(.2f);
                WorldStrike[] seen = Object.FindObjectsByType<WorldStrike>(FindObjectsSortMode.None);
                WorldStrike burst = seen.First(s => s.name == WorldStrike.HitName);
                Vector2 on = (Vector2)burst.transform.position - feet;
                Assert.LessOrEqual(Mathf.Abs(on.x), body.Width * .25f, id + "'s burst is beside the foe");
                Assert.That(on.y, Is.InRange(0f, (mob.transform.position.y + body.Height - feet.y) * .65f), id + "'s burst is not on the foe's body");
                if (id == "HR004") Assert.Less(((Vector2)seen.First(s => s.name == WorldStrike.ObjectName).transform.position - feet).magnitude, .02f, "the sword of light does not stand at the foe's feet");
                mob.transform.position += new Vector3(.3f, 0f);
                yield return null;
                yield return null;
                Assert.Less(((Vector2)burst.transform.position - (Vector2)body.transform.position - on).magnitude, .02f, id + "'s burst stays behind");
                yield return new WaitForSeconds(.5f);
            }

            // Blow after blow the weapon stays in the hand, even when the hero is struck in between.
            HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(All, "HR001");
            yield return new WaitForSeconds(.6f);
            stats.RestoreStaminaPercent(100f);
            mob.transform.position = hero.transform.position + new Vector3(1f, 0f);
            yield return new WaitForFixedUpdate();
            WorldArtSkin fighter = WorldArtSkin.Of(hero);
            for (int blow = 0; blow < 4; blow++)
            {
                Strike(hero);
                if (blow == 2) WorldArtSkin.Strike(hero);
                for (float end = Time.time + .4f; Time.time < end;)
                {
                    yield return null;
                    StringAssert.Contains(WorldArms.Suffix, fighter.Picture.sprite.name, "the hero lowers the arms in the middle of a fight");
                    Assert.IsTrue(fighter.transform.Find(WorldArms.ToolName).GetComponent<SpriteRenderer>().enabled, "the weapon is gone in the middle of a fight");
                }
            }

            // With nobody near, a click is only a click.
            Object.Destroy(mob);
            yield return null;
            if (Object.FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None).Any(e => Vector2.Distance(e.transform.position, hero.transform.position) < WorldStrike.FoeNear)) yield break;
            Strike(hero);
            Assert.Zero(Object.FindObjectsByType<WorldStrike>(FindObjectsSortMode.None).Length, "a click on nothing is a fight");
        }
    }
}
#endif
