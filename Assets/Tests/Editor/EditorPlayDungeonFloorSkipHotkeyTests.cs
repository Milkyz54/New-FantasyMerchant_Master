using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Tools;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Temporary test tool, so these cover only the part that can be got wrong silently: asking for a
    /// floor that has no layout. The key handling and the stairs walk need a running dungeon and are
    /// checked in play. Delete alongside EditorPlayDungeonFloorSkipHotkey.cs.
    /// </summary>
    public class EditorPlayDungeonFloorSkipHotkeyTests
    {
        [Test]
        public void SteppingStaysInsideTheRealFloorRange()
        {
            Assert.AreEqual(2, EditorPlayDungeonFloorSkipHotkey.ResolveTargetFloor(1, 1));
            Assert.AreEqual(1, EditorPlayDungeonFloorSkipHotkey.ResolveTargetFloor(2, -1));
        }

        [Test]
        public void TheEndsDoNotRunOff()
        {
            // Floor 11 has no layout and floor 0 does not exist; both would build an empty room.
            Assert.AreEqual(
                DungeonFloorAscendRules.MaxFloor,
                EditorPlayDungeonFloorSkipHotkey.ResolveTargetFloor(DungeonFloorAscendRules.MaxFloor, 1));

            Assert.AreEqual(
                DungeonFloorAscendRules.MinFloor,
                EditorPlayDungeonFloorSkipHotkey.ResolveTargetFloor(DungeonFloorAscendRules.MinFloor, -1));
        }

        [Test]
        public void ItOnlyActsInTheDungeonScene()
        {
            Assert.AreEqual("Dungeon", EditorPlayDungeonFloorSkipHotkey.DungeonSceneName);
        }
    }
}
