using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSwapSystemTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroSwapCooldownBridge.ClearCooldown();
            HeroSwapCooldownBridge.LoadFromPrefs();
            HeroSwapContextRules.OverrideIsInDungeonForTests = null;
            HeroSwapContextRules.OverrideIsInCombatForTests = null;
            HeroProgressionSaveBridge.ClearSaved();
            HeroProgressionSystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroSwapCooldownBridge.ClearCooldown();
            HeroSwapContextRules.OverrideIsInDungeonForTests = null;
            HeroSwapContextRules.OverrideIsInCombatForTests = null;
            HeroProgressionSaveBridge.ClearSaved();
            DestroyHosts();
        }

        [Test]
        public void TrySwap_Succeeds_UnlocksCooldown()
        {
            HeroUnlockStateSystem unlock = CreateUnlock();
            unlock.UnlockHero("HR001");
            HeroSwapResult result = HeroSwapSystem.TrySwap("HR001");
            Assert.IsTrue(result.success);
            Assert.AreEqual("HR001", unlock.ActiveHeroId);
            Assert.Greater(HeroSwapCooldownBridge.GetRemainingSeconds(), 500f);
            DestroyHost(unlock.gameObject);
        }

        [Test]
        public void TrySwap_BlockedInDungeon()
        {
            HeroUnlockStateSystem unlock = CreateUnlock();
            unlock.UnlockHero("HR001");
            HeroSwapContextRules.OverrideIsInDungeonForTests = () => true;
            HeroSwapResult result = HeroSwapSystem.TrySwap("HR001");
            Assert.IsFalse(result.success);
            Assert.AreEqual(HeroSwapFailReason.InDungeon, result.reason);
            DestroyHost(unlock.gameObject);
        }

        [Test]
        public void TrySwap_BlockedInCombat()
        {
            HeroUnlockStateSystem unlock = CreateUnlock();
            unlock.UnlockHero("HR001");
            HeroSwapContextRules.OverrideIsInCombatForTests = () => true;
            HeroSwapResult result = HeroSwapSystem.TrySwap("HR001");
            Assert.IsFalse(result.success);
            Assert.AreEqual(HeroSwapFailReason.InCombat, result.reason);
            DestroyHost(unlock.gameObject);
        }

        [Test]
        public void TrySwap_BlockedOnCooldown()
        {
            HeroUnlockStateSystem unlock = CreateUnlock();
            unlock.UnlockHero("HR001");
            unlock.UnlockHero("HR002");
            Assert.IsTrue(HeroSwapSystem.TrySwap("HR001").success);
            HeroSwapResult second = HeroSwapSystem.TrySwap("HR002");
            Assert.IsFalse(second.success);
            Assert.AreEqual(HeroSwapFailReason.OnCooldown, second.reason);
            DestroyHost(unlock.gameObject);
        }

        [Test]
        public void CooldownBridge_PersistsAcrossLoad()
        {
            HeroUnlockStateSystem unlock = CreateUnlock();
            HeroSwapCooldownBridge.StartCooldown(600);
            long endBefore = long.Parse(PlayerPrefs.GetString(HeroSwapCooldownBridge.PlayerPrefsKey, "0"));
            HeroSwapCooldownBridge.LoadFromPrefs();
            Assert.Greater(HeroSwapCooldownBridge.GetRemainingSeconds(), 500f);
            HeroSwapCooldownBridge.ClearCooldown();
            DestroyHost(unlock.gameObject);
        }

        [Test]
        public void ResolveSwapCooldownSeconds_ReadsJson()
        {
            Assert.AreEqual(600, HeroSwapSystem.ResolveSwapCooldownSeconds());
        }

        private static HeroUnlockStateSystem CreateUnlock()
        {
            GameObject go = new GameObject("HeroUnlockTest");
            go.AddComponent<HeroProgressionSystem>();
            HeroUnlockStateSystem unlock = go.AddComponent<HeroUnlockStateSystem>();
            unlock.ApplyDefaultNewGameState();
            return unlock;
        }

        private static void DestroyHosts()
        {
            HeroProgressionSystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
            HeroActiveSwapPanel[] panels = Object.FindObjectsByType<HeroActiveSwapPanel>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < panels.Length; i++)
            {
                if (panels[i] != null)
                {
                    DestroyHost(panels[i].gameObject);
                }
            }
        }

        private static void DestroyHost(GameObject go)
        {
            if (go != null)
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
