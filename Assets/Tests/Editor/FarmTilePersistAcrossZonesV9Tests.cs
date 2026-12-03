using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 FARM-TILE-PERSIST-1 — tilled and planted ground lives on WorldFarmTile GameObjects inside
    /// Main, so unloading Main destroys it. ZoneSceneTeleport stashes the tiles first; the two doors
    /// that call SceneManager.LoadScene themselves did not, so walking into the barn or the dungeon
    /// wiped the vegetable patch and the next save wrote an empty worldFarmTiles array.
    ///
    /// Same shape as the BARN-VIT-1 / DUN-VIT-1 gap one line over: these are MonoBehaviour-and-scene
    /// bound, so the wiring is checked at source level. What the stash itself does is covered by the
    /// WorldFarmTileSaveBridge tests.
    /// </summary>
    public class FarmTilePersistAcrossZonesV9Tests
    {
        private const string Stash = "WorldFarmTileZoneTransitionBridge.CaptureBeforeSceneLoadIfOnMain()";

        /// <summary>
        /// Every file that loads a scene by hand. A new entry here is a new door, and a door that
        /// leaves Main needs the stash — that is exactly the review this list forces.
        /// </summary>
        private static readonly string[] KnownDirectSceneLoaders =
        {
            "Assets/Scripts/Farm/BarnExitPortal.cs",
            "Assets/Scripts/Farm/BarnInteriorController.cs",
            "Assets/Scripts/Farm/LivestockBarnEntrance.cs",
            "Assets/Scripts/Map/DungeonGate.cs",
            "Assets/Scripts/Map/ZoneSceneTeleport.cs",
            "Assets/Scripts/Player/DeathPenaltyHandler.cs",
            "Assets/Scripts/Player/StaminaDepletionHandler.cs"
        };

        [Test]
        public void EnteringTheBarn_StashesTheFarmTilesFirst()
        {
            AssertStashComesBeforeLoad(
                "Assets/Scripts/Farm/LivestockBarnEntrance.cs",
                "SceneManager.LoadScene(BarnNavContext.BarnSceneName)",
                "Walking into the barn will destroy every tilled and planted tile in Main.");
        }

        [Test]
        public void EnteringTheDungeon_StashesTheFarmTilesFirst()
        {
            AssertStashComesBeforeLoad(
                "Assets/Scripts/Map/DungeonGate.cs",
                "SceneManager.LoadScene(dungeonSceneName)",
                "Entering the dungeon from Main will destroy every tilled and planted tile.");
        }

        /// <summary>The path that was always correct; if it stops stashing, every zone breaks at once.</summary>
        [Test]
        public void ZoneSceneTeleport_StillStashesOnBothOverloads()
        {
            string src = File.ReadAllText("Assets/Scripts/Map/ZoneSceneTeleport.cs");
            Assert.AreEqual(
                2,
                CountOccurrences(src, Stash),
                "LoadSceneWithReturn and LoadSceneWithSpawn must each stash the farm tiles before loading.");
        }

        /// <summary>
        /// The doors that only ever load Main (death and exhaustion respawn) do not need the stash —
        /// the capture is a no-op off Main and the restore runs on arrival. This pins that reasoning
        /// so a future reader does not "fix" them.
        /// </summary>
        [Test]
        public void RespawnLoaders_DoNotNeedTheStash_BecauseTheyOnlyEverLoadMain()
        {
            foreach (string path in new[]
                     {
                         "Assets/Scripts/Player/DeathPenaltyHandler.cs",
                         "Assets/Scripts/Player/StaminaDepletionHandler.cs"
                     })
            {
                string src = File.ReadAllText(path);
                StringAssert.Contains(
                    "SceneManager.LoadScene(mainSceneName)",
                    src,
                    path + " now loads something other than Main; if it can leave Main it needs the stash.");
            }
        }

        /// <summary>
        /// The guard that closes the class. DUN-VIT-1, BARN-VIT-1 and this bug were all one thing:
        /// a new door was added that loads a scene itself and silently skipped what ZoneSceneTeleport
        /// does first. If this list goes stale, that happens again.
        /// </summary>
        [Test]
        public void NoUnreviewedDoorLoadsASceneByHand()
        {
            List<string> found = Directory
                .GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories)
                .Where(path => File.ReadAllText(path).Contains("SceneManager.LoadScene("))
                .Select(path => path.Replace(Path.DirectorySeparatorChar, '/'))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();

            string[] unreviewed = found.Except(KnownDirectSceneLoaders, StringComparer.Ordinal).ToArray();
            Assert.IsEmpty(
                unreviewed,
                "New scene loader(s) found: " + string.Join(", ", unreviewed) +
                ". If any of them can leave Main, it must call " + Stash +
                " before LoadScene or the player's farm tiles are destroyed. Then add it to KnownDirectSceneLoaders.");

            string[] gone = KnownDirectSceneLoaders.Except(found, StringComparer.Ordinal).ToArray();
            Assert.IsEmpty(gone, "These no longer load a scene by hand; drop them from the list: " + string.Join(", ", gone));
        }

        private static void AssertStashComesBeforeLoad(string path, string loadCall, string consequence)
        {
            string src = File.ReadAllText(path);
            int stash = src.IndexOf(Stash, StringComparison.Ordinal);
            int load = src.IndexOf(loadCall, StringComparison.Ordinal);

            Assert.Greater(stash, -1, path + " no longer stashes the farm tiles. " + consequence);
            Assert.Greater(load, -1, path + " no longer loads that scene by name; this test needs updating.");
            Assert.Less(stash, load, "The stash must happen before LoadScene, while Main's tiles still exist.");
        }

        private static int CountOccurrences(string haystack, string needle)
        {
            int count = 0;
            int at = haystack.IndexOf(needle, StringComparison.Ordinal);
            while (at >= 0)
            {
                count++;
                at = haystack.IndexOf(needle, at + needle.Length, StringComparison.Ordinal);
            }

            return count;
        }
    }
}
