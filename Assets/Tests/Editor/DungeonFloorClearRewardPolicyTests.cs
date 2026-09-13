using FantasyMerchant.Combat.Dungeon;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class DungeonFloorClearRewardPolicyTests
    {
        [Test]
        public void ShouldRecordFloorClearIncome_IsFalse()
        {
            Assert.IsFalse(DungeonFloorClearRewardPolicy.GrantsGoldOnFloorClear);
            Assert.IsFalse(DungeonFloorClearRewardPolicy.ShouldRecordFloorClearIncome(100));
            Assert.IsFalse(DungeonFloorClearRewardPolicy.ShouldRecordFloorClearIncome(500));
        }
    }
}
