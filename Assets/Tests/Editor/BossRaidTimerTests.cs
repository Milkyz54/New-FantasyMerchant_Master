using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BossRaidTimerTests
    {
        [Test]
        public void RaidActiveCountdown_StartsAt1200Seconds_WhenRaidBecomesActive()
        {
            var go = new GameObject("raid");
            var raid = go.AddComponent<BossRaidManager>();
            raid.EditModeTests_SetActiveRaidCountdown(1200f);
            Assert.AreEqual(1200f, raid.EditModeTests_GetRaidTimeRemaining(), 0.001f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void RaidCountdown_ReachesZero_AbortsRaid_ToIdle()
        {
            var go = new GameObject("raid");
            var raid = go.AddComponent<BossRaidManager>();
            raid.EditModeTests_SetActiveRaidCountdown(2f);
            raid.EditModeTests_AdvanceRaidCountdown(3f);
            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
            Assert.AreEqual(0f, raid.EditModeTests_GetRaidTimeRemaining(), 0.001f);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void RaidTimeRemaining_SerializesInGameSaveFile()
        {
            var original = new GameSaveFile
            {
                saveDataVersion = 1,
                gold = 10,
                playerHeroId = "HERO_A",
                wasRaidActiveOnSave = true,
                raidTimeRemaining = 777.25f
            };
            string json = JsonUtility.ToJson(original);
            GameSaveFile copy = JsonUtility.FromJson<GameSaveFile>(json);
            Assert.AreEqual(777.25f, copy.raidTimeRemaining, 0.001f);
        }
    }
}
