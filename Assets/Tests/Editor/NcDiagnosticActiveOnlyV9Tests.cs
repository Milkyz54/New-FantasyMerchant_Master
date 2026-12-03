using System;
using System.IO;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 NC-DIAG-1 — the C05/C06 collision trace could never be settled because the diagnostic it
    /// was read from counted disabled objects. MainSceneContentCleanup turns off 13 legacy objects
    /// on Main (the shop merchants, WaterZone, the old DungeonGate, CityZone and more), and those
    /// showed up in the "block=&lt;none&gt; means walk-through" list as if the player could walk
    /// through them - when in fact they are not in the scene's play at all.
    ///
    /// Two of C06's three named gaps (shop NPCs, WaterZone) are on that disabled list, so the
    /// evidence was pointing at objects that had already been moved to CityIndoor / ForestZone.
    /// </summary>
    public class NcDiagnosticActiveOnlyV9Tests
    {
        private const string DiagnosticPath = "Assets/Scripts/Tools/NcBlockingDiagnostic.cs";
        private const string CleanupPath = "Assets/Scripts/Map/MainSceneContentCleanup.cs";

        [Test]
        public void BlockingCensus_CountsOnlyObjectsThatAreActuallyInPlay()
        {
            string src = File.ReadAllText(DiagnosticPath);
            int census = src.IndexOf("int total = 0, nonTrigger = 0", StringComparison.Ordinal);
            Assert.Greater(census, -1, "The collider census moved; this test needs updating.");

            int guard = src.IndexOf("activeInHierarchy", census, StringComparison.Ordinal);
            int logLine = src.IndexOf("COLLIDERS total=", census, StringComparison.Ordinal);

            Assert.Greater(guard, -1, "The collider census no longer skips disabled objects.");
            Assert.Less(guard, logLine, "The active check must happen inside the loop, before the totals are printed.");
        }

        [Test]
        public void WalkThroughList_DoesNotReportDisabledObjectsAsHoles()
        {
            string src = File.ReadAllText(DiagnosticPath);
            int sweep = src.IndexOf("var visible = new List<SpriteRenderer>()", StringComparison.Ordinal);
            Assert.Greater(sweep, -1, "The visible-obstacle sweep moved; this test needs updating.");

            int guard = src.IndexOf("activeInHierarchy", sweep, StringComparison.Ordinal);
            int header = src.IndexOf("VISIBLE within", sweep, StringComparison.Ordinal);

            Assert.Greater(guard, -1, "The walk-through list no longer skips disabled objects.");
            Assert.Less(guard, header, "Disabled objects must be filtered before the list is reported.");
        }

        /// <summary>
        /// Skipped objects are counted and printed, never dropped in silence - otherwise a thing
        /// that is disabled *by mistake* would simply vanish from the report instead of being
        /// visible as a disabled object.
        /// </summary>
        [Test]
        public void SkippedObjects_AreReportedNotSwallowed()
        {
            string src = File.ReadAllText(DiagnosticPath);
            StringAssert.Contains("inactiveSkipped=", src, "The census must say how many disabled objects it skipped.");
            StringAssert.Contains("disabled object(s) skipped", src, "The walk-through list must say how many it skipped.");
        }

        /// <summary>
        /// Two of C06's three gaps name objects on the cleanup list. If they are ever taken off it
        /// they come back into play and the C06 question becomes live again - this test is the
        /// reminder.
        /// </summary>
        [Test]
        public void TheC06NamedObjects_AreStillTheOnesCleanupDisables()
        {
            string src = File.ReadAllText(CleanupPath);
            foreach (string name in new[] { "NpcShopSeedMerchant", "NpcShopLivestockMerchant", "WaterZone" })
            {
                StringAssert.Contains(
                    name,
                    src,
                    name + " left the Main cleanup list, so it is in play again - C06 needs a fresh runtime look.");
            }
        }
    }
}
