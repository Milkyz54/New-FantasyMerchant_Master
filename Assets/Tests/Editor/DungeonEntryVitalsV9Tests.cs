using System;
using System.IO;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 DUN-VIT-1 — walking into the dungeon refilled HP/STA. Every other zone portal loads through
    /// ZoneSceneTeleport, which snapshots vitals first; DungeonGate calls SceneManager.LoadScene itself
    /// and was not taking the snapshot, so the Dungeon scene started on a fresh PlayerStats at full.
    /// Interact() is MonoBehaviour-and-scene bound, so the wiring is checked at source level. What the
    /// snapshot itself does is covered by PlayerVitalsScenePersistBridgeTests.
    /// </summary>
    public class DungeonEntryVitalsV9Tests
    {
        private const string Capture = "PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad()";

        [Test]
        public void DungeonGate_SnapshotsVitalsBeforeLoadingTheDungeon()
        {
            string src = File.ReadAllText("Assets/Scripts/Map/DungeonGate.cs");
            int capture = src.IndexOf(Capture, StringComparison.Ordinal);
            int load = src.IndexOf("SceneManager.LoadScene(dungeonSceneName)", StringComparison.Ordinal);

            Assert.Greater(capture, -1, "DungeonGate no longer snapshots player vitals; entering the dungeon will refill the bars.");
            Assert.Greater(load, -1, "DungeonGate no longer loads the dungeon scene by name; this test needs updating.");
            Assert.Less(capture, load, "The snapshot must be taken before LoadScene, while the old scene's player is still alive.");
        }

        [Test]
        public void ZoneSceneTeleport_StillSnapshotsForEveryOtherPortal()
        {
            string src = File.ReadAllText("Assets/Scripts/Map/ZoneSceneTeleport.cs");
            Assert.Greater(
                src.IndexOf(Capture, StringComparison.Ordinal),
                -1,
                "ZoneSceneTeleport is the shared capture point for every other zone portal; without it they all refill on transition.");
        }
    }
}
