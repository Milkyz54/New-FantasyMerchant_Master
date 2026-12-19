using System;
using System.IO;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 BARN-VIT-1 — the barn doors carried the same gap DungeonGate did: they call
    /// SceneManager.LoadScene themselves instead of going through ZoneSceneTeleport, so no HP/STA
    /// snapshot was taken and both the barn and the walk back to Main started on a fresh
    /// PlayerStats at full. These are MonoBehaviour-and-scene bound, so the wiring is checked at
    /// source level; what the snapshot does is covered by PlayerVitalsScenePersistBridgeTests.
    /// </summary>
    public class BarnEntryVitalsV9Tests
    {
        private const string Capture = "PlayerVitalsScenePersistBridge.CaptureActivePlayerBeforeSceneLoad()";

        [Test]
        public void EnteringTheBarn_SnapshotsVitalsFirst()
        {
            AssertCaptureComesBeforeLoad(
                "Assets/Scripts/Farm/LivestockBarnEntrance.cs",
                "SceneManager.LoadScene(BarnNavContext.BarnSceneName)",
                "Entering the barn will refill the bars.");
        }

        [Test]
        public void LeavingTheBarn_SnapshotsVitalsFirst()
        {
            AssertCaptureComesBeforeLoad(
                "Assets/Scripts/Farm/BarnExitPortal.cs",
                "SceneManager.LoadScene(BarnNavContext.MainSceneName)",
                "Walking back to Main will refill the bars.");
        }

        /// <summary>
        /// Midnight takes the hero home by loading Main itself, like the barn doors. Owner playtest
        /// 2026-12-19: 130/130 and 125/125 in the city, 100/100 and 100/100 on waking.
        /// </summary>
        [Test]
        public void BeingSentHomeAtMidnight_SnapshotsVitalsFirst()
        {
            AssertCaptureComesBeforeLoad(
                "Assets/Scripts/Player/StaminaDepletionHandler.cs",
                "SceneManager.LoadScene(mainSceneName)",
                "The hero wakes up with the old 100/100 bars.");
        }

        /// <summary>
        /// Dying away from home woke the hero at 100/100 and 100/100. Plan V9 §7.5 gives back 35% HP; the
        /// owner chose on 2026-12-19 that stamina stays as it was.
        /// </summary>
        [Test]
        public void GoingHomeAfterDeath_HealsThenSnapshots_ThenLoads()
        {
            const string path = "Assets/Scripts/Player/DeathPenaltyHandler.cs";
            AssertCaptureComesBeforeLoad(
                path,
                "SceneManager.LoadScene(mainSceneName)",
                "The hero wakes up with the old 100/100 bars.");

            string src = File.ReadAllText(path);
            int confirm = src.IndexOf("private void ConfirmReturnHome()", StringComparison.Ordinal);
            int heal = src.IndexOf("RestorePartialHp();", confirm, StringComparison.Ordinal);
            int goHome = src.IndexOf("EnsureMainSceneAndWarpHome();", confirm, StringComparison.Ordinal);
            Assert.Less(heal, goHome, "Healed after the trip, the hero would arrive home with 0 HP.");
        }

        /// <summary>The Escape key inside the barn must go through the exit portal, which snapshots;
        /// if it ever loads Main by itself it needs its own snapshot, like the two doors above.</summary>
        [Test]
        public void EscapeInsideTheBarn_LeavesThroughTheExitPortal()
        {
            string src = File.ReadAllText("Assets/Scripts/Farm/BarnInteriorController.cs");
            StringAssert.Contains(
                "BarnExitPortal.ExitBarnToMain()",
                src,
                "The in-barn Escape exit no longer routes through the portal that snapshots vitals.");
        }

        private static void AssertCaptureComesBeforeLoad(string path, string loadCall, string consequence)
        {
            string src = File.ReadAllText(path);
            int capture = src.IndexOf(Capture, StringComparison.Ordinal);
            int load = src.IndexOf(loadCall, StringComparison.Ordinal);

            Assert.Greater(capture, -1, path + " no longer snapshots player vitals. " + consequence);
            Assert.Greater(load, -1, path + " no longer loads that scene by name; this test needs updating.");
            Assert.Less(capture, load, "The snapshot must be taken before LoadScene, while the old scene's player is still alive.");
        }
    }
}
