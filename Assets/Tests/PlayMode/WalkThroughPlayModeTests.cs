#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
    /// The hero walks through nothing (owner 2026-12-24): trees, rocks, houses, shops, walls, water, gates, people, animals and monsters.
    /// Every zone and every shop is opened, and the hero is pushed against all that stands there.
    /// </summary>
    public sealed class WalkThroughPlayModeTests
    {
        private const float HeroRadius = .25f, Stride = .09f;

        // Pictures of things that are solid at their foot. Flowers, grass, clay, crops and what floats or lies flat are walked over.
        private static readonly Regex Hard = new(@"^(grand|tree|birch|willow|pine|snag|palm|fir|appletree|orangetree|eldertree|boulder|rock|g_Rock|g_Tree|g_IronDeposit|home|b_|shop_|well|workshop|warehouse|hut|tent|mill|watchtower|gate_(dungeon|forest|lake|market))\d*", RegexOptions.CultureInvariant);

        [UnityTearDown]
        public IEnumerator Leave()
        {
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheWalk"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        [Timeout(170000)]
        public IEnumerator NothingIsWalkedThrough([Values("Main", "CityIndoor", "ForestZone", "LakeZone")] string zone)
        {
            yield return Open(zone, 2f);
            Rigidbody2D hero = Hero();
            Collider2D own = hero.GetComponentInChildren<Collider2D>();
            var open = new List<string>();
            int things = 0;
            foreach (SpriteRenderer art in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (!art.enabled || art.forceRenderingOff || !art.sprite || art.name is "Shade" or "Outline" || art.sortingOrder != WorldArt.Standing || !Hard.IsMatch(art.sprite.name)) continue;
                Vector2 foot = art.transform.position;
                // Beyond the land, or out at sea, nobody gets to it.
                if (WorldMovementPlayAreaBoundsRules.IsOutsidePlayArea(foot, HeroRadius) || LakeBridgeWalkableRules.BlocksHeroMovement(foot)) continue;
                things++;
                if (!WorldMovementTagBlockingRules.OverlapsSolid(foot + Vector2.up * .15f, HeroRadius, own)) open.Add($"{art.sprite.name} at {foot}");
            }
            Assert.Greater(things, 60, zone);
            Assert.IsEmpty(open, $"{zone}: {open.Count} of {things} can be walked through: " + string.Join(", ", open.Take(12)));
            yield return PushAgainstEverybody(zone, hero);

            if (zone == "CityIndoor")
            {
                Vector2 hall = CityIndoorCommercialZoneLayoutRules.MarketHallWorld;
                foreach (float aside in new[] { -3.2f, 0f, 3.2f })
                    Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(hall + new Vector2(aside, .8f), HeroRadius, own), "the market hall is walked through at " + aside);
            }
            if (zone == "Main")
            {
                Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(HomeHillLayoutRules.PondMiddle, HeroRadius, own), "the duck pond is walked on");
                foreach (Rect wet in new[] { new Rect(HomeHillLayoutRules.PondMiddle - Vector2.one, Vector2.one * 2f), new Rect(HomeYardLayoutRules.PondFoot + Vector2.up, Vector2.one) })
                    Assert.IsTrue(Farm.BuiltGround.Occupied(SceneManager.GetActiveScene(), wet, out string why) && why.Contains("water"), "built on the water, where its shore would open");
            }
            // The way home leads between the posts of its arch.
            if (GameObject.Find(zone == "CityIndoor" ? "CityExitDoor" : "ForestExitPortal") is { } arch && arch.GetComponent<ZoneGate>())
            {
                Vector2 foot = (Vector2)arch.transform.position + Vector2.up * (ZoneGate.StepUp + .25f);
                Assert.IsFalse(WorldMovementTagBlockingRules.OverlapsSolid(foot, .4f, own), "the arch is shut");
                foreach (float post in new[] { -ZoneGate.PostAside, ZoneGate.PostAside })
                    Assert.IsTrue(WorldMovementTagBlockingRules.OverlapsSolid(foot + Vector2.right * post, HeroRadius, own), "a post of the arch is walked through");
            }
        }

        [UnityTest]
        [Timeout(170000)]
        public IEnumerator ShopKeepers_StandTheirGround()
        {
            foreach (ShopInteriorDef shop in ShopInteriorRegistry.Interiors)
            {
                yield return Open(shop.SceneName, .8f);
                Assert.IsNotEmpty(Bodies(), shop.SceneName + ": nobody is there");
                yield return PushAgainstEverybody(shop.SceneName, Hero());
            }
        }

        private static List<WorldBody> Bodies() => WorldBodies.All.Where(b => b && b.Stands && b.gameObject.scene == SceneManager.GetActiveScene()).ToList();

        private static Rigidbody2D Hero() => GameObject.FindGameObjectsWithTag("Player").Select(o => o.GetComponent<Rigidbody2D>()).First(b => b && b.gameObject.activeInHierarchy);

        private static IEnumerator Open(string scene, float wait)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/" + scene + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSecondsRealtime(wait);
        }

        // Within one frame, so that nobody walks away meanwhile: from eight sides straight at each of them.
        private static IEnumerator PushAgainstEverybody(string where, Rigidbody2D hero)
        {
            Vector2 home = hero.position;
            foreach (WorldBody body in Bodies())
            {
                Vector2 room = WorldBodies.Room(body.Half);
                for (int side = 0; side < 8; side++)
                {
                    float a = side * Mathf.PI / 4f;
                    Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a));
                    Vector2 at = body.Feet - way * 1.6f;
                    if (WorldMovementBlockingRules.WouldBlockPosition(at, HeroRadius, 0, hero.GetComponentInChildren<Collider2D>())) continue;
                    for (int step = 0; step < 26; step++)
                    {
                        hero.position = at;
                        hero.transform.position = at;
                        at = PlayerMovementBlockingBridge.ResolvePosition(hero, way * Stride);
                        Vector2 off = at - body.Feet;
                        Assert.Greater(new Vector2(off.x / room.x, off.y / room.y).magnitude, .98f, $"{where}: walked into {body.transform.parent?.name}/{body.name} from side {side}");
                    }
                }
            }
            hero.position = home;
            hero.transform.position = home;
            yield return null;
        }
    }
}
#endif
