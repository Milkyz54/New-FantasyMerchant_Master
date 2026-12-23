using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Owner decision 2026-12-23: chests open, once a day each, and hold what their floor already drops.</summary>
    public sealed class DungeonChestRulesTests
    {
        private string saved;

        [SetUp]
        public void SetUp()
        {
            saved = PlayerPrefs.HasKey(DungeonChestSaveBridge.PlayerPrefsKey) ? PlayerPrefs.GetString(DungeonChestSaveBridge.PlayerPrefsKey) : null;
            DungeonChestSaveBridge.ClearSaved();
        }

        [TearDown]
        public void TearDown()
        {
            if (saved == null) PlayerPrefs.DeleteKey(DungeonChestSaveBridge.PlayerPrefsKey);
            else PlayerPrefs.SetString(DungeonChestSaveBridge.PlayerPrefsKey, saved);
            PlayerPrefs.Save();
        }

        [Test]
        public void ACommonDrop_IsFoundMoreOftenThanARareOne()
        {
            float[] weights = { 0.6f, 0f, 0.2f };
            int[] found = new int[3];
            for (int i = 0; i < 80; i++) found[DungeonChestRules.Pick(weights, (i + 0.5f) / 80f)]++;
            CollectionAssert.AreEqual(new[] { 60, 0, 20 }, found);
        }

        [TestCase(0f, 1)]
        [TestCase(1f, 2)]
        public void TheEndsOfTheRoll_StayOnWhatCanDrop(float roll, int expected)
        {
            Assert.AreEqual(expected, DungeonChestRules.Pick(new[] { 0f, 0.5f, 0.5f, 0f }, roll));
        }

        [Test]
        public void NothingThatDrops_MeansNothingToPick()
        {
            Assert.AreEqual(-1, DungeonChestRules.Pick(new float[0], 0.5f));
            Assert.AreEqual(-1, DungeonChestRules.Pick(new[] { 0f, 0f }, 0.5f));
        }

        [Test]
        public void AnOpenedChest_StaysEmptyThatDayOnly_AndLeavesTheOthersAlone()
        {
            DungeonChestSaveBridge.MarkOpened(4, 10, 1);
            DungeonChestSaveBridge.MarkOpened(4, 3, 0);

            Assert.IsTrue(DungeonChestSaveBridge.IsOpened(4, 10, 1));
            Assert.IsTrue(DungeonChestSaveBridge.IsOpened(4, 3, 0));
            Assert.IsFalse(DungeonChestSaveBridge.IsOpened(4, 10, 0), "The other chest on floor 10");
            Assert.IsFalse(DungeonChestSaveBridge.IsOpened(5, 10, 1), "The next day");

            DungeonChestSaveBridge.MarkOpened(5, 1, 0);
            Assert.IsFalse(DungeonChestSaveBridge.IsOpened(5, 3, 0), "Yesterday's chests came along into today");
        }

        [Test]
        public void AnUnreadableRecord_LeavesTheChestsClosed()
        {
            PlayerPrefs.SetString(DungeonChestSaveBridge.PlayerPrefsKey, "{not a record");
            Assert.IsFalse(DungeonChestSaveBridge.IsOpened(0, 1, 0));
            DungeonChestSaveBridge.MarkOpened(0, 1, 0);
            Assert.IsTrue(DungeonChestSaveBridge.IsOpened(0, 1, 0));
        }

        [Test]
        public void EveryFloorsChest_HoldsSomething()
        {
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
                Assert.Greater(DungeonFloorDataCatalog.Load(floor).ChestRolls, 0, "Floor " + floor);
        }
    }
}
