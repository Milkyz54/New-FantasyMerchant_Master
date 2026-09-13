using FantasyMerchant.Combat.BossRaid;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class BossRaidCommerceSpawnRulesTests
    {
        [Test]
        public void CanStartActiveRaid_RequiresBossPrefabOnly()
        {
            Assert.IsFalse(BossRaidCommerceSpawnRules.CanStartActiveRaid(null));

            GameObject prefabGo = new GameObject("BossPrefab");
            RaidBossEnemy prefab = prefabGo.AddComponent<RaidBossEnemy>();
            Assert.IsTrue(BossRaidCommerceSpawnRules.CanStartActiveRaid(prefab));

            Object.DestroyImmediate(prefabGo);
        }
    }
}
