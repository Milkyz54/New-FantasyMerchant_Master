using System;
using System.IO;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Owner decision 2026-12-06, after a playtest on day 1 opened the hero panel with H while J
    /// refused it with "Hero swap locked - Reach day 3, or hero level 2".
    ///
    /// <para>Both keys already opened the same panel (HS3, HeroSwapUnifiedOpenBridge), but only J
    /// went through ProgressiveUIGatekeeper. H, and the on-screen Swap Hero button, called the
    /// bridge straight through. So H is gone and the gate moved into the bridge, which is the one
    /// point every remaining door passes.</para>
    ///
    /// <para>This overrides HERO_System_Integration_Checkpoints §HS3, which specifies "UI กด J / H
    /// ผ่าน HeroSwapUnifiedOpenBridge" - the owner was shown that line and chose one key anyway.</para>
    /// </summary>
    public sealed class HeroSwapHKeyRemovedV9Tests
    {
        private const string PanelPath = "Assets/Scripts/UI/HeroSwapPanel.cs";
        private const string BridgePath = "Assets/Scripts/UI/HeroSwapUnifiedOpenBridge.cs";

        [Test]
        public void HeroSwapPanel_NoLongerBindsAKeyToTheProgressionPanel()
        {
            string src = File.ReadAllText(PanelPath);

            StringAssert.DoesNotContain(
                "KeyCode.H",
                src,
                "H is bound again. The owner asked for one key, and J is the one that keeps it.");
            StringAssert.DoesNotContain(
                "toggleKey",
                src,
                "A toggle key is back on HeroSwapPanel; it is the second door this change removed.");
        }

        [Test]
        public void TheProgressionPanel_StillHasItsOwnKey()
        {
            // Removing one door must not leave the panel unreachable.
            StringAssert.Contains(
                "KeyCode.J",
                File.ReadAllText("Assets/Scripts/UI/HeroActiveSwapPanel.cs"),
                "J is gone too, so nothing opens the hero panel from the keyboard at all.");
        }

        [Test]
        public void TheBridge_AsksTheGatekeeper_BeforeItOpensThePanel()
        {
            string src = File.ReadAllText(BridgePath);
            int entry = src.IndexOf("TryOpenProgressionHeroPanel", StringComparison.Ordinal);
            Assert.Greater(entry, -1, $"TryOpenProgressionHeroPanel is gone from {BridgePath}.");

            int gate = src.IndexOf("HeroActiveSwapPanelKey", entry, StringComparison.Ordinal);
            Assert.Greater(
                gate,
                entry,
                "The bridge opens the hero panel without consulting ProgressiveUIGatekeeper. The "
                + "on-screen Swap Hero button comes through here, so the day-3 / Lv.2 gate is off.");

            int open = src.IndexOf("active.OpenPanel()", entry, StringComparison.Ordinal);
            Assert.Greater(open, gate, "The gate is checked after the panel is already open.");
        }
    }
}
