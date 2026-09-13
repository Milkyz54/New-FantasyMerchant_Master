using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class RaidCombatPlayerStatsAuthorityTests
    {
        private GameObject taggedPlayer;
        private GameObject stalePlayer;

        [SetUp]
        public void SetUp()
        {
            GameObject[] scenePlayers = GameObject.FindGameObjectsWithTag("Player");
            for (int i = 0; i < scenePlayers.Length; i++)
            {
                Object.DestroyImmediate(scenePlayers[i]);
            }

            taggedPlayer = new GameObject("TaggedPlayer");
            taggedPlayer.tag = "Player";
            PlayerStats taggedStats = taggedPlayer.AddComponent<PlayerStats>();
            taggedStats.TakeDamage(10);

            stalePlayer = new GameObject("StalePlayer");
            PlayerStats staleStats = stalePlayer.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(staleStats);
        }

        [TearDown]
        public void TearDown()
        {
            if (taggedPlayer != null)
            {
                Object.DestroyImmediate(taggedPlayer);
            }

            if (stalePlayer != null)
            {
                Object.DestroyImmediate(stalePlayer);
            }
        }

        [Test]
        public void ResolveAuthoritative_PrefersTaggedPlayerOverStaleInstance()
        {
            PlayerStats resolved = RaidCombatPlayerStatsAuthority.ResolveAuthoritative();

            Assert.IsNotNull(resolved);
            Assert.AreSame(taggedPlayer.GetComponent<PlayerStats>(), resolved);
            Assert.AreEqual(90, resolved.CurrentHp);
        }
    }
}
