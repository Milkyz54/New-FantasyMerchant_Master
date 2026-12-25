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
            yield return Open(zone, 1f);
            // At noon everybody is out.
            foreach (Environment.GameClock clock in Object.FindObjectsByType<Environment.GameClock>(FindObjectsSortMode.None)) clock.SetTime(12, 0);
            yield return new WaitForSecondsRealtime(2f);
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

        /// <summary>Owner, 2026-12-25: the hero could still walk through some of the townsfolk. Level with their feet, as one meets them in the street.</summary>
        [UnityTest]
        [Timeout(170000)]
        public IEnumerator Townsfolk_AreMetFaceToFace_AndNeverSteppedThrough()
        {
            yield return Open("CityIndoor", 1f);
            foreach (Environment.GameClock clock in Object.FindObjectsByType<Environment.GameClock>(FindObjectsSortMode.None)) clock.SetTime(12, 0);
            yield return new WaitForSecondsRealtime(3f);
            Rigidbody2D hero = Hero();
            Vector2 home = hero.position, feet = WorldBodies.HeroFeet;
            int met = 0, alone = 0;
            foreach (WorldBody body in Bodies().Where(b => b.Firm > 0f))
                foreach (float side in new[] { -1f, 1f })
                    foreach (float off in new[] { -.15f, 0f, .15f })
                    {
                        Vector2 at = body.Feet - feet + new Vector2(-1.4f * side, off);
                        if (WorldMovementBlockingRules.WouldBlockPosition(at, HeroRadius, 0, hero.GetComponentInChildren<Collider2D>())) continue;
                        met++;
                        float nearest = float.MaxValue;
                        for (int step = 0; step < 34; step++)
                        {
                            hero.position = at;
                            hero.transform.position = at;
                            at = PlayerMovementBlockingBridge.ResolvePosition(hero, Vector2.right * side * Stride);
                            nearest = Mathf.Min(nearest, ((at + feet - body.Feet) / body.Room).magnitude);
                        }
                        Assert.Greater(nearest, .98f, $"stepped into {body.transform.parent?.name} from {(side > 0f ? "the left" : "the right")}, {off} off the middle");
                        // Where two stand together, the way round the one may lead past the other as well: past, not through.
                        if (Bodies().Any(b => b != body && b.Stands && Mathf.Abs(b.Feet.x - body.Feet.x) < 2.4f && Mathf.Abs(b.Feet.y - body.Feet.y) < 1.2f)) continue;
                        alone++;
                        Assert.Greater(Mathf.Abs(at.x - body.Feet.x), .4f, $"walked through {body.transform.parent?.name} from {(side > 0f ? "the left" : "the right")}, {off} off the middle");
                        Assert.Less((at.x - body.Feet.x) * side, 0f, $"came out behind {body.transform.parent?.name}");
                    }
            Assert.Greater(met, 60, "Hardly anybody was in the street");
            Assert.Greater(alone, 20, "Nobody stood by themselves");

            // Somebody who walks up to a hero standing still goes round them.
            hero.position = home;
            hero.transform.position = home;
            yield return null;
            Transform walker = Bodies().First(b => b.transform.parent && b.transform.parent.name.StartsWith("Resident_")).transform;
            Vector2 start = (Vector2)hero.transform.position + feet + Vector2.left * 2f, to = start + Vector2.right * 4f;
            GameObject one = walker.parent.gameObject;
            Vector3 lift = one.transform.position - walker.position;
            Object.FindFirstObjectByType<MarketHillFolk>().enabled = false;
            WorldBody own = walker.GetComponent<WorldBody>();
            one.transform.position = (Vector3)start + lift;
            for (int i = 0; i < 200 && ((Vector2)walker.position - to).sqrMagnitude > .01f; i++)
            {
                Vector3 next = Vector3.MoveTowards(one.transform.position, (Vector3)to + lift, .04f);
                one.transform.position = WorldBodies.RoundHero(one, one.transform.position, next, (Vector3)to + lift);
                Vector2 gap = (Vector2)walker.position - ((Vector2)hero.transform.position + feet);
                Assert.Greater(new Vector2(gap.x / own.Room.x, gap.y / own.Room.y).magnitude, .98f, "A resident walked through the hero");
            }
            Assert.Less(((Vector2)walker.position - to).magnitude, .15f, "The resident never got past the hero");
        }

        /// <summary>A passer-by's solid circle bars the way; it does not push a hero it comes to overlap.</summary>
        [UnityTest]
        [Timeout(170000)]
        public IEnumerator APassersSolidCircle_DoesNotShoveTheHero()
        {
            yield return Open("CityIndoor", 1f);
            Rigidbody2D hero = Hero();
            CircleCollider2D circle = null;
            for (float since = Time.realtimeSinceStartup; !circle && Time.realtimeSinceStartup - since < 10f;)
            {
                yield return null;
                circle = Object.FindObjectsByType<CircleCollider2D>(FindObjectsSortMode.None).FirstOrDefault(c => !c.isTrigger && c.enabled && c.name == WorldMovementActorColliderBridge.ChildName && c.transform.parent.name.StartsWith("Pedestrian_"));
            }
            Assert.IsNotNull(circle, "No passer-by has a solid circle");
            Transform one = circle.transform.parent;
            foreach (MonoBehaviour mind in one.GetComponents<MonoBehaviour>()) mind.enabled = false;
            Vector2 at = hero.position;
            one.position = at + new Vector2(.5f, 0f);
            yield return new WaitForSeconds(1f);
            Assert.Less(Vector2.Distance(hero.position, at), .01f, "The hero is shoved aside");
        }

        /// <summary>Whoever comes along the street stops for a hero who stands there, or goes round, and never shoves.</summary>
        [UnityTest]
        [Timeout(170000)]
        public IEnumerator PassersBy_DoNotPushAHeroWhoStandsStill()
        {
            yield return Open("CityIndoor", 1f);
            foreach (Environment.GameClock clock in Object.FindObjectsByType<Environment.GameClock>(FindObjectsSortMode.None)) clock.SetTime(12, 0);
            yield return new WaitForSecondsRealtime(2f);
            Rigidbody2D hero = Hero();
            Collider2D own = hero.GetComponentInChildren<Collider2D>();
            float whole = WorldMovementBlockingRules.ResolveBodyRadius(hero, own) + .02f; // set down half inside a wall, physics would move the hero out
            var shoved = new List<string>();
            int met = 0;
            for (int round = 0; round < 6 && met < 6; round++) // some of them only stand and look about
            foreach (Transform one in Bodies().Where(b => b.transform.parent && b.transform.parent.name.StartsWith("Pedestrian_")).Select(b => b.transform.parent).ToList())
            {
                if (met >= 6) break;
                if (!one) continue;
                Vector2 was = one.position;
                yield return new WaitForSeconds(.2f);
                if (!one) continue;
                Vector2 way = (Vector2)one.position - was;
                if (way.magnitude < .02f) continue; // it stands and looks about
                Vector2 at = (Vector2)one.position + way.normalized * 1.15f;
                if (WorldMovementBlockingRules.WouldBlockPosition(at, whole, 0, own)) continue;
                ZoneSceneTeleport.ApplyToPlayer(hero.gameObject, at);
                Core.PlayerPositionMovementClampSafeSyncBridge.Sync(hero.gameObject, at);
                float near = float.MaxValue, far = 0f;
                for (float since = Time.time; Time.time - since < 1.6f;)
                {
                    yield return null;
                    if (one) near = Mathf.Min(near, Vector2.Distance(one.position, hero.position));
                    far = Mathf.Max(far, Vector2.Distance(hero.position, at));
                }
                if (near > 1f) continue; // it turned off before
                met++;
                if (far > .03f) shoved.Add($"{one.name} came as near as {near:0.00} and pushed the hero {far:0.00} from {at:0.00}, by " + string.Join(", ", Physics2D.OverlapCircleAll(at, whole).Where(c => c != own && !c.isTrigger).Select(c => (c.transform.parent ? c.transform.parent.name + "/" : "") + c.name)));
            }
            Assert.Greater(met, 2, "Hardly anybody came along");
            Assert.IsEmpty(shoved, string.Join("; ", shoved));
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
            Vector2 home = hero.position, feet = WorldBodies.HeroFeet;
            Assert.AreEqual(-.5f, feet.y, .06f, "The hero's feet are not where the picture shows them");
            // Everybody who is drawn as a person has a body: nobody may be left out, whichever system put them there.
            foreach (SpriteRenderer who in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                if (who.enabled && !who.forceRenderingOff && who.sprite && who.color.a > .5f && who.name is not ("Shade" or "Outline") && WorldBodies.Person(who.sprite.name))
                    Assert.IsTrue(who.TryGetComponent(out WorldBody own) && own.Stands, $"{where}: {who.sprite.name} under {who.transform.parent?.name} has no body");
            foreach (WorldBody body in Bodies())
            {
                Vector2 room = body.Room;
                for (int side = 0; side < 8; side++)
                {
                    float a = side * Mathf.PI / 4f;
                    Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a));
                    Vector2 at = body.Feet - feet - way * 1.6f;
                    if (WorldMovementBlockingRules.WouldBlockPosition(at, HeroRadius, 0, hero.GetComponentInChildren<Collider2D>())) continue;
                    for (int step = 0; step < 26; step++)
                    {
                        hero.position = at;
                        hero.transform.position = at;
                        at = PlayerMovementBlockingBridge.ResolvePosition(hero, way * Stride);
                        Vector2 off = at + feet - body.Feet;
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
