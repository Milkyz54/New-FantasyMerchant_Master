using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorExitPortalInteractRulesTests
    {
        [Test]
        public void CanExitDungeonViaDownPath_OnlyFloor1()
        {
            Assert.IsTrue(DungeonFloorEscapeExitInteractRules.CanExitDungeonViaDownPath(1));
            Assert.IsFalse(DungeonFloorEscapeExitInteractRules.CanExitDungeonViaDownPath(2));
            Assert.IsFalse(DungeonFloorEscapeExitInteractRules.CanExitDungeonViaDownPath(10));
        }

        [Test]
        public void Floor1ExitPrompt_IsNonEmpty()
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(DungeonFloorEscapeExitInteractRules.Floor1ExitPrompt));
            StringAssert.Contains("exit dungeon", DungeonFloorEscapeExitInteractRules.Floor1ExitPrompt);
        }
    }
}
